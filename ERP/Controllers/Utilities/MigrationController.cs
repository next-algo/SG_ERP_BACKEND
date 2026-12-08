using ERP.Common;
using ERP.Service;
using ERP.Service.Services;
using ERP.Service.Services.Complaint;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.Utilities
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class MigrationController : ControllerBase
    {
        //private readonly IDataMigrationService _migrationService;
        private readonly ILogger<MigrationController> _logger;
        private readonly IRecurringJobManager _jobManager;
        private readonly IConfiguration _configuration;
        private readonly IPriceChangeService _priceChangeService;
        private readonly IHeaderService _headerService;
        private readonly IReportService _reportService;
        private readonly IItemReportService _itemReportService;
        private readonly ILogService _logService;
        private readonly IWhatsappMessageLogsService _whatsappMessageLogsService;
        private readonly IComplaintService _complaintService;

        private const string COMPLAINT_TYPE_LINKS_BACKFILL_JOB = "Complaint Type Links Backfill Job";


        public MigrationController(/*IDataMigrationService migrationService, */ILogger<MigrationController> logger, IRecurringJobManager jobManager, IConfiguration configuration, IPriceChangeService priceChangeService, IHeaderService headerService, ILogService logService, IReportService reportService, IItemReportService itemReportService, IWhatsappMessageLogsService whatsappMessageLogsService, IComplaintService complaintService)
        {
            _complaintService = complaintService;
            _logger = logger;
            //_migrationService = migrationService;
            _jobManager = jobManager;
            _configuration = configuration;
            _priceChangeService = priceChangeService;
            _headerService = headerService;
            _logService = logService;
            _reportService = reportService;
            _itemReportService = itemReportService;
            _whatsappMessageLogsService = whatsappMessageLogsService;
        }

        ///// <summary>
        ///// Migrate User Data From Live To Testing
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> MigrateUserDataFromLiveToTesting()
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Migrate User Data From Live To Testing",
        //                      () => _migrationService.MigrateUserDataFromLiveToTesting(),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        ///// <summary>
        ///// Migrate Menu Data From Live To Testing
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> MigrateMenuDataFromLiveToTesting()
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Migrate Menu Data From Live To Testing",
        //                      () => _migrationService.MigrateMenuDataFromLiveToTesting(),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        ///// <summary>
        ///// Migrate Menu Data From Live To Testing
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> MigrateUpdatedBranchDataFromLiveToTesting()
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Migrate Update Branch Data From Live To Testing",
        //                      () => _migrationService.MigrateUpdatedBranchDataFromLiveToTesting(),
        //                      _cronExpression,
        //                      _recurringJobOptions);
        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        //[HttpGet]
        //public async Task<IActionResult> AddBasicTableUpdationJob()
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                       "Update Designation Table Job",
        //                       () => _migrationService.UpdateDesignationTable(),
        //                       _cronExpression,
        //                       _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                        "Update Department Table Job",
        //                        () => _migrationService.UpdateDepartmentTable(),
        //                        _cronExpression,
        //                        _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                        "Update Company Table Job",
        //                        () => _migrationService.UpdateCompanyTable(),
        //                        _cronExpression,
        //                        _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                        "Update Category Table Job",
        //                        () => _migrationService.UpdateCategoryTable(),
        //                        _cronExpression,
        //                        _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                       "Update Capacity Table Job",
        //                       () => _migrationService.UpdateCapacityTable(),
        //                       _cronExpression,
        //                       _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                      "Update Item Table Job",
        //                      () => _migrationService.UpdateItemTable(),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                       "Update Branch Table Job",
        //                       () => _migrationService.UpdateBranchTable(),
        //                       _cronExpression,
        //                       _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                      "Update Store Data Job",
        //                      () => _migrationService.UpdateStoreTable(),
        //                      _cronExpression,
        //                      _recurringJobOptions);


        //        _jobManager.AddOrUpdate(
        //                        "Update Master Table Job",
        //                        () => _migrationService.UpdateMasterTable(),
        //                        _cronExpression,
        //                        _recurringJobOptions);

        //        _jobManager.AddOrUpdate(
        //                        "Update Employee Table Job",
        //                        () => _migrationService.UpdateEmployeeTable(),
        //                        _cronExpression,
        //                        _recurringJobOptions);
        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        //        [HttpGet]
        //        public async Task<IActionResult> DatabaseBackupJob()
        //        {
        //            try
        //            {
        //                string? _cronExpression = _configuration.GetSection("AppSettings:DB_CRON").Value;
        //                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //                _jobManager.AddOrUpdate(
        //                                "Database Backup Job",
        //                                () => _migrationService.DatabaseBackupTask(new Common.ViewModel.DatabaseBackupVM
        //                                {
        //#if DEBUG
        //                                    DatabaseName = _configuration.GetSection("DebugDatabaseMaintenance:DatabaseName").Value,
        //                                    BackupBasePath = _configuration.GetSection("DebugDatabaseMaintenance:BasePath").Value,
        //                                    Password = _configuration.GetSection("DebugDatabaseMaintenance:Password").Value,
        //                                    Server = _configuration.GetSection("DebugDatabaseMaintenance:Server").Value,
        //                                    Username = _configuration.GetSection("DebugDatabaseMaintenance:Username").Value,
        //#else
        //                                    DatabaseName = _configuration.GetSection("ReleaseDatabaseMaintenance:DatabaseName").Value,
        //                                    BackupBasePath = _configuration.GetSection("ReleaseDatabaseMaintenance:BasePath").Value,
        //                                    Password = _configuration.GetSection("ReleaseDatabaseMaintenance:Password").Value,
        //                                    Server = _configuration.GetSection("ReleaseDatabaseMaintenance:Server").Value,
        //                                    Username = _configuration.GetSection("ReleaseDatabaseMaintenance:Username").Value,
        //#endif
        //                                }),
        //                                _cronExpression,
        //                                _recurringJobOptions);

        //                return Ok();
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.LogError(ex.Message);
        //                return BadRequest(new { message = ex.Message });
        //            }
        //        }

        ///// <summary>
        ///// Used to Update All Data of Given Year
        ///// </summary>
        ///// <param name="TranYear"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> UpdateAllDataMigrations(string TranYear)
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Range Update Header Table Job",
        //                      () => _migrationService.UpdateHeaderTableRange(TranYear),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        ///// <summary>
        ///// Used to Update All Data of Given Year
        ///// </summary>
        ///// <param name="TranYear"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> UpdatePriceListMigrations(string TranYear)
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Range Update Price Change Job",
        //                      () => _migrationService.UpdatePriceChangeTableRange(TranYear),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}


        ///// <summary>
        ///// Update Header Data From TestingDatabase
        ///// </summary>
        ///// <param name="TranYear"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> UpdateHeaderDataFromTestingDatabase(string TranYear)
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Update Header Data From Testing Database",
        //                      () => _migrationService.UpdateHeaderDataFromTestingDatabase(TranYear),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}


        ///// <summary>
        ///// Used to Update Old User List
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> UpdateOldUserList()
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Range Update OldUser Change Job",
        //                      () => _migrationService.UpdateOldUserTable(),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        ///// <summary>
        ///// Used to Update Old Log List
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> UpdateOldlogList()
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Range Update OldLog Change Job",
        //                      () => _migrationService.UpdateOldLogTable(),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        ///// <summary>
        ///// Used to Update Old Log List
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> UpdateInstallment_HeaderTable(string TranYear)
        //{
        //    try
        //    {
        //        string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
        //        var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

        //        _jobManager.AddOrUpdate(
        //                      "Update Installment Header Table Job",
        //                      () => _migrationService.UpdateInstallment_HeaderTable(TranYear),
        //                      _cronExpression,
        //                      _recurringJobOptions);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}


        /// <summary>
        /// Create Product Price Updating Job
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult ProductPriceUpdatingJob()
        {
            try
            {
                string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };
                _jobManager.AddOrUpdate(
                              "Product Price Updating Job",
                              () => _priceChangeService.UpdatePriceJob(),
                              "0 0 * * * *",
                              _recurringJobOptions);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update TurnOver Pending Sheet Job
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult UpdateTurnOverPendingSheetJob()
        {
            try
            {
                string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };
                _jobManager.AddOrUpdate(
                              "Update TurnOver Pending Sheet Job",
                              () => _priceChangeService.UpdateTurnOverPendingSheetJob(),
                              "0 0 * * * *",
                              _recurringJobOptions);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Create Product Price Updating Job
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult UpdatePriceListOnShopifyJob()
        {
            try
            {
                string? _cronExpression = _configuration.GetSection("AppSettings:CRON").Value;
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };
                _jobManager.AddOrUpdate(
                              "Update Price List On Shopify Job",
                              () => _priceChangeService.UpdatePriceListOnShopifyJob(),
                              "*/15 * * * *",
                              _recurringJobOptions);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Check whether the Shopify settings load and whether this server can reach Shopify
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> TestShopifyConnections()
        {
            try
            {
                return Ok(await _priceChangeService.TestShopifyConnections());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message + " - " + ex.InnerException?.Message });
            }
        }

        /// <summary>
        /// Create Product In Stock / Out Of Stock Updating Job
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult UpdateStockOnShopifyJob()
        {
            try
            {
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };
                _jobManager.AddOrUpdate(
                              "Update Stock On Shopify Job",
                              () => _priceChangeService.UpdateStockOnShopifyJob(),
                              "*/15 * * * *",
                              _recurringJobOptions);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Copy the legacy CustomerComplaints.ComplaintTypeId values into the
        /// ComplaintComplaintTypes junction table.
        ///
        /// Registered on a schedule that never fires, so the backfill only ever runs when
        /// this endpoint is called. The work is idempotent - complaints already linked are
        /// skipped - so it is safe to call again whenever a batch of legacy rows needs
        /// picking up.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult ComplaintTypeLinksBackfillJob()
        {
            try
            {
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };
                _jobManager.AddOrUpdate(
                              COMPLAINT_TYPE_LINKS_BACKFILL_JOB,
                              () => _complaintService.BackfillComplaintTypeLinks(),
                              Cron.Never(), // On Demand Only
                              _recurringJobOptions);

                // The schedule never fires on its own, so the backfill runs once per call -
                // here, or from the Trigger button on the Hangfire dashboard.
                _jobManager.Trigger(COMPLAINT_TYPE_LINKS_BACKFILL_JOB);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Send All Failed Invoices Again To FBR
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult SendAllFailedInvoicesAgainToFBR()
        {
            try
            {
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };
                _jobManager.AddOrUpdate(
                              "Send All Failed Invoices Again To FBR",
                              () => _reportService.SendAllFailedInvoicesAgainToFBR(),
                              "0 0 * * * *", // Every Hour
                              _recurringJobOptions);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Fault API Log Table Cleaning Job
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult FaultAPILogTableCleaningJob()
        {
            try
            {
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };
                _jobManager.AddOrUpdate(
                              "Fault API Log Table Cleaning Job",
                              () => _logService.Fault_API_Log_Table_CleaningJob(),
                              "0 0 1 * * *",
                              _recurringJobOptions);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        //[HttpGet]
        //public async Task<IActionResult> RandomMethod()
        //{
        //    try
        //    {
        //        await _migrationService.RandomMethod();

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        /// <summary>
        /// FINANCIAL_YEAR_CLOSING_JOB
        /// </summary>
        /// <param name="FinancialYear">FinancialYear</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> FINANCIAL_YEAR_CLOSING_JOB(string FinancialYear)
        {
            try
            {
                string? _cronExpression = _configuration.GetSection("AppSettings:CLOSING_CRON").Value;
                var _recurringJobOptions = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(_configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) };

                List<string> ExcludeBranchList = new List<string>()
                {
                    "044",//LED WORLD
                };

                _jobManager.AddOrUpdate(
                              "FINANCIAL_YEAR_CLOSING_JOB",
                              () => _itemReportService.FINANCIAL_YEAR_CLOSING(FinancialYear, ExcludeBranchList),
                              "0 0 * 7,8 *",
                              _recurringJobOptions);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }


        ///// <summary>
        ///// Upload Item Excel For Item Type
        ///// </summary>
        ///// <param name="file"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<IActionResult> UploadItemExcelForItemType(IFormFile file)
        //{
        //    try
        //    {
        //        #region Declarations
        //        List<Item> dataList = new List<Item>();
        //        int totalSheetsCount = 0;
        //        string errorList = "";
        //        #endregion

        //        string fileExtension = Path.GetExtension(file.FileName).ToLower();

        //        using (var stream = new MemoryStream())
        //        {
        //            await file.CopyToAsync(stream);
        //            stream.Position = 0;

        //            // Process the uploaded Excel file
        //            if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
        //            {
        //                HSSFWorkbook workbook = new HSSFWorkbook(stream);
        //                totalSheetsCount = workbook.Count;

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    EORChecking(workbook.GetSheetAt(i), i + 1, ref dataList, ref errorList);
        //                }

        //                if (errorList != "")
        //                    throw new Exception(errorList);

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    dataList = await ProcessSheet_Items(workbook.GetSheetAt(i), i + 1, dataList);
        //                }
        //            }
        //            else // This will read 2007 Excel format    
        //            {
        //                XSSFWorkbook workbook = new XSSFWorkbook(stream);
        //                totalSheetsCount = workbook.Count;

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    EORChecking(workbook.GetSheetAt(i), i + 1, ref dataList, ref errorList);
        //                }

        //                if (errorList != "")
        //                    throw new Exception(errorList);

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    dataList = await ProcessSheet_Items(workbook.GetSheetAt(i), i + 1, dataList);
        //                }
        //            }
        //        }

        //        await _migrationService.UpdateItemType(dataList);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
        //void EORChecking(ISheet sheet, int currentSheetNo, ref List<Item> infos, ref string ErrorList)
        //{
        //    bool foundEOR = false;
        //    for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
        //    {
        //        IRow row = sheet.GetRow(i);
        //        if (row == null)
        //            continue;

        //        var firstRowData = row?.GetCell(0)?.ToString();

        //        if (firstRowData?.ToUpper() == "EOR")
        //        {
        //            foundEOR = true;
        //            break;
        //        }
        //    }
        //    if (!foundEOR)
        //    {
        //        ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, EOR Missing\n";
        //    }
        //}
        //async Task<List<Item>> ProcessSheet_Items(ISheet sheet, int currentSheetNo, List<Item> infos)
        //{
        //    IRow headerRow = sheet.GetRow(0);
        //    int totalColumns = headerRow.LastCellNum;

        //    // Get Required Columns Index
        //    var ItemCode = -1;
        //    var Type = -1;


        //    // Map Column Headers to Indexes
        //    for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
        //    {
        //        ICell cell = headerRow.GetCell(currentColumn);
        //        if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;

        //        switch (cell.ToString().Trim())
        //        {
        //            case "ItemCode": ItemCode = currentColumn; break;
        //            case "Type": Type = currentColumn; break;
        //        }
        //    }

        //    // Throw if required columns are missing
        //    var missingColumns = new List<string>();
        //    if (ItemCode == -1) missingColumns.Add("ItemCode");
        //    if (Type == -1) missingColumns.Add("Type");

        //    if (missingColumns.Any())
        //    {
        //        throw new Exception($"The following required columns are missing in Sheet {currentSheetNo}: {string.Join(", ", missingColumns)}");
        //    }

        //    // Process Rows
        //    for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
        //    {
        //        IRow row = sheet.GetRow(i);
        //        if (row == null) continue;

        //        var firstRowData = row?.GetCell(0)?.ToString();

        //        if (firstRowData?.ToUpper() == "EOR")
        //            break;

        //        // Skip empty rows
        //        if (string.IsNullOrEmpty(row?.GetCell(ItemCode)?.ToString()) &&
        //            string.IsNullOrEmpty(row?.GetCell(Type)?.ToString()))
        //        {
        //            continue;
        //        }

        //        infos.Add(new Item
        //        {
        //            ItemCode = row.GetCell(ItemCode)?.ToString(),
        //            ItemType = row.GetCell(Type)?.ToString(),
        //            Status = 1,
        //        });
        //    }

        //    return infos;
        //}

        ///// <summary>
        ///// Upload Item Excel For Item Serial Status
        ///// </summary>
        ///// <param name="file"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<IActionResult> UploadItemExcelForItemSerialStatus(IFormFile file)
        //{
        //    try
        //    {
        //        #region Declarations
        //        List<Item> dataList = new List<Item>();
        //        int totalSheetsCount = 0;
        //        string errorList = "";
        //        #endregion

        //        string fileExtension = Path.GetExtension(file.FileName).ToLower();

        //        using (var stream = new MemoryStream())
        //        {
        //            await file.CopyToAsync(stream);
        //            stream.Position = 0;

        //            // Process the uploaded Excel file
        //            if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
        //            {
        //                HSSFWorkbook workbook = new HSSFWorkbook(stream);
        //                totalSheetsCount = workbook.Count;

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    EORChecking(workbook.GetSheetAt(i), i + 1, ref dataList, ref errorList);
        //                }

        //                if (errorList != "")
        //                    throw new Exception(errorList);

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    dataList = await ProcessSheet_ItemSerialStatus(workbook.GetSheetAt(i), i + 1, dataList);
        //                }
        //            }
        //            else // This will read 2007 Excel format    
        //            {
        //                XSSFWorkbook workbook = new XSSFWorkbook(stream);
        //                totalSheetsCount = workbook.Count;

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    EORChecking(workbook.GetSheetAt(i), i + 1, ref dataList, ref errorList);
        //                }

        //                if (errorList != "")
        //                    throw new Exception(errorList);

        //                for (int i = 0; i < totalSheetsCount; i++)
        //                {
        //                    dataList = await ProcessSheet_ItemSerialStatus(workbook.GetSheetAt(i), i + 1, dataList);
        //                }
        //            }
        //        }

        //        await _migrationService.UpdateItemSerialStatus(dataList);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        //async Task<List<Item>> ProcessSheet_ItemSerialStatus(ISheet sheet, int currentSheetNo, List<Item> infos)
        //{
        //    IRow headerRow = sheet.GetRow(0);
        //    int totalColumns = headerRow.LastCellNum;

        //    // Get Required Columns Index
        //    var ItemCode = -1;
        //    var Type = -1;


        //    // Map Column Headers to Indexes
        //    for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
        //    {
        //        ICell cell = headerRow.GetCell(currentColumn);
        //        if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;

        //        switch (cell.ToString().Trim())
        //        {
        //            case "ItemCode": ItemCode = currentColumn; break;
        //        }
        //    }

        //    // Throw if required columns are missing
        //    var missingColumns = new List<string>();
        //    if (ItemCode == -1) missingColumns.Add("ItemCode");

        //    if (missingColumns.Any())
        //    {
        //        throw new Exception($"The following required columns are missing in Sheet {currentSheetNo}: {string.Join(", ", missingColumns)}");
        //    }

        //    // Process Rows
        //    for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
        //    {
        //        IRow row = sheet.GetRow(i);
        //        if (row == null) continue;

        //        var firstRowData = row?.GetCell(0)?.ToString();

        //        if (firstRowData?.ToUpper() == "EOR")
        //            break;

        //        // Skip empty rows
        //        if (string.IsNullOrEmpty(row?.GetCell(ItemCode)?.ToString()))
        //        {
        //            continue;
        //        }

        //        infos.Add(new Item
        //        {
        //            ItemCode = row.GetCell(ItemCode)?.ToString(),
        //            Status = 1,
        //        });
        //    }

        //    return infos;
        //}
    }
}
