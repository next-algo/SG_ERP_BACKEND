namespace ERP.Common
{
    /// <summary>
    /// What Bank Alfalah posts to us after a QR payment is credited (Notification API spec v1.2,
    /// RequestNotificationTransaction). Property names match the spec exactly. Numbers are kept as
    /// the text the bank sent, because the Datahash is computed over that text.
    /// </summary>
    public class BAFLNotificationRequestVM
    {
        public string? UserId { get; set; }
        public string? Password { get; set; }
        public string? STAN { get; set; }
        public string? P2M_ID { get; set; }
        public string? MerchantPAN { get; set; }
        public string? ICA { get; set; }
        public string? TransactionAmount { get; set; }

        /// <summary>The bank confirmed this carries the QR's Reference ID (tag 62-05).</summary>
        public string? OrderID { get; set; }

        public string? TerminalID { get; set; }
        public string? Datahash { get; set; }
    }

    /// <summary>ResponseNotificationTransaction from the spec.</summary>
    public class BAFLNotificationResponseVM
    {
        public string StatusCode { get; set; } = string.Empty;
        public string StatusDescription { get; set; } = string.Empty;
    }

    /// <summary>
    /// The QR's Reference ID (tag 62-05, 22 digits) and how it maps to an installment account.
    /// Layout: zero padding + branch code (3) + account code digits (7, from XX-XX-XXX).
    /// e.g. branch 048, account 14-01-059 → "0000000000000481401059".
    /// No dates in it - the bank asked for that so one QR can be paid every month.
    /// </summary>
    public static class BankQrReference
    {
        public const int LENGTH = 22;

        public static string Build(string branchCode, string accountCode)
        {
            var _digits = (branchCode ?? "").Trim() + (accountCode ?? "").Replace("-", "").Trim();
            return _digits.PadLeft(LENGTH, '0');
        }

        /// <summary>
        /// Branch and account (XX-XX-XXX) from a Reference ID, or null when it is not one of ours.
        /// Also takes the 13-digit bill number (tag 62-01 = the Reference ID's last 13 digits) - the
        /// bank's sample notification carried a 13-digit OrderId, not the 22-digit Reference ID.
        /// </summary>
        public static (string BranchCode, string AccountCode)? Parse(string? reference)
        {
            var _ref = (reference ?? "").Trim();
            if (_ref.Length < 10 || _ref.Length > LENGTH || !_ref.All(char.IsDigit))
                return null;

            _ref = _ref.PadLeft(LENGTH, '0');

            var _tail = _ref.Substring(LENGTH - 10);
            var _branch = _tail.Substring(0, 3);
            var _account = $"{_tail.Substring(3, 2)}-{_tail.Substring(5, 2)}-{_tail.Substring(7, 3)}";

            return (_branch, _account);
        }
    }

    /// <summary>
    /// Global Settings → Bank Alfalah QR, as read. The password and hash key never leave the server;
    /// the screen only learns whether they are set.
    /// </summary>
    public class BankQrSettingsVM
    {
        public string UserId { get; set; } = string.Empty;
        public bool PasswordSet { get; set; }
        public bool HashKeySet { get; set; }
        public string AllowedIps { get; set; } = string.Empty;
        public string Iban { get; set; } = string.Empty;
        public string Mcc { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string TerminalId { get; set; } = string.Empty;
    }

    /// <summary>Global Settings → Bank Alfalah QR, as saved. Empty Password / HashKey = keep the current one.</summary>
    public class BankQrSettingsSaveVM
    {
        public string? UserId { get; set; }
        public string? Password { get; set; }
        public string? HashKey { get; set; }
        public string? AllowedIps { get; set; }
        public string? Iban { get; set; }
        public string? Mcc { get; set; }
        public string? MerchantName { get; set; }
        public string? City { get; set; }
        public string? TerminalId { get; set; }
    }

    /// <summary>Utilities → Alfa QR Payments filters. Status: ALL / RECEIVED / UNMATCHED / REJECTED.</summary>
    public class BankQrPaymentQueryVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string? Status { get; set; }
        public string? Search { get; set; }
    }

    public class BankQrPaymentVM
    {
        public int Id { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string? STAN { get; set; }
        public string? OrderID { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? AccountCode { get; set; }
        public string? CustomerName { get; set; }
        public double Amount { get; set; }
        public string? ProcessingStatus { get; set; }
        public string? ResponseCode { get; set; }
        public string? ResponseDescription { get; set; }
        public string? TerminalID { get; set; }
        public string? RemoteIp { get; set; }
    }

    public class BankQrPaymentListVM
    {
        public List<BankQrPaymentVM> Rows { get; set; } = new();

        /// <summary>Counts and amounts for the whole date range, per status (ignores the status filter).</summary>
        public int ReceivedCount { get; set; }
        public double ReceivedAmount { get; set; }
        public int UnmatchedCount { get; set; }
        public double UnmatchedAmount { get; set; }
        public int RejectedCount { get; set; }
        public double RejectedAmount { get; set; }
    }

    /// <summary>Merchant values Bank Alfalah issued for the QR (GlobalVariables BAFL_QR_*).</summary>
    public class BankQrMerchantVM
    {
        public string Iban { get; set; } = string.Empty;
        public string Mcc { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string TerminalId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Builds the Raast QR string in the layout of the bank's "QR String Pattern (Merchant)" sheet
    /// (EMVCo tag-length-value). One static QR per installment account, reused every month:
    /// tag 01 = 11 (static), the amount in tag 54 fixes what the customer pays, no dates anywhere,
    /// and the GUID in tag 28-00 is derived from the account so the same account always gets the
    /// same QR. Tag 02 (Visa PAN) is left out - the bank said to drop it for Raast.
    /// The CRC is CRC-16/CCITT-FALSE, checked against the bank's own sample (112D).
    /// </summary>
    public static class BankQrString
    {
        public const string RAAST_CODE = "ALFHPKKA";

        /// <summary>
        /// branchName (Branch.Name) goes into tag 59 - the name the customer sees after scanning - so they
        /// recognise their own branch. Falls back to the bank-registered merchant name when none is given.
        /// </summary>
        public static string Build(BankQrMerchantVM merchant, string branchCode, string accountCode, long amount, string? branchName = null)
        {
            var _displayName = DisplayName(branchName);
            if (_displayName == "")
                _displayName = DisplayName(merchant.MerchantName);

            var _reference = BankQrReference.Build(branchCode, accountCode);
            var _billNumber = _reference.Substring(BankQrReference.LENGTH - 13);
            var _guid = Guid(_reference);

            var _raast = Tag("00", _guid) + Tag("01", RAAST_CODE) + Tag("02", merchant.Iban);
            var _additional = Tag("01", _billNumber) + Tag("05", _reference) + Tag("07", merchant.TerminalId);

            var _body = Tag("00", "01") +
                        Tag("01", "11") +
                        Tag("28", _raast) +
                        Tag("52", merchant.Mcc) +
                        Tag("53", "586") +
                        Tag("54", amount.ToString(System.Globalization.CultureInfo.InvariantCulture)) +
                        Tag("58", "PK") +
                        Tag("59", _displayName) +
                        Tag("60", merchant.City) +
                        Tag("62", _additional) +
                        "6304";

            return _body + Crc16(_body);
        }

        /// <summary>
        /// Tag 59 allows 25 characters; banking apps cope best with plain letters, digits and a few
        /// marks, so anything else becomes a space and runs of spaces collapse.
        /// </summary>
        public static string DisplayName(string? name)
        {
            var _clean = new string((name ?? "").ToUpperInvariant()
                                .Select(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '-' || c == '&' ? c : ' ')
                                .ToArray());
            _clean = string.Join(" ", _clean.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            return _clean.Length > 25 ? _clean.Substring(0, 25).TrimEnd() : _clean;
        }

        /// <summary>32 hex characters, stable per Reference ID - one GUID per QR, as the bank asked.</summary>
        public static string Guid(string reference)
        {
            var _hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.ASCII.GetBytes("BAFL-QR:" + reference));
            return Convert.ToHexString(_hash).Substring(0, 32);
        }

        private static string Tag(string id, string value)
        {
            if (value.Length > 99)
                throw new ArgumentException($"QR tag {id} is longer than 99 characters.");

            return id + value.Length.ToString("00") + value;
        }

        private static string Crc16(string data)
        {
            ushort _crc = 0xFFFF;
            foreach (var b in System.Text.Encoding.ASCII.GetBytes(data))
            {
                _crc ^= (ushort)(b << 8);
                for (int i = 0; i < 8; i++)
                    _crc = (_crc & 0x8000) != 0 ? (ushort)((_crc << 1) ^ 0x1021) : (ushort)(_crc << 1);
            }
            return _crc.ToString("X4");
        }
    }
}
