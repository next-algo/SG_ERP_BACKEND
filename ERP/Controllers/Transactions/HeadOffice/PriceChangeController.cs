using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Item;
using ERP.Common.ViewModel.PriceChange;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using DataType = ERP.Common.DataType;

namespace ERP.Controllers.Transactions
{
    /// <summary>
    /// PriceChange Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.TRANSACTION)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class PriceChangeController : ControllerBase
    {
        private readonly IPriceChangeService _priceChangeService;
        private readonly ILogger<PriceChangeController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IItemService _itemService;
        private readonly IHubContext<UsersHub> _hubContext;


        /// <summary>
        /// Transaction Controller
        /// </summary>
        /// <param name="priceChangeService"></param>
        /// <param name="logger"></param>
        /// <param name="securityLayerService"></param>
        public PriceChangeController(IPriceChangeService priceChangeService, ILogger<PriceChangeController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext, IItemService itemService)
        {
            _priceChangeService = priceChangeService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
            _itemService = itemService;
        }

        /// <summary>
        /// Create new Transaction
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(PriceChangeHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.Insert(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }


        /// <summary>
        /// Get Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] QueryParameters queryParameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryParameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _queryParams = queryParameters.FilterDescription.Split(',');

                if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);

                var _result = await _priceChangeService.Get(queryParameters);

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(new
                {
                    totalCount = GlobalVariables.TotalCount,
                }));

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Existing Header
        /// </summary>
        /// <param name="header">Header Object</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(PriceChangeHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.Update(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Upload Price Sheet Excel
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadExcelForPriceUpdation_UpdatedVersion(IFormFile file)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = "Excel File",
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                   HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion


                List<string> requiredColumns = new List<string>
                {
                   "Item_Code",
                   "Actual_Rate",
                   "Purchase_Rate",
                   "Saleman_Rate",
                   "INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX",
                   "MRP_INCLUSIVE_OF_SALES_TAX",
                   "Fix_Rate",
                   "Lock_Rate",
                   "Star_Fix",
                   "SG_SM_Rate",
                };

                #region Declarations
                List<PriceChangeDetailVM> itemCost = new List<PriceChangeDetailVM>();
                int totalSheetsCount = 0;
                string errorList = "";
                #endregion

                string fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    var ItemList = await _itemService.GetItemsDictionary();
                    // Process the uploaded Excel file
                    if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
                    {
                        HSSFWorkbook workbook = new HSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForPriceListUpdation(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForPriceListUpdation(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForPriceListUpdation(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref itemCost);
                    }
                    else // This will read 2007 Excel format    
                    {
                        XSSFWorkbook workbook = new XSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForPriceListUpdation(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForPriceListUpdation(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForPriceListUpdation(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref itemCost);
                    }
                }
                return Ok(itemCost);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        void HeaderCheckingForPriceListUpdation(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);

            if (headerRow == null)
            {
                throw new Exception($"In Sheet {currentSheetNo} - {sheet.SheetName}, header row is empty!");
            }

            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _Actual_Rate = -1;
            var _Purchase_Rate = -1;
            var _Saleman_Rate = -1;
            var _WholeSale_Rate = -1;
            var _MRP_Rate = -1;
            var _Fix_Rate = -1;
            var _Lock_Rate = -1;
            var _Halaf_Rate = -1;
            var _SG_SM_Rate = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                string? cell = headerRow.GetCell(currentColumn)?.ToString();
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell?.Trim().ToUpper() == "Item_Code".ToUpper())
                    {
                        _Item_Code = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "Actual_Rate".ToUpper())
                    {
                        _Actual_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "Purchase_Rate".ToUpper())
                    {
                        _Purchase_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "Saleman_Rate".ToUpper())
                    {
                        _Saleman_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX".ToUpper())
                    {
                        _WholeSale_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "MRP_INCLUSIVE_OF_SALES_TAX".ToUpper())
                    {
                        _MRP_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "Fix_Rate".ToUpper())
                    {
                        _Fix_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "Lock_Rate".ToUpper())
                    {
                        _Lock_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "Star_Fix".ToUpper())
                    {
                        _Halaf_Rate = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "SG_SM_Rate".ToUpper())
                    {
                        _SG_SM_Rate = currentColumn;
                    }
                }
            }

            //Excel Validation Checks
            if (_Item_Code == -1 || _Actual_Rate == -1 || _Purchase_Rate == -1 || _Saleman_Rate == -1 || _WholeSale_Rate == -1 || _MRP_Rate == -1 || _Fix_Rate == -1 || _Lock_Rate == -1 || _Halaf_Rate == -1 || _SG_SM_Rate == -1)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}";

                if (_Item_Code == -1)
                    ErrorList += ", Item_Code Column";

                if (_Actual_Rate == -1)
                    ErrorList += ", Actual_Rate Column";

                if (_Purchase_Rate == -1)
                    ErrorList += ", Purchase_Rate Column";

                if (_Saleman_Rate == -1)
                    ErrorList += ", Saleman_Rate Column";

                if (_WholeSale_Rate == -1)
                    ErrorList += ", INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX Column";

                if (_MRP_Rate == -1)
                    ErrorList += ", MRP_INCLUSIVE_OF_SALES_TAX Column";

                if (_Fix_Rate == -1)
                    ErrorList += ", Fix_Rate Column";

                if (_Lock_Rate == -1)
                    ErrorList += ", Lock_Rate Column";

                if (_Halaf_Rate == -1)
                    ErrorList += ", Star_Fix Column";

                if (_SG_SM_Rate == -1)
                    ErrorList += ", SG_SM_Rate Column";

                ErrorList += " Missing!\n";
            }

            return;
        }
        void EORCheckingForPriceListUpdation(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            bool foundEOR = false;
            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                {
                    foundEOR = true;
                    break;
                }
            }
            if (!foundEOR)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, EOR Missing\n";
            }
        }
        void ItemCodeCheckingForPriceListUpdation(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _ITEM_CODE = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                ICell cell = headerRow.GetCell(currentColumn);
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell.StringCellValue?.Trim().ToUpper() == "ITEM_CODE".ToUpper())
                    {
                        _ITEM_CODE = currentColumn;
                        break;
                    }
                }
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                    break;


                string? ItemCode = row?.GetCell(_ITEM_CODE)?.ToString();

                if (!ItemList.ContainsKey(ItemCode + ""))
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, Item Code {ItemCode} Not Found!\n";

            }
        }
        void ProcessSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref List<PriceChangeDetailVM> itemCost)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _Actual_Rate = -1;
            var _Purchase_Rate = -1;
            var _Saleman_Rate = -1;
            var _WholeSale_Rate = -1;
            var _MRP_Rate = -1;
            var _Fix_Rate = -1;
            var _Lock_Rate = -1;
            var _Halaf_Rate = -1;
            var _SG_SM_Rate = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                var cell = headerRow.GetCell(currentColumn)?.ToString();
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell?.Trim().ToUpper() == "Item_Code".ToUpper())
                        _Item_Code = currentColumn;
                    if (cell?.Trim().ToUpper() == "Actual_Rate".ToUpper())
                        _Actual_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "Purchase_Rate".ToUpper())
                        _Purchase_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "Saleman_Rate".ToUpper())
                        _Saleman_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX".ToUpper())
                        _WholeSale_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "MRP_INCLUSIVE_OF_SALES_TAX".ToUpper())
                        _MRP_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "Fix_Rate".ToUpper())
                        _Fix_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "Lock_Rate".ToUpper())
                        _Lock_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "Star_Fix".ToUpper())
                        _Halaf_Rate = currentColumn;
                    if (cell?.Trim().ToUpper() == "SG_SM_Rate".ToUpper())
                        _SG_SM_Rate = currentColumn;
                }
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                    break;

                // Check if all required fields are empty
                if ((_Item_Code == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Item_Code)?.ToString())) &&
                    (_Actual_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Actual_Rate)?.ToString())) &&
                    (_Purchase_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Purchase_Rate)?.ToString())) &&
                    (_Saleman_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Saleman_Rate)?.ToString())) &&
                    (_WholeSale_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_WholeSale_Rate)?.ToString())) &&
                    (_MRP_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_MRP_Rate)?.ToString())) &&
                    (_Fix_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Fix_Rate)?.ToString())) &&
                    (_Lock_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Lock_Rate)?.ToString())) &&
                    (_Halaf_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Halaf_Rate)?.ToString())) &&
                    (_SG_SM_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SG_SM_Rate)?.ToString())))
                    continue;


                var _temp = new PriceChangeDetailVM();

                _temp.ItemCode = row?.GetCell(_Item_Code)?.ToString();
                _temp.Description = ItemList[_temp.ItemCode].ItemDescription;

                var _actualRate = double.Parse(GetCellValue(row?.GetCell(_Actual_Rate), DataType.NUMBER));
                _temp.ActualRate = _actualRate == -1 ? ItemList[_temp.ItemCode].ActualRate : _actualRate;

                var _purchaseRate = double.Parse(GetCellValue(row?.GetCell(_Purchase_Rate), DataType.NUMBER));
                _temp.PurchaseRate = _purchaseRate == -1 ? ItemList[_temp.ItemCode].PurchaseRate : _purchaseRate;

                var _salemanRate = double.Parse(GetCellValue(row?.GetCell(_Saleman_Rate), DataType.NUMBER));
                _temp.SalemanRate = _salemanRate == -1 ? ItemList[_temp.ItemCode].SalemanRate : _salemanRate;

                var _saleRate = double.Parse(GetCellValue(row?.GetCell(_WholeSale_Rate), DataType.NUMBER));
                _temp.SaleRate = _saleRate == -1 ? ItemList[_temp.ItemCode].SaleRate : _saleRate;

                var _retailRate = double.Parse(GetCellValue(row?.GetCell(_MRP_Rate), DataType.NUMBER));
                _temp.RetailRate = _retailRate == -1 ? ItemList[_temp.ItemCode].RetailRate : _retailRate;

                var _fixRate = double.Parse(GetCellValue(row?.GetCell(_Fix_Rate), DataType.NUMBER));
                _temp.FixRate = _fixRate == -1 ? ItemList[_temp.ItemCode].FixRate : _fixRate;

                var _lockRate = double.Parse(GetCellValue(row?.GetCell(_Lock_Rate), DataType.NUMBER));
                _temp.LockRate = _lockRate == -1 ? ItemList[_temp.ItemCode].LockRate : _lockRate;

                var _halafRate = double.Parse(GetCellValue(row?.GetCell(_Halaf_Rate), DataType.NUMBER));
                _temp.HalafRate = _halafRate == -1 ? ItemList[_temp.ItemCode].HalafRate : _halafRate;

                var _groupRate = double.Parse(GetCellValue(row?.GetCell(_SG_SM_Rate), DataType.NUMBER));
                _temp.GroupRate = _groupRate == -1 ? ItemList[_temp.ItemCode].GroupRate : _groupRate;

                // Add row data to list of Infos
                itemCost.Add(_temp);

            }
        }
        private string GetCellValue(ICell cell, string dataType)
        {
            // If the cell is null, return an empty string
            if (cell == null)
                return "";

            // Use the evaluator to get the evaluated value of the cell
            var evaluator = cell.Sheet.Workbook.GetCreationHelper().CreateFormulaEvaluator();
            var cellValue = evaluator.Evaluate(cell);

            // Check if the evaluated value is null or empty and if it's a number data type
            if ((cellValue == null || string.IsNullOrWhiteSpace(cellValue.FormatAsString())) && dataType == DataType.NUMBER)
            {
                return "0";
            }

            if (dataType == DataType.NUMBER)
            {
                // Text cells come back quoted from FormatAsString (e.g. "\"-\""), so read the raw text instead
                var numberValue = (cellValue.CellType == CellType.String ? cellValue.StringValue : cellValue.FormatAsString())?.Trim();

                // Excel shows zero as "-" in Accounting format, so a typed "-" also means zero
                if (string.IsNullOrWhiteSpace(numberValue) || numberValue == "-")
                    return "0";

                if (!double.TryParse(numberValue, out _))
                    throw new Exception($"In Sheet {cell.Sheet.SheetName}, Cell {cell.Address} has invalid number '{numberValue}'!");

                return numberValue;
            }

            // If the evaluated value is null or empty for other types, return an empty string
            if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.FormatAsString()))
            {
                return "";
            }

            // Otherwise, return the evaluated value as a trimmed string
            return cellValue.FormatAsString().Trim();
        }

        private double ParseDouble(string value, double defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            if (double.TryParse(value, out double result))
                return result;

            return defaultValue;
        }
        /// <summary>
        /// Upload Price Sheet Excel
        /// </summary>
        /// <param name="file"></param>
        /// <param name="sheetType"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadExcelForCostSheet_UpdatedVersion(IFormFile file, string sheetType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = "Excel File",
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                   HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Declarations
                List<ItemCostSheetVM> itemCost = new List<ItemCostSheetVM>();
                int totalSheetsCount = 0;
                string errorList = "";
                #endregion

                string fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    //var ItemList = await _itemService.GetRegularItemsDictionary();

                    Dictionary<string, Repository.Item> ItemList = new();

                    if (sheetType == PriceListSheetType.COMMISSION_SHEET)
                    {
                        ItemList = await _itemService.GetItemsDictionary(companyCode: Constants.ALLDATA, categoryCode: Constants.ALLDATA, isRequiredActive: false, Constants.ALLDATA);
                    }
                    else
                    {
                        ItemList = await _itemService.GetItemsDictionary(companyCode: Constants.ALLDATA, categoryCode: Constants.ALLDATA, isRequiredActive: false, ItemType.REGULAR);
                    }

                    // Process the uploaded Excel file
                    if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
                    {
                        HSSFWorkbook workbook = new HSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;
                        HeaderCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList, sheetType);
                        EORCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref itemCost, sheetType);

                        itemCost = await UpdateCurrentStockInItems(itemCost);

                    }
                    else // This will read 2007 Excel format    
                    {
                        XSSFWorkbook workbook = new XSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;
                        HeaderCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList, sheetType);
                        EORCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref itemCost, sheetType);

                        itemCost = await UpdateCurrentStockInItems(itemCost);

                    }
                }
                return Ok(itemCost);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        void HeaderCheckingForCostSheet(ISheet sheet, int currentSheetNo, ref string ErrorList, string sheetType)
        {
            IRow headerRow = sheet.GetRow(2);

            if (headerRow == null)
            {
                throw new Exception($"In Sheet {currentSheetNo} - {sheet.SheetName}, header row is empty!");
            }

            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _ITEM_CODE = -1;

            //Cost Sheet
            var _MRP_EXCLUSIVE_OF_SALES_TAX = -1;
            var _SALES_TAX = -1;
            var _MRP_INCLUSIVE_OF_SALES_TAX = -1;
            var _INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX = -1;
            var _DISCOUNT_ON_INVOICE = -1;
            var _ADVANCE_INCOME_TAX = -1;
            var _PURCHASE_RATE = -1;
            var _SMC = -1;
            var _EARLY_PAYMENT = -1;
            var _REBATE = -1;
            var _SLAB = -1;
            var _SPECIAL = -1;
            var _SELL_IN = -1;
            var _SELL_OUT = -1;
            var _QUARTER = -1;
            var _TOUR = -1;
            var _OTHER1 = -1;
            var _OTHER2 = -1;
            var _OTHER3 = -1;
            var _OTHER4 = -1;
            var _EXTRA = -1;
            var _TOTAL = -1;
            var _ANNUAL = -1;
            var _TOTAL_DISCOUNT = -1;
            var _NET_COST = -1;
            var _OVERHEAD_HEAD_OFFICE = -1;
            var _ACTUAL_RATE = -1;

            //Price Sheet
            var _SALEMAN_RATE = -1;
            var _FIX_RATE = -1;
            var _HALAF_RATE = -1;
            var _LOCK_RATE = -1;
            var _SG_SM_Rate = -1;

            //Commission Sheet
            var _CASH_COMMISSION = -1;
            var _FIX_COMMISSION = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                string? cell = headerRow.GetCell(currentColumn)?.ToString();
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell?.Trim().ToUpper() == "ITEM_CODE".ToUpper())
                    {
                        _ITEM_CODE = currentColumn;
                        continue;
                    }

                    if (cell?.Trim().ToUpper() == "MRP_EXCLUSIVE_OF_SALES_TAX".ToUpper())
                    {
                        _MRP_EXCLUSIVE_OF_SALES_TAX = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "SALES_TAX".ToUpper())
                    {
                        _SALES_TAX = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "MRP_INCLUSIVE_OF_SALES_TAX".ToUpper())
                    {
                        _MRP_INCLUSIVE_OF_SALES_TAX = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX".ToUpper())
                    {
                        _INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "DISCOUNT_ON_INVOICE".ToUpper())
                    {
                        _DISCOUNT_ON_INVOICE = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "ADVANCE_INCOME_TAX".ToUpper())
                    {
                        _ADVANCE_INCOME_TAX = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "PURCHASE_RATE".ToUpper())
                    {
                        _PURCHASE_RATE = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "SMC".ToUpper())
                    {
                        _SMC = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "EARLY_PAYMENT".ToUpper())
                    {
                        _EARLY_PAYMENT = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "REBATE_MONTHLY".ToUpper())
                    {
                        _REBATE = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "SLAB".ToUpper())
                    {
                        _SLAB = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "SPECIAL_ADDITIONAL".ToUpper())
                    {
                        _SPECIAL = currentColumn;
                    }
                    if (cell?.Trim().ToUpper() == "SELL_IN".ToUpper())
                    {
                        _SELL_IN = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "SELL_OUT".ToUpper())
                    {
                        _SELL_OUT = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "QUARTER".ToUpper())
                    {
                        _QUARTER = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "TOUR".ToUpper())
                    {
                        _TOUR = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "OTHER1".ToUpper())
                    {
                        _OTHER1 = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "OTHER2".ToUpper())
                    {
                        _OTHER2 = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "OTHER3".ToUpper())
                    {
                        _OTHER3 = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "OTHER4".ToUpper())
                    {
                        _OTHER4 = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "EXTRA".ToUpper())
                    {
                        _EXTRA = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "TOTAL".ToUpper())
                    {
                        _TOTAL = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "ANNUAL".ToUpper())
                    {
                        _ANNUAL = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "TOTAL_DISCOUNT".ToUpper())
                    {
                        _TOTAL_DISCOUNT = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "NET_COST".ToUpper())
                    {
                        _NET_COST = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "OVERHEAD_HEAD_OFFICE".ToUpper())
                    {
                        _OVERHEAD_HEAD_OFFICE = currentColumn;
                    }
                    if (cell?.Trim().ToUpper() == "ACTUAL_RATE".ToUpper())
                    {
                        _ACTUAL_RATE = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "SALEMAN_RATE".ToUpper())
                    {
                        _SALEMAN_RATE = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "FIX_RATE".ToUpper())
                    {
                        _FIX_RATE = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "STAR_FIX".ToUpper())
                    {
                        _HALAF_RATE = currentColumn;
                        continue;
                    }
                    if (cell?.Trim().ToUpper() == "LOCK_RATE".ToUpper())
                    {
                        _LOCK_RATE = currentColumn;
                    }
                    if (cell?.Trim().ToUpper() == "SG_SM_Rate".ToUpper())
                    {
                        _SG_SM_Rate = currentColumn;
                    }
                    if (cell?.Trim().ToUpper() == "CASH_COMMISSION".ToUpper())
                    {
                        _CASH_COMMISSION = currentColumn;
                    }
                    if (cell?.Trim().ToUpper() == "FIX_COMMISSION".ToUpper())
                    {
                        _FIX_COMMISSION = currentColumn;
                    }
                }
            }

            if (sheetType == PriceListSheetType.COST_SHEET)
            {
                //Excel Validation Checks
                if (_ITEM_CODE == -1 || _MRP_EXCLUSIVE_OF_SALES_TAX == -1 || _SALES_TAX == -1 || _MRP_INCLUSIVE_OF_SALES_TAX == -1 || _INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX == -1 ||
                    _DISCOUNT_ON_INVOICE == -1 || _ADVANCE_INCOME_TAX == -1 || _PURCHASE_RATE == -1 || _SMC == -1 || _EARLY_PAYMENT == -1 || _REBATE == -1 || _SPECIAL == -1 || _SLAB == -1 ||
                    _SELL_IN == -1 || _SELL_OUT == -1 || _QUARTER == -1 || _TOUR == -1 || _OTHER1 == -1 || _OTHER2 == -1 || _OTHER3 == -1 || _OTHER4 == -1 || _EXTRA == -1 || _TOTAL == -1 || _ANNUAL == -1 || _TOTAL_DISCOUNT == -1 || _NET_COST == -1 || _OVERHEAD_HEAD_OFFICE == -1 ||
                    _ACTUAL_RATE == -1)
                {
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}";

                    if (_ITEM_CODE == -1)
                        ErrorList += ", ITEM_CODE Column";

                    if (_MRP_EXCLUSIVE_OF_SALES_TAX == -1)
                        ErrorList += ", MRP_EXCLUSIVE_OF_SALES_TAX Column";

                    if (_SALES_TAX == -1)
                        ErrorList += ", SALES_TAX Column";

                    if (_MRP_INCLUSIVE_OF_SALES_TAX == -1)
                        ErrorList += ", MRP_INCLUSIVE_OF_SALES_TAX Column";

                    if (_INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX == -1)
                        ErrorList += ", INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX Column";

                    if (_DISCOUNT_ON_INVOICE == -1)
                        ErrorList += ", DISCOUNT_ON_INVOICE Column";

                    if (_ADVANCE_INCOME_TAX == -1)
                        ErrorList += ", ADVANCE_INCOME_TAX Column";

                    if (_PURCHASE_RATE == -1)
                        ErrorList += ", PURCHASE_RATE Column";

                    if (_SMC == -1)
                        ErrorList += ", SMC Column";

                    if (_EARLY_PAYMENT == -1)
                        ErrorList += ", EARLY_PAYMENT Column";

                    if (_REBATE == -1)
                        ErrorList += ", REBATE Column";

                    if (_SLAB == -1)
                        ErrorList += ", SLAB Column";

                    if (_SPECIAL == -1)
                        ErrorList += ", SPECIAL Column";

                    if (_SELL_IN == -1)
                        ErrorList += ", SELL_IN Column";

                    if (_SELL_OUT == -1)
                        ErrorList += ", SELL_OUT Column";

                    if (_QUARTER == -1)
                        ErrorList += ", QUARTER Column";

                    if (_TOUR == -1)
                        ErrorList += ", TOUR Column";

                    if (_OTHER1 == -1)
                        ErrorList += ", OTHER1 Column";

                    if (_OTHER2 == -1)
                        ErrorList += ", OTHER2 Column";

                    if (_OTHER3 == -1)
                        ErrorList += ", OTHER3 Column";

                    if (_OTHER4 == -1)
                        ErrorList += ", OTHER4 Column";

                    if (_EXTRA == -1)
                        ErrorList += ", EXTRA Column";

                    if (_TOTAL == -1)
                        ErrorList += ", TOTAL Column";

                    if (_ANNUAL == -1)
                        ErrorList += ", ANNUAL Column";

                    if (_TOTAL_DISCOUNT == -1)
                        ErrorList += ", TOTAL_DISCOUNT Column";

                    if (_NET_COST == -1)
                        ErrorList += ", NET_COST Column";

                    if (_OVERHEAD_HEAD_OFFICE == -1)
                        ErrorList += ", OVERHEAD_HEAD_OFFICE Column";

                    if (_ACTUAL_RATE == -1)
                        ErrorList += ", ACTUAL_RATE Column";

                    ErrorList += " Missing!\n";
                }
            }

            if (sheetType == PriceListSheetType.PRICE_SHEET)
            {
                //Excel Validation Checks
                if (_ITEM_CODE == -1 || _SALEMAN_RATE == -1 || _FIX_RATE == -1 || _HALAF_RATE == -1 || _LOCK_RATE == -1 || _SG_SM_Rate == -1)
                {
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}";

                    if (_ITEM_CODE == -1)
                        ErrorList += ", ITEM_CODE Column";

                    if (_SALEMAN_RATE == -1)
                        ErrorList += ", SALEMAN_RATE Column";

                    if (_FIX_RATE == -1)
                        ErrorList += ", FIX_RATE Column";

                    if (_HALAF_RATE == -1)
                        ErrorList += ", STAR_FIX Column";

                    if (_LOCK_RATE == -1)
                        ErrorList += ", LOCK_RATE Column";

                    if (_SG_SM_Rate == -1)
                        ErrorList += ", SG_SM_Rate Column";

                    ErrorList += " Missing!\n";
                }
            }

            if (sheetType == PriceListSheetType.COMMISSION_SHEET)
            {
                //Excel Validation Checks
                if (_ITEM_CODE == -1 || _CASH_COMMISSION == -1 || _FIX_COMMISSION == -1)
                {
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}";

                    if (_ITEM_CODE == -1)
                        ErrorList += ", ITEM_CODE Column";

                    if (sheetType == PriceListSheetType.COMMISSION_SHEET)
                    {
                        if (_CASH_COMMISSION == -1)
                            ErrorList += ", CASH_COMMISSION Column";

                        if (_FIX_COMMISSION == -1)
                            ErrorList += ", FIX_COMMISSION Column";
                    }

                    ErrorList += " Missing!\n";
                }
            }

            return;
        }
        void EORCheckingForCostSheet(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            bool foundEOR = false;
            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                {
                    foundEOR = true;
                    break;
                }
            }
            if (!foundEOR)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, EOR Missing\n";
            }
        }
        void ItemCodeCheckingForCostSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _ITEM_CODE = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                ICell cell = headerRow.GetCell(currentColumn);
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell.StringCellValue?.Trim().ToUpper() == "ITEM_CODE".ToUpper())
                    {
                        _ITEM_CODE = currentColumn;
                        break;
                    }
                }
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                    break;


                string? ItemCode = row?.GetCell(_ITEM_CODE)?.ToString();

                if (!ItemList.ContainsKey(ItemCode + ""))
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, Item Code {ItemCode} Not Found!\n";

            }
        }
        void ProcessSheetForCostSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref List<ItemCostSheetVM> itemCost, string sheetType)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _ITEM_CODE = -1;
            var _MRP_EXCLUSIVE_OF_SALES_TAX = -1;
            var _SALES_TAX = -1;
            var _MRP_INCLUSIVE_OF_SALES_TAX = -1;
            var _INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX = -1;
            var _DISCOUNT_ON_INVOICE = -1;
            var _ADVANCE_INCOME_TAX = -1;
            var _PURCHASE_RATE = -1;
            var _SMC = -1;
            var _EARLY_PAYMENT = -1;
            var _REBATE = -1;
            var _SLAB = -1;
            var _SPECIAL = -1;
            var _SELL_IN = -1;
            var _SELL_OUT = -1;
            var _QUARTER = -1;
            var _TOUR = -1;
            var _OTHER1 = -1;
            var _OTHER2 = -1;
            var _OTHER3 = -1;
            var _OTHER4 = -1;
            var _EXTRA = -1;
            var _TOTAL = -1;
            var _ANNUAL = -1;
            var _TOTAL_DISCOUNT = -1;
            var _NET_COST = -1;
            var _OVERHEAD_HEAD_OFFICE = -1;
            var _ACTUAL_RATE = -1;
            var _SALEMAN_RATE = -1;
            var _FIX_RATE = -1;
            var _HALAF_RATE = -1;
            var _LOCK_RATE = -1;
            var _SG_SM_Rate = -1;
            var _CASH_COMMISSION = -1;
            var _FIX_COMMISSION = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                var cell = headerRow.GetCell(currentColumn)?.ToString();
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell?.Trim().ToUpper() == "ITEM_CODE".ToUpper())
                    {
                        _ITEM_CODE = currentColumn;
                        continue;
                    }

                    if (sheetType == PriceListSheetType.COST_SHEET)
                    {
                        //Cost Sheet
                        if (cell?.Trim().ToUpper() == "MRP_EXCLUSIVE_OF_SALES_TAX".ToUpper())
                        {
                            _MRP_EXCLUSIVE_OF_SALES_TAX = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "SALES_TAX".ToUpper())
                        {
                            _SALES_TAX = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "MRP_INCLUSIVE_OF_SALES_TAX".ToUpper())
                        {
                            _MRP_INCLUSIVE_OF_SALES_TAX = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX".ToUpper())
                        {
                            _INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "DISCOUNT_ON_INVOICE".ToUpper())
                        {
                            _DISCOUNT_ON_INVOICE = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "ADVANCE_INCOME_TAX".ToUpper())
                        {
                            _ADVANCE_INCOME_TAX = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "PURCHASE_RATE".ToUpper())
                        {
                            _PURCHASE_RATE = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "SMC".ToUpper())
                        {
                            _SMC = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "EARLY_PAYMENT".ToUpper())
                        {
                            _EARLY_PAYMENT = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "REBATE_MONTHLY".ToUpper())
                        {
                            _REBATE = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "SLAB".ToUpper())
                        {
                            _SLAB = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "SPECIAL_ADDITIONAL".ToUpper())
                        {
                            _SPECIAL = currentColumn;
                        }
                        if (cell?.Trim().ToUpper() == "SELL_IN".ToUpper())
                        {
                            _SELL_IN = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "SELL_OUT".ToUpper())
                        {
                            _SELL_OUT = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "QUARTER".ToUpper())
                        {
                            _QUARTER = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "TOUR".ToUpper())
                        {
                            _TOUR = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "OTHER1".ToUpper())
                        {
                            _OTHER1 = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "OTHER2".ToUpper())
                        {
                            _OTHER2 = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "OTHER3".ToUpper())
                        {
                            _OTHER3 = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "OTHER4".ToUpper())
                        {
                            _OTHER4 = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "EXTRA".ToUpper())
                        {
                            _EXTRA = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "TOTAL".ToUpper())
                        {
                            _TOTAL = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "ANNUAL".ToUpper())
                        {
                            _ANNUAL = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "TOTAL_DISCOUNT".ToUpper())
                        {
                            _TOTAL_DISCOUNT = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "NET_COST".ToUpper())
                        {
                            _NET_COST = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "OVERHEAD_HEAD_OFFICE".ToUpper())
                        {
                            _OVERHEAD_HEAD_OFFICE = currentColumn;
                        }
                        if (cell?.Trim().ToUpper() == "ACTUAL_RATE".ToUpper())
                        {
                            _ACTUAL_RATE = currentColumn;
                            continue;
                        }
                    }

                    if (sheetType == PriceListSheetType.PRICE_SHEET)
                    {
                        //Price Sheet
                        if (cell?.Trim().ToUpper() == "SALEMAN_RATE".ToUpper())
                        {
                            _SALEMAN_RATE = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "FIX_RATE".ToUpper())
                        {
                            _FIX_RATE = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "HALAF_RATE".ToUpper())
                        {
                            _HALAF_RATE = currentColumn;
                            continue;
                        }
                        if (cell?.Trim().ToUpper() == "LOCK_RATE".ToUpper())
                        {
                            _LOCK_RATE = currentColumn;
                        }
                        if (cell?.Trim().ToUpper() == "SG_SM_Rate".ToUpper())
                        {
                            _SG_SM_Rate = currentColumn;
                        }
                    }

                    if (sheetType == PriceListSheetType.COMMISSION_SHEET)
                    {
                        //Commission Sheet
                        if (cell?.Trim().ToUpper() == "CASH_COMMISSION".ToUpper())
                        {
                            _CASH_COMMISSION = currentColumn;
                        }
                        if (cell?.Trim().ToUpper() == "FIX_COMMISSION".ToUpper())
                        {
                            _FIX_COMMISSION = currentColumn;
                        }
                    }
                }
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                    break;

                // Check if all required fields are empty
                if ((_ITEM_CODE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_ITEM_CODE)?.ToString())) &&
                    (_MRP_EXCLUSIVE_OF_SALES_TAX == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_MRP_EXCLUSIVE_OF_SALES_TAX)?.ToString())) &&
                    (_SALES_TAX == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SALES_TAX)?.ToString())) &&
                    (_MRP_INCLUSIVE_OF_SALES_TAX == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_MRP_INCLUSIVE_OF_SALES_TAX)?.ToString())) &&
                    (_INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX)?.ToString())) &&
                    (_DISCOUNT_ON_INVOICE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_DISCOUNT_ON_INVOICE)?.ToString())) &&
                    (_ADVANCE_INCOME_TAX == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_ADVANCE_INCOME_TAX)?.ToString())) &&
                    (_PURCHASE_RATE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_PURCHASE_RATE)?.ToString())) &&
                    (_SMC == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SMC)?.ToString())) &&
                    (_EARLY_PAYMENT == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_EARLY_PAYMENT)?.ToString())) &&
                    (_REBATE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_REBATE)?.ToString())) &&
                    (_SLAB == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SLAB)?.ToString())) &&
                    (_SPECIAL == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SPECIAL)?.ToString())) &&
                    (_SELL_IN == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SELL_IN)?.ToString())) &&
                    (_SELL_OUT == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SELL_OUT)?.ToString())) &&
                    (_QUARTER == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_QUARTER)?.ToString())) &&
                    (_TOUR == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_TOUR)?.ToString())) &&
                    (_OTHER1 == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_OTHER1)?.ToString())) &&
                    (_OTHER2 == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_OTHER2)?.ToString())) &&
                    (_OTHER3 == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_OTHER3)?.ToString())) &&
                    (_OTHER4 == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_OTHER4)?.ToString())) &&
                    (_EXTRA == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_EXTRA)?.ToString())) &&
                    (_TOTAL == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_TOTAL)?.ToString())) &&
                    (_ANNUAL == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_ANNUAL)?.ToString())) &&
                    (_TOTAL_DISCOUNT == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_TOTAL_DISCOUNT)?.ToString())) &&
                    (_NET_COST == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_NET_COST)?.ToString())) &&
                    (_OVERHEAD_HEAD_OFFICE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_OVERHEAD_HEAD_OFFICE)?.ToString())) &&
                    (_ACTUAL_RATE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_ACTUAL_RATE)?.ToString())) &&
                    (_SALEMAN_RATE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SALEMAN_RATE)?.ToString())) &&
                    (_FIX_RATE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_FIX_RATE)?.ToString())) &&
                    (_HALAF_RATE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_HALAF_RATE)?.ToString())) &&
                    (_LOCK_RATE == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_LOCK_RATE)?.ToString())) &&
                    (_SG_SM_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SG_SM_Rate)?.ToString())) &&
                    (_CASH_COMMISSION == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_CASH_COMMISSION)?.ToString())) &&
                    (_FIX_COMMISSION == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_FIX_COMMISSION)?.ToString())))
                    continue;

                var _temp = new ItemCostSheetVM();

                _temp.ItemCode = row?.GetCell(_ITEM_CODE)?.ToString();
                _temp.ItemDescription = ItemList[_temp.ItemCode].ItemDescription;

                var MRP_EXCLUSIVE_OF_SALES_TAX = _MRP_EXCLUSIVE_OF_SALES_TAX == -1
                            ? ItemList[_temp.ItemCode].MRPExlusiveOfSalesTax
                            : ParseDouble(GetCellValue(row?.GetCell(_MRP_EXCLUSIVE_OF_SALES_TAX), DataType.NUMBER));

                _temp.MRPExlusiveOfSalesTax =
                    (MRP_EXCLUSIVE_OF_SALES_TAX == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].MRPExlusiveOfSalesTax
                        : MRP_EXCLUSIVE_OF_SALES_TAX;

                // SALES TAX
                var SALES_TAX = _SALES_TAX == -1
                    ? ItemList[_temp.ItemCode].SalesTax
                    : ParseDouble(GetCellValue(row?.GetCell(_SALES_TAX), DataType.NUMBER));

                _temp.SalesTax =
                    (SALES_TAX == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].SalesTax
                        : SALES_TAX;

                // MRP INCLUSIVE
                var MRP_INCLUSIVE_OF_SALES_TAX = _MRP_INCLUSIVE_OF_SALES_TAX == -1
                    ? ItemList[_temp.ItemCode].RetailRate
                    : ParseDouble(GetCellValue(row?.GetCell(_MRP_INCLUSIVE_OF_SALES_TAX), DataType.NUMBER));

                _temp.RetailRate =
                    (MRP_INCLUSIVE_OF_SALES_TAX == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].RetailRate
                        : MRP_INCLUSIVE_OF_SALES_TAX;

                // INVOICE VALUE
                var INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX = _INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX == -1
                    ? ItemList[_temp.ItemCode].SaleRate
                    : ParseDouble(GetCellValue(row?.GetCell(_INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX), DataType.NUMBER));

                _temp.SaleRate =
                    (INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].SaleRate
                        : INVOICE_VALUE_INCLUSIVE_OF_SALES_TAX;

                // DISCOUNT ON INVOICE
                var DISCOUNT_ON_INVOICE = _DISCOUNT_ON_INVOICE == -1
                    ? ItemList[_temp.ItemCode].DiscountOnInvoice
                    : ParseDouble(GetCellValue(row?.GetCell(_DISCOUNT_ON_INVOICE), DataType.NUMBER));

                _temp.DiscountOnInvoice =
                    (DISCOUNT_ON_INVOICE == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].DiscountOnInvoice
                        : DISCOUNT_ON_INVOICE;

                // ADVANCE INCOME TAX
                var ADVANCE_INCOME_TAX = _ADVANCE_INCOME_TAX == -1
                    ? ItemList[_temp.ItemCode].AdvanceIncomeTax
                    : ParseDouble(GetCellValue(row?.GetCell(_ADVANCE_INCOME_TAX), DataType.NUMBER));

                _temp.AdvanceIncomeTax =
                    (ADVANCE_INCOME_TAX == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].AdvanceIncomeTax
                        : ADVANCE_INCOME_TAX;

                // PURCHASE RATE
                var PURCHASE_RATE = _PURCHASE_RATE == -1
                    ? ItemList[_temp.ItemCode].PurchaseRate
                    : ParseDouble(GetCellValue(row?.GetCell(_PURCHASE_RATE), DataType.NUMBER));

                _temp.PurchaseRate =
                    (PURCHASE_RATE == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].PurchaseRate
                        : PURCHASE_RATE;

                // SALESMAN COMMISSION
                var SALESMAN_COMMISSION = _SMC == -1
                    ? ItemList[_temp.ItemCode].SalesmanCommission
                    : ParseDouble(GetCellValue(row?.GetCell(_SMC), DataType.NUMBER));

                _temp.SalesmanCommission =
                    (SALESMAN_COMMISSION == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].SalesmanCommission
                        : SALESMAN_COMMISSION;

                // EARLY PAYMENT DISCOUNT
                var EARLY_PAYMENT_DISCOUNT = _EARLY_PAYMENT == -1
                    ? ItemList[_temp.ItemCode].EarlyPaymentDiscount
                    : ParseDouble(GetCellValue(row?.GetCell(_EARLY_PAYMENT), DataType.NUMBER));

                _temp.EarlyPaymentDiscount =
                    (EARLY_PAYMENT_DISCOUNT == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].EarlyPaymentDiscount
                        : EARLY_PAYMENT_DISCOUNT;

                // REBATE DISCOUNT
                var REBATE_DISCOUNT = _REBATE == -1
                    ? ItemList[_temp.ItemCode].RebateDiscount
                    : ParseDouble(GetCellValue(row?.GetCell(_REBATE), DataType.NUMBER));

                _temp.RebateDiscount =
                    (REBATE_DISCOUNT == -1 || sheetType != PriceListSheetType.COST_SHEET)
                        ? ItemList[_temp.ItemCode].RebateDiscount
                        : REBATE_DISCOUNT;

                // SLAB
                var SLAB_DISCOUNT = _SLAB == -1
                    ? ItemList[_temp.ItemCode].SlabDiscount
                    : ParseDouble(GetCellValue(row?.GetCell(_SLAB), DataType.NUMBER));

                _temp.SlabDiscount = (SLAB_DISCOUNT == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].SlabDiscount
                    : SLAB_DISCOUNT;

                // SPECIAL
                var SPECIAL_DISCOUNT = _SPECIAL == -1
                    ? ItemList[_temp.ItemCode].SpecialDiscount
                    : ParseDouble(GetCellValue(row?.GetCell(_SPECIAL), DataType.NUMBER));

                _temp.SpecialDiscount = (SPECIAL_DISCOUNT == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].SpecialDiscount
                    : SPECIAL_DISCOUNT;

                // SELL IN
                var SELL_IN_INCENTIVE = _SELL_IN == -1
                    ? ItemList[_temp.ItemCode].SellInIncentive
                    : ParseDouble(GetCellValue(row?.GetCell(_SELL_IN), DataType.NUMBER));

                _temp.SellInIncentive = (SELL_IN_INCENTIVE == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].SellInIncentive
                    : SELL_IN_INCENTIVE;

                // SELL OUT
                var SELL_OUT_INCENTIVE = _SELL_OUT == -1
                    ? ItemList[_temp.ItemCode].SellOutIncentive
                    : ParseDouble(GetCellValue(row?.GetCell(_SELL_OUT), DataType.NUMBER));

                _temp.SellOutIncentive = (SELL_OUT_INCENTIVE == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].SellOutIncentive
                    : SELL_OUT_INCENTIVE;

                // QUARTER
                var QUARTER_DISCOUNT = _QUARTER == -1
                    ? ItemList[_temp.ItemCode].QuarterDiscount
                    : ParseDouble(GetCellValue(row?.GetCell(_QUARTER), DataType.NUMBER));

                _temp.QuarterDiscount = (QUARTER_DISCOUNT == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].QuarterDiscount
                    : QUARTER_DISCOUNT;

                // TOUR
                var TOUR_DISCOUNT = _TOUR == -1
                    ? ItemList[_temp.ItemCode].TourDiscount
                    : ParseDouble(GetCellValue(row?.GetCell(_TOUR), DataType.NUMBER));

                _temp.TourDiscount = (TOUR_DISCOUNT == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].TourDiscount
                    : TOUR_DISCOUNT;

                // OTHER 1–5
                var OTHER1 = _OTHER1 == -1 ? ItemList[_temp.ItemCode].Other1 : ParseDouble(GetCellValue(row?.GetCell(_OTHER1), DataType.NUMBER));
                _temp.Other1 = (OTHER1 == -1 || sheetType != PriceListSheetType.COST_SHEET) ? ItemList[_temp.ItemCode].Other1 : OTHER1;

                var OTHER2 = _OTHER2 == -1 ? ItemList[_temp.ItemCode].Other2 : ParseDouble(GetCellValue(row?.GetCell(_OTHER2), DataType.NUMBER));
                _temp.Other2 = (OTHER2 == -1 || sheetType != PriceListSheetType.COST_SHEET) ? ItemList[_temp.ItemCode].Other2 : OTHER2;

                var OTHER3 = _OTHER3 == -1 ? ItemList[_temp.ItemCode].Other3 : ParseDouble(GetCellValue(row?.GetCell(_OTHER3), DataType.NUMBER));
                _temp.Other3 = (OTHER3 == -1 || sheetType != PriceListSheetType.COST_SHEET) ? ItemList[_temp.ItemCode].Other3 : OTHER3;

                var OTHER4 = _OTHER4 == -1 ? ItemList[_temp.ItemCode].Other4 : ParseDouble(GetCellValue(row?.GetCell(_OTHER4), DataType.NUMBER));
                _temp.Other4 = (OTHER4 == -1 || sheetType != PriceListSheetType.COST_SHEET) ? ItemList[_temp.ItemCode].Other4 : OTHER4;

                var OTHER5 = _EXTRA == -1 ? ItemList[_temp.ItemCode].Other5 : ParseDouble(GetCellValue(row?.GetCell(_EXTRA), DataType.NUMBER));
                _temp.Other5 = (OTHER5 == -1 || sheetType != PriceListSheetType.COST_SHEET) ? ItemList[_temp.ItemCode].Other5 : OTHER5;

                // TOTAL
                var TOTAL = _TOTAL == -1
                    ? ItemList[_temp.ItemCode].Total
                    : ParseDouble(GetCellValue(row?.GetCell(_TOTAL), DataType.NUMBER));

                _temp.Total = (TOTAL == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].Total
                    : TOTAL;

                // ANNUAL INCENTIVE
                var ANNUAL_INCENTIVE = _ANNUAL == -1
                    ? ItemList[_temp.ItemCode].AnnualIncentive
                    : ParseDouble(GetCellValue(row?.GetCell(_ANNUAL), DataType.NUMBER));

                _temp.AnnualIncentive = (ANNUAL_INCENTIVE == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].AnnualIncentive
                    : ANNUAL_INCENTIVE;

                // TOTAL DISCOUNT
                var TOTAL_DISCOUNT = _TOTAL_DISCOUNT == -1
                    ? ItemList[_temp.ItemCode].TotalDiscount
                    : ParseDouble(GetCellValue(row?.GetCell(_TOTAL_DISCOUNT), DataType.NUMBER));

                _temp.TotalDiscount = (TOTAL_DISCOUNT == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].TotalDiscount
                    : TOTAL_DISCOUNT;

                // NET COST
                var NET_COST = _NET_COST == -1
                    ? ItemList[_temp.ItemCode].NetCost
                    : ParseDouble(GetCellValue(row?.GetCell(_NET_COST), DataType.NUMBER));

                _temp.NetCost = (NET_COST == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].NetCost
                    : NET_COST;

                // HEAD OFFICE OVERHEAD
                var OVERHEAD_HEAD_OFFICE = _OVERHEAD_HEAD_OFFICE == -1
                    ? ItemList[_temp.ItemCode].HeadOfficeOverhead
                    : ParseDouble(GetCellValue(row?.GetCell(_OVERHEAD_HEAD_OFFICE), DataType.NUMBER));

                _temp.HeadOfficeOverhead = (OVERHEAD_HEAD_OFFICE == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].HeadOfficeOverhead
                    : OVERHEAD_HEAD_OFFICE;

                // ACTUAL RATE
                var ACTUAL_RATE = _ACTUAL_RATE == -1
                    ? ItemList[_temp.ItemCode].ActualRate
                    : ParseDouble(GetCellValue(row?.GetCell(_ACTUAL_RATE), DataType.NUMBER));

                _temp.ActualRate = (ACTUAL_RATE == -1 || sheetType != PriceListSheetType.COST_SHEET)
                    ? ItemList[_temp.ItemCode].ActualRate
                    : ACTUAL_RATE;

                // SALEMAN RATE
                var SALEMAN_RATE = _SALEMAN_RATE == -1
                    ? ItemList[_temp.ItemCode].SalemanRate
                    : ParseDouble(GetCellValue(row?.GetCell(_SALEMAN_RATE), DataType.NUMBER));

                _temp.SalemanRate = (SALEMAN_RATE == -1 || sheetType != PriceListSheetType.PRICE_SHEET)
                    ? ItemList[_temp.ItemCode].SalemanRate
                    : SALEMAN_RATE;

                // FIX RATE
                var FIX_RATE = _FIX_RATE == -1
                    ? ItemList[_temp.ItemCode].FixRate
                    : ParseDouble(GetCellValue(row?.GetCell(_FIX_RATE), DataType.NUMBER));

                _temp.FixRate = (FIX_RATE == -1 || sheetType != PriceListSheetType.PRICE_SHEET)
                    ? ItemList[_temp.ItemCode].FixRate
                    : FIX_RATE;

                // HALAF RATE
                var HALAF_RATE = _HALAF_RATE == -1
                    ? ItemList[_temp.ItemCode].HalafRate
                    : ParseDouble(GetCellValue(row?.GetCell(_HALAF_RATE), DataType.NUMBER));

                _temp.HalafRate = (HALAF_RATE == -1 || sheetType != PriceListSheetType.PRICE_SHEET)
                    ? ItemList[_temp.ItemCode].HalafRate
                    : HALAF_RATE;

                // LOCK RATE
                var LOCK_RATE = _LOCK_RATE == -1
                    ? ItemList[_temp.ItemCode].LockRate
                    : ParseDouble(GetCellValue(row?.GetCell(_LOCK_RATE), DataType.NUMBER));

                _temp.LockRate = (LOCK_RATE == -1 || sheetType != PriceListSheetType.PRICE_SHEET)
                    ? ItemList[_temp.ItemCode].LockRate
                    : LOCK_RATE;

                // GROUP RATE
                var SG_SM_Rate = _SG_SM_Rate == -1
                    ? ItemList[_temp.ItemCode].GroupRate
                    : ParseDouble(GetCellValue(row?.GetCell(_SG_SM_Rate), DataType.NUMBER));

                _temp.GroupRate = (SG_SM_Rate == -1 || sheetType != PriceListSheetType.PRICE_SHEET)
                    ? ItemList[_temp.ItemCode].GroupRate
                    : SG_SM_Rate;

                // CASH COMMISSION
                var CASH_COMMISSION = _CASH_COMMISSION == -1
                    ? ItemList[_temp.ItemCode].CashCommision ?? 0
                    : ParseDouble(GetCellValue(row?.GetCell(_CASH_COMMISSION), DataType.NUMBER));

                _temp.CashCommission = (CASH_COMMISSION == -1 || sheetType != PriceListSheetType.COMMISSION_SHEET)
                    ? ItemList[_temp.ItemCode].CashCommision ?? 0
                    : CASH_COMMISSION;

                // FIX COMMISSION
                var FIX_COMMISSION = _FIX_COMMISSION == -1
                    ? ItemList[_temp.ItemCode].FixCommision ?? 0
                    : ParseDouble(GetCellValue(row?.GetCell(_FIX_COMMISSION), DataType.NUMBER));

                _temp.FixCommission = (FIX_COMMISSION == -1 || sheetType != PriceListSheetType.COMMISSION_SHEET)
                    ? ItemList[_temp.ItemCode].FixCommision ?? 0
                    : FIX_COMMISSION;

                // Add row data to list of Infos
                itemCost.Add(_temp);

            }
        }
        async Task<List<ItemCostSheetVM>> UpdateCurrentStockInItems(List<ItemCostSheetVM> itemCost)
        {
            var ItemListWithStock = await _itemService.GetItemsDictionaryWithStock(itemCost.Select(x => x.ItemCode).ToList());

            foreach (var item in itemCost)
            {
                if (ItemListWithStock.ContainsKey(item.ItemCode))
                {
                    item.HeadOfficeStock = ItemListWithStock[item.ItemCode].HeadOfficeStock ?? 0;
                    item.BranchStock = ItemListWithStock[item.ItemCode].BranchStock ?? 0;
                }
            }

            return itemCost;

        }



        /// <summary>
        /// Upload Price Sheet Excel With Select Company and Category
        /// </summary>
        /// <param name="file"></param>
        /// <param name="sheetType"></param>
        /// <param name="companyCode"></param>
        /// <param name="categoryCode"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadExcelForCostSheetWithSelectedCompanyAndCategory(IFormFile file, string sheetType, string companyCode, string categoryCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = "Excel File",
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                   HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                if (string.IsNullOrEmpty(companyCode?.Trim()) || string.IsNullOrEmpty(categoryCode?.Trim()))
                    return BadRequest(new { message = "Company Code and Category Code are required." });
                #endregion

                #region Declarations
                List<ItemCostSheetVM> itemCost = new List<ItemCostSheetVM>();
                int totalSheetsCount = 0;
                string errorList = "";
                #endregion

                string fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    Dictionary<string, Repository.Item> allItemList = new();

                    if (sheetType == PriceListSheetType.COMMISSION_SHEET)
                    {
                        allItemList = await _itemService.GetItemsDictionary(companyCode, categoryCode, isRequiredActive: false, Constants.ALLDATA);
                    }
                    else
                    {
                        allItemList = await _itemService.GetItemsDictionary(companyCode, categoryCode, isRequiredActive: false, ItemType.REGULAR);
                    }

                    // Process the uploaded Excel file
                    if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
                    {
                        HSSFWorkbook workbook = new HSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;
                        HeaderCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList, sheetType);
                        EORCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, allItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, allItemList, ref itemCost, sheetType);

                        itemCost = await UpdateCurrentStockInItems(itemCost);

                    }
                    else // This will read 2007 Excel format    
                    {
                        XSSFWorkbook workbook = new XSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;
                        HeaderCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList, sheetType);
                        EORCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, allItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, allItemList, ref itemCost, sheetType);

                        itemCost = await UpdateCurrentStockAndItemChecking(itemCost, companyCode, categoryCode);

                    }
                }
                return Ok(itemCost);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        async Task<List<ItemCostSheetVM>> UpdateCurrentStockAndItemChecking(List<ItemCostSheetVM> itemCost, string companyCode, string categoryCode)
        {
            var ItemListWithStock = await _itemService.GetItemsDictionaryWithStock(itemCost.Select(x => x.ItemCode).ToList());
            var ItemListOfRequiredCompanyAndCategory = await _itemService.GetItemsDictionary(companyCode, categoryCode, isRequiredActive: true, ItemType.REGULAR);

            foreach (var item in itemCost)
            {
                if (ItemListWithStock.ContainsKey(item.ItemCode))
                {
                    item.HeadOfficeStock = ItemListWithStock[item.ItemCode].HeadOfficeStock ?? 0;
                    item.BranchStock = ItemListWithStock[item.ItemCode].BranchStock ?? 0;
                }
            }

            foreach (var item in ItemListOfRequiredCompanyAndCategory.Values)
            {
                if (!itemCost.Exists(x => x.ItemCode == item.ItemCode))
                {
                    ItemCostSheetVM costSheetItem = new();
                    costSheetItem.ItemCode = item.ItemCode;
                    costSheetItem.ItemDescription = item.ItemDescription;
                    costSheetItem.IsSkippedFromExcel = 1;

                    itemCost.Add(costSheetItem);
                }
            }

            return itemCost;
        }

        /// <summary>
        /// Create new Transaction
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertCostSheet(CostSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.PRICING_HUB, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be PRH!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check
                if (header.SheetType == PriceListSheetType.COST_SHEET && header.CostSheetType == CostSheetType.COMMAND)
                {
                    if (header.ApplicableFrom == null)
                        throw new Exception("Invalid From Date!");

                    if (header.ApplicableTo == null)
                        throw new Exception("Invalid To Date!");

                    if (header.ApplicableFrom > header.ApplicableTo)
                        throw new Exception("Invalid Date Range!");

                    if (string.IsNullOrEmpty(header.ApplicableDateField?.Trim()))
                        throw new Exception("Please Select Applicable Date Fields!");
                }

                if (header.SheetType == PriceListSheetType.COST_SHEET && header.CostSheetType == CostSheetType.POLICY)
                {
                    if (header.ApplicableTo != null)
                        throw new Exception("To Date is Restricted in Policy!");

                    //Check is there any Locked Column in Policy
                    //In Policy, no Locked Column is allowed
                    foreach (var item in header.PriceChangeDetails)
                    {
                        if (item.MRPExlusiveOfSalesTax == -2)
                            throw new Exception($"MRPExclusiveOfSalesTax Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SalesTax == -2)
                            throw new Exception($"SalesTax Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.RetailRate == -2)
                            throw new Exception($"RetailRate Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SaleRate == -2)
                            throw new Exception($"SaleRate Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.DiscountOnInvoice == -2)
                            throw new Exception($"DiscountOnInvoice Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.AdvanceIncomeTax == -2)
                            throw new Exception($"AdvanceIncomeTax Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.PurchaseRate == -2)
                            throw new Exception($"PurchaseRate Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.EarlyPaymentDiscount == -2)
                            throw new Exception($"EarlyPaymentDiscount Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SpecialDiscount == -2)
                            throw new Exception($"SpecialDiscount Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SlabDiscount == -2)
                            throw new Exception($"SlabDiscount Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SellInIncentive == -2)
                            throw new Exception($"SellInIncentive Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SellOutIncentive == -2)
                            throw new Exception($"SellOutIncentive Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.Other1 == -2)
                            throw new Exception($"Other1 Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.Other2 == -2)
                            throw new Exception($"Other2 Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.AnnualIncentive == -2)
                            throw new Exception($"AnnualIncentive Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.HeadOfficeOverhead == -2)
                            throw new Exception($"HeadOfficeOverhead Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.ActualRate == -2)
                            throw new Exception($"ActualRate Cannot be -2 in Policy of Item {item.ItemCode}!");
                    }
                }

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.InsertCostSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Existing Header
        /// </summary>
        /// <param name="header">Header Object</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateCostSheet(CostSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.PRICING_HUB, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be PRH!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check
                if (header.SheetType == PriceListSheetType.COST_SHEET && header.CostSheetType == CostSheetType.COMMAND)
                {
                    throw new Exception("Editing Not Allowed in Command!");
                }


                if (header.SheetType == PriceListSheetType.COST_SHEET && header.CostSheetType == CostSheetType.POLICY)
                {
                    if (header.ApplicableTo != null)
                        throw new Exception("To Date is Restricted in Policy!");

                    //Check is there any Locked Column in Policy
                    //In Policy, no Locked Column is allowed
                    foreach (var item in header.PriceChangeDetails)
                    {
                        if (item.MRPExlusiveOfSalesTax == -2)
                            throw new Exception($"MRPExclusiveOfSalesTax Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SalesTax == -2)
                            throw new Exception($"SalesTax Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.RetailRate == -2)
                            throw new Exception($"RetailRate Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SaleRate == -2)
                            throw new Exception($"SaleRate Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.DiscountOnInvoice == -2)
                            throw new Exception($"DiscountOnInvoice Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.AdvanceIncomeTax == -2)
                            throw new Exception($"AdvanceIncomeTax Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.PurchaseRate == -2)
                            throw new Exception($"PurchaseRate Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.EarlyPaymentDiscount == -2)
                            throw new Exception($"EarlyPaymentDiscount Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SpecialDiscount == -2)
                            throw new Exception($"SpecialDiscount Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SlabDiscount == -2)
                            throw new Exception($"SlabDiscount Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SellInIncentive == -2)
                            throw new Exception($"SellInIncentive Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.SellOutIncentive == -2)
                            throw new Exception($"SellOutIncentive Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.Other1 == -2)
                            throw new Exception($"Other1 Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.Other2 == -2)
                            throw new Exception($"Other2 Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.AnnualIncentive == -2)
                            throw new Exception($"AnnualIncentive Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.HeadOfficeOverhead == -2)
                            throw new Exception($"HeadOfficeOverhead Cannot be -2 in Policy of Item {item.ItemCode}!");

                        if (item.ActualRate == -2)
                            throw new Exception($"ActualRate Cannot be -2 in Policy of Item {item.ItemCode}!");
                    }
                }

                #endregion
                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.UpdateCostSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCostSheet([FromQuery] QueryParameters queryParameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryParameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _queryParams = queryParameters.FilterDescription.Split(',');

                if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);

                var _result = await _priceChangeService.GetCostSheet(queryParameters);

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(new
                {
                    totalCount = GlobalVariables.TotalCount,
                }));

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }


        /// <summary>
        /// Upload Local Price Sheet Excel
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadExcelForLocalCostSheet(IFormFile file)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = "Excel File",
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                   HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Declarations
                List<LocalCostSheetDetailVM> itemCost = new List<LocalCostSheetDetailVM>();
                int totalSheetsCount = 0;
                string errorList = "";
                #endregion

                string fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    var LocalItemList = await _itemService.GetLocalItemsDictionary();
                    // Process the uploaded Excel file
                    if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
                    {
                        HSSFWorkbook workbook = new HSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, LocalItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, LocalItemList, ref itemCost);

                        itemCost = await UpdateCurrentStockInItems(itemCost);
                    }
                    else // This will read 2007 Excel format    
                    {
                        XSSFWorkbook workbook = new XSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, LocalItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForLocalCostSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, LocalItemList, ref itemCost);

                        itemCost = await UpdateCurrentStockInItems(itemCost);
                    }
                }
                return Ok(itemCost);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        void HeaderCheckingForLocalCostSheet(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);

            if (headerRow == null)
            {
                throw new Exception($"In Sheet {currentSheetNo} - {sheet.SheetName}, header row is empty!");
            }

            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _Purchase_Rate = -1;
            var _Discount = -1;
            var _Net_Cost = -1;
            var _Overhead_Head_Office = -1;
            var _Actual_Rate = -1;
            var _Saleman_Rate = -1;
            var _Fix_Rate = -1;
            var _Lock_Rate = -1;
            var _Halaf_Rate = -1;
            var _SG_SM_Rate = -1;
            var _MRP_Rate = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                string? cell = headerRow.GetCell(currentColumn)?.ToString();
                if (string.IsNullOrWhiteSpace(cell)) continue;

                string colName = cell.Trim().ToUpper();

                if (colName == "ITEM_CODE") _Item_Code = currentColumn;
                else if (colName == "PURCHASE_RATE") _Purchase_Rate = currentColumn;
                else if (colName == "DISCOUNT") _Discount = currentColumn;
                else if (colName == "NET_COST") _Net_Cost = currentColumn;
                else if (colName == "OVERHEAD_HEAD_OFFICE") _Overhead_Head_Office = currentColumn;
                else if (colName == "ACTUAL_RATE") _Actual_Rate = currentColumn;
                else if (colName == "SALEMAN_RATE") _Saleman_Rate = currentColumn;
                else if (colName == "FIX_RATE") _Fix_Rate = currentColumn;
                else if (colName == "LOCK_RATE") _Lock_Rate = currentColumn;
                else if (colName == "STAR_FIX") _Halaf_Rate = currentColumn;
                else if (colName == "SG_SM_RATE") _SG_SM_Rate = currentColumn;
                else if (colName == "MRP") _MRP_Rate = currentColumn;
            }

            //Excel Validation Checks
            if (_Item_Code == -1 || _Purchase_Rate == -1 || _Discount == -1 || _Net_Cost == -1 ||
                _Overhead_Head_Office == -1 || _Actual_Rate == -1 || _Saleman_Rate == -1 ||
                _Fix_Rate == -1 || _Lock_Rate == -1 || _Halaf_Rate == -1 || _SG_SM_Rate == -1 || _MRP_Rate == -1)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}";

                if (_Item_Code == -1) ErrorList += ", Item_Code Column";
                if (_Purchase_Rate == -1) ErrorList += ", Purchase_Rate Column";
                if (_Discount == -1) ErrorList += ", Discount Column";
                if (_Net_Cost == -1) ErrorList += ", Net_Cost Column";
                if (_Overhead_Head_Office == -1) ErrorList += ", Overhead_Head_Office Column";
                if (_Actual_Rate == -1) ErrorList += ", Actual_Rate Column";
                if (_Saleman_Rate == -1) ErrorList += ", Saleman_Rate Column";
                if (_Fix_Rate == -1) ErrorList += ", Fix_Rate Column";
                if (_Lock_Rate == -1) ErrorList += ", Lock_Rate Column";
                if (_Halaf_Rate == -1) ErrorList += ", STAR_FIX Column";
                if (_SG_SM_Rate == -1) ErrorList += ", SG_SM_Rate Column";
                if (_MRP_Rate == -1) ErrorList += ", MRP Column";

                ErrorList += " Missing!\n";
            }

            return;
        }
        void EORCheckingForLocalCostSheet(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            bool foundEOR = false;
            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                {
                    foundEOR = true;
                    break;
                }
            }
            if (!foundEOR)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, EOR Missing\n";
            }
        }
        void ItemCodeCheckingForLocalCostSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _ITEM_CODE = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                ICell cell = headerRow.GetCell(currentColumn);
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell.StringCellValue?.Trim().ToUpper() == "ITEM_CODE".ToUpper())
                    {
                        _ITEM_CODE = currentColumn;
                        break;
                    }
                }
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                    break;


                string? ItemCode = row?.GetCell(_ITEM_CODE)?.ToString();

                if (!ItemList.ContainsKey(ItemCode + ""))
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, Item Code {ItemCode} Not Found!\n";

            }
        }
        void ProcessSheetForLocalCostSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref List<LocalCostSheetDetailVM> itemCost)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _Purchase_Rate = -1;
            var _Discount = -1;
            var _Net_Cost = -1;
            var _Overhead_Head_Office = -1;
            var _Actual_Rate = -1;
            var _Saleman_Rate = -1;
            var _Fix_Rate = -1;
            var _Lock_Rate = -1;
            var _Halaf_Rate = -1;
            var _SG_SM_Rate = -1;
            var _MRP_Rate = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                var cell = headerRow.GetCell(currentColumn)?.ToString();
                if (string.IsNullOrWhiteSpace(cell)) continue;

                string colName = cell.Trim().ToUpper();

                if (colName == "ITEM_CODE") _Item_Code = currentColumn;
                else if (colName == "PURCHASE_RATE") _Purchase_Rate = currentColumn;
                else if (colName == "DISCOUNT") _Discount = currentColumn;
                else if (colName == "NET_COST") _Net_Cost = currentColumn;
                else if (colName == "OVERHEAD_HEAD_OFFICE") _Overhead_Head_Office = currentColumn;
                else if (colName == "ACTUAL_RATE") _Actual_Rate = currentColumn;
                else if (colName == "SALEMAN_RATE") _Saleman_Rate = currentColumn;
                else if (colName == "FIX_RATE") _Fix_Rate = currentColumn;
                else if (colName == "LOCK_RATE") _Lock_Rate = currentColumn;
                else if (colName == "STAR_FIX") _Halaf_Rate = currentColumn;
                else if (colName == "SG_SM_RATE") _SG_SM_Rate = currentColumn;
                else if (colName == "MRP") _MRP_Rate = currentColumn;
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();
                if (firstRowData?.ToUpper() == "EOR")
                    break;

                // Check if all required fields are empty
                if ((_Item_Code == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Item_Code)?.ToString())) &&
                    (_Purchase_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Purchase_Rate)?.ToString())) &&
                    (_Discount == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Discount)?.ToString())) &&
                    (_Net_Cost == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Net_Cost)?.ToString())) &&
                    (_Overhead_Head_Office == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Overhead_Head_Office)?.ToString())) &&
                    (_Actual_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Actual_Rate)?.ToString())) &&
                    (_Saleman_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Saleman_Rate)?.ToString())) &&
                    (_Fix_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Fix_Rate)?.ToString())) &&
                    (_Lock_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Lock_Rate)?.ToString())) &&
                    (_Halaf_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Halaf_Rate)?.ToString())) &&
                    (_SG_SM_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SG_SM_Rate)?.ToString())) &&
                    (_MRP_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_MRP_Rate)?.ToString())))
                    continue;

                var _temp = new LocalCostSheetDetailVM();

                _temp.ItemCode = row?.GetCell(_Item_Code)?.ToString();
                _temp.Description = ItemList[_temp.ItemCode].ItemDescription;

                var _purchaseRate = double.Parse(GetCellValue(row?.GetCell(_Purchase_Rate), DataType.NUMBER));
                _temp.PurchaseRate = _purchaseRate == -1 ? ItemList[_temp.ItemCode].PurchaseRate : _purchaseRate;

                var _discount = double.Parse(GetCellValue(row?.GetCell(_Discount), DataType.NUMBER));
                _temp.Other5 = _discount == -1 ? ItemList[_temp.ItemCode].Other5 : _discount;

                var _overhead = double.Parse(GetCellValue(row?.GetCell(_Overhead_Head_Office), DataType.NUMBER));
                _temp.HeadOfficeOverhead = _overhead == -1 ? ItemList[_temp.ItemCode].HeadOfficeOverhead : _overhead;

                var _actualRate = double.Parse(GetCellValue(row?.GetCell(_Actual_Rate), DataType.NUMBER));
                _temp.ActualRate = _actualRate == -1 ? ItemList[_temp.ItemCode].ActualRate : _actualRate;

                var _salemanRate = double.Parse(GetCellValue(row?.GetCell(_Saleman_Rate), DataType.NUMBER));
                _temp.SalemanRate = _salemanRate == -1 ? ItemList[_temp.ItemCode].SalemanRate : _salemanRate;

                var _fixRate = double.Parse(GetCellValue(row?.GetCell(_Fix_Rate), DataType.NUMBER));
                _temp.FixRate = _fixRate == -1 ? ItemList[_temp.ItemCode].FixRate : _fixRate;

                var _lockRate = double.Parse(GetCellValue(row?.GetCell(_Lock_Rate), DataType.NUMBER));
                _temp.LockRate = _lockRate == -1 ? ItemList[_temp.ItemCode].LockRate : _lockRate;

                var _halafRate = double.Parse(GetCellValue(row?.GetCell(_Halaf_Rate), DataType.NUMBER));
                _temp.HalafRate = _halafRate == -1 ? ItemList[_temp.ItemCode].HalafRate : _halafRate;

                var _groupRate = double.Parse(GetCellValue(row?.GetCell(_SG_SM_Rate), DataType.NUMBER));
                _temp.GroupRate = _groupRate == -1 ? ItemList[_temp.ItemCode].GroupRate : _groupRate;

                var _mrpRate = double.Parse(GetCellValue(row?.GetCell(_MRP_Rate), DataType.NUMBER));
                _temp.RetailRate = _mrpRate == -1 ? ItemList[_temp.ItemCode].RetailRate : _mrpRate;

                // Add row data to list of Infos
                itemCost.Add(_temp);
            }
        }
        async Task<List<LocalCostSheetDetailVM>> UpdateCurrentStockInItems(List<LocalCostSheetDetailVM> itemCost)
        {
            var ItemListWithStock = await _itemService.GetItemsDictionaryWithStock(itemCost.Select(x => x.ItemCode).ToList());

            foreach (var item in itemCost)
            {
                if (ItemListWithStock.ContainsKey(item.ItemCode))
                {
                    item.HeadOfficeStock = ItemListWithStock[item.ItemCode].HeadOfficeStock ?? 0;
                    item.BranchStock = ItemListWithStock[item.ItemCode].BranchStock ?? 0;
                }
            }

            return itemCost;

        }


        /// <summary>
        /// Create new Transaction
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertLocalCostSheet(LocalCostSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.PRICING_HUB, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be PRH!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check

                if (header.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET && header.CostSheetType == CostSheetType.POLICY)
                {
                    //Check that there is no Negative Rate
                    foreach (var item in header.PriceChangeDetails)
                    {
                        if (item.PurchaseRate < 0)
                            throw new Exception($"PurchaseRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.Other5 < 0)
                            throw new Exception($"Discount Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.HeadOfficeOverhead < 0)
                            throw new Exception($"HeadOfficeOverhead Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.ActualRate < 0)
                            throw new Exception($"ActualRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.SalemanRate < 0)
                            throw new Exception($"SalemanRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.FixRate < 0)
                            throw new Exception($"FixRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.LockRate < 0)
                            throw new Exception($"LockRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.HalafRate < 0)
                            throw new Exception($"HalafRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.RetailRate < 0)
                            throw new Exception($"MRP Cannot be less than zero in Policy of Item {item.ItemCode}!");
                    }
                }

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.InsertLocalCostSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Existing Header
        /// </summary>
        /// <param name="header">Header Object</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateLocalCostSheet(LocalCostSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.PRICING_HUB, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be PRH!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check
                if (header.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET && header.CostSheetType == CostSheetType.COMMAND)
                {
                    throw new Exception("Editing Not Allowed in Command!");
                }


                if (header.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET && header.CostSheetType == CostSheetType.POLICY)
                {
                    //Check that there is no Negative Rate
                    foreach (var item in header.PriceChangeDetails)
                    {
                        if (item.PurchaseRate < 0)
                            throw new Exception($"PurchaseRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.Other5 < 0)
                            throw new Exception($"Discount Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.HeadOfficeOverhead < 0)
                            throw new Exception($"HeadOfficeOverhead Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.ActualRate < 0)
                            throw new Exception($"ActualRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.SalemanRate < 0)
                            throw new Exception($"SalemanRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.FixRate < 0)
                            throw new Exception($"FixRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.LockRate < 0)
                            throw new Exception($"LockRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.HalafRate < 0)
                            throw new Exception($"HalafRate Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.RetailRate < 0)
                            throw new Exception($"MRP Cannot be less than zero in Policy of Item {item.ItemCode}!");
                    }
                }

                #endregion
                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.UpdateLocalCostSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetLocalCostSheet([FromQuery] QueryParameters queryParameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryParameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _queryParams = queryParameters.FilterDescription.Split(',');

                if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);

                var _result = await _priceChangeService.GetLocalCostSheet(queryParameters);

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(new
                {
                    totalCount = GlobalVariables.TotalCount,
                }));

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }


        #region WEB SHEET
        /// <summary>
        /// Upload Web Sheet Excel
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadExcelForWebSheet(IFormFile file)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = "Excel File",
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                   HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Declarations
                List<WebSheetDetailVM> itemCost = new List<WebSheetDetailVM>();
                int totalSheetsCount = 0;
                string errorList = "";
                #endregion

                string fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    var temList = await _itemService.GetItemsDictionary();
                    // Process the uploaded Excel file
                    if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
                    {
                        HSSFWorkbook workbook = new HSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, temList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, temList, ref itemCost);

                        itemCost = await UpdateCurrentStockInItems(itemCost);
                    }
                    else // This will read 2007 Excel format    
                    {
                        XSSFWorkbook workbook = new XSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, temList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForWebSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, temList, ref itemCost);

                        itemCost = await UpdateCurrentStockInItems(itemCost);
                    }
                }
                return Ok(itemCost);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        void HeaderCheckingForWebSheet(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);

            if (headerRow == null)
            {
                throw new Exception($"In Sheet {currentSheetNo} - {sheet.SheetName}, header row is empty!");
            }

            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _Web_Rate = -1;
            var _Web_Discount_Rate = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                string? cell = headerRow.GetCell(currentColumn)?.ToString();
                if (string.IsNullOrWhiteSpace(cell)) continue;

                string colName = cell.Trim().ToUpper();

                if (colName == "ITEM_CODE") _Item_Code = currentColumn;
                else if (colName == "WEB_RATE") _Web_Rate = currentColumn;
                else if (colName == "WEB_DISCOUNT_RATE") _Web_Discount_Rate = currentColumn;
            }

            //Excel Validation Checks
            if (_Item_Code == -1 || _Web_Rate == -1 || _Web_Discount_Rate == -1)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}";

                if (_Item_Code == -1) ErrorList += ", Item_Code Column";
                if (_Web_Rate == -1) ErrorList += ", Purchase_Rate Column";
                if (_Web_Discount_Rate == -1) ErrorList += ", Discount Column";

                ErrorList += " Missing!\n";
            }

            return;
        }
        void EORCheckingForWebSheet(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            bool foundEOR = false;
            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                {
                    foundEOR = true;
                    break;
                }
            }
            if (!foundEOR)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, EOR Missing\n";
            }
        }
        void ItemCodeCheckingForWebSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _ITEM_CODE = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                ICell cell = headerRow.GetCell(currentColumn);
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell.StringCellValue?.Trim().ToUpper() == "ITEM_CODE".ToUpper())
                    {
                        _ITEM_CODE = currentColumn;
                        break;
                    }
                }
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                    break;


                string? ItemCode = row?.GetCell(_ITEM_CODE)?.ToString();

                if (!ItemList.ContainsKey(ItemCode + ""))
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, Item Code {ItemCode} Not Found!\n";

            }
        }
        void ProcessSheetForWebSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref List<WebSheetDetailVM> itemCost)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _Web_Rate = -1;
            var _Web_Discount_Rate = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                var cell = headerRow.GetCell(currentColumn)?.ToString();
                if (string.IsNullOrWhiteSpace(cell)) continue;

                string colName = cell.Trim().ToUpper();

                if (colName == "ITEM_CODE") _Item_Code = currentColumn;
                else if (colName == "WEB_RATE") _Web_Rate = currentColumn;
                else if (colName == "WEB_DISCOUNT_RATE") _Web_Discount_Rate = currentColumn;
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();
                if (firstRowData?.ToUpper() == "EOR")
                    break;

                // Check if all required fields are empty
                if ((_Item_Code == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Item_Code)?.ToString())) &&
                    (_Web_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Web_Rate)?.ToString())) &&
                    (_Web_Discount_Rate == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Web_Discount_Rate)?.ToString())))
                    continue;

                var _temp = new WebSheetDetailVM();

                _temp.ItemCode = row?.GetCell(_Item_Code)?.ToString();
                _temp.Description = ItemList[_temp.ItemCode].ItemDescription;

                var _webRate = double.Parse(GetCellValue(row?.GetCell(_Web_Rate), DataType.NUMBER));
                _temp.WebRate = _webRate == -1 ? ItemList[_temp.ItemCode].WebRate : _webRate;

                var _web_Discount_Rate = double.Parse(GetCellValue(row?.GetCell(_Web_Discount_Rate), DataType.NUMBER));
                _temp.WebDiscountRate = _web_Discount_Rate == -1 ? ItemList[_temp.ItemCode].WebDiscountRate : _web_Discount_Rate;

                //Fetch Current Rates
                _temp.RetailRate = ItemList[_temp.ItemCode].WebDiscountRate;
                _temp.LockRate = ItemList[_temp.ItemCode].LockRate;
                _temp.HalafRate = ItemList[_temp.ItemCode].HalafRate;

                // Add row data to list of Infos
                itemCost.Add(_temp);
            }
        }
        async Task<List<WebSheetDetailVM>> UpdateCurrentStockInItems(List<WebSheetDetailVM> itemCost)
        {
            var ItemListWithStock = await _itemService.GetItemsDictionaryWithStock(itemCost.Select(x => x.ItemCode).ToList());

            foreach (var item in itemCost)
            {
                if (ItemListWithStock.ContainsKey(item.ItemCode))
                {
                    item.HeadOfficeStock = ItemListWithStock[item.ItemCode].HeadOfficeStock ?? 0;
                }
            }

            return itemCost;

        }


        /// <summary>
        /// Create new Transaction
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertWebSheet(WebSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.WEBSITE_SHEET, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be WST!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check

                //Check that there is no Negative Rate
                foreach (var item in header.PriceChangeDetails)
                {
                    if (item.WebRate < 0)
                        throw new Exception($"WebRate Cannot be less than zero of Item {item.ItemCode}!");

                    if (item.WebDiscountRate < 0)
                        throw new Exception($"WebDiscountRate Cannot be less than zero of Item {item.ItemCode}!");
                }

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.InsertWebSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Existing Header
        /// </summary>
        /// <param name="header">Header Object</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateWebSheet(WebSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.WEBSITE_SHEET, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be WST!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check
                //Check that there is no Negative Rate
                foreach (var item in header.PriceChangeDetails)
                {
                    if (item.WebRate < 0)
                        throw new Exception($"PurchaseRate Cannot be less than zero of Item {item.ItemCode}!");

                    if (item.WebDiscountRate < 0)
                        throw new Exception($"Discount Cannot be less than zero of Item {item.ItemCode}!");
                }
                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.UpdateWebSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetWebSheet([FromQuery] QueryParameters queryParameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryParameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _queryParams = queryParameters.FilterDescription.Split(',');

                if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);

                var _result = await _priceChangeService.GetWebSheet(queryParameters);

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(new
                {
                    totalCount = GlobalVariables.TotalCount,
                }));

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        #endregion

        #region Turnover Sheet
        /// <summary>
        /// Upload Turnover Sheet
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadExcelForTurnoverSheet(IFormFile file)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = "Excel File",
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                   HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Declarations
                List<TurnoverSheetDetailVM> itemCost = new List<TurnoverSheetDetailVM>();
                int totalSheetsCount = 0;
                string errorList = "";
                #endregion

                string fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    var ItemList = await _itemService.GetItemsDictionary(Constants.ALLDATA, Constants.ALLDATA, true, Constants.ALLDATA);
                    // Process the uploaded Excel file
                    if (fileExtension == ".xls") // This will read the Excel 97-2000 formats    
                    {
                        HSSFWorkbook workbook = new HSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref itemCost);

                        itemCost = await UpdateCurrentStockInItems(itemCost);
                    }
                    else // This will read 2007 Excel format    
                    {
                        XSSFWorkbook workbook = new XSSFWorkbook(stream);
                        totalSheetsCount = workbook.Count;

                        var activeSheetIndex = workbook.ActiveSheetIndex;

                        HeaderCheckingForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        EORCheckingForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ref errorList);
                        ItemCodeCheckingForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref errorList);

                        if (errorList != "")
                            throw new Exception(errorList);

                        ProcessSheetForTurnoverSheet(workbook.GetSheetAt(activeSheetIndex), activeSheetIndex + 1, ItemList, ref itemCost);

                        itemCost = await UpdateCurrentStockInItems(itemCost);
                    }
                }
                return Ok(itemCost);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        void HeaderCheckingForTurnoverSheet(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);

            if (headerRow == null)
            {
                throw new Exception($"In Sheet {currentSheetNo} - {sheet.SheetName}, header row is empty!");
            }

            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _SM_TURNOVER = -1;
            var _BM_TURNOVER = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                string? cell = headerRow.GetCell(currentColumn)?.ToString();
                if (string.IsNullOrWhiteSpace(cell)) continue;

                string colName = cell.Trim().ToUpper();

                if (colName == "ITEM_CODE") _Item_Code = currentColumn;
                else if (colName == "SM_TURNOVER") _SM_TURNOVER = currentColumn;
                else if (colName == "BM_TURNOVER") _BM_TURNOVER = currentColumn;
            }

            //Excel Validation Checks
            if (_Item_Code == -1 || _SM_TURNOVER == -1 || _BM_TURNOVER == -1)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}";

                if (_Item_Code == -1) ErrorList += ", Item_Code Column";
                if (_SM_TURNOVER == -1) ErrorList += ", SM_TURNOVER Column";
                if (_BM_TURNOVER == -1) ErrorList += ", BM_TURNOVER Column";

                ErrorList += " Missing!\n";
            }

            return;
        }
        void EORCheckingForTurnoverSheet(ISheet sheet, int currentSheetNo, ref string ErrorList)
        {
            bool foundEOR = false;
            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                {
                    foundEOR = true;
                    break;
                }
            }
            if (!foundEOR)
            {
                ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, EOR Missing\n";
            }
        }
        void ItemCodeCheckingForTurnoverSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref string ErrorList)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _ITEM_CODE = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                ICell cell = headerRow.GetCell(currentColumn);
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    if (cell.StringCellValue?.Trim().ToUpper() == "ITEM_CODE".ToUpper())
                    {
                        _ITEM_CODE = currentColumn;
                        break;
                    }
                }
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();

                if (firstRowData?.ToUpper() == "EOR")
                    break;

                string? ItemCode = row?.GetCell(_ITEM_CODE)?.ToString();

                if (!ItemList.ContainsKey(ItemCode + ""))
                    ErrorList += $"In Sheet {currentSheetNo} - {sheet.SheetName}, Item Code {ItemCode} Not Found!\n";

            }
        }
        void ProcessSheetForTurnoverSheet(ISheet sheet, int currentSheetNo, Dictionary<string, Repository.Item> ItemList, ref List<TurnoverSheetDetailVM> itemCost)
        {
            IRow headerRow = sheet.GetRow(2);
            int totalColumns = headerRow.LastCellNum;

            //Get Required Columns Index
            var _Item_Code = -1;
            var _SM_TURNOVER = -1;
            var _BM_TURNOVER = -1;

            for (int currentColumn = 0; currentColumn < totalColumns; currentColumn++)
            {
                var cell = headerRow.GetCell(currentColumn)?.ToString();
                if (string.IsNullOrWhiteSpace(cell)) continue;

                string colName = cell.Trim().ToUpper();

                if (colName == "ITEM_CODE") _Item_Code = currentColumn;
                else if (colName == "SM_TURNOVER") _SM_TURNOVER = currentColumn;
                else if (colName == "BM_TURNOVER") _BM_TURNOVER = currentColumn;
            }

            for (int i = 3; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var firstRowData = row?.GetCell(0)?.ToString();
                if (firstRowData?.ToUpper() == "EOR")
                    break;

                // Check if all required fields are empty
                if ((_Item_Code == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_Item_Code)?.ToString())) &&
                    (_SM_TURNOVER == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_SM_TURNOVER)?.ToString())) &&
                    (_BM_TURNOVER == -1 ? true : string.IsNullOrEmpty(row?.GetCell(_BM_TURNOVER)?.ToString())))
                    continue;

                var _temp = new TurnoverSheetDetailVM();

                _temp.ItemCode = row?.GetCell(_Item_Code)?.ToString();
                _temp.Description = ItemList[_temp.ItemCode].ItemDescription;

                var _SMTurnover = double.Parse(GetCellValue(row?.GetCell(_SM_TURNOVER), DataType.NUMBER));
                _temp.SMTurnoverPercentage = _SMTurnover == -1 ? ItemList[_temp.ItemCode].SMTurnoverPercentage : _SMTurnover;

                var _BMTurnover = double.Parse(GetCellValue(row?.GetCell(_BM_TURNOVER), DataType.NUMBER));
                _temp.BMTurnoverPercentage_Part1 = _BMTurnover == -1 ? ItemList[_temp.ItemCode].BMTurnoverPercentage_Part1 : _BMTurnover;

                // Add row data to list of Infos
                itemCost.Add(_temp);
            }
        }
        async Task<List<TurnoverSheetDetailVM>> UpdateCurrentStockInItems(List<TurnoverSheetDetailVM> itemCost)
        {
            var ItemListWithStock = await _itemService.GetItemsDictionaryWithStock(itemCost.Select(x => x.ItemCode).ToList());

            foreach (var item in itemCost)
            {
                if (ItemListWithStock.ContainsKey(item.ItemCode))
                {
                    item.HeadOfficeStock = ItemListWithStock[item.ItemCode].HeadOfficeStock ?? 0;
                    item.BranchStock = ItemListWithStock[item.ItemCode].BranchStock ?? 0;
                }
            }

            return itemCost;

        }

        /// <summary>
        /// Create new Transaction
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertTurnoverSheet(TurnoverSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.PRICING_HUB, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be PRH!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check

                if (header.SheetType == PriceListSheetType.TURNOVER_SHEET && header.CostSheetType == CostSheetType.POLICY)
                {
                    //Check that there is no Negative Rate
                    foreach (var item in header.PriceChangeDetails)
                    {
                        if (item.SMTurnoverPercentage < 0)
                            throw new Exception($"SM Turnover Percentage Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.BMTurnoverPercentage_Part1 < 0)
                            throw new Exception($"BM Turnover Percentage Part1 Cannot be less than zero in Policy of Item {item.ItemCode}!");
                    }
                }

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.InsertTurnoverSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Existing Header
        /// </summary>
        /// <param name="header">Header Object</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateTurnoverSheet(TurnoverSheetHeaderVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region TYPE CHECK
                if (string.Compare(header.Type, PRICE_LIST_TYPE.PRICING_HUB, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be PRH!" });
                #endregion

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region Business Logic Check
                if (header.SheetType == PriceListSheetType.TURNOVER_SHEET && header.CostSheetType == CostSheetType.COMMAND)
                {
                    throw new Exception("Editing Not Allowed in Command!");
                }


                if (header.SheetType == PriceListSheetType.TURNOVER_SHEET && header.CostSheetType == CostSheetType.POLICY)
                {
                    //Check that there is no Negative Rate
                    foreach (var item in header.PriceChangeDetails)
                    {
                        if (item.SMTurnoverPercentage < 0)
                            throw new Exception($"SM Turnover Percentage Cannot be less than zero in Policy of Item {item.ItemCode}!");

                        if (item.BMTurnoverPercentage_Part1 < 0)
                            throw new Exception($"BM Turnover Percentage Part1 Cannot be less than zero in Policy of Item {item.ItemCode}!");
                    }
                }

                #endregion
                header.UserName = UserSession.UserName;

                var _result = await _priceChangeService.UpdateTurnoverSheet(header);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTurnoverSheet([FromQuery] QueryParameters queryParameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryParameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _queryParams = queryParameters.FilterDescription.Split(',');

                if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);

                var _result = await _priceChangeService.GetTurnoverSheet(queryParameters);

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(new
                {
                    totalCount = GlobalVariables.TotalCount,
                }));

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        #endregion

    }
}
