using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.PdfTemplates;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace ERP.Controllers.Files
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _itemService;
        private readonly ILogger<ItemController> _logger;
        private readonly IConverter _converter;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        public ItemController(IItemService itemService, ILogger<ItemController> logger, IConverter converter, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _itemService = itemService;
            _logger = logger;
            _converter = converter;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        #region CRUD OPERATIONS
        /// <summary>
        /// Get Item List
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllItemDetail([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetAllItemDetail(parameters);

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
                };

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Check If Code Available or Not
        /// </summary>
        /// <param name="Code">Code</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckCodeAvailability([FromQuery] string Code)
        {
            try
            {
                return Ok(new { result = await _itemService.CheckCodeAvailability(Code) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity Object</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(ItemFullVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                var _result = await _itemService.Insert(Entity);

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
        /// Update Entity
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(ItemFullVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(await _itemService.Update(Entity));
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

        /// <summary>
        /// Used to Insert or Update Item
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertOrUpdateItem(ItemDVM item)
        {
            try
            {
                return Ok(await _itemService.InsertOrUpdate(item));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Set Bulk Branch Visibility
        /// </summary>
        /// <param name="queryVM"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SetBulkBranchVisibility(ItemBranchVisibilityQueryVM queryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryVM),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                queryVM.UserName = UserSession.UserName;

                return Ok(await _itemService.SetBulkBranchVisibility(queryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }


        /// <summary>
        /// Get Item List with Stock
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemListWithStock([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetList(parameters);
                var allItemCount = await _itemService.Count(parameters);

                var paginationMetadata = new
                {
                    totalCount = allItemCount,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item List With Stock With Branch Visibility
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemListWithStockWithBranchVisibility([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetListWithStockWithBranchVisibility(parameters);
                var allItemCount = await _itemService.Count(parameters);

                var paginationMetadata = new
                {
                    totalCount = allItemCount,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// This api only Return Product Code and Description
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemList([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetItemList(parameters);
                var allItemCount = await _itemService.Count(parameters);

                var paginationMetadata = new
                {
                    totalCount = allItemCount,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// This api only Return Product Code and Description
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemListWithBranchVisibility([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetItemListWithBranchVisibility(parameters);
                var allItemCount = await _itemService.Count(parameters);

                var paginationMetadata = new
                {
                    totalCount = allItemCount,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Local Item List
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetLocalItemList([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetLocalItemList(parameters);

                var paginationMetadata = new
                {
                    totalCount = result.Count,
                };

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item List For Costing Sheet
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemList_ForCostingSheet([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetItemList_ForCostingSheet(parameters);
                var allItemCount = await _itemService.Count(parameters);

                var paginationMetadata = new
                {
                    totalCount = allItemCount,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Get Item List For Costing Sheet With Stock
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemListWithStock_ForCostingSheet([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetAll_ForCostingSheet(parameters);
                var allItemCount = await _itemService.Count(parameters);

                var paginationMetadata = new
                {
                    totalCount = allItemCount,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item detail by Code
        /// </summary>
        /// <param name="itemCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemByCode(string itemCode)
        {
            try
            {
                return Ok(await _itemService.GetItemByCode(itemCode));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Usage of one item for the Edit Item screen: year-wise transaction counts, last sale and
        /// purchase, stock in transit, whether it is dormant, and its latest rate changes.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetItemInsight(string itemCode)
        {
            try
            {
                return Ok(await _itemService.GetItemInsight(itemCode));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Count for the item list's Dormant chip. Separate from GetItemCounts because it scans the
        /// transactions (a few seconds) and the other counts reload on every chip click.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDormantItemCount()
        {
            try
            {
                return Ok(new { dormant = await _itemService.GetDormantItemCount() });
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item By Code With Branch Visibility
        /// </summary>
        /// <param name="itemCode"></param>
        /// <param name="branchCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemByCodeWithBranchVisibility(string itemCode, string branchCode)
        {
            try
            {
                return Ok(await _itemService.GetItemByCodeWithBranchVisibility(itemCode, branchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item By Code And Type
        /// </summary>
        /// <param name="itemCode"></param>
        /// <param name="itemType"></param>
        /// <param name="itemStatus"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemByCodeAndType(string itemCode, string itemType, int? itemStatus)
        {
            try
            {
                return Ok(await _itemService.GetItemByCodeAndType(itemCode, itemType, itemStatus));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item detail by Code For Cost Sheet
        /// </summary>
        /// <param name="itemCode"></param>
        /// <param name="itemType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemByCodeForCostSheet(string itemCode, string itemType)
        {
            try
            {
                return Ok(await _itemService.GetItemByCodeForCostSheet(itemCode, itemType));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// It will return Stock of GD and Branch
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemStockByLocation([FromQuery] QueryParameters parameters)
        {
            try
            {
                return Ok(await _itemService.GetStockOfBranch_GD(parameters));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// It will return Stock By GoDown Wise
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetStockOfAllGD([FromQuery] ItemFilterVM filter)
        {
            try
            {
                return Ok(await _itemService.GetStockOfGD(filter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get All Items Stock Shops wise
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllItemStockOnShops([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _itemService.GetAllItemStockOnShops(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get All Items Stock on All Go-downs
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllItemStockOnGD([FromQuery] ItemFilterVM salesFilter)
        {
            try
            {
                return Ok(await _itemService.GetAllItemStockOnGD(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /*[HttpGet]
        public async Task<IActionResult> GetItemListPDF([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetList(parameters);
                var globalSetting = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    DPI = 320,
                    Margins = new MarginSettings { Left = 10, Right = 10 },
                    DocumentTitle = "PDF Report"
                };
                var objectSetting = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = ListPdfTemplate.ItemListTemplate(result),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "StyleSheet", "bootstrap.min.css") },
                    HeaderSettings = { FontName = "time new roman", FontSize = 10, Center = "Item List\n" + parameters.FilterDescription, Line = false, Spacing = 5 },
                    FooterSettings = { FontName = "time new roman", FontSize = 9, Center = ERP.Common.Client.COMPANY_NAME, Spacing = 0.4, Left = "[date] - [time]", Right = "Page [page] of [toPage]" }
                };

                var pdf = new HtmlToPdfDocument
                {
                    GlobalSettings = globalSetting,
                    Objects = { objectSetting }
                };

                return File(_converter.Convert(pdf), "application/octet-stream", "Item List.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }*/

        [HttpGet]
        public async Task<IActionResult> GetItemListExcel([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _itemService.GetList(parameters);
                using (var workbook = new XLWorkbook())
                {
                    var _worksheet = workbook.Worksheets.Add("Item List");
                    var _currentRow = 1;
                    _worksheet.Cell(_currentRow, 1).Value = "Code";
                    _worksheet.Cell(_currentRow, 2).Value = "Description";
                    _worksheet.Cell(_currentRow, 3).Value = "Saleman Rate";
                    _worksheet.Cell(_currentRow, 4).Value = "MRP";
                    _worksheet.Cell(_currentRow, 5).Value = "Actual Rate";

                    foreach (var item in result)
                    {
                        _currentRow++;
                        _worksheet.Cell(_currentRow, 1).Value = item.ItemCode;
                        _worksheet.Cell(_currentRow, 2).Value = item.ItemDescription;
                        _worksheet.Cell(_currentRow, 3).Value = item.SalemanRate;
                        _worksheet.Cell(_currentRow, 4).Value = item.RetailRate;
                        _worksheet.Cell(_currentRow, 5).Value = item.ActualRate;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", "Item List.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            try
            {

                List<ItemVM> item = new List<ItemVM>();
                //List<string> requiredColumns = new List<string> { "CODE", "FIX COM", "CASH COM", "SM RATE", "LOCK RATE", "COMPANY FIX", "SG RATE", "MRP", "STS" };
                List<string> requiredColumns = new List<string> { "CODE", "SM RATE", "LOCK RATE", "COMPANY FIX", "HALAF" };
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var document = SpreadsheetDocument.Open(stream, false))
                    {
                        var sheet = document.WorkbookPart.Workbook.Sheets.GetFirstChild<Sheet>();
                        var worksheetPart = (WorksheetPart)document.WorkbookPart.GetPartById(sheet.Id);

                        var rows = worksheetPart.Worksheet.Descendants<Row>().ToList();
                        var headers = new List<string>();

                        // Read the first row (headers)
                        var headerRow = rows.FirstOrDefault();
                        if (headerRow != null)
                        {
                            foreach (var cell in headerRow.Descendants<Cell>())
                            {
                                var header = GetCellValue(cell, document, DataType.TEXT);
                                if (header != null)
                                    headers.Add(header.Trim());
                            }
                        }

                        var excelCheck = requiredColumns.All(x => headers.Contains(x));

                        if (!excelCheck)
                        {
                            return BadRequest(new { message = $"Excel file must contain these columns ({string.Join(", ", requiredColumns)})" });
                        }

                        // Read the rest of the rows
                        for (int i = 1; i < rows.Count; i++)
                        {
                            var row = rows[i];

                            item.Add(new ItemVM
                            {
                                ItemCode = GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[0])), document, DataType.TEXT),
                                SalemanRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[1])), document, DataType.NUMBER)),
                                LockRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[2])), document, DataType.NUMBER)),
                                FixRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[3])), document, DataType.NUMBER)),
                                HalafRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[4])), document, DataType.NUMBER)),
                            });

                            /*item.Add(new ItemVM
                            {
                                ItemCode = GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[0])), document, DataType.TEXT),
                                FixCommision = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[1])), document, DataType.NUMBER)),
                                CashCommision = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[2])), document, DataType.NUMBER)),
                                SalemanRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[3])), document, DataType.NUMBER)),
                                LockRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[4])), document, DataType.NUMBER)),
                                FixRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[5])), document, DataType.NUMBER)),
                                HalafRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[6])), document, DataType.NUMBER)),
                                RetailRate = double.Parse(GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[7])), document, DataType.NUMBER)),
                                IsSGSM = GetCellValue(row?.Descendants<Cell>()?.ElementAtOrDefault(headers.FindIndex(x => x == requiredColumns[8])), document, DataType.TEXT) == "SG" ? true : false,
                            });*/
                        }
                    }
                }
                return Ok(await _itemService.UpdateItems(item));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        private string GetCellValue(Cell? cell, SpreadsheetDocument document, string DataType)
        {
            if (cell == null)
            {
                return DataType == Common.DataType.TEXT ? string.Empty : "0";
            }

            var value = cell.CellValue;

            if (value != null)
            {
                var cellText = value.Text;

                if (cell.DataType != null && cell.DataType == CellValues.SharedString)
                {
                    cellText = document.WorkbookPart.SharedStringTablePart.SharedStringTable
                        .ElementAt(int.Parse(cellText)).InnerText;
                }

                return cellText;
            }

            return "";
        }

        /// <summary>
        /// Get Price Change History of Item by Item Code and Date
        /// </summary>
        /// <param name="priceHistoryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPriceChangeHistory([FromQuery] PriceHistoryVM priceHistoryVM)
        {
            try
            {
                return Ok(await _itemService.GetPriceChangeHistory(priceHistoryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Turnover Change History of Item by Item Code and Date
        /// </summary>
        /// <param name="priceHistoryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTurnoverChangeHistory([FromQuery] PriceHistoryVM priceHistoryVM)
        {
            try
            {
                return Ok(await _itemService.GetTurnoverChangeHistory(priceHistoryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item Command History by Item Code and Date
        /// </summary>
        /// <param name="priceHistoryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemCommandHistory([FromQuery] PriceHistoryVM priceHistoryVM)
        {
            try
            {
                return Ok(await _itemService.GetItemCommandHistory(priceHistoryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Turnover Command History by Item Code and Date
        /// </summary>
        /// <param name="priceHistoryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTurnoverCommandHistory([FromQuery] PriceHistoryVM priceHistoryVM)
        {
            try
            {
                return Ok(await _itemService.GetTurnoverCommandHistory(priceHistoryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Cash Commission Change History
        /// </summary>
        /// <param name="priceHistoryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCashCommissionChangeHistory([FromQuery] PriceHistoryVM priceHistoryVM)
        {
            try
            {
                return Ok(await _itemService.GetCashCommissionChangeHistory(priceHistoryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Fix Commission Change History
        /// </summary>
        /// <param name="priceHistoryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetFixCommissionChangeHistory([FromQuery] PriceHistoryVM priceHistoryVM)
        {
            try
            {
                return Ok(await _itemService.GetFixCommissionChangeHistory(priceHistoryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ItemController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item Counts
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemCounts(string? filter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(filter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                var _result = await _itemService.GetItemCounts(filter);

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
    }
}
