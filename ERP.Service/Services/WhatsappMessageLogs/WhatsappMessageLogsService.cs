using AutoMapper;
using DinkToPdf.Contracts;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Repository;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;
using ERP.Service.Services;
using Newtonsoft.Json;
using System.Text;

namespace ERP.Service
{
    public class WhatsappMessageLogsService : IWhatsappMessageLogsService
    {
        private readonly IWhatsappMessageLogsRepo _whatsappMessageLogsRepo;
        private readonly IHeaderRepo _headerRepo;
        private readonly IExternalSystemRepo _externalSystemRepo;
        private readonly ILogRepo _logRepo;
        private readonly ISMSTemplateRepo _smsTemplateRepo;
        private readonly IWhatsappInboxService _whatsappInboxService;

        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _converter;
        private readonly IMapper _mapper;

        public WhatsappMessageLogsService(IWhatsappMessageLogsRepo whatsappMessageLogsRepo, IMapper mapper, IHeaderRepo headerRepo, IViewRenderService viewRenderService, IConverter converter, IExternalSystemRepo externalSystemRepo, ILogRepo logRepo, ISMSTemplateRepo smsTemplateRepo, IWhatsappInboxService whatsappInboxService)
        {
            _whatsappMessageLogsRepo = whatsappMessageLogsRepo;
            _mapper = mapper;
            _headerRepo = headerRepo;
            _viewRenderService = viewRenderService;
            _converter = converter;
            _externalSystemRepo = externalSystemRepo;
            _logRepo = logRepo;
            _smsTemplateRepo = smsTemplateRepo;
            _whatsappInboxService = whatsappInboxService;
        }
        public async Task<List<WhatsappMessageLog>> GetWhatsappMessagesList(QueryParameters queryParameters, int status)
        {
            return await _whatsappMessageLogsRepo.GetWhatsappMessagesList(queryParameters, status);
        }
        public async Task<WhatsappMessageLog> SendComplaintMessageToCustomer(ComplaintVM complaint, string? userName)
        {
             var message = new WhatsappMessageLog
            {
                Subject = WhatsappMessageType.CUSTOMER_COMPLAINT,
                BranchCode = complaint.BranchCode,
                AccountCode = complaint.TransactionNumber,
                CustomerName = complaint.CustomerName,
                CreationDate = DateTime.UtcNow,
                CreatedBy = userName,
                Status = WhatsappMessageStatus.FAILED,
            };

            var whatsappURL = COMPLAINT_WHATSAPP.API_URL;

            try
            {
                var _status = await _externalSystemRepo.GetKeyValue(COMPLAINT_WHATSAPP.STATUS);

                if (string.Equals(_status?.Trim(), COMPLAINT_WHATSAPP.NO, StringComparison.OrdinalIgnoreCase))
                {
                    message.Response = new WhatsappAPIResponseVM { Message = $"Complaint Whatsapp Messages Are Turned Off ({COMPLAINT_WHATSAPP.STATUS} = N)!" };

                    return message;
                }

                message.MobileNumber = _Converter.FormatPhoneNumbers(complaint.WhatsAppNumber ?? string.Empty);

                if (string.IsNullOrEmpty(message.MobileNumber?.Trim()))
                    message.MobileNumber = _Converter.FormatPhoneNumbers(complaint.MobileNumber ?? string.Empty);

                if (string.IsNullOrEmpty(message.MobileNumber?.Trim()))
                {
                    message.Response = new WhatsappAPIResponseVM { Message = "Invalid Mobile Number!" };
                    await _whatsappMessageLogsRepo.Insert(message);

                    return message;
                }

                var _messageTemplate = await _smsTemplateRepo.GetSMSTemplatesByName(ERP.Common.SMSTemplate.Customer_Complaint);

                var templateBodyParams = new
                {
                    CustomerName = complaint.CustomerName,
                    ComplaintNumber = complaint.TransactionNumber,
                    Date = complaint.TransactionDate?.ToString("dd/MM/yyyy"),
                    ItemDescription = complaint.ItemDescription,
                    ComplaintType = complaint.ComplaintTypeName,
                    BranchName = complaint.BranchName,
                    ItemCode = complaint.ItemCode,
                    SerialNumber = complaint.SerialNumber,
                    InvoiceNo = complaint.InvoiceNo,
                    MobileNumber = complaint.MobileNumber,
                    WhatsAppNumber = complaint.WhatsAppNumber,
                    ComplaintStatus = complaint.ComplaintStatus,
                };

                var _data = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonConvert.SerializeObject(templateBodyParams));

                // WhatsApp sends the wording from the Meta-approved template, so the SMSTemplates row only
                // supplies readable text for the log row. A missing row must not stop the message going out.
                message.Message = string.IsNullOrWhiteSpace(_messageTemplate?.Description)
                    ? $"complaint_launch ({complaint.CustomerName}, {complaint.TransactionNumber}, {complaint.TransactionDate?.ToString("dd/MM/yyyy")})"
                    : _Converter.ProcessTemplate(_messageTemplate.Description, _data);

                // Complaints have their own WhatsApp key so they stop sharing the installment row. While
                // that row is empty the installment key is used, so nothing breaks before it is filled in.
                var _complaintWhatsappAPIKey = await _externalSystemRepo.GetKeyValue(COMPLAINT_WHATSAPP.API_KEY);

                if (string.IsNullOrWhiteSpace(_complaintWhatsappAPIKey))
                    _complaintWhatsappAPIKey = await _externalSystemRepo.GetKeyValue(INSTALLMENT_WHATSAPP.API_KEY);

                if (string.IsNullOrWhiteSpace(_complaintWhatsappAPIKey))
                {
                    message.Response = new WhatsappAPIResponseVM { Message = $"WHATSAPP API KEY CANNOT BE EMPTY! Set {COMPLAINT_WHATSAPP.API_KEY} in GlobalVariables." };
                    await _whatsappMessageLogsRepo.Insert(message);

                    return message;
                }

                message.Status = WhatsappMessageStatus.IN_PROCESS;
                await _whatsappMessageLogsRepo.Insert(message);

                var whatsappPayload = new
                {
                    //phone= "923247330428", // HARDCODED FOR TESTING - REMOVE THIS IN PRODUCTION
                    phone = message.MobileNumber,
                    template = "complaint_launch",
                    language = "en",
                    body_params = new object[]
                    {
                        complaint.CustomerName ?? string.Empty,
                        complaint.TransactionNumber ?? string.Empty,
                        complaint.TransactionDate?.ToString("dd/MM/yyyy") ?? string.Empty
                    }
                };

                using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
                {
                    var content = new StringContent(JsonConvert.SerializeObject(whatsappPayload), Encoding.UTF8, "application/json");

                    // WABA authenticates with the token in the query string, not an Authorization header.
                    // whatsappURL itself stays token-free because it is what gets written to APIFaultLogs.
                    HttpResponseMessage response = await client.PostAsync($"{whatsappURL}?token={_complaintWhatsappAPIKey.Trim()}", content);

                    string responseContent = await response.Content.ReadAsStringAsync();

                    WhatsappAPIResponseVM apiResponse = JsonConvert.DeserializeObject<WhatsappAPIResponseVM>(
                        responseContent,
                        new JsonSerializerSettings { Error = (s, a) => a.ErrorContext.Handled = true })
                        ?? new WhatsappAPIResponseVM();

                    if (string.IsNullOrWhiteSpace(apiResponse.Message))
                        apiResponse.Message = responseContent;

                    if (response.IsSuccessStatusCode && apiResponse.Success)
                    {
                        if (Constants.REQUIRED_DONE_API_LOGS)
                        {
                            await _logRepo.Insert_API_Faults(new APIFaultLog
                            {
                                API_Url = whatsappURL,
                                Data = System.Text.Json.JsonSerializer.Serialize(whatsappPayload),
                                TransactionMode = TransactionMode.CREATE,
                                Username = "",
                                Status = 'D',
                            });

                            await _logRepo.Insert_API_Faults(new APIFaultLog
                            {
                                API_Url = "Object Received",
                                Data = System.Text.Json.JsonSerializer.Serialize(response),
                                TransactionMode = TransactionMode.CREATE,
                                Username = Constants.ERP_SOFTWARE,
                                Status = 'D',
                            });
                        }

                        message.Response = apiResponse;

                        await _whatsappMessageLogsRepo.UpdateWhatsappMessageStatus(message, WhatsappMessageStatus.SENT);
                    }
                    else
                    {
                        await _logRepo.Insert_API_Faults(new APIFaultLog
                        {
                            API_Url = whatsappURL,
                            Data = System.Text.Json.JsonSerializer.Serialize(response),
                            TransactionMode = TransactionMode.CREATE,
                            Username = Constants.ERP_SOFTWARE,
                            Status = 'F',
                            ErrorMessage = "Error While Calling API!"
                        });

                        message.Response = apiResponse;

                        await _whatsappMessageLogsRepo.UpdateWhatsappMessageStatus(message, WhatsappMessageStatus.FAILED);
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                await _logRepo.Insert_API_Faults(new APIFaultLog
                {
                    API_Url = whatsappURL,
                    Data = System.Text.Json.JsonSerializer.Serialize(message),
                    TransactionMode = TransactionMode.CREATE,
                    Username = Constants.ERP_SOFTWARE,
                    Status = 'F',
                    ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message
                });

                message.Status = WhatsappMessageStatus.FAILED;
                message.Response = new WhatsappAPIResponseVM { Message = ex?.Message ?? "Error While Calling API!" };

                // Only a row that actually made it in can be updated; Id stays 0 when it failed earlier.
                if (message.Id > 0)
                    await _whatsappMessageLogsRepo.UpdateWhatsappMessageStatus(message, WhatsappMessageStatus.FAILED);

                return message;
            }
        }
        public async Task<WhatsappMessageLog> SendComplaintMessageToTechnician(ComplaintVM complaint, string? userName)
        {
             var message = new WhatsappMessageLog
            {
                Subject = WhatsappMessageType.TECHNICIAN_ASSIGNMENT,
                BranchCode = complaint.BranchCode,
                AccountCode = complaint.TransactionNumber,
                CustomerName = complaint.CustomerName,
                CreationDate = DateTime.UtcNow,
                CreatedBy = userName,
                Status = WhatsappMessageStatus.FAILED,
            };

            var whatsappURL = COMPLAINT_WHATSAPP.API_URL;

            try
            {
                var _status = await _externalSystemRepo.GetKeyValue(COMPLAINT_WHATSAPP.STATUS);

                if (string.Equals(_status?.Trim(), COMPLAINT_WHATSAPP.NO, StringComparison.OrdinalIgnoreCase))
                {
                    message.Response = new WhatsappAPIResponseVM { Message = $"Complaint Whatsapp Messages Are Turned Off ({COMPLAINT_WHATSAPP.STATUS} = N)!" };

                    return message;
                }

                message.MobileNumber = _Converter.FormatPhoneNumbers(complaint.TechnicianNumber ?? string.Empty);

                if (string.IsNullOrEmpty(message.MobileNumber?.Trim()))
                {
                    message.Response = new WhatsappAPIResponseVM { Message = $"Invalid Technician WhatsApp Number for '{complaint.TechnicianName}'!" };
                    await _whatsappMessageLogsRepo.Insert(message);

                    return message;
                }

                var _messageTemplate = await _smsTemplateRepo.GetSMSTemplatesByName(ERP.Common.SMSTemplate.Technician_Complaint);

                var templateBodyParams = new
                {
                    CustomerName = complaint.CustomerName,
                    ComplaintNumber = complaint.TransactionNumber,
                    Date = complaint.TransactionDate?.ToString("dd/MM/yyyy"),
                    ItemDescription = complaint.ItemDescription,
                    ComplaintType = complaint.ComplaintTypeName,
                    BranchName = complaint.BranchName,
                    ItemCode = complaint.ItemCode,
                    SerialNumber = complaint.SerialNumber,
                    InvoiceNo = complaint.InvoiceNo,
                    MobileNumber = complaint.MobileNumber,
                    WhatsAppNumber = complaint.WhatsAppNumber,
                    ComplaintStatus = complaint.ComplaintStatus,
                };

                var _data = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonConvert.SerializeObject(templateBodyParams));

                message.Message = string.IsNullOrWhiteSpace(_messageTemplate?.Description)
                    ? $"technician_name ({complaint.TechnicianName}, {complaint.TransactionNumber}, {complaint.CustomerName})"
                    : _Converter.ProcessTemplate(_messageTemplate.Description, _data);

                var _complaintWhatsappAPIKey = await _externalSystemRepo.GetKeyValue(COMPLAINT_WHATSAPP.API_KEY);

                if (string.IsNullOrWhiteSpace(_complaintWhatsappAPIKey))
                    _complaintWhatsappAPIKey = await _externalSystemRepo.GetKeyValue(INSTALLMENT_WHATSAPP.API_KEY);

                if (string.IsNullOrWhiteSpace(_complaintWhatsappAPIKey))
                {
                    message.Response = new WhatsappAPIResponseVM { Message = $"WHATSAPP API KEY CANNOT BE EMPTY! Set {COMPLAINT_WHATSAPP.API_KEY} in GlobalVariables." };
                    await _whatsappMessageLogsRepo.Insert(message);

                    return message;
                }

                message.Status = WhatsappMessageStatus.IN_PROCESS;
                await _whatsappMessageLogsRepo.Insert(message);

                var whatsappPayload = new
                {
                    //phone= "923247330428", // HARDCODED FOR TESTING - REMOVE THIS IN PRODUCTION
                    phone = message.MobileNumber,
                    template = "technician_name",
                    language = "en",
                    body_params = new object[]
                    {
                        complaint.TechnicianNumber ?? string.Empty,
                        complaint.TechnicianName ?? string.Empty,
                        complaint.TransactionNumber ?? string.Empty,
                        complaint.ItemDescription ?? string.Empty,
                        complaint.ComplaintTypeName ?? string.Empty,
                        complaint.WhatsAppNumber ?? string.Empty,
                        complaint.CustomerName ?? string.Empty,
                        complaint.TransactionDate?.ToString("dd/MM/yyyy") ?? string.Empty
                    }
                };

                using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
                {
                    var content = new StringContent(JsonConvert.SerializeObject(whatsappPayload), Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync($"{whatsappURL}?token={_complaintWhatsappAPIKey.Trim()}", content);

                    string responseContent = await response.Content.ReadAsStringAsync();

                    WhatsappAPIResponseVM apiResponse = JsonConvert.DeserializeObject<WhatsappAPIResponseVM>(
                        responseContent,
                        new JsonSerializerSettings { Error = (s, a) => a.ErrorContext.Handled = true })
                        ?? new WhatsappAPIResponseVM();

                    if (string.IsNullOrWhiteSpace(apiResponse.Message))
                        apiResponse.Message = responseContent;

                    if (response.IsSuccessStatusCode && apiResponse.Success)
                    {
                        if (Constants.REQUIRED_DONE_API_LOGS)
                        {
                            await _logRepo.Insert_API_Faults(new APIFaultLog
                            {
                                API_Url = whatsappURL,
                                Data = System.Text.Json.JsonSerializer.Serialize(whatsappPayload),
                                TransactionMode = TransactionMode.CREATE,
                                Username = "",
                                Status = 'D',
                            });

                            await _logRepo.Insert_API_Faults(new APIFaultLog
                            {
                                API_Url = "Object Received",
                                Data = System.Text.Json.JsonSerializer.Serialize(response),
                                TransactionMode = TransactionMode.CREATE,
                                Username = Constants.ERP_SOFTWARE,
                                Status = 'D',
                            });
                        }

                        message.Response = apiResponse;

                        await _whatsappMessageLogsRepo.UpdateWhatsappMessageStatus(message, WhatsappMessageStatus.SENT);
                    }
                    else
                    {
                        await _logRepo.Insert_API_Faults(new APIFaultLog
                        {
                            API_Url = whatsappURL,
                            Data = System.Text.Json.JsonSerializer.Serialize(response),
                            TransactionMode = TransactionMode.CREATE,
                            Username = Constants.ERP_SOFTWARE,
                            Status = 'F',
                            ErrorMessage = "Error While Calling API!"
                        });

                        message.Response = apiResponse;

                        await _whatsappMessageLogsRepo.UpdateWhatsappMessageStatus(message, WhatsappMessageStatus.FAILED);
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                await _logRepo.Insert_API_Faults(new APIFaultLog
                {
                    API_Url = whatsappURL,
                    Data = System.Text.Json.JsonSerializer.Serialize(message),
                    TransactionMode = TransactionMode.CREATE,
                    Username = Constants.ERP_SOFTWARE,
                    Status = 'F',
                    ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message
                });

                message.Status = WhatsappMessageStatus.FAILED;
                message.Response = new WhatsappAPIResponseVM { Message = ex?.Message ?? "Error While Calling API!" };

                if (message.Id > 0)
                    await _whatsappMessageLogsRepo.UpdateWhatsappMessageStatus(message, WhatsappMessageStatus.FAILED);

                return message;
            }
        }
        /// <summary>
        /// Uploads the receipt PDF to Meta and sends the approved installment_e_receipt template
        /// through the in-house WhatsApp inbox, so it's logged there with delivery/read status.
        /// </summary>
        private async Task SendReceiptViaMeta(WhatsappMessageLog message, string? branchCode, byte[] pdf, string fileName, List<string> bodyParams)
        {
            using var stream = new MemoryStream(pdf);
            var (mediaId, _, localPath) = await _whatsappInboxService.UploadMedia(stream, fileName, "application/pdf");

            var sent = await _whatsappInboxService.Send(new WhatsappSendVM
            {
                MobileNumber = message.MobileNumber!,
                CustomerName = message.CustomerName,
                BranchCode = branchCode,
                MessageType = WhatsappInboxMessageType.TEMPLATE,
                TemplateName = INSTALLMENT_WHATSAPP.RECEIPT_TEMPLATE,
                TemplateLanguage = "en",
                TemplateHeaderType = "document",
                TemplateHeaderMediaId = mediaId,
                MediaUrl = localPath,
                MediaFileName = fileName,
                TemplateBodyParams = bodyParams,
                // Body left empty: the inbox stores the approved template text with these values filled
                // in - exactly what the customer receives.
            });

            var ok = sent.Status != WhatsappMessageStatusInbox.FAILED;
            message.Response = new WhatsappAPIResponseVM
            {
                Success = ok,
                Message = ok ? (sent.WamId ?? "Sent") : (sent.FailedReason ?? "WhatsApp rejected the message"),
            };
            await _whatsappMessageLogsRepo.UpdateWhatsappMessageStatus(message, ok ? WhatsappMessageStatus.SENT : WhatsappMessageStatus.FAILED);
        }
    }
}
