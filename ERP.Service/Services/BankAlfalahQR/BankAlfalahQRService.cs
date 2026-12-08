using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ERP.Service.Services
{
    /// <summary>
    /// Bank Alfalah QR payment notifications (Notification API spec v1.2). The bank has already
    /// credited the money when it calls, and it does not call again, so every notification is stored
    /// whatever the outcome - a rejected one is still a payment someone has to look at.
    /// Posting the installment receipt is a later step; this records and matches the payment.
    /// </summary>
    public class BankAlfalahQRService : IBankAlfalahQRService
    {
        private readonly IBankAlfalahQRRepo _bankAlfalahQRRepo;
        private readonly IExternalSystemRepo _externalSystemRepo;

        public BankAlfalahQRService(IBankAlfalahQRRepo bankAlfalahQRRepo, IExternalSystemRepo externalSystemRepo)
        {
            _bankAlfalahQRRepo = bankAlfalahQRRepo;
            _externalSystemRepo = externalSystemRepo;
        }

        public async Task<BAFLNotificationResponseVM> ProcessNotification(string rawJson, string? remoteIp, DateTime? receivedAtUtc = null, string source = BAFL_QR.SOURCE_ERP)
        {
            var _log = new BankQRNotification
            {
                RemoteIp = remoteIp,
                ProcessingStatus = BAFL_QR.REJECTED,
                CreationDate = receivedAtUtc ?? DateTime.UtcNow,
                CreatedBy = source,
                Status = (int)Common.Status.Active,
            };

            //── Parse ───────────────────────────────────────────────────────────────
            JObject _json;
            try
            {
                //Numbers kept as decimals so "5500" and "5500.00" keep the exact text the hash was made from.
                _json = JsonConvert.DeserializeObject<JObject>(rawJson, new JsonSerializerSettings
                {
                    FloatParseHandling = FloatParseHandling.Decimal,
                    DateParseHandling = DateParseHandling.None,
                }) ?? throw new JsonException("Empty body");
            }
            catch (JsonException)
            {
                //Unreadable, so the password cannot be masked - keep only the size, never the body.
                _log.RawRequest = $"<invalid JSON, {rawJson?.Length ?? 0} chars>";
                return await Reply(_log, BAFL_QR.CODE_FAILED, "Invalid request");
            }

            var _request = ReadRequest(_json);

            _log.STAN = _request.STAN;
            _log.P2MId = _request.P2M_ID;
            _log.MerchantPAN = _request.MerchantPAN;
            _log.ICA = _request.ICA;
            _log.TerminalID = _request.TerminalID;
            _log.OrderID = _request.OrderID;
            _log.Amount = double.TryParse(_request.TransactionAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out var _amount) ? _amount : 0;
            _log.RawRequest = MaskPassword(_json);

            //── Checks ──────────────────────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(_request.UserId) || string.IsNullOrWhiteSpace(_request.Password) ||
                string.IsNullOrWhiteSpace(_request.STAN) || string.IsNullOrWhiteSpace(_request.OrderID) ||
                string.IsNullOrWhiteSpace(_request.Datahash) || _amount <= 0)
                return await Reply(_log, BAFL_QR.CODE_FAILED, "Required field missing");

            var _allowedIps = (await _externalSystemRepo.GetKeyValue(BAFL_QR.ALLOWED_IPS) ?? "")
                                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (_allowedIps.Length > 0 && !_allowedIps.Contains(remoteIp))
                return await Reply(_log, BAFL_QR.CODE_FAILED, "Caller not allowed");

            var _userId = await _externalSystemRepo.GetKeyValue(BAFL_QR.USER_ID);
            var _password = await _externalSystemRepo.GetKeyValue(BAFL_QR.PASSWORD);

            if (string.IsNullOrWhiteSpace(_userId) || string.IsNullOrWhiteSpace(_password))
                return await Reply(_log, BAFL_QR.CODE_ERROR, "Something went wrong");   //our setup is incomplete

            if (!SameText(_request.UserId, _userId) || !SameText(_request.Password, _password))
                return await Reply(_log, BAFL_QR.CODE_INVALID_CREDENTIALS, "User ID/Password Incorrect");

            var _hashKey = await _externalSystemRepo.GetKeyValue(BAFL_QR.HASH_KEY);
            var _expectedHash = ComputeHash(_request, _hashKey);

            if (!SameText(_request.Datahash!.Trim().ToLowerInvariant(), _expectedHash))
                return await Reply(_log, BAFL_QR.CODE_INVALID_HASH, "Invalid Data Hash");

            //A repeat of a payment we already accepted: confirm again, store nothing new.
            if (await _bankAlfalahQRRepo.IsAlreadyAccepted(_request.STAN!))
                return new BAFLNotificationResponseVM { StatusCode = BAFL_QR.CODE_SUCCESS, StatusDescription = "SUCCESS" };

            //── Match the payment to an installment account ─────────────────────────
            var _account = BankQrReference.Parse(_request.OrderID);

            //Kept even when unmatched, so the screen shows which branch/account the QR pointed at.
            _log.BranchCode = _account?.BranchCode;
            _log.AccountCode = _account?.AccountCode;

            if (_account == null || !await _bankAlfalahQRRepo.InstallmentAccountExists(_account.Value.BranchCode, _account.Value.AccountCode))
            {
                _log.ProcessingStatus = BAFL_QR.UNMATCHED;
                return await Reply(_log, BAFL_QR.CODE_NOT_FOUND, "NOT FOUND");
            }

            _log.ProcessingStatus = BAFL_QR.RECEIVED;

            return await Reply(_log, BAFL_QR.CODE_SUCCESS, "SUCCESS");
        }

        public async Task<BankQrPaymentListVM> GetPayments(BankQrPaymentQueryVM query)
        {
            return await _bankAlfalahQRRepo.GetPayments(query);
        }

        public async Task<BankQrSettingsVM> GetSettings()
        {
            async Task<string> Get(string key) => (await _externalSystemRepo.GetKeyValue(key) ?? "").Trim();

            return new BankQrSettingsVM
            {
                UserId = await Get(BAFL_QR.USER_ID),
                PasswordSet = (await Get(BAFL_QR.PASSWORD)) != "",
                HashKeySet = (await Get(BAFL_QR.HASH_KEY)) != "",
                AllowedIps = await Get(BAFL_QR.ALLOWED_IPS),
                Iban = await Get(BAFL_QR.IBAN),
                Mcc = await Get(BAFL_QR.MCC),
                MerchantName = await Get(BAFL_QR.MERCHANT_NAME),
                City = await Get(BAFL_QR.CITY),
                TerminalId = await Get(BAFL_QR.TERMINAL_ID),
            };
        }

        /// <summary>
        /// Limits come from the QR standard: name 25, city 15; the bank's sheet fixes IBAN at 24 and
        /// MCC at 4 digits. Password and hash key are only replaced when a new value is typed.
        /// </summary>
        public async Task SaveSettings(BankQrSettingsSaveVM s)
        {
            string Clean(string? v) => (v ?? "").Trim();

            var _iban = Clean(s.Iban).ToUpper().Replace(" ", "");
            var _mcc = Clean(s.Mcc);
            var _name = Clean(s.MerchantName).ToUpper();
            var _city = Clean(s.City).ToUpper();
            var _terminal = Clean(s.TerminalId);
            var _ips = string.Join(",", Clean(s.AllowedIps).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

            if (Clean(s.UserId) == "")
                throw new Exception("User ID is required.");
            if (_iban.Length != 24 || !_iban.StartsWith("PK"))
                throw new Exception("IBAN must be 24 characters and start with PK.");
            if (_mcc.Length != 4 || !_mcc.All(char.IsDigit))
                throw new Exception("MCC must be 4 digits.");
            if (_name == "" || _name.Length > 25)
                throw new Exception("Merchant name is required, up to 25 characters.");
            if (_city == "" || _city.Length > 15)
                throw new Exception("City is required, up to 15 characters.");
            if (_terminal == "" || _terminal.Length > 20)
                throw new Exception("Terminal ID is required.");
            if ((await _externalSystemRepo.GetKeyValue(BAFL_QR.PASSWORD) ?? "") == "" && Clean(s.Password) == "")
                throw new Exception("Password is required.");

            await _externalSystemRepo.SetKeyValue(BAFL_QR.USER_ID, Clean(s.UserId));
            await _externalSystemRepo.SetKeyValue(BAFL_QR.ALLOWED_IPS, _ips);
            await _externalSystemRepo.SetKeyValue(BAFL_QR.IBAN, _iban);
            await _externalSystemRepo.SetKeyValue(BAFL_QR.MCC, _mcc);
            await _externalSystemRepo.SetKeyValue(BAFL_QR.MERCHANT_NAME, _name);
            await _externalSystemRepo.SetKeyValue(BAFL_QR.CITY, _city);
            await _externalSystemRepo.SetKeyValue(BAFL_QR.TERMINAL_ID, _terminal);

            //Not trimmed - a password or key may legitimately carry spaces at the ends.
            if (!string.IsNullOrEmpty(s.Password))
                await _externalSystemRepo.SetKeyValue(BAFL_QR.PASSWORD, s.Password);
            if (!string.IsNullOrEmpty(s.HashKey))
                await _externalSystemRepo.SetKeyValue(BAFL_QR.HASH_KEY, s.HashKey);
        }

        private async Task<BAFLNotificationResponseVM> Reply(BankQRNotification log, string code, string description)
        {
            log.ResponseCode = code;
            log.ResponseDescription = description;
            await _bankAlfalahQRRepo.Insert(log);

            return new BAFLNotificationResponseVM { StatusCode = code, StatusDescription = description };
        }

        /// <summary>Field names are matched case-insensitively; numbers come back as the exact text sent.</summary>
        private static BAFLNotificationRequestVM ReadRequest(JObject json)
        {
            string? Field(string name)
            {
                var _token = json.GetValue(name, StringComparison.OrdinalIgnoreCase);
                if (_token == null || _token.Type == JTokenType.Null) return null;
                if (_token is JValue _value && _value.Value is IFormattable _number)
                    return _number.ToString(null, CultureInfo.InvariantCulture);
                return _token.ToString().Trim();
            }

            return new BAFLNotificationRequestVM
            {
                UserId = Field("UserId"),
                Password = Field("Password"),
                STAN = Field("STAN"),
                P2M_ID = Field("P2M_ID"),
                MerchantPAN = Field("MerchantPAN"),
                ICA = Field("ICA"),
                TransactionAmount = Field("TransactionAmount"),
                OrderID = Field("OrderID"),
                TerminalID = Field("TerminalID"),
                Datahash = Field("Datahash"),
            };
        }

        /// <summary>
        /// Datahash as the bank confirmed with a live sample (26-Oct-2026): the fields in the spec's
        /// table order joined with "+", HMAC-SHA256 with the notification hash key, lowercase hex.
        /// Plain SHA256 when no key is configured.
        /// </summary>
        private static string ComputeHash(BAFLNotificationRequestVM r, string? key)
        {
            var _data = Encoding.ASCII.GetBytes(string.Join("+",
                r.UserId, r.Password, r.STAN, r.P2M_ID, r.MerchantPAN, r.ICA ?? "",
                r.TransactionAmount, r.OrderID, r.TerminalID));

            var _hash = string.IsNullOrWhiteSpace(key)
                ? SHA256.HashData(_data)
                : HMACSHA256.HashData(Encoding.ASCII.GetBytes(key), _data);

            return Convert.ToHexString(_hash).ToLowerInvariant();
        }

        //Constant-time compare, so the response time gives nothing away about a guessed value.
        private static bool SameText(string? a, string? b)
        {
            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a ?? ""), Encoding.UTF8.GetBytes(b ?? ""));
        }

        private static string MaskPassword(JObject json)
        {
            var _copy = (JObject)json.DeepClone();
            var _password = _copy.Properties().FirstOrDefault(p => p.Name.Equals("Password", StringComparison.OrdinalIgnoreCase));
            if (_password != null) _password.Value = "***";
            return _copy.ToString(Formatting.None);
        }
    }
}
