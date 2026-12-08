-- =====================================================================================
-- Stock VS Payable, day weighted averages, in a single round trip.
--
-- Stock, rates and payable balances are step functions: they only move on a day that
-- actually carries a transaction, a ledger entry or a price sheet. Rather than replaying
-- the window one day at a time, the opening balance and the movements are read once, then
-- the change points are walked with window functions and each segment is weighted by the
-- number of days it covers. The averages come out the same, but the work no longer grows
-- with the length of the date range.
--
-- Every domain constant arrives as a parameter so the values stay owned by C# (Enum.cs)
-- and cannot drift away from this file. EF global query filters do NOT apply to raw SQL,
-- so the Status predicates below are written out by hand and must be kept in step with
-- DbContext.OnModelCreating.
--
-- Date predicates deliberately compare a bare column against a constant. Wrapping the
-- column instead (date_trunc / +interval) makes them non-sargable, which loses the index
-- and wrecks the planner's row estimates.
-- =====================================================================================

WITH itm AS (
    SELECT i."ItemCode"    AS ic,
           i."CompanyCode" AS comp,
           CASE @rate_kind WHEN 1 THEN i."ActualRate"
                           WHEN 2 THEN i."PurchaseRate"
                           WHEN 3 THEN i."SalemanRate"
                           WHEN 4 THEN i."NetCost"
                           ELSE        i."RetailRate" END AS base_rate
    FROM "Items" i
    WHERE (@companies     = @all_data OR POSITION(i."CompanyCode"  IN @companies)     > 0)
      AND (@categories    = @all_data OR POSITION(i."CategoryCode" IN @categories)    > 0)
      AND (@subcategories = @all_data OR POSITION(i."CapacityCode" IN @subcategories) > 0)
      AND (@item_types    = @all_data OR POSITION(i."TypeCode"     IN @item_types)    > 0)
),

-- Transactions in scope for the whole financial year up to the end of the window.
tx AS (
    SELECT t."ItemCode"              AS ic,
           t."CompanyCode"           AS br,
           t."TransactionDate"::date AS d,
           CASE WHEN t."Type" = ANY(@stock_out_types) THEN -t."Quantity" ELSE t."Quantity" END AS q
    FROM "Transactions" t
    JOIN itm           ON itm.ic   = t."ItemCode"
    JOIN "Companies" c ON c."Code" = t."CompanyCode"
    WHERE t."TransactionYear"  = @financial_year
      AND t."TransactionDate" >= @fy_start
      AND t."TransactionDate" <  @d_to + 1
      AND c."Status" <> @status_not_active
      AND (t."TransactionStatus" IS NULL OR t."TransactionStatus" <> @txn_pending)
      AND t."Status" <> @status_deleted
      AND (@branches = @all_data OR POSITION(t."CompanyCode" IN @branches) > 0)
),

-- Price sheets, collapsed to the last sheet posted per item per day.
pc AS (
    SELECT DISTINCT ON (d."ItemCode", d."CreationDate"::date)
           d."ItemCode"              AS ic,
           d."CreationDate"::date    AS d,
           CASE @rate_kind WHEN 1 THEN d."ActualRate"
                           WHEN 2 THEN d."PurchaseRate"
                           WHEN 3 THEN d."SalemanRate"
                           WHEN 4 THEN d."NetCost"
                           ELSE        d."RetailRate" END AS rate
    FROM "PriceChangeDetails" d
    JOIN "PriceChangeHeaders" h ON h."Id" = d."PriceChangeHeaderId"
    JOIN itm ON itm.ic = d."ItemCode"
    WHERE @rate_follows_sheets
      AND d."CreationDate" < @d_to + 1
      AND d."Status" = @status_active
      AND h."Status" = @status_active
      AND (h."SheetType"     IS NULL OR h."SheetType" = ANY(@sheet_types))
      AND (h."CostSheetType" IS NULL OR h."CostSheetType" = @cost_sheet_policy)
    ORDER BY d."ItemCode", d."CreationDate"::date, d."CreationDate" DESC
),

-- Opening balances (before the window) and in window movements.
open_q AS (SELECT ic, br,    SUM(q) AS v FROM tx WHERE d <  @d_from GROUP BY 1, 2),
mv     AS (SELECT ic, br, d, SUM(q) AS v FROM tx WHERE d >= @d_from GROUP BY 1, 2, 3),
open_r AS (SELECT DISTINCT ON (ic) ic, rate FROM pc WHERE d <  @d_from ORDER BY ic, d DESC),
pr     AS (SELECT ic, d, rate               FROM pc WHERE d >= @d_from AND d <= @d_to),
keys   AS (SELECT ic, br FROM open_q UNION SELECT ic, br FROM mv),

-- One row per change point. pri lets a sheet posted on the window's first day win over
-- the carried in opening rate, which lands on that same day.
ev AS (
    SELECT k.ic, k.br, @d_from AS d, COALESCE(o.v, 0)::numeric AS delta, orr.rate, 0 AS pri
    FROM keys k
    LEFT JOIN open_q o   ON o.ic   = k.ic AND o.br = k.br
    LEFT JOIN open_r orr ON orr.ic = k.ic
    UNION ALL
    SELECT ic, br, d, v::numeric, NULL, 0 FROM mv
    UNION ALL
    SELECT k.ic, k.br, pr.d, 0::numeric, pr.rate, 1 FROM keys k JOIN pr ON pr.ic = k.ic
),
coll AS (
    SELECT ic, br, d,
           SUM(delta) AS delta,
           (ARRAY_AGG(rate ORDER BY pri DESC) FILTER (WHERE rate IS NOT NULL))[1] AS rate
    FROM ev GROUP BY 1, 2, 3
),

-- Running quantity, the group id used to carry a rate forward, and the segment length.
run AS (
    SELECT ic, br, d,
           SUM(delta)  OVER w AS stock,
           rate,
           count(rate) OVER w AS rate_grp,
           LEAD(d)     OVER w AS next_d
    FROM coll WINDOW w AS (PARTITION BY ic, br ORDER BY d)
),
filled AS (
    SELECT r.*, first_value(rate) OVER (PARTITION BY ic, br, rate_grp ORDER BY d) AS held_rate
    FROM run r
),
seg AS (
    SELECT itm.comp,
           f.stock,
           (LEAST(COALESCE(f.next_d, @d_to + 1), @d_to + 1) - f.d) AS days,
           -- Today is always priced off the item rate, never off a sheet.
           CASE WHEN f.d = @today THEN itm.base_rate
                ELSE COALESCE(f.held_rate, itm.base_rate) END AS rate,
           COALESCE(f.next_d, @d_to + 1) >= @d_to + 1 AS is_closing
    FROM filled f
    JOIN itm ON itm.ic = f.ic
    WHERE CASE @zone_mode WHEN 1 THEN f.stock >  0
                          WHEN 2 THEN f.stock <  0
                          WHEN 3 THEN f.stock =  0
                          WHEN 4 THEN f.stock <> 0
                          WHEN 5 THEN f.stock >  1
                          ELSE TRUE END
),
stock_avg AS (
    SELECT comp,
           SUM(stock * COALESCE(rate, 0) * days)::numeric / (@d_to - @d_from + 1) AS avg_amount,
           SUM(stock) FILTER (WHERE is_closing)                                   AS closing_qty
    FROM seg GROUP BY 1
),

-- Payable: the same walk, one balance per company instead of per item and branch.
led AS (
    SELECT ctl."CompanyCode" AS comp,
           (l."TransactionDate" + make_interval(hours => @utc_offset))::date AS d,
           (l."DebitAmount" - l."CreditAmount") AS amt
    FROM "Ledgers" l
    JOIN "Masters"  m   ON m."AccountCode" = l."AccountCode" AND m."BranchCode" = l."CompanyCode"
    JOIN "Controls" ctl ON ctl."Code" = m."ControlCode"
    WHERE l."TransactionYear"  = @financial_year
      AND l."TransactionDate" >= @fy_start
      AND l."TransactionDate" <  (@d_to + 1) - make_interval(hours => @utc_offset)
      AND l."CompanyCode" = @head_office
      AND l."Status" <> @status_deleted
      AND ctl."CompanyCode" IS NOT NULL
      AND (@companies = @all_data OR POSITION(ctl."CompanyCode" IN @companies) > 0)
),
pay_open AS (SELECT comp,    SUM(amt) AS v FROM led WHERE d <  @d_from GROUP BY 1),
pay_mv   AS (SELECT comp, d, SUM(amt) AS v FROM led WHERE d >= @d_from GROUP BY 1, 2),
pay_keys AS (SELECT comp FROM pay_open UNION SELECT comp FROM pay_mv),
pay_ev AS (
    SELECT k.comp, @d_from AS d, COALESCE(o.v, 0) AS v
    FROM pay_keys k LEFT JOIN pay_open o ON o.comp = k.comp
    UNION ALL
    SELECT comp, d, v FROM pay_mv
),
pay_coll AS (SELECT comp, d, SUM(v) AS v FROM pay_ev GROUP BY 1, 2),
pay_run AS (
    SELECT comp, d, SUM(v) OVER w AS bal, LEAD(d) OVER w AS next_d
    FROM pay_coll WINDOW w AS (PARTITION BY comp ORDER BY d)
),
pay_avg AS (
    SELECT comp,
           SUM(bal * (LEAST(COALESCE(next_d, @d_to + 1), @d_to + 1) - d))::numeric
             / (@d_to - @d_from + 1) AS avg_amount
    FROM pay_run GROUP BY 1
),

-- Head office sale for the window, company wise.
ho_sale AS (
    SELECT itm.comp,
           SUM(CASE WHEN t."Type" = ANY(@sale_debit_types) THEN t."DebitAmount"
                    ELSE -t."CreditAmount" END) AS total
    FROM "Transactions" t
    JOIN itm ON itm.ic = t."ItemCode"
    WHERE t."TransactionYear"  = @financial_year
      AND t."TransactionDate" >= @d_from      - make_interval(hours => @utc_offset)
      AND t."TransactionDate" <  (@d_to + 1)  - make_interval(hours => @utc_offset)
      AND t."CompanyCode" = @head_office
      AND (t."TransactionStatus" IS NULL OR t."TransactionStatus" <> @txn_pending)
      AND t."Type" = ANY(@sale_types)
      AND t."Status" <> @status_deleted
    GROUP BY 1
)

SELECT c."Code"                           AS "CompanyCode",
       trim(c."Description")              AS "CompanyName",
       COALESCE(s.avg_amount,  0)::float8 AS "StockAmountAverage",
       COALESCE(pa.avg_amount, 0)::float8 AS "PayableAmountAverage",
       COALESCE(s.closing_qty, 0)::float8 AS "TotalStock",
       COALESCE(hs.total,      0)::float8 AS "TotalSaleAmount"
FROM "Companies" c
LEFT JOIN stock_avg s  ON s.comp  = c."Code"
LEFT JOIN pay_avg   pa ON pa.comp = c."Code"
LEFT JOIN ho_sale   hs ON hs.comp = c."Code"
WHERE (@companies = @all_data OR POSITION(c."Code" IN @companies) > 0)
  AND NOT (c."Code" = ANY(@hidden_companies))
  AND NOT (COALESCE(s.closing_qty,  0) = 0 AND COALESCE(s.avg_amount,  0) = 0
       AND COALESCE(pa.avg_amount,  0) = 0 AND COALESCE(hs.total,      0) = 0)
ORDER BY c."Code";
