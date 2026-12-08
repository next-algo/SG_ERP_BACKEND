using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Header;
using ERP.Repository;
using ERP.Repository.Repository;
using Microsoft.EntityFrameworkCore;

namespace ERP.Service.Services
{
    public class IncentiveService : IIncentiveService
    {

        private readonly ITransactionRepo _transactionRepo;
        private readonly ICategoryRepo _categoryRepo;
        private readonly ICompanyRepo _companyRepo;
        private readonly IMapper _mapper;
        private readonly IHeaderRepo _headerRepo;
        private readonly IBookedIncentiveHistoryRepo _bookedIncentiveHistoryRepo;

        public IncentiveService(ITransactionRepo saleDetailRepository, ICategoryRepo categoryRepo, ICompanyRepo companyRepo, IMapper mapper, IHeaderRepo headerRepo, IBookedIncentiveHistoryRepo bookedIncentiveHistoryRepo)
        {
            _transactionRepo = saleDetailRepository;
            _categoryRepo = categoryRepo;
            _companyRepo = companyRepo;
            _mapper = mapper;
            _headerRepo = headerRepo;
            _bookedIncentiveHistoryRepo = bookedIncentiveHistoryRepo;
        }

        public async Task<dynamic> GetIncentiveOfCompany_CategoryWise(IncentiveQueryParameters queryParameters)
        {
            return new
            {
                result = await _transactionRepo.GetIncentiveOfCompany_CategoryWise(queryParameters),
                isAlreadyAdded = await _headerRepo.IsIncentiveJVAlreadyAdded(queryParameters.Month, int.Parse(queryParameters.Year), queryParameters.CompanyCode)
            };
        }

        public async Task<dynamic> GetIncentiveOfCompany_ItemWise(IncentiveQueryParameters queryParameters)
        {
            return await _transactionRepo.GetIncentiveOfCompany_ItemWise(queryParameters);
        }

        public async Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_PurchaseWise(IncentiveQueryParameters queryParameters)
        {
            return await _transactionRepo.GetIncentiveOfCompany_PurchaseWise(queryParameters);
        }

        public async Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_SaleWise(IncentiveQueryParameters queryParameters)
        {
            return await _transactionRepo.GetIncentiveOfCompany_SaleWise(queryParameters);
        }

        private async Task<VoucherHeaderVM> GenerateAutomatedJV(IncentiveAutoJVVM header)
        {
            // Load reference data
            var categoriesData = (await _categoryRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 1,
                OrderBy = "code",
                Skip = 0,
                ReportType = "All",
                PageCount = 1000
            })).ToDictionary(x => x.Code);

            var companiesData = (await _companyRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 1,
                OrderBy = "code",
                Skip = 0,
                ReportType = "All",
                PageCount = 1000
            })).ToDictionary(x => x.Code);

            // Validate and extract company data
            var company = companiesData[header.CompanyCode];
            var IncentiveDebitCode = company.IncentiveDebitCode;
            var IncentiveCreditCode = company.IncentiveCreditCode;

            if (string.IsNullOrEmpty(IncentiveDebitCode) || string.IsNullOrEmpty(IncentiveCreditCode))
                throw new Exception("Incentive Debit/Credit Account Code Not Found!");

            // Build JVR Header
            var monthName = _DateTime.GetMonthName(header.Month).ToUpper();
            var year = header.Year;
            var companyAbbr = company.IncentiveAbbreviation;

            if (string.IsNullOrEmpty(companyAbbr))
                throw new Exception($"Please Set the Incentive Abbreviation of {company.Description}");

            var IncentiveJVR = new VoucherHeaderVM
            {
                Type = TransactionType.JVR,
                SubType = TransactionSubType.IJV,
                Status = (int)Status.Active,
                BranchCode = Constants.HEADOFFICE,
                TransactionDate = header.ToDate.ToUniversalTime(),
                Ledgers = new List<VoucherDetailVM>(),

                //TrnId Used for Company Code in this context
                TrnId = header.CompanyCode,

                Remarks = $"{company.Description} INCENTIVE - {monthName} - {year}"
            };

            // Define incentive types and field selectors
            var incentiveTypes = new Dictionary<string, Func<IncentiveReport, double>>
            {
                { "REB", x => x.RebateDiscount },
                { "SLB", x => x.SlabDiscount },
                { "SPC", x => x.SpecialDiscount },
                { "SLI", x => x.SellInIncentive },
                { "QTR", x => x.QuarterDiscount },
                { "TUR", x => x.TourDiscount },
                { "OTR1", x => x.Other1 },
                { "OTR2", x => x.Other2 },
                { "OTR3", x => x.Other3 },
                { "OTR4", x => x.Other4 },
                { "EXT", x => x.Other5 },
                { "ANL", x => x.AnnualIncentive },
                { "SLO", x => x.SellOutIncentive },
            };

            // Add EarlyPaymentDiscount as separate entry
            var earlyPaymentTotal = header.IncentiveReport.Sum(x => x.EarlyPaymentDiscount);
            if (earlyPaymentTotal > 0)
            {
                var remarks = $"{companyAbbr} EPD INCT - {monthName} - {year}";

                IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                {
                    AccountCode = IncentiveDebitCode,
                    DebitAmount = earlyPaymentTotal,
                    CreditAmount = 0,
                    Description = remarks,
                    //In Update Case, we will find this entry on the base of IncentiveRemarks field.
                    IncentiveRemarks = remarks,
                    IncentiveType = "EPD",
                });

                IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                {
                    AccountCode = IncentiveCreditCode,
                    DebitAmount = 0,
                    CreditAmount = earlyPaymentTotal,
                    Description = remarks,
                    //In Update Case, we will find this entry on the base of IncentiveRemarks field.
                    IncentiveRemarks = remarks,
                    IncentiveType = "EPD",
                });
            }

            // Validate category incentive abbreviations before grouping
            var missingAbbrCategories = header.IncentiveReport
                .Select(x => x.CategoryCode)
                .Distinct()
                .Where(code => string.IsNullOrEmpty(categoriesData[code].IncentiveAbbreviation))
                .Select(code => categoriesData[code].Description) // assuming Description holds category name
                .ToList();

            if (missingAbbrCategories.Any())
            {
                var missingList = string.Join(", ", missingAbbrCategories);
                throw new Exception($"Please set the Incentive Abbreviation for the following categories: {missingList}");
            }

            // Process all other incentive types grouped by CategoryAbbreviation
            var groupedByCategory = header.IncentiveReport
                .GroupBy(x => categoriesData[x.CategoryCode].IncentiveAbbreviation);

            foreach (var categoryGroup in groupedByCategory)
            {
                var categoryAbbr = categoryGroup.Key;

                if (string.IsNullOrEmpty(companyAbbr))
                    throw new Exception($"Please Set the Incentive Abbreviation of {company.Description}");

                foreach (var type in incentiveTypes)
                {
                    var label = type.Key;
                    var selector = type.Value;
                    var total = categoryGroup.Sum(selector);

                    var remarks = $"{companyAbbr} {categoryAbbr} {label} INCT - {monthName} - {year}";

                    if (total > 0)
                    {
                        IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = IncentiveDebitCode,
                            DebitAmount = total,
                            CreditAmount = 0,
                            Description = remarks,

                            IncentiveType = label,
                            IncentiveCategory = categoryAbbr,
                            //In Update Case, we will find this entry on the base of IncentiveRemarks field.
                            IncentiveRemarks = remarks,
                        });

                        IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = IncentiveCreditCode,
                            DebitAmount = 0,
                            CreditAmount = total,
                            Description = remarks,

                            IncentiveType = label,
                            IncentiveCategory = categoryAbbr,
                            //In Update Case, we will find this entry on the base of IncentiveRemarks field.
                            IncentiveRemarks = remarks,
                        });
                    }
                    else if (total < 0) // total < 0
                    {
                        // Reverse the entry when total is negative
                        var absTotal = Math.Abs(total);

                        IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = IncentiveDebitCode,
                            DebitAmount = 0,
                            CreditAmount = absTotal,
                            Description = remarks + " (Reversal)",

                            IncentiveType = label,
                            IncentiveCategory = categoryAbbr,
                            //In Update Case, we will find this entry on the base of IncentiveRemarks field.
                            IncentiveRemarks = remarks + " (Reversal)",
                        });

                        IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = IncentiveCreditCode,
                            DebitAmount = absTotal,
                            CreditAmount = 0,
                            Description = remarks + " (Reversal)",

                            IncentiveType = label,
                            IncentiveCategory = categoryAbbr,
                            //In Update Case, we will find this entry on the base of IncentiveRemarks field.
                            IncentiveRemarks = remarks + " (Reversal)",
                        });
                    }
                }
            }

            // Total validation (after full processing)
            IncentiveJVR.Total = IncentiveJVR.Ledgers.Sum(x => x.DebitAmount);
            //if (IncentiveJVR.Total <= 0)
            //    throw new Exception("Incentive Amount Cannot Be Zero Or Negative!");

            if (IncentiveJVR.Total < 0)
                throw new Exception("Incentive Amount Cannot Be Negative!");

            return IncentiveJVR;
        }


        private VoucherHeaderVM GenerateIncentiveReceivingAutomatedJV(IncentiveReceivingHeaderJVVM header)
        {
            var IncentiveJVR = new VoucherHeaderVM
            {
                Type = TransactionType.JVR,
                SubType = TransactionSubType.IRJV,
                Status = (int)Status.Active,
                BranchCode = Constants.HEADOFFICE,
                TransactionDate = header.TransactionDate.ToUniversalTime(),
                Ledgers = new List<VoucherDetailVM>(),

                //TrnId Used for Company Code in this context
                TrnId = header.CompanyCode,

                Remarks = header.Remarks,
            };

            foreach (var ledger in header.Ledgers)
            {
                //Don't Need to Process it.
                if (ledger.Amount == 0)
                    continue;

                if (string.IsNullOrEmpty(ledger.CreditAccount) || string.IsNullOrEmpty(ledger.DebitAccount))
                    throw new Exception("Incentive Debit/Credit Account Code Not Empty!");

                IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                {
                    AccountCode = ledger.DebitAccount,
                    DebitAmount = ledger.Amount,
                    CreditAmount = 0,
                    Description = ledger.Description,
                    ReferenceLedgerId = ledger.Id,
                });

                IncentiveJVR.Ledgers.Add(new VoucherDetailVM
                {
                    AccountCode = ledger.CreditAccount,
                    DebitAmount = 0,
                    CreditAmount = ledger.Amount,
                    Description = ledger.Description,
                    ReferenceLedgerId = ledger.Id,
                });
            }

            // Total validation (after full processing)
            IncentiveJVR.Total = IncentiveJVR.Ledgers.Sum(x => x.DebitAmount);
            if (IncentiveJVR.Total <= 0)
                throw new Exception("Incentive Receiving Amount Cannot Be Zero Or Negative!");

            return IncentiveJVR;
        }

        public async Task<VoucherHeaderVM> InsertAutomatedJVForIncentive(IncentiveAutoJVVM header)
        {
            var _securityCheck = await _headerRepo.IsIncentiveJVAlreadyAdded(header.Month, int.Parse(header.Year), header.CompanyCode);

            if (_securityCheck)
                throw new Exception("Incentive JV Already Added For This Month!");

            var IncentiveJVR = await GenerateAutomatedJV(header);

            // Insert & return
            var _Entity = _mapper.Map<Header>(IncentiveJVR);
            _Entity.CreatedBy = header.UserName;

            var _result = _mapper.Map<VoucherHeaderVM>(await _headerRepo.Insert(_Entity));

            #region Store Incentive Transactions
            var _purchaseTransactions = await GetIncentiveOfCompany_PurchaseWise(new IncentiveQueryParameters
            {
                From = header.FromDate,
                To = header.ToDate,
                Month = header.Month,
                Year = header.Year,
                PurchaseDate = header.PurchaseField,
                CompanyCode = header.CompanyCode,
            });

            var _saleTransactions = await GetIncentiveOfCompany_SaleWise(new IncentiveQueryParameters
            {
                From = header.FromDate,
                To = header.ToDate,
                Month = header.Month,
                Year = header.Year,
                PurchaseDate = header.PurchaseField,
                CompanyCode = header.CompanyCode,
            });

            List<IncentiveHistory> incentiveHistories = new List<IncentiveHistory>();

            foreach (var transaction in _purchaseTransactions)
            {
                incentiveHistories.Add(new IncentiveHistory
                {
                    HeaderId = _result.Id,
                    TransactionId = transaction.Id,

                    PurchaseField = header.PurchaseField,
                    Date = header.ToDate,

                    TransactionNumber = transaction.TransactionNumber,
                    TransactionDate = transaction.TransactionDate ?? new DateTime(),
                    Type = transaction.Type,

                    AccountCode = transaction.AccountCode,
                    RefOrDO = transaction.RefOrDO,

                    InvoiceNumber = transaction.InvoiceNumber,
                    InvoiceDate = transaction.InvoiceDate,

                    ItemCode = transaction.ItemCode,

                    Quantity = transaction.Quantity,
                    PurchaseRate = transaction.PurchaseRatePerUnit ?? 0,
                    SaleRate = transaction.SaleRatePerUnit ?? 0,
                    TaxAmount = transaction.SalesTaxAmount ?? 0,
                    DiscountAmount = transaction.DiscountAmount ?? 0,
                    IncomeTax = transaction.IncomeTaxAmount ?? 0,

                    EarlyPaymentDiscount = transaction.EarlyPaymentDiscount,
                    RebateDiscount = transaction.RebateDiscount,
                    SlabDiscount = transaction.SlabDiscount,
                    SpecialDiscount = transaction.SpecialDiscount,
                    SellInIncentive = transaction.SellInIncentive,
                    QuarterDiscount = transaction.QuarterDiscount,
                    TourDiscount = transaction.TourDiscount,
                    Other1 = transaction.Other1,
                    Other2 = transaction.Other2,
                    Other3 = transaction.Other3,
                    Other4 = transaction.Other4,
                    Other5 = transaction.Other5,
                    AnnualIncentive = transaction.AnnualIncentive,
                    SellOutIncentive = transaction.SellOutIncentive,
                    SalesmanCommission = transaction.SalesmanCommission,

                    Status = (int)Status.Active,
                });
            }

            foreach (var transaction in _saleTransactions)
            {
                incentiveHistories.Add(new IncentiveHistory
                {
                    HeaderId = _result.Id,
                    TransactionId = transaction.Id,

                    PurchaseField = header.PurchaseField,
                    Date = header.ToDate,

                    TransactionNumber = transaction.TransactionNumber,
                    TransactionDate = transaction.TransactionDate ?? new DateTime(),
                    Type = transaction.Type,

                    RefOrDO = transaction.RefOrDO,
                    InvoiceNumber = transaction.InvoiceNumber,

                    ItemCode = transaction.ItemCode,

                    Quantity = transaction.Quantity,
                    SaleRate = transaction.SaleRatePerUnit ?? 0,

                    TaxAmount = transaction.SalesTaxAmount ?? 0,
                    DiscountAmount = transaction.DiscountAmount ?? 0,

                    SellOutIncentive = transaction.SellOutIncentive,
                    SalesmanCommission = transaction.SalesmanCommission,

                    Status = (int)Status.Active,
                });
            }

            //Audit stamps were never set on the initial snapshot, so every row landed with an
            //empty CreationDate and CreatedBy.
            foreach (var detail in incentiveHistories)
            {
                detail.CreationDate = DateTime.UtcNow;
                detail.CreatedBy = header.UserName;
            
                detail.ModificationDate = DateTime.UtcNow;
                detail.ModifiedBy = header.UserName;
            }

            await _bookedIncentiveHistoryRepo.Insert(incentiveHistories);

            //The snapshot is rebuilt from the transactions while the JV is built from the (editable) report,
            //so it has to be pulled back in line with whatever was actually booked.
            await _bookedIncentiveHistoryRepo.ResyncSnapshotWithJV(_result.Id, header.UserName ?? "");
            #endregion

            return _result;

        }

        public async Task<VoucherHeaderVM> UpdateAutomatedJVForIncentive(IncentiveAutoJVVM header)
        {
            var isIncentiveSnapshotAdded = true;

            // Step 1: Load existing JV
            var existingJV = await _headerRepo.GetIncentiveJV(header.Month, int.Parse(header.Year), header.CompanyCode);
            if (existingJV == null)
            {
                throw new Exception("No existing JV found to update.");
            }

            #region TO_RESTRICT_THE_USER_TO_UPDATE_AN_ALREADY_RECEIVED_INCENTIVE_JV
            //The receiving JVs point at the ledger entries of this booking JV by their row id. Regenerating the JV
            //drops and recreates those entries, which leaves the received amount hanging against a row that no
            //longer exists - the receiving JV then reads back as "nothing received". So the receiving JVs have to
            //go first. Checked before anything is generated so a rejected update leaves nothing behind.
            var _blockingReceivingJVs = await _headerRepo.GetIncentiveReceivingJVsAgainstBookingJV(existingJV.Id);

            if (_blockingReceivingJVs.Count != 0)
            {
                var _blockingList = string.Join(Environment.NewLine,
                    _blockingReceivingJVs.Select(x => $"  - JV # {x.TransactionNumber}  -  {x.TransactionDate:dd/MM/yyyy}  -  {x.Amount:N0}"));

                throw new Exception(
                    "You cannot update this Incentive JV because incentive has already been received against it."
                    + Environment.NewLine + Environment.NewLine +
                    "Delete the following Incentive Receiving JV(s) first, then update this JV and create them again:"
                    + Environment.NewLine + Environment.NewLine +
                    _blockingList
                    + Environment.NewLine + Environment.NewLine +
                    "Incentive Receiving JVs can only be deleted from the Journal Voucher screen.");
            }
            #endregion

            // Step 2: Recreate expected JV using existing logic
            var newJV = await GenerateAutomatedJV(header);

            if (existingJV != null)
            {
                // Add Header ID to the new JV
                newJV.Id = existingJV.Id;
                newJV.TransactionNumber = existingJV.TransactionNumber;
                //Attach Existing Remarks
                newJV.Remarks = existingJV.Remarks;

                var existingLedgers = existingJV.Ledgers;

                foreach (var newLedger in newJV.Ledgers)
                {
                    var matchedExisting = existingLedgers.FirstOrDefault(x =>
                        x.AccountCode == newLedger.AccountCode &&
                        x.IncentiveRemarks == newLedger.IncentiveRemarks);

                    if (matchedExisting != null)
                    {
                        newLedger.Id = matchedExisting.Id; // Attach existing DB ID
                        newLedger.Description = matchedExisting.Description; //Attach Existing Remarks
                    }
                }
            }

            // Update & return
            var _Entity = _mapper.Map<Header>(newJV);
            _Entity.ModifiedBy = header.UserName;

            var _result = _mapper.Map<VoucherHeaderVM>(await _headerRepo.Update(_Entity));

            #region Store Incentive Transactions
            var _purchaseTransactions = await GetIncentiveOfCompany_PurchaseWise(new IncentiveQueryParameters
            {
                From = header.FromDate,
                To = header.ToDate,
                Month = header.Month,
                Year = header.Year,
                PurchaseDate = header.PurchaseField,
                CompanyCode = header.CompanyCode,
            });

            var _saleTransactions = await GetIncentiveOfCompany_SaleWise(new IncentiveQueryParameters
            {
                From = header.FromDate,
                To = header.ToDate,
                Month = header.Month,
                Year = header.Year,
                PurchaseDate = header.PurchaseField,
                CompanyCode = header.CompanyCode,
            });

            List<IncentiveHistory> incentiveHistories = new List<IncentiveHistory>();

            foreach (var transaction in _purchaseTransactions)
            {
                incentiveHistories.Add(new IncentiveHistory
                {
                    HeaderId = _result.Id,
                    TransactionId = transaction.Id,

                    PurchaseField = header.PurchaseField,
                    Date = header.ToDate,

                    TransactionNumber = transaction.TransactionNumber,
                    TransactionDate = transaction.TransactionDate ?? new DateTime(),
                    Type = transaction.Type,

                    AccountCode = transaction.AccountCode,
                    RefOrDO = transaction.RefOrDO,

                    InvoiceNumber = transaction.InvoiceNumber,
                    InvoiceDate = transaction.InvoiceDate,

                    ItemCode = transaction.ItemCode,

                    Quantity = transaction.Quantity,
                    PurchaseRate = transaction.PurchaseRatePerUnit ?? 0,
                    SaleRate = transaction.SaleRatePerUnit ?? 0,
                    TaxAmount = transaction.SalesTaxAmount ?? 0,
                    DiscountAmount = transaction.DiscountAmount ?? 0,
                    IncomeTax = transaction.IncomeTaxAmount ?? 0,

                    EarlyPaymentDiscount = transaction.EarlyPaymentDiscount,
                    RebateDiscount = transaction.RebateDiscount,
                    SlabDiscount = transaction.SlabDiscount,
                    SpecialDiscount = transaction.SpecialDiscount,
                    SellInIncentive = transaction.SellInIncentive,
                    QuarterDiscount = transaction.QuarterDiscount,
                    TourDiscount = transaction.TourDiscount,
                    Other1 = transaction.Other1,
                    Other2 = transaction.Other2,
                    Other3 = transaction.Other3,
                    Other4 = transaction.Other4,
                    Other5 = transaction.Other5,
                    AnnualIncentive = transaction.AnnualIncentive,
                    SellOutIncentive = transaction.SellOutIncentive,
                    SalesmanCommission = transaction.SalesmanCommission,

                    Status = (int)Status.Active,
                });
            }

            foreach (var transaction in _saleTransactions)
            {
                incentiveHistories.Add(new IncentiveHistory
                {
                    HeaderId = _result.Id,
                    TransactionId = transaction.Id,

                    PurchaseField = header.PurchaseField,
                    Date = header.ToDate,

                    TransactionNumber = transaction.TransactionNumber,
                    TransactionDate = transaction.TransactionDate ?? new DateTime(),
                    Type = transaction.Type,

                    RefOrDO = transaction.RefOrDO,
                    InvoiceNumber = transaction.InvoiceNumber,

                    ItemCode = transaction.ItemCode,

                    Quantity = transaction.Quantity,
                    SaleRate = transaction.SaleRatePerUnit ?? 0,

                    TaxAmount = transaction.SalesTaxAmount ?? 0,
                    DiscountAmount = transaction.DiscountAmount ?? 0,

                    SellOutIncentive = transaction.SellOutIncentive,
                    SalesmanCommission = transaction.SalesmanCommission,

                    Status = (int)Status.Active,
                });
            }

            isIncentiveSnapshotAdded = await _bookedIncentiveHistoryRepo.IsSnapshotAdded(_result.Id);

            if (isIncentiveSnapshotAdded)
            {
                await _bookedIncentiveHistoryRepo.Update(incentiveHistories, _result.Id, header.UserName);
            }
            else
            {
                //Audit stamps were never set on the initial snapshot, so every row landed with an
                //empty CreationDate and CreatedBy.
                foreach (var detail in incentiveHistories)
                {
                    detail.CreationDate = DateTime.UtcNow;
                    detail.CreatedBy = header.UserName;

                    detail.ModificationDate = DateTime.UtcNow;
                    detail.ModifiedBy = header.UserName;
                }

                //Only when there is no snapshot yet. Without the braces this ran on every update as well,
                //adding a full duplicate set of rows on top of the ones Update had just corrected.
                await _bookedIncentiveHistoryRepo.Insert(incentiveHistories);
            }

            //The snapshot is rebuilt from the transactions while the JV is built from the (editable) report,
            //so it has to be pulled back in line with whatever was actually booked.
            await _bookedIncentiveHistoryRepo.ResyncSnapshotWithJV(_result.Id, header.UserName ?? "");
            #endregion

            return _result;
        }

        public async Task<List<IncentiveReceivingHeaderJVVM>> GetIncentiveJVs(string companyCode, string status)
        {
            return await _headerRepo.GetIncentiveJVs(companyCode, status);
        }

        public async Task<VoucherHeaderVM> InsertIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header)
        {
            var IncentiveReceivingJVR = GenerateIncentiveReceivingAutomatedJV(header);

            // Insert & return
            var _Entity = _mapper.Map<Header>(IncentiveReceivingJVR);
            _Entity.CreatedBy = header.UserName;

            var _result = _mapper.Map<VoucherHeaderVM>(await _headerRepo.Insert(_Entity));
            return _result;
        }

        public async Task<int> SaveAsDraftIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header)
        {
            //// Step 1: Load existing JV
            //var existingJV = await _headerRepo.GetIncentiveJVById(header.Id);
            //if (existingJV == null)
            //    throw new Exception("No existing JV found to update.");

            //foreach (var ledger in header.Ledgers)
            //{
            //    var _result = existingJV.Ledgers.FirstOrDefault(x => x.Id == ledger.Id);
            //    _result.TaxAmount = ledger.TaxAmount;
            //    _result.ReceiptNumber = ledger.ReceiptNumber;
            //}

            //existingJV.ModifiedBy = header.UserName;

            //return _mapper.Map<VoucherHeaderVM>(await _headerRepo.Update(existingJV));

            return await _headerRepo.SaveAsDraftIncentiveReceivableJV(header);
        }

        public async Task<dynamic> GetIncentiveReceivingJVDetails(int JVEntryId)
        {
            return await _headerRepo.GetIncentiveReceivingJVDetails(JVEntryId);
        }
        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CompanyWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode)
        {
            return await _headerRepo.IncentiveComparisonReport_CompanyWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired, SeriesCode);
        }

        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveCategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode)
        {
            return await _headerRepo.IncentiveComparisonReport_IncentiveCategoryWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired, SeriesCode);
        }

        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveTypeWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired)
        {
            return await _headerRepo.IncentiveComparisonReport_IncentiveTypeWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired);
        }

        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired)
        {
            return await _headerRepo.IncentiveComparisonReport_CategoryWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired);
        }

        public async Task<List<IncentiveOfCompanyDetailVM>> GetAllRawData(int HeaderId)
        {
            return await _bookedIncentiveHistoryRepo.GetAllRawData(HeaderId);
        }


    }
}
