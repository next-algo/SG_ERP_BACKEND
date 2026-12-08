# ERP.BankReceiver — Bank Alfalah QR notification receiver

The bank calls `https://api.stm-erp.com/api/BankAlfalah/QRNotification` after it credits a QR
payment, and it never calls twice. While the main ERP is being deployed IIS answers 503 for a few
seconds, so a notification arriving then would be lost. This small app takes that one URL out of the
main ERP: it runs as its own IIS application (own folder, own app pool) nested under the API site,
so a deployment of the main ERP does not touch it. The bank keeps the same URL.

- Same database and the same `BankAlfalahQRService` as the main ERP (one copy of the checks).
  Rows land in `BankQRNotifications` exactly as before; `CreatedBy` = `BAFL-RECEIVER`.
- If the database cannot be reached, the request is written to `App_Data\spool` and stored
  automatically once the database answers (checked every minute; `CreatedBy` = `BAFL-RECEIVER-SPOOL`,
  original arrival time kept). Spool files hold the raw body including the password — the folder
  is not served by IIS and each file is deleted as soon as its row is stored.
- Only `/api/BankAlfalah/QRNotification` moves. Alfa QR Payments and the Bank Alfalah QR settings
  (`/api/BankAlfalah/GetPayments`, `GetSettings`, `SaveSettings`) stay in the main ERP.
- NA Deploy keeps publishing the main ERP: with two web projects it picks `ERP/ERP.csproj`.
  This app is published by hand, only when it changes.

## Routes (relative to the bank's URL)

| Method | Path | What |
|---|---|---|
| POST | `/api/BankAlfalah/QRNotification` | The bank's notification. Always HTTP 200 + `{StatusCode, StatusDescription}` |
| GET | `/api/BankAlfalah/QRNotification/health` | `200 {status:"ok", database:true, spoolPending:n}` or `503` when the database is unreachable |

## Server setup (once) — on 157.90.147.20

1. **Publish** the project (Visual Studio → right-click ERP.BankReceiver → Publish → Folder, Release)
   and copy the output to a folder **outside** the main API site's folder, `C:\Applications\STM\STM_BAFL_RECEIVER` (next to STM_BACKEND).

2. **Connection string** — create `C:\Applications\STM\STM_BAFL_RECEIVER\appsettings.Production.json`
   (not in the repo, never overwritten by a publish), with the same value as the main ERP's
   `ConnectionStrings:Release` in its own appsettings.json on the server:
   ```json
   { "ConnectionStrings": { "ERP": "<same as the main ERP's Release connection string>" } }
   ```

3. **App pool** (No Managed Code) and **folder rights** for its identity (logs + spool):
   ```bat
   %windir%\system32\inetsrv\appcmd add apppool /name:BAFL_RECEIVER /managedRuntimeVersion:"" /startMode:AlwaysRunning
   %windir%\system32\inetsrv\appcmd set apppool BAFL_RECEIVER /processModel.idleTimeout:00:00:00 /recycling.periodicRestart.time:00:00:00
   icacls "C:\Applications\STM\STM_BAFL_RECEIVER" /grant "IIS AppPool\BAFL_RECEIVER:(OI)(CI)M"
   ```

4. **Nested application** at the bank's exact URL under the main API site
   (site `STM_BACKEND`, bound to api.stm-erp.com):
   ```bat
   %windir%\system32\inetsrv\appcmd add app /site.name:"STM_BACKEND" /path:/api/BankAlfalah/QRNotification /physicalPath:"C:\Applications\STM\STM_BAFL_RECEIVER" /applicationPool:BAFL_RECEIVER
   ```
   Undo (everything goes back to the main ERP's endpoint at once):
   ```bat
   %windir%\system32\inetsrv\appcmd delete app "STM_BACKEND/api/BankAlfalah/QRNotification"
   ```

5. **Check**
   - Browser: `https://api.stm-erp.com/api/BankAlfalah/QRNotification/health` → `"status":"ok"`.
   - A test POST (dummy body) → a new row in Alfa QR Payments with `CreatedBy = BAFL-RECEIVER`.
   - Alfa QR Payments screen still opens (it stays in the main ERP).
   - Then a real Rs 1 payment.

## Updating it later

Only when this project, `BankAlfalahQRService`/`BankAlfalahQRRepo`, or the tables it touches
(`BankQRNotifications`, `GlobalVariables`, `Masters`) change. Copy the new publish output over the
folder (drop an `app_offline.htm` first if the DLLs are locked; delete it after). Keep
`appsettings.Production.json` and `App_Data\`.

## Watch

- `App_Data\spool\*.json` — waiting for the database (should be empty most of the time).
- `App_Data\spool\*.failed` / `*.bad` — failed with the database up / unreadable: needs a look.
- `Logs\bafl-receiver-<date>.txt` — one line per notification; a `LOST` line means both the
  database and the disk failed (check the bank's merchant portal for that time).
