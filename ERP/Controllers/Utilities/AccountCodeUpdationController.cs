using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.CustomAttributes;
using ERP.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.Utilities
{
    /// <summary>
    /// A/C Code Updation - moves every ledger entry of one account onto another instead of editing
    /// each entry by hand. Only the Ledgers table is rewritten; accounts that master setup or the
    /// application code depend on are refused by the preview.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class AccountCodeUpdationController : ControllerBase
    {
        private readonly IAccountCodeUpdationService _accountCodeUpdationService;
        private readonly ILogger<AccountCodeUpdationController> _logger;

        public AccountCodeUpdationController(IAccountCodeUpdationService accountCodeUpdationService,
                                             ILogger<AccountCodeUpdationController> logger)
        {
            _accountCodeUpdationService = accountCodeUpdationService;
            _logger = logger;
        }

        /// <summary>Accounts for the pickers. Search matches the code or the description.</summary>
        [HttpGet]
        public async Task<IActionResult> SearchAccounts(string? branchCode, string? search, int limit = 25)
        {
            try
            {
                GetAdminSession();

                return Ok(await _accountCodeUpdationService.SearchAccounts(branchCode, search, limit));
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// The card shown once a code is picked - description, whether it may be moved, and its total and
        /// entry count for the chosen period (no year and no dates = all years).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAccountDetail(string branchCode, string accountCode, string? financialYear,
                                                          DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                GetAdminSession();

                var _scope = new AccountCodeUpdationQueryVM
                {
                    BranchCode = branchCode,
                    FinancialYear = financialYear,
                    FromDate = fromDate,
                    ToDate = toDate,
                };

                return Ok(await _accountCodeUpdationService.GetAccountDetail(accountCode, _scope));
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// Everything the review step shows. Writes nothing - the counts, balances and warnings here
        /// are what Execute re-checks before it touches a row.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Preview(AccountCodeUpdationQueryVM query)
        {
            try
            {
                GetAdminSession();

                return Ok(await _accountCodeUpdationService.Preview(query));
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>Moves the entries. Re-runs the preview first and refuses on any block.</summary>
        [HttpPost]
        public async Task<IActionResult> Execute(AccountCodeUpdationQueryVM query)
        {
            try
            {
                var _session = GetAdminSession();

                var _result = await _accountCodeUpdationService.Execute(query, _session.UserName);

                _logger.LogInformation("A/C Code Updation run {RunId}: {Rows} entries moved from {Old} to {New} by {User}",
                                        _result.RunId, _result.RowsMoved, query.OldAccountCode, query.NewAccountCode, _session.UserName);

                return Ok(_result);
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>Puts the rows of one run back on the account they came from.</summary>
        [HttpPost]
        public async Task<IActionResult> Undo(int runId)
        {
            try
            {
                var _session = GetAdminSession();

                var _rows = await _accountCodeUpdationService.Undo(runId, _session.UserName);

                _logger.LogInformation("A/C Code Updation run {RunId} undone: {Rows} entries put back by {User}",
                                        runId, _rows, _session.UserName);

                return Ok(new { rowsMoved = _rows });
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>Past runs, newest first.</summary>
        [HttpGet]
        public async Task<IActionResult> GetLogs(int limit = 50)
        {
            try
            {
                GetAdminSession();

                return Ok(await _accountCodeUpdationService.GetLogs(limit));
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// The whole screen is Admin / Super Admin only - it rewrites posted ledger entries in bulk, which
        /// no other screen in the system allows. Admin is allowed too because User Maintenance no longer
        /// offers the Super Admin role, so the client's own admins could not reach the screen.
        /// </summary>
        private UserSessionVM GetAdminSession()
        {
            var _session = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            if (_session.UserRole != Roles.SuperAdmin && _session.UserRole != Roles.Admin)
                throw new Exception("A/C Code Updation is available to Admin only.");

            return _session;
        }

        private IActionResult Failed(Exception ex)
        {
            _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" +
                                                     ControllerContext.RouteData.Values["action"],
                                                     ex?.Message + " - " + ex?.InnerException?.Message));

            return BadRequest(new { message = ex?.Message });
        }
    }
}
