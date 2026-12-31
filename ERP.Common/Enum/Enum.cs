
namespace ERP.Common
{
    public static class FBR_URL
    {
        public const string Local_URL = "http://localhost:8524/api/IMSFiscal/GetInvoiceNumberByModel";
        public const string Cloud_URL = "https://gw.fbr.gov.pk/imsp/v1/api/Live/PostData";
    }

    public static class FBR
    {
        public const string FBR_STATUS = "FBR_STATUS";
        public const string YES = "Y";
        public const string NO = "N";
        public const string FBR_API_KEY = "FBR_API_KEY";
    }

    public static class COMPLAINT_STATUS
    {
        public const string All = "ALL";           // All
        public const string Pending = "PE";        // Complaint created
        public const string Assigned = "AS";       // Assigned to technician
        public const string OnTheWay = "OT";       // Technician en route
        public const string Workshop = "WS";       // In workshop
        public const string PartsRequired = "PR";  // Parts needed
        public const string OnHold = "OH";         // Temporarily paused
        public const string Resolved = "RV";       // Issue resolved by technician
        public const string Completed = "CO";      // Verified & closed by HO
        public const string Cancelled = "CA";      // Cancelled
    }
    public static class INSTALLER_STATUS
    {
        public const string Pending = "PE";        // Installer created
        public const string Forwarded = "FW";      // Not Installed
        public const string Installed = "INS";      // No Feed-Back 
        public const string Completed = "CO";      // Complete With Feed-Back
        public const string Closed = "CL";      // Closed  
        public const string Cancel = "CA";      // Cancel 
    }

    public static class SERIAL_NUMBER
    {
        public const string IS_SERIAL_NO_ALLOWED_IN_SYSTEM = "IS_SERIAL_NO_ALLOWED_IN_SYSTEM";
        public const string IS_SERIAL_NO_RESTRICTED_IN_SYSTEM = "IS_SERIAL_NO_RESTRICTED_IN_SYSTEM";
        public const string SERIAL_NO_IMPLEMENTATION_DATE = "SERIAL_NO_IMPLEMENTATION_DATE";
        public const string MIN_MAX_LENGTH_FOR_SERIAL = "MIN_MAX_LENGTH_FOR_SERIAL";
        public const string YES = "Y";
        public const string NO = "N";
    }

    public static class ERROR
    {
        public const string ERR_FBR_STATUS_OFF = "E_FSO";
        public const string ERR_POSID_EMPTY = "E_PE";
        public const string ERR_FBR_TOKEN_EMPTY = "E_TE";
        public const string ERR_KNOWN_ERROR_RECEIVED_FROM_FBR = "E_KERFF";
        public const string ERR_UNKNOWN_ERROR_RECEIVED_FROM_FBR = "E_UERFF";
        public const string ERR_ERROR_WHILE_CALLING_API = "E_EWCA";
        public const string ERR_NOT_SEND = "NS";

    }

    public static class COMPLAINT_WHATSAPP
    {
        public const string STATUS = "COMPLAINT_WHATSAPP_STATUS";
        public const string NO = "N";
        public const string API_KEY = "COMPLAINT_WHATSAPP_API_KEY";
        public const string API_URL = "https://waba.oncloudapi.com/api/v1/inbox/send/template";
    }

    public static class INSTALLMENT_WHATSAPP
    {
        public const string STATUS = "INSTALLMENT_WHATSAPP_STATUS";
        public const string YES = "Y";
        public const string NO = "N";
        public const string API_KEY = "INSTALLMENT_WHATSAPP_API_KEY";
        // Which gateway sends installment receipts: META (direct Cloud API, default) or ONCLOUD (old BSP).
        // Switch back to ONCLOUD from GlobalVariables without a deploy if Meta ever misbehaves.
        public const string PROVIDER = "INSTALLMENT_WHATSAPP_PROVIDER";
        public const string PROVIDER_META = "META";
        public const string PROVIDER_ONCLOUD = "ONCLOUD";
        public const string RECEIPT_TEMPLATE = "installment_e_receipt";
        public const string INSTALLMENT_LEDGER_PDF_URL = "https://api.stmassociates.com.pk/api/account/GetInstallmentLedgerPDF?BranchCode={{BranchCode}}&AccountCode={{AccountCode}}&Uid={{Uid}}";
        //public const string INSTALLMENT_LEDGER_PDF_URL = "http://116.58.42.117:8085/api/account/GetInstallmentLedgerPDF?BranchCode={{BranchCode}}&AccountCode={{AccountCode}}&Uid={{Uid}}";
    }

    public static class WA_INBOX
    {
        public const string PHONE_NUMBER_ID = "WA_INBOX_PHONE_NUMBER_ID";
        public const string ACCESS_TOKEN = "WA_INBOX_ACCESS_TOKEN";
        public const string WEBHOOK_VERIFY_TOKEN = "WA_INBOX_WEBHOOK_VERIFY_TOKEN";
        public const string WABA_ID = "WA_INBOX_WABA_ID";
        public const string QUICK_REPLIES = "WA_INBOX_QUICK_REPLIES"; // JSON list, shared by all inbox users
        public const string GRAPH_API_BASE = "https://graph.facebook.com/v22.0";
    }

    /// <summary>
    /// User Security Center: device tracking, Device Lock (admin approves a device by code),
    /// Single Session, security alerts.
    /// </summary>
    public static class UserSecurity
    {
        //Request header carrying the browser's own random device key (sent by every frontend request).
        public const string DEVICE_KEY_HEADER = "X-Device-Key";
        //JWT claim holding the session id - every request is checked against UserSessions with it.
        public const string SESSION_CLAIM = "ssid";

        //GlobalVariables keys - written only through UserSecurityController (Admin).
        public const string PAUSE_ALL = "USER_SECURITY_PAUSE_ALL";
        public const string MAX_DEVICES = "USER_SECURITY_MAX_DEVICES";
        public const int DEFAULT_MAX_DEVICES = 3;

        public static bool IsProtectedKey(string? key) =>
            key != null && key.StartsWith("USER_SECURITY_", StringComparison.OrdinalIgnoreCase);

        //UserDevice.ApprovalStatus
        public const string DEVICE_NOT_APPROVED = "N";
        public const string DEVICE_APPROVED = "A";
        public const string DEVICE_BLOCKED = "B";

        //UserDevice.DeviceType
        public const string TYPE_MOBILE = "MOBILE";
        public const string TYPE_TABLET = "TABLET";
        public const string TYPE_LAPTOP = "LAPTOP";
        public const string TYPE_PC = "PC";
        public static readonly string[] DEVICE_TYPES = { TYPE_MOBILE, TYPE_TABLET, TYPE_LAPTOP, TYPE_PC };

        //DeviceApprovalRequest.RequestStatus
        public const string REQUEST_PENDING = "P";
        public const string REQUEST_APPROVED = "A";
        public const string REQUEST_REJECTED = "R";
        public const string REQUEST_EXPIRED = "E";
        //Approved and the waiting screen has already been signed in - the ticket cannot be used again.
        public const string REQUEST_USED = "U";
        public const int CODE_VALID_MINUTES = 15;
        //Wrong codes an admin may type for one user before lookups for that user pause.
        public const int MAX_WRONG_CODES = 5;

        //UserSession.EndReason
        public const string END_LOGOUT = "LOGOUT";
        public const string END_REPLACED = "REPLACED";
        public const string END_SAME_DEVICE = "SAME_DEVICE";
        public const string END_ADMIN = "ADMIN";
        public const string END_DEVICE_BLOCKED = "DEVICE_BLOCKED";
        public const string END_DEVICE_REMOVED = "DEVICE_REMOVED";
        public const string END_DEVICE_LOCK_ON = "DEVICE_LOCK_ON";

        //UserSecurityAlert.AlertType
        public const string ALERT_NEW_DEVICE = "NEW_DEVICE";
        public const string ALERT_UNCOMMON_IP = "UNCOMMON_IP";
        public const string ALERT_SESSION_REPLACED = "SESSION_REPLACED";
        public const string ALERT_MANY_DEVICES = "MANY_DEVICES";
        public const string ALERT_BLOCKED_DEVICE = "BLOCKED_DEVICE";

        //UserSecurityAlert.ReviewStatus
        public const string ALERT_OPEN = "O";
        public const string ALERT_REVIEWED = "R";

        //A session seen within this many minutes counts as online / as the branch's live network.
        public const int ONLINE_MINUTES = 10;
    }

    /// <summary>
    /// Bank Alfalah Raast QR payments. Credentials, hash key and the bank's IPs live in
    /// GlobalVariables under these keys so they can be set (or rotated) without a deployment.
    /// </summary>
    public static class BAFL_QR
    {
        public const string USER_ID = "BAFL_QR_USER_ID";
        public const string PASSWORD = "BAFL_QR_PASSWORD";

        /// <summary>When set, Datahash is HMAC-SHA256 with this key (the spec's .NET sample); when empty, plain SHA256.</summary>
        public const string HASH_KEY = "BAFL_QR_HASH_KEY";

        /// <summary>Comma-separated IPs the bank calls from. Empty = not enforced (until the bank shares them).</summary>
        public const string ALLOWED_IPS = "BAFL_QR_ALLOWED_IPS";

        /// <summary>
        /// BAFL_QR_* keys are only read and written through BankAlfalahController (Super Admin), never
        /// through the generic Service/GetValueByKey (anonymous) or SetValueByKey (any user) - the
        /// password and hash key would be readable by anyone, and a changed password would let
        /// anyone post fake payment notifications.
        /// </summary>
        public static bool IsProtectedKey(string? key) =>
            key != null && key.StartsWith("BAFL_QR_", StringComparison.OrdinalIgnoreCase);

        //Merchant values printed into every QR (see BankQrString).
        public const string IBAN = "BAFL_QR_IBAN";
        public const string MCC = "BAFL_QR_MCC";
        public const string MERCHANT_NAME = "BAFL_QR_MERCHANT_NAME";
        public const string CITY = "BAFL_QR_CITY";
        public const string TERMINAL_ID = "BAFL_QR_TERMINAL_ID";

        //Response codes from the Notification API specification.
        public const string CODE_SUCCESS = "00";
        public const string CODE_NOT_FOUND = "01";
        public const string CODE_FAILED = "02";
        public const string CODE_INVALID_HASH = "04";
        public const string CODE_INVALID_CREDENTIALS = "05";
        public const string CODE_ERROR = "0002";

        //What happened to a notification on our side.
        public const string RECEIVED = "RECEIVED";       // matched to an installment account, receipt still to be posted
        public const string UNMATCHED = "UNMATCHED";     // valid, but the Reference ID points to no installment account
        public const string REJECTED = "REJECTED";       // failed a check (credentials, hash, IP, missing fields)

        //Which host took the bank's call (stored in BankQRNotifications.CreatedBy).
        public const string SOURCE_ERP = "BAFL-QR";                    // main ERP endpoint (until the receiver is live)
        public const string SOURCE_RECEIVER = "BAFL-RECEIVER";         // ERP.BankReceiver, straight from the bank
        public const string SOURCE_RECEIVER_SPOOL = "BAFL-RECEIVER-SPOOL"; // ERP.BankReceiver, replayed from disk after the database was unreachable
    }

    public static class WhatsappMessageDirection
    {
        public const string IN = "In";
        public const string OUT = "Out";
    }

    public static class WhatsappMessageStatusInbox
    {
        public const string QUEUED = "Queued";
        public const string SENT = "Sent";
        public const string DELIVERED = "Delivered";
        public const string READ = "Read";
        public const string FAILED = "Failed";
    }

    public static class WhatsappInboxMessageType
    {
        public const string TEXT = "text";
        public const string TEMPLATE = "template";
        public const string IMAGE = "image";
        public const string VIDEO = "video";
        public const string AUDIO = "audio";
        public const string DOCUMENT = "document";
        public const string STICKER = "sticker";
        public const string LOCATION = "location";
        public const string CONTACTS = "contacts";
        public const string REACTION = "reaction";
        public const string INTERACTIVE_BUTTON = "interactive_button";
        public const string INTERACTIVE_LIST = "interactive_list";
    }

    public static class Constants
    {
#if DEBUG
        public const bool IS_PRODUCTION_ENVIROMENT = true;
#else
        public const bool IS_PRODUCTION_ENVIROMENT = true;
#endif

        public const bool IS_TAX_YEAR_REQUIRED = true;
        public const int PASSWORD_EXPIRY_DAYS = 30;
        public const int MAX_ALERT_LIMIT = 50;
        public const string OPENING_BALANCE = "OPENING BALANCE";
        public const string OPENING_STOCK = "OPENING STOCK";
        //Marker stamped on CreatedBy of opening entries generated by the FY-closing jobs
        //(serial + accounts), so they can be told apart from user-added opening balances.
        public const string SYSTEM_FY_CLOSING = "SYSTEM-FY-CLOSING";
        public const string ALLDATA = "ALL";
        public const string NONE = "NONE";
        public const string AMOUNT = "AMT";
        public const string QUANTITY = "QTY";
        public const string HEADOFFICE = "029";
        public const string TRADERS_FOR_INSTALLMENT_SALE = "084";
        public const string SHOWROOM = "02";
        public const string FIRSTLEVEL = "1";
        public const string SECONDLEVEL = "2";
        public const string THIRDLEVEL = "3";

        public const string PAYMENT = "PAYMENT";
        public const string COLLECTION = "COLLECTION";

        public const string EXPENSE = "7";

        public const string OTHER_INCOME = "91";
        public const string OTHER_INCOME_CASH_CREDIT = "91-03";
        public const string OTHER_INCOME_INSTALLMENT = "91-04";

        public const string OTHER_INCOME_ADJUSTMENT_ALL = "92";
        public const string OTHER_INCOME_ADJUSTMENT_CASH_CREDIT = "92-01-001";
        public const string OTHER_INCOME_ADJUSTMENT_INSTALLMENT = "92-01-002";

        public const string DEFAULT_TRANSACTION_NUMBER = "000001";
        public const string DEFAULT_EMP_NUMBER = "0";
        public const string DEFAULT_INSTALLMENT_TRANSACTION_NUMBER = "I-0001";
        public const string DEFAULT_EMPLOYEE_CODE = "001";

        public const int DEFAULT_TRANSACTION_LENGTH = 6;
        public const int DEFAULT_INSTALLMENT_TRANSACTION_LENGTH = 4;

        public const string PRIMARY_SALE = "PS";

        public const string BRANCH_ACCOUNTS_IN_HEADOFFICE = "13-50-5";
        public const string HEADOFFICE_ACCOUNT_IN_BRANCHES = "22-01-001";

        public const string STOCK_IN_HAND = "15-01-001";
        public const string STOCK_DIFF = "25-01-001";
        //Placeholder left on employee master account fields (Incentive/Advance/Loan) that were
        //never set up. It is not a real account and must never be read as one.
        public const string DUMMY_ACCOUNT = "10-00-000";
        //22-11-000 "SUPPLIERS PAYABLE STM"
        public const string REGISTERED_SUPPLIERS_ACCOUNT_RANGE = "22-11";
        //22-12-000 "STM ASSOCIATES PRIVATE LIMITED" - the entity most purchases are booked
        //under now. Incentive reports must cover both ranges; see GetIncentiveOfCompany_*.
        public const string ASSOCIATES_SUPPLIERS_ACCOUNT_RANGE = "22-12";



        public const int TYPE_LENGTH = 3;
        public const int CONTROL_LENGTH = 3;
        public const int CONTROL_GROUP_LENGTH = 3;
        public const int COMPANY_LENGTH = 3;
        public const int CATEGORY_LENGTH = 3;
        public const int CAPACITY_LENGTH = 3;
        public const int SERIES_LENGTH = 3;
        public const int BANK_LENGTH = 3;

        public const int DESIGNATION_LENGTH = 3;
        public const int DEPARTMENT_LENGTH = 3;
        public const int EMPLOYEE_LENGTH = 3;

        public const int STORE_LENGTH = 2;

        public const int INSTALLMENT_DOCUMENT_LENGTH = 2;

        public const int REGIONAL_MANAGER_LENGTH = 3;
        public const int AREA_LENGTH = 2;
        public const int COLLECTOR_LENGTH = 3;
        public const int BASIC_MAINTENANCE_LENGTH = 3;

        public const int VERIFICATION_LENGTH = 3;

        public const int LEVEL2_LENGTH = 2;
        public const int LEVEL3_LENGTH = 3;

        public const string INCENTIVE = "INCENTIVE";
        public const string ADVANCE_DEDUCTION = "ADVANCE DEDUCTION";
        public const string LOAN_DEDUCTION = "LOAN DEDUCTION";

        public const string STOCK_IN_TRANSIT_STORE = "24";

        public const string INSTALLMENT_CONTROL_LEDGER = "300";


        public const bool REQUIRED_DONE_API_LOGS = true;


        public const string FINANCIAL_TRANSACTION_TYPES = "JVR, CRV, CPV, BRV, BPV";

        public const string DELIVERED = "D";
        public const string NOT_DELIVERED = "ND";

        public const string MIN_MAX_MONTHS_FOR_INSTALLMENT_SALE = "MIN_MAX_MONTHS_FOR_INSTALLMENT_SALE";
        public const string BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE = "BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE";

        /// <summary>
        /// Companies left out of the Stock VS Payable report, as the JSON list [{code, name}] the
        /// report's "Hidden Companies" settings popup saves. Missing / empty = hide nothing.
        /// </summary>
        public const string STOCK_VS_PAYABLE_HIDDEN_COMPANIES = "STOCK_VS_PAYABLE_HIDDEN_COMPANIES";

        /// <summary>
        /// Company-wide month (1–12) the LEAVE YEAR starts in — 1 = Jan–Dec, 7 = Jul–Jun. Held in
        /// GlobalVariables (Global Settings → HR) because allocation, carry-forward, balances and
        /// leave-year deduction counters must all agree on one year for everyone.
        /// </summary>
        public const string LEAVE_YEAR_START_MONTH = "LEAVE_YEAR_START_MONTH";

        /// <summary>
        /// Date (yyyy-MM-dd) the HR module goes live. Leave balances before it come in as an
        /// OPENING balance as of the day before; attendance deductions and day-close only count
        /// from it; leaves can't be applied before it. Empty = not set (no cut-off anywhere).
        /// </summary>
        public const string HR_LIVE_FROM = "HR_LIVE_FROM";

        /// <summary>
        /// "true" lets an opening balance / adjustment take a leave balance below zero (leave
        /// taken in advance). Off by default — a client switches it on in Global Settings.
        /// </summary>
        public const string ALLOW_NEGATIVE_LEAVE_BALANCE = "ALLOW_NEGATIVE_LEAVE_BALANCE";

        /// <summary>
        /// Comma separated account codes the A/C Code Updation utility must refuse. Held in
        /// GlobalVariables so a newly hardcoded account can be protected without a deployment;
        /// AccountCodeUpdationRepo falls back to its built-in list when the key is absent.
        /// </summary>
        public const string PROTECTED_ACCOUNT_CODES = "PROTECTED_ACCOUNT_CODES";


        public const string ONLINE = "ONLINE";
        public const string CREDIT_CARD = "CREDIT CARD";

        public const string ERP_SOFTWARE = "ERP_SOFTWARE";

        public const string IZONE_ITEM_COMPANY_CODE = "268";
        public const string IZONE_WHOLESALE_RECEIVABLE_CODE = "13-50-570, 13-50-572";


        public const int VALUE_FOR_UNCHANGED_PRICE = -2;


        public const string IS_ENABLE_TO_UPDATE_PURCHASE_RATE_BY_COST_SHEET_KEY = "IS_ENABLE_TO_UPDATE_PURCHASE_RATE_BY_COST_SHEET";
        /// <summary>GlobalVariables key: "N" = Head Office Sale / Issue save without SM, MRP, Actual and Purchase rate checks. Missing or "Y" = checks on.</summary>
        public const string IS_HO_SALE_RATE_CHECK_ENABLED_KEY = "IS_HO_SALE_RATE_CHECK_ENABLED";
        /// <summary>GlobalVariables key: holds the screen watermark switch (User Security Center), among others.</summary>
        public const string UTILITIES_SETTINGS_KEY = "UTILITIES_SETTINGS";
        /// <summary>GlobalVariables keys only an Admin / Super Admin may change.</summary>
        public static readonly HashSet<string> ADMIN_ONLY_SETTING_KEYS = new(StringComparer.OrdinalIgnoreCase)
        {
            UTILITIES_SETTINGS_KEY,
            IS_HO_SALE_RATE_CHECK_ENABLED_KEY,
        };
        public const string YES = "Y";
        public const string NO = "N";
        public const string BRANCH_WISE = "B";
        public const string INSTALLER_WISE = "I";

        public const string SEARCH_TYPE_EQUAL = "E";
        public const string SEARCH_TYPE_CONTAIN = "C";
        
        public static int   COMPLAINT_LENGTH = 6;

        public const string COMPLAINT_TYPE_BACKFILL_USER = "COMPLAINT-TYPE-BACKFILL";

        public static int   JOB_POSTING_LENGTH = 6;
        public static int   JOB_APPLICATION_LENGTH = 6;
        public static int   MACHINE_LENGTH = 3;

    }

    public static class SHOPIFY_STORE
    {
        public const string SHOPIFY_STORE_DETAILS = "SHOPIFY_STORE_DETAILS";

        //Combined GoDown + Branch quantity below this count is shown Out Of Stock on the website
        public const string SHOPIFY_STOCK_THRESHOLD = "SHOPIFY_STOCK_THRESHOLD";

        public const int DEFAULT_STOCK_THRESHOLD = 5;
    }

    public static class Priority
    {
        public const int Low = 1;
        public const int Medium = 2;
        public const int High = 3;
    }

    public static class IncentiveType
    {
        public const string SAME_AS_ON_PURCHASE = "SOP";
        public const string AS_PER_SELECTED_DATE = "ASD";
    }

    public static class InvoiceStatus
    {
        public const int DONE = 1;
        public const int PENDING = 2;
        public const int OVERDUE = 3;
    }

    public static class SoftwareInvoiceStatus
    {
        public const int PAID = 1;
        public const int UNPAID = 2;
        public const int CANCELED = 3;
    }

    public static class AVERAGE_TYPE
    {
        public const string PERPETUAL = "PA";
        public const string WEIGHTED = "WA";
    }

    public static class ApplicableDateField
    {
        public const string INVOICE_DATE = "INVDATE";
        public const string TRANSACTION_DATE = "TRNDATE";
    }


    public static class PriceListSheetType
    {
        public const string WEB_SHEET = "WEBSHT";
        public const string COST_SHEET = "CSTSHT";
        public const string PRICE_SHEET = "PRSSHT";
        public const string COMMISSION_SHEET = "CMSSHT";
        public const string LOCAL_COST_PRICE_SHEET = "LCSPRSSHT";
        public const string TURNOVER_SHEET = "TRNOVRSHT";
    }

    public static class CostSheetType
    {
        public const string COMMAND = "COMMAND";
        public const string POLICY = "POLICY";
    }


    public static class PRICE_LIST_TYPE
    {
        //public const string COST = "CST";
        public const string PRICING_HUB = "PRH";
        public const string WEBSITE_SHEET = "WST";
    }

    public static class DATA_MIGRATION_STATUS
    {
        public static bool IS_ERROR_OCCURED = false;
        public static string MESSAGE = "";
    }

    public static class API_CLASSIFICATION
    {
        public const string TRANSACTION = "transaction";
        public const string REPORTS = "report";
        public const string DASHBOARD = "dashboard";
        public const string BASIC = "basic";
        public const string UTILITY = "utility";
        public const string DATA_TRANSFER = "datatransfer";
        public const string HR = "hr";
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string SuperAdmin = "Super Admin";
        public const string SAdmin = "SADMIN";
        /// <summary>HR staff: full leave inbox (every pending request) without the other Admin powers.</summary>
        public const string HR = "HR";

        /// <summary>Roles that act as HR in the leave workflow: see and action every request.</summary>
        public static readonly string[] HrLevel = { Admin, SuperAdmin, SAdmin, HR };
    }

    // Free-form category tag on a Notification (drives icon/color on the FE).
    // A plain string (not an enum) so any future module adds its own category
    // here without the Notification table or its consumers needing to change.
    public static class NotificationType
    {
        public const string Leave = "LEAVE";
    }

    public static class MenuTypes
    {
        public const string Seperator = "separator";
        public const string DropDown = "dropDown";
        public const string Link = "link";
        public const string Icon = "icon";
    }
    public static class ExternalSystem
    {
        public const string Email = "Email";
        public const string SMS = "SMS";
    }

    public static class UserActiveStatus
    {
        public const bool Online = true;
        public const bool Offline = false;
    }

    public static class UserSession
    {
        //Just For Verification
        public static string Temp_UserName = string.Empty;

        public static string? UserIP = string.Empty;
        public static string UserID = string.Empty;
        public static string UserRole = string.Empty;
        public static string UserName = string.Empty;
        public static List<string?> AllowedBranchesCode = new List<string?>();
        public static bool IsChangeLogAllow = false;

        public static string CUser()
        {
            return UserName + ", " + UserID;
        }
    }

    public interface IUserContext
    {
        string UserId { get; set; }
        string UserName { get; set; }
        string UserRole { get; set; }

        string UserFullDetail
        {

            get
            {
                return UserId + ", " + UserName;
            }
        }

    }

    public static class ChangeLogType
    {
        public const string UPDATE = "UPDATE";
        public const string ADD = "ADD";
        public const string DELETE = "DELETE";
    }

    public static class PurchaseComparisonLevel
    {
        public const string CATEGORY = "CATEGORY";
        public const string COMPANY = "COMPANY";
        public const string ITEM = "ITEM";
    }

    public static class GlobalVariables
    {
        public static int TotalCount = 0;
        public static bool DUMP_LIVE_DATA_TO_LIVE_DB = true;
        public static DateTime? From_Date = null;
        public static DateTime? To_Date = null;
        public static string SelectedConnectionString = "";
    }

    public static class Menu
    {
        public const string Dashboard = "Dashboard";
        public const string Files = "Files";
        public const string Transactions = "Transactions";
        public const string Reports = "Reports";
        public const string Utilities = "Utilities";
        public const string UserManagement = "User Management";
    }
    public static class Icon
    {
        public const string Dashboard = "dashboard";
        public const string Files = "description";
        public const string Transactions = "show_chart";
        public const string Reports = "library_books";
        public const string Utilities = "build";
        public const string UserManagement = "person";
    }
    public static class MenuCode
    {
        public const string Files = "01";
        public const string Transactions = "02";
        public const string Reports = "03";
        public const string Utilities = "04";
        public const string Dashboard = "05";
        public const string UserManagement = "06";

    }

    public static class InstallmentReceiveStatus
    {
        public const string Normal = "N";
        public const string Self = "S";
        public const string Bank = "B";
        public const string Inspector = "I";

    }

    public static class Accounts
    {
        public const string SALARY_PAYABLE_TO_STAFF = "22-04-007";
        public const string EOBI = "22-04-008";

        public const string INSURANCE = "22-04-005";
        public const string OTHER_DEDUCTION = "22-04-004";

        public const string SALARY_TAX_PAYABLE = "22-04-006";

        public const string BRANCH_SALARY_EXPENSE = "71-01-001";
        public const string BRANCH_OVERTIME_EXPENSE = "71-01-002";

        public const string HEADOFFICE_SALARY_EXPENSE = "71-21-002";
        public const string HEADOFFICE_OVERTIME_EXPENSE = "71-21-002";

        public const string HEADOFFICE_SALES_ACCOUNT = "31-01-001";
        public const string HEADOFFICE_GST_SALES_ACCOUNT = "31-01-002";

        public const string HEAD_OFFICE_STAFF_WELFARE = "91-11-101";

        public const string BRANCH_CASH_IN_HAND = "12-01-001";

        public const string ACCOUNT_RECEIVABLE_RANGE = "13-";

        public const string PURCHASE_ACCOUNT = "41-01-001";
    }

    /// <summary>
    /// Account code ranges of the two expense groups that make up the first level
    /// of the HO Expense Yearly Comparison report.
    /// </summary>
    public static class HeadOfficeExpenseGroup
    {
        public const string CASH_CREDIT_FROM = "71-21-000";
        public const string CASH_CREDIT_TO = "71-38-999";
        public const string CASH_CREDIT_NAME = "CASH & CREDIT";
        public const string CASH_CREDIT_RANGE = "( 71-21 TO 71-38 )";

        public const string LEASING_FROM = "71-11-000";
        public const string LEASING_TO = "71-20-999";
        public const string LEASING_NAME = "LEASING";
        public const string LEASING_RANGE = "( 71-11 TO 71-20 )";
    }

    public static class ItemStatus
    {
        public const string NO_SALE = "1";
        public const string SLOW_MOVING = "2";
        public const string AVERAGE = "3";
        public const string FAST = "4";
    }

    public static class ItemType
    {
        public const string REGULAR = "REGULAR";
        public const string LOCAL = "LOCAL";
    }

    public static class WhatsappMessageStatus
    {
        public const int IN_QUEUE = 1;
        public const int SENT = 2;
        public const int FAILED = 3;
        public const int IN_PROCESS = 4;
    }

    public static class WhatsappMessageType
    {
        public const string INSTALLMENT_PAYMENT_RECEIPT = "INSTALLMENT_PAYMENT_RECEIPT";
        public const string CUSTOMER_COMPLAINT = "CUSTOMER_COMPLAINT";
        public const string TECHNICIAN_ASSIGNMENT = "TECHNICIAN_ASSIGNMENT";
    }

    public static class WhatsappMessageTemplate
    {
        public const string INSTALLMENT_PAYMENT_RECEIPT = "INSTALLMENT_PAYMENT_RECEIPT";
    }

    public static class TransactionMode
    {
        public const string CREATE = "CREATE";
        public const string READ = "READ";
        public const string UPDATE = "UPDATE";
        public const string DELETE = "DELETE";

    }

    public static class ItemStock
    {
        public const string NON_ZERO = "fc921c55";
        public const string POSITIVE = "cfa059e6";
        public const string NEGATIVE = "401533ec";
        public const string ZERO = "7a3d2ca8";
        public const string MORE_THAN_ONE = "b3fc58c3";
    }

    public static class HOPaymentTypes
    {
        public const string CASH = "fc921c55";
        public const string BANK = "cfa059e6";
        public const string CHEQUE = "401533ec";
        public const string CREDIT_CARD = "7a3d2ca8";
    }

    public static class ShopStockComparison
    {
        public const string NOT_IN_SELECTED_BRANCH = "1768c922";
        public const string NOT_IN_ALL_BRANCHES = "1df8c9fx";
        public const string TOTAL_LESS_THAN_3 = "36ae2463";
        public const string NOT_IN_GODOWN = "937a7524";
        public const string SHOP_MORE_THAN_1 = "d3e57f9f";
        public const string NEGATIVE_STOCK = "b4dfacf5";
    }

    public enum Status
    {
        Active = 1,
        NotActive = 2,
        Suspended = 3,
        Cancelled = 4,
        Deleted = 5,
        Pending = 6,
        InQueue = 7,
    }

    public enum TicketStatus
    {
        Open = 1,
        InProgress = 2,
        Complete = 3,
        Closed = 4,
        Awaiting = 5,
        Pending_Approval = 6,
        Future_Task = 7,
        Testing = 8,
    }
  
    public static class TicketType
    {
        public const string BUG = "B";
        public const string IMPROVEMENT = "I";
        public const string NEW_FEATURE = "N";
        public const string REQUEST = "R";
    }

    public static class TransactionStatus
    {
        public const string PENDING = "P";
    }

    /// <summary>
    /// Item list "Dormant" chip and the Edit Item note: active items with no transaction for
    /// DORMANT_MONTHS and no stock anywhere. Rate changes do not count as use.
    /// </summary>
    public static class ItemUsage
    {
        public const string DORMANT = "D";
        public const int DORMANT_MONTHS = 12;
    }

    public static class EmailStatus
    {
        public const string Send = "S";
        public const string Fail = "F";
        public const string Pending = "P";
    }

    public static class SaleCode
    {
        public const string Cash_Sales = "CASH_SALES";
        public const string Cash = "12";
        public const string Cash_Only = "12-01";
        public const string Cash_CreditCard = "12-03";
        public const string CreditCode = "13";
        public const string Installment = "14";
        public const string Credit = "Credit";
        public const string All = "All";
    }
    public static class RateType
    {
        public const string FIX = "FIX";
        public const string HALAF = "HALAF";
        public const string SM = "SM";
        public const string LOCK = "LOCK";
    }
    public static class SalaryType
    {
        public const string SLY = "SLY";
        public const string WELFARE = "W/F";
        public const string EXTRA_WELFARE = "EWF";
    }

    public static class PaymentMode
    {
        public const string CASH = "CASH";
        public const string ONLINE = "ONLINE";
        public const string CHEQUE = "CHEQUE";
        public const string CREDITCARD = "CREDIT CARD";
    }
    public static class Comparison
    {
        public const string GREATER = "GREATER";
        public const string EQUAL = "EQUAL";
        public const string LESS = "LESS";
    }

    public static class PurchaseCode
    {
        public const string Cash = "12";
        public const string CreditCode = "22";
        public const string All = "All";
    }
    public static class RatesCode
    {
        public const string ActualRate = "01";
        public const string CalculatedActualRate = "08";
        public const string SMRate = "02";
        public const string PurchaseRate = "03";
        public const string MRPRate = "04";
        public const string AverageActualRate = "05";
        public const string AverageSMRate = "06";
        public const string AveragePurchaseRate = "07";
        public const string NetCostRate = "09";

    }

    public static class EmailTemplate
    {
        public const string Forgot_Password = "Forgot_Password";
        public const string Email_Verification = "Email_Verification";

    }
    /// <summary>
    /// Chart of Account levels as used by the Add Account popup (LDC compatible).
    /// SEL Masters keep fixed width codes: LEVEL1 = 11-00-000, LEVEL2 = 11-02-000, LEVEL3 = 11-02-010
    /// </summary>
    public static class AccountLevel
    {
        public const string LEVEL1 = "LEVEL1";
        public const string LEVEL2 = "LEVEL2";
        public const string LEVEL3 = "LEVEL3";
        public const string LEVEL4 = "LEVEL4";
    }
    public static class SMSTemplate
    {
        public const string Login_Alert = "Login Alert";
        public const string Two_Factor_SMS = "Two Factor SMS";
        public const string Customer_Complaint = "complaint_launch";
        public const string Technician_Complaint = "technician_name";

    }

    public static class SearchType
    {
        public const string CONTAIN = "C";
        public const string EQUAL = "E";

    }

    public static class TransactionType
    {
        public const string INV = "INV";
        public const string TRN = "TRN";
        public const string SRN = "SRN";

        public const string GRN = "GRN";
        public const string BIL = "BIL";
        public const string PRN = "PRN";

        public const string CRV = "CRV";
        public const string CPV = "CPV";

        public const string JVR = "JVR";
        public const string SLY = "SLY";

        public const string BRV = "BRV";
        public const string BPV = "BPV";

        public const string ISS = "ISS";
        public const string REC = "REC";

        public const string MOV = "MOV";

        public const string ORD = "ORD";

        public const string SOR = "SOR";

        public const string ARC = "ARC";

        public const string OPN = "OPN";

        public const string DMD = "DMD";
    }

    public static class TransactionSubType
    {
        public const string IJV = "IJV";
        public const string IRJV = "IRJV";

        public const string NEW_INSTALLMENT_SALE = "NIS";
    }

    public static class DocumentTransactionType
    {
        public const string IDI = "IDI";
        public const string IDO = "IDO";

        public const string IDM = "IDM";
    }

    public static class CustomerStatus
    {
        public const string ACCEPTED = "A";
        public const string FORWARD = "F";
        public const string REJECTED = "R";
        public const string DELAYED = "D";
        public const string MARGIN = "M";
        public const string CANCEL = "C";
        public const string BLANK = "B";
    }

    public static class CommissionType
    {
        public const string CASH_COMMISSION = "CSC";
        public const string FIX_COMMISSION = "FXC";
    }

    public static class TransactionYear
    {
        public const string _2022_2023 = "2022-2023";
    }

    public static class Client
    {
        // Company name printed on PDF footers and e-mails - change it here only.
        public const string COMPANY_NAME = "SMART GEAR";
        // Frontend address used in e-mail links. Set the live Smart Gear domain before go-live.
        public const string URL = "http://localhost:4200";
    }

    public static class Ranks
    {
        public const int TOP_10 = 10;
    }

    public static class SortType
    {
        public const int Amount = 1;
        public const int Qunatity = 2;
    }

    public static class ReportType
    {
        public const string PDF = "PDF";
        public const string EXCEL = "EXCEL";
        public const string BRANCHWISE = "BRANCHWISE";
        public const string DATEWISE = "DATEWISE";
    }

    public static class DataType
    {
        public const string TEXT = "TEXT";
        public const string NUMBER = "NUMBER";
        public const string BOOL = "BOOL";
    }
    public static class AccountType
    {
        public const string Supplier = "22";
        public const string Bank = "12-02";
        public const string Expense = "7";
        public const string Other = "Other";
    }

    public static class ExpenseType
    {
        public const string AllExpense = "7";
        public const string InstallmentExpense = "71-11";
    }
    public static class CommissionCode
    {
        public const string FIX_COMMISSION = "FIX";
        public const string CASH_COMMISSION = "CASH";
    }

    public static class InstallmentRecoveryFilter
    {
        public static string Receivable = "REC";
        public static string Include_Negative_Receivable = "INR";
        public static string Collection = "CLN";
        public static string Nill_Collection = "NCN";
        public static string Extra_Amount = "EAT";
        public static string Outstanding = "OTS";
        public static string Close_Accounts = "CAC";
        public static string Sale_Return = "SRN";
        public static string Short_Installment = "SRI";
        public static string JVR_Accounts = "JVR";
        public static string JVR_Closed_Accounts = "JVRC";

        public static string Positive_Receivable = "PREC";
        public static string Negative_Receivable = "NREC";
        public static string All_Receivable = "AREC";
        public static string Positive_Outstanding = "POTS";
        public static string Negative_Outstanding = "NOTS";
        public static string All_Outstanding = "AOTS";
    }

    public static class ItemStatusFilter
    {
        public static string Show__Only_Items_Having_No_Movement = "SOIHNM";
        public static string Exclude_Items_Having_No_Movement = "EIHNM";
        public static string Without_Purchase = "WP";
    }

    public static class BasicMaintenanceType
    {
        public static string Complaint = "COM";
        public static string Technician = "TEC";
        public static string Installer = "INS";
        public static string EmployeeDocument = "EDOC";
        // HR work location an employee is tagged to (Head Office, a branch, a warehouse...).
        public static string Location = "LOC";
    }
    public static class CustomerReportRepeatStatus
    {
        public static char New = 'N';
        public static char Repeated = 'R';
    }
    public static class JobPostingStatus
    {
        public static string Open = "O";
        public static string Close = "C";
    }
    public static class Gender
    {
        public static string Male = "M";
        public static string Female = "F";
        public static string Any = "A";
    }
    public static class EmploymentMode
    {
        public static string FullTime = "F";
        public static string PartTime = "P";
        public static string ContractBased = "C";
    }
    public static class WorkMode
    {
        public static string OnSite = "O";
        public static string Remote = "R";
        public static string Hybrid = "H";
    }
    public static class MaritalStatus
    {
        public static string Single = "S";
        public static string Married = "M";
        public static string Divorce = "D";
    }
    public static class Religion
    {
        public static string Islam = "I";
        public static string Christianity = "C";
        public static string Hinduism = "H";
        public static string Sikhism = "S";
        public static string Other = "O";
    }
    public static class ApplicationStatus
    {
        public static string Applied = "AP";
        public static string ShortList = "SL";
        public static string Interview = "IW";
        public static string Rejected = "RE";
        public static string Forwarded = "FW";
        public static string OnHold = "OH";
        public static string Accepted = "AC";
    }
    public static class EmployeeStatus
    {
        public static string Permanent = "PR";     // Full-time permanent
        public static string Contract = "CT";      // Fixed-term contract
        public static string Probation = "PB";     // Under probation period
        public static string Temporary = "TP";     // Temporary employee
        public static string Intern = "IN";        // Internship
        public static string PartTime = "PT";      // Part-time
        public static string Freelancer = "FL";    // Freelance / consultant
        public static string DailyWage = "DW";     // Daily wage worker
        public static string Trainee = "TR";       // Trainee employee
        public static string Remote = "RM";        // Remote worker
        public static string Outsourced = "OS";    // Third-party resource
        public static string Resigned = "RS";      // Resigned
        public static string Terminated = "TM";    // Terminated
        public static string Retired = "RT";       // Retired
        public static string Suspended = "SP";     // Suspended
        public static string OnLeave = "LV";       // Long leave / inactive

        // The ONE place that says which statuses mean "no longer on staff". Every HR list, dropdown,
        // report and job reads these — add a new exit status here only, never a local array.
        // (Declared after the codes above so they are initialised first.)
        /// <summary>Left the company: resigned, terminated, retired. MasterEmployees.Status stays Active for these.</summary>
        public static readonly string[] Separated = { Resigned, Terminated, Retired };
        /// <summary>Separated, plus suspended (on the books but taken off duty).</summary>
        public static readonly string[] SeparatedOrSuspended = { Resigned, Terminated, Retired, Suspended };
    }
    /// <summary>
    /// Query-string parameter each Workforce Demographics card drills down through.
    /// A card reports its FilterName, a slice reports its Key: the UI sets one from
    /// the other and re-calls the employee endpoint.
    /// </summary>
    public static class WorkforceFilter
    {
        public static string Religion = "religion";
        public static string Gender = "gender";
        public static string MaritalStatus = "maritalStatus";
        public static string BloodGroup = "bloodGroup";
        public static string DepartmentCode = "departmentCode";
        public static string AgeBand = "ageBand";
        public static string TenureBand = "tenureBand";
        public static string Status = "status";
    }
    /// <summary>
    /// Slice keys of the Employee Dashboard. Every card except Blood Group drills down
    /// through the single "bucket" parameter, so clicking a tile is: bucket = slice.Key.
    /// </summary>
    public static class EmployeeDashboardBucket
    {
        /// <summary>Query-string parameter these cards drill down through.</summary>
        public static string FilterName = "bucket";

        // ---------- CNIC Compliance (the four tiles are mutually exclusive) ----------
        public static string CnicExpired = "CNIC-EXPIRED";
        public static string CnicExpiring30 = "CNIC-EXP30";
        public static string CnicExpiring90 = "CNIC-EXP90";
        public static string CnicNoExpiry = "CNIC-NOEXPIRY";

        // ---------- People Operations ----------
        public static string Birthday30 = "BIRTHDAY30";
        public static string Anniversary30 = "ANNIVERSARY30";
        public static string NewJoiner30 = "NEWJOINER30";
        public static string NearingRetirement = "RETIREMENT";

        // ---------- Record Completeness: the gaps behind each bar ----------
        public static string MissingCnic = "MISSING-CNIC";
        public static string MissingCnicExpiry = "MISSING-CNICEXPIRY";
        public static string MissingBloodGroup = "MISSING-BLOODGROUP";
        public static string MissingGender = "MISSING-GENDER";
        public static string MissingReligion = "MISSING-RELIGION";
        public static string MissingDob = "MISSING-DOB";
        public static string MissingMaritalStatus = "MISSING-MARITAL";
        public static string MissingMobile = "MISSING-MOBILE";
    }
    public static class AttandenceType
    {
        public static string Machine = "M";
        public static string Software = "S";
    }
    public static class AttandenceVerifyMode
    {
        public static int FingerPrint = 1;
        public static int Face = 15;
    }
    public static class AttandenceSource
    {
        public static string Poll = "Poll";
        public static string Direct = "Direct";
        public static string RealTime = "RealTime";
        public static string Adms = "ADMS";
    }
    /// <summary>
    /// How a machine's punches reach the server.
    /// Relay: a PC/laptop service pulls from the device (SDK) and posts JSON + heartbeats.
    /// Adms : the device itself pushes over ADMS (/iclock), identified by its SerialNumber.
    /// </summary>
    public static class MachineConnectionType
    {
        public static string Relay = "Relay";
        public static string Adms = "ADMS";
    }
    public enum AttendanceState
    {
        ClockIn = 0,
        ClockOut = 1
    }

    public enum HolidayStatus
    {    
        Active = 1,

        Cancelled = 2,

        Postponed = 3
    }
    

    public enum HolidayType
    {
        National = 1,

        Religious = 2,

        Company = 3,

        Optional = 4,

        WeeklyOff = 5
    }


    // Legacy: superseded by the LeaveType master entity (HR config table). Still referenced
    // by the old single-row Leave entity; removed once Leave moves to a LeaveTypeId FK.
    public enum LeaveTypeEnum
    {
        Annual = 1,

        ImmediateFamilyDeath = 2,

        Umrah = 3,

        Hajj = 4,

        Maternity = 5,

        Marriage = 6,

        ShortLeave = 7,

        HalfDay = 8,

        Unpaid = 9
    }


    public enum LeaveStatus
    {
        Pending = 1,

        Approved = 2,

        Rejected = 3,

        Cancelled = 4,

        // Some requested days approved, the rest rejected (day-wise partial approval).
        PartiallyApproved = 5
    }

    // Status of ONE day inside a leave request (LeaveDay). The header's LeaveStatus is
    // derived from these: all Approved => Approved, mixed => PartiallyApproved, ...
    public enum LeaveDayStatus
    {
        Pending = 1,

        Approved = 2,

        Rejected = 3,

        Cancelled = 4
    }

    // Kind of a LeaveLedger transaction. The ledger is INSERT-ONLY: corrections are new
    // rows (CreditBack), never edits — balance = SUM(Days) stays audit-proof.
    public enum LeaveLedgerEntryType
    {
        // Yearly quota credit (recurring types only, e.g. Annual +26).
        Allocation = 1,

        // Previous year's unused days carried in (capped by LeaveType.MaxCarryForwardDays).
        CarryForward = 2,

        // Days consumed by an APPROVED paid leave day (negative).
        Debit = 3,

        // Reversal when an approved leave is cancelled (positive, refs the same Leave).
        CreditBack = 4,

        // Policy deductions written by the EOD attendance job (e.g. 3 lates = -1, 9.8.1).
        AttendanceDeduction = 5,

        // Balance brought in from the previous system at go-live (HR, Excel import or
        // manual). Yearly types: days LEFT in the cut-off leave year (replaces that year's
        // allocation). Event types: minus the days already used (Umrah -7), once types:
        // minus the quota when already availed. A correction is another Opening row (delta).
        Opening = 6,

        // Manual correction by HR after the opening is in use (+ / −, reason mandatory).
        Adjustment = 7
    }

    // ═══════════════ HRPolicy — dynamic rule building blocks ═══════════════
    // The whole HR module is policy-driven: EVENTS get a configurable OUTCOME,
    // and counter thresholds get configurable DEDUCTIONS (HRPolicyDeductionRule
    // rows). Nothing behavioural is hardcoded — a new company only edits data.

    // What an attendance event (or a late-band classification) turns INTO.
    public enum AttendanceEventOutcome
    {
        // Event has no consequence at all.
        Ignore = 0,

        CountAsLate = 1,

        CountAsHalfDay = 2,

        // Whole day treated as absent.
        CountAsAbsent = 3,

        CountAsShortLeave = 4,

        // Left before shift end (only meaningful for clock-out events).
        CountAsEarlyLeave = 5
    }

    // Where a policy deduction is taken from.
    public enum DeductionSource
    {
        // Deduction disabled.
        None = 0,

        // Leave balance only — if none remains, nothing further happens.
        LeaveBalance = 1,

        // Straight from salary.
        Salary = 2,

        // Leave balance first; when exhausted the remainder goes to salary.
        BalanceThenSalary = 3
    }

    // How off days falling INSIDE a leave range are charged.
    public enum SandwichMode
    {
        // Off days are never charged.
        None = 0,

        // Charged only when leave lies on BOTH sides (Sat + Mon => Sunday charged).
        Enclosed = 1,

        // Charged when leave lies on EITHER side of the off day.
        Adjacent = 2
    }

    // The monthly/yearly counter a deduction rule watches.
    public enum AttendanceCounterType
    {
        Late = 1,
        HalfDay = 2,
        ShortLeave = 3,
        MissingClockIn = 4,
        MissingClockOut = 5,
        Absent = 6,
        EarlyLeave = 7
    }

    // How a deduction rule fires against its counter.
    public enum DeductionTriggerMode
    {
        // Repeats: every N occurrences beyond the free allowance (3, 6, 9 ...).
        EveryN = 1,

        // Fires once when the count REACHES N (tiered rules, e.g. "3rd short
        // leave = half day, 4th = full day" = two AtCount rows).
        AtCount = 2
    }

    // The window a deduction counter resets in.
    public enum CounterPeriod
    {
        Month = 1,

        // The policy's leave year (starts at HRPolicy.LeaveYearStartMonth).
        LeaveYear = 2
    }

    // Whether a weekly off row is a full or half working day off.
    public enum WeeklyOffType
    {
        FullDay = 1,
        HalfDay = 2
    }

    // Which weeks of the month a weekly off row applies to (covers
    // "alternate Saturdays off" and similar arrangements).
    public enum WeekPattern
    {
        All = 1,
        First = 2,
        Second = 3,
        Third = 4,
        Fourth = 5,
        Last = 6,

        // 1st / 3rd / 5th occurrence of the day in the month.
        Odd = 7,

        // 2nd / 4th occurrence of the day in the month.
        Even = 8
    }

    public static class AttendanceStatus
    {
        public const string PRESENT = "P";
        public const string ON_TIME = "OT";
        public const string ABSENT = "A";
        public const string LEAVE = "L";
        public const string LATE = "LT";
        public const string HALF_DAY = "HD";
        public const string HOLIDAY = "H";
        public const string WEEK_END = "W";
        public const string EARLY_LEAVE = "EL";

        // Attendance-exempt staff (policy AttendanceRequired = false): payable
        // working day without punches — written by the EOD engine, never ABSENT.
        public const string EXEMPT = "EX";
    }
    public static class CustomerComplaintSource
    {
        public const string OWN_BRANCHES = "OBR";
        public const string DEALERS_OR_OTHERS = "OTH";
        public const string IN_HOUSE = "INH";
        public const string KONOVO_SERVICE_CENTER = "KSC";
    }
}
