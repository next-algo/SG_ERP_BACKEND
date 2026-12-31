using AutoMapper;
using BenchmarkDotNet.Engines;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Header;
using ERP.Repository;
using ERP.Repository.Repository;
using ERP.Repository.Repository.CashVoucher;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Reflection.Metadata;

namespace ERP.Service.Services
{
    public class HeaderService : IHeaderService
    {
        private readonly IHeaderRepo _headerRepo;
        private readonly IMasterRepo _masterRepo;
        private readonly IItemRepo _itemRepo;
        private readonly IPriceChangeRepo _priceChangeRepo;
        private readonly ILedgerRepo _ledgerRepo;
        private readonly IBranchRepo _branchRepo;
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IUserRepo _userRepo;
        private readonly ICustomerMobileRepo _customerMobileRepo;
        private readonly IExternalSystemRepo _externalSystemRepo;
        private readonly IBookedIncentiveHistoryRepo _bookedIncentiveHistoryRepo;
        private readonly IMapper _mapper;

        public HeaderService(IHeaderRepo headerRepo, IMapper mapper, ICustomerMobileRepo customerMobileRepo, IEmployeeRepo employeeRepo, ILedgerRepo ledgerRepo, IBranchRepo branchRepo, IItemRepo itemRepo, IPriceChangeRepo priceChangeRepo, IUserRepo userRepo, IMasterRepo masterRepo, IExternalSystemRepo externalSystemRepo, IBookedIncentiveHistoryRepo bookedIncentiveHistoryRepo)
        {
            _bookedIncentiveHistoryRepo = bookedIncentiveHistoryRepo;
            _headerRepo = headerRepo;
            _mapper = mapper;
            _customerMobileRepo = customerMobileRepo;
            _employeeRepo = employeeRepo;
            _ledgerRepo = ledgerRepo;
            _branchRepo = branchRepo;
            _itemRepo = itemRepo;
            _priceChangeRepo = priceChangeRepo;
            _userRepo = userRepo;
            _masterRepo = masterRepo;
            _externalSystemRepo = externalSystemRepo;
        }

        public async Task<double> GetAccountBalance(string BranchCode, string AccountCode, string FinancialYear)
        {
            return await _ledgerRepo.GetAccountBalance(BranchCode, AccountCode, FinancialYear);
        }

        public async Task<int> InsertOrUpdate(HeaderDVM Entity)
        {
            var _entity = _mapper.Map<Header>(Entity);

            if (Entity.HeaderStatus == "A")
                _entity.Status = (int)Common.Status.Active;
            else
                _entity.Status = (int)Common.Status.NotActive;

            _entity.BranchCode = _entity.BranchCode.PadLeft(_entity.BranchCode.Length + 1, '0');

            #region Transaction Logics
            if (Entity.Type.ToUpper() == TransactionType.JVR)
            {
                _entity.Total = Entity.Ledgers.Sum(x => x.DebitAmount);
            }

            if (Entity.Type.ToUpper() == TransactionType.INV)
            {
                await _customerMobileRepo.InsertOrUpdate(new CustomerMobileDirectory
                {
                    MobileNumber = _entity.MobileNumber,
                    CustomerName = _entity.CustomerName,
                    Address = _entity.Address,
                    CNIC = _entity.CNIC,
                    NTN = _entity.NTN,
                    BranchCode = _entity.BranchCode,
                    EmployeeCode = _entity.EmployeeCode,
                    Date = DateOnly.FromDateTime(Entity.Date),
                });
            }
            #endregion

            if (!string.IsNullOrWhiteSpace(Entity.Time?.Trim()))
            {
                var time = TimeSpan.Parse(Entity.Time);
                _entity.TransactionDate = Entity.Date.Add(time);
                _entity.TransactionDate = _entity.TransactionDate.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours);
            }

            return await _headerRepo.InsertOrUpdate(_entity);
        }

        public async Task<bool?> UpdateSerialNumberInTransactions(List<Transaction> Transactions, string TransactionNumber, string BranchCode, string TransactionYear, string Type, string UserName)
        {
            var existingEntity = await _headerRepo.GetRequiredTransaction(TransactionNumber, BranchCode, TransactionYear, Type);

            if (existingEntity != null)
            {
                // ===============================
                // Build lookup from incoming entity
                // ===============================
                var incomingLookup = Transactions
                    .Where(x => x.SerialNumbers != null)
                    .GroupBy(x => new { x.ItemCode, x.StoreCode })
                    .ToDictionary(
                        g => g.Key,
                        g => new Queue<Transaction>(g)
                    );

                // ===============================
                // Update Transactions
                // ===============================
                foreach (var existingTransaction in existingEntity.Transactions)
                {
                    var key = new
                    {
                        existingTransaction.ItemCode,
                        existingTransaction.StoreCode
                    };

                    if (incomingLookup.TryGetValue(key, out var queue) && queue.Count > 0)
                    {
                        var matchedIncoming = queue.Dequeue();
                        existingTransaction.SerialNumbers = matchedIncoming.SerialNumbers;
                    }
                }

                // ===============================
                // Update Details
                // ===============================
                foreach (var detail in existingEntity.Details)
                {
                    var key = new
                    {
                        detail.ItemCode,
                        detail.StoreCode
                    };

                    if (incomingLookup.TryGetValue(key, out var queue) && queue.Count > 0)
                    {
                        var matchedIncoming = queue.Dequeue();
                        detail.SerialNumbers = matchedIncoming.SerialNumbers;
                    }
                }

                // ===============================
                // Audit Info
                // ===============================
                existingEntity.ModifiedBy =
                    Constants.ERP_SOFTWARE + " - " + UserName;

                await _headerRepo.Update(existingEntity);

                //if (existingEntity.Transactions.Count > 0)
                //{
                //    foreach (var item in existingEntity.Transactions)
                //    {
                //        var requiredItem = Transactions.Where(x => x.ItemCode == item.ItemCode && x.StoreCode == item.StoreCode).FirstOrDefault();

                //        if (requiredItem != null && requiredItem.SerialNumbers != null)
                //        {
                //            item.SerialNumbers = requiredItem.SerialNumbers;
                //        }
                //    }
                //}

                //if (existingEntity.Details.Count > 0)
                //{
                //    foreach (var item in existingEntity.Details)
                //    {
                //        var requiredItem = Transactions.Where(x => x.ItemCode == item.ItemCode && x.StoreCode == item.StoreCode).FirstOrDefault();

                //        if (requiredItem != null && requiredItem.SerialNumbers != null)
                //        {
                //            item.SerialNumbers = requiredItem.SerialNumbers;
                //        }
                //    }
                //}

                //existingEntity.ModifiedBy = Constants.ERP_SOFTWARE + " - " + UserName;

                //await _headerRepo.Update(existingEntity);
            }
            else
            {
                throw new Exception("Transaction Not Found!");
            }

            return true;
        }
        public async Task<HeaderVM?> HOPaymentInsert(HOPaymentVM Entity, UserSessionVM UserSession)
        {
            Header header = new();

            header.BranchCode = Entity.BranchCode;
            header.Type = TransactionType.CPV;
            header.TransactionDate = Entity.TransactionDate;

            header.ReferenceCode = Entity.Branch_CreditCode;
            header.Remarks = Entity.Remarks;
            header.Total = Entity.Total;

            header.ReferenceTransactionId = Entity.ReferenceTransactionId;

            header.TrnId = Entity.TrnId;
            header.AccountTitle = Entity.AccountTitle;
            header.FromBankName = Entity.FromBankName;

            header.CNIC = Entity.CNIC;
            header.ChequeNumber = Entity.ChequeNumber;

            header.HOCode = Entity.HeadOffice_DebitCode;

            header.CreatedBy = UserSession.UserName;

            header.Status = (int)Status.Active;

            //Debit Side Entry
            header.Ledgers.Add(new Ledger
            {
                AccountCode = Entity.Branch_DebitCode,
                ReferenceCode = Entity.Branch_CreditCode,
                Description = Entity.Remarks,
                DebitAmount = Entity.Total,
                TransactionStatus = "N",
                CreditAmount = 0,
            });

            //Credit Side Entry
            header.Ledgers.Add(new Ledger
            {
                AccountCode = Entity.Branch_CreditCode,
                ReferenceCode = null,
                Description = Entity.Remarks,
                DebitAmount = 0,
                CreditAmount = Entity.Total,
            });

            var _result = await _headerRepo.Insert(header);

            return _mapper.Map<HeaderVM>(_result);
        }

        public async Task<dynamic> GetPaymentReceiveStatus(DateTime From, DateTime To, string PaymentNature, string Type, string Search, string BranchCode)
        {
            return await _headerRepo.GetPaymentReceiveStatus(From, To, PaymentNature, Type, Search, BranchCode);
        }

        public async Task<List<HeaderVM>> Get(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeaderVM>>(await _headerRepo.Get(queryParameters));
        }
        public async Task<HeaderVM> Insert(HeaderVM Entity)
        {
            return _mapper.Map<HeaderVM>(await _headerRepo.Insert(_mapper.Map<Header>(Entity)));
        }
        public async Task<HeaderVM> Update(HeaderVM Entity)
        {
            return _mapper.Map<HeaderVM>(await _headerRepo.Update(_mapper.Map<Header>(Entity)));
        }

        #region VOUCHER METHODS
        public async Task<List<VoucherHeaderVM>> GetVoucher(QueryParameters queryParameters)
        {
            return _mapper.Map<List<VoucherHeaderVM>>(await _headerRepo.GetVouchers(queryParameters));
        }

        public async Task<VoucherHeaderVM?> InsertVoucher(VoucherHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            if ((Entity.FromTransactionNumber != null && Entity.BranchCode1 != null) && !await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(Entity.FromTransactionNumber, Entity.BranchCode1, _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate)))
                throw new Exception($"Payment Already Received Against PAYMENT # {Entity.FromTransactionNumber}!");

            return _mapper.Map<VoucherHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<VoucherHeaderVM?> UpdateVoucher(VoucherHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            #region TO_RESTRICT_THE_USER_TO_UPDATE_ALREADY_RECEIVED_HO_CPV
            //This case will run when any user that edit the CPV which is generated through HO Payment and also received in HeadOffice
            if ((Entity.Type == TransactionType.CPV && Entity.TransactionNumber != null && Entity.BranchCode != null) && !await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(Entity.TransactionNumber, Entity.BranchCode, _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate)))
                throw new Exception($"You cannot edit this transaction because payment already received against PAYMENT # {Entity.TransactionNumber} in Head Office!");
            #endregion

            #region TO_RESTRICT_THE_USER_TO_CHANGE_AN_ALREADY_RECEIVED_LINE_OF_INCENTIVE_JV
            //The receiving JVs point at the lines of this booking JV by their row id, so a received line has to stay
            //exactly as it is. A line that is not sent back (removed, or its account code re-selected - which gives it
            //a new row) would leave the received amount hanging against a deleted row. Lines without any receipt are free.
            if (Entity.Type == TransactionType.JVR)
            {
                var _receivedLines = await _headerRepo.GetReceivedIncentiveLinesOfJV(Entity.Id);

                List<string> _changedLines = new();
                List<string> _removedLines = new();

                foreach (var line in _receivedLines)
                {
                    var _lineInfo = $"  - {line.Description}  ({line.AccountCode})  -  Received {line.ReceivedAmount:N0} in JV # {string.Join(", ", line.ReceivingJVNumbers)}";

                    var _sentLine = Entity.Ledgers.FirstOrDefault(x => x.Id == line.LedgerId);

                    if (_sentLine == null)
                        _removedLines.Add(_lineInfo);
                    else if ((_sentLine.AccountCode ?? "").Trim() != line.AccountCode.Trim() ||
                             _sentLine.DebitAmount != line.DebitAmount ||
                             _sentLine.CreditAmount != line.CreditAmount ||
                             (_sentLine.IncentiveCategory ?? "").Trim() != (line.IncentiveCategory ?? "").Trim() ||
                             (_sentLine.IncentiveType ?? "").Trim() != (line.IncentiveType ?? "").Trim())
                        _changedLines.Add(_lineInfo);
                }

                if (_changedLines.Count != 0 || _removedLines.Count != 0)
                {
                    var _message = "";

                    if (_changedLines.Count != 0)
                        _message += "You cannot change these lines because incentive has already been received against them:"
                                    + Environment.NewLine + Environment.NewLine
                                    + string.Join(Environment.NewLine, _changedLines)
                                    + Environment.NewLine + Environment.NewLine;

                    if (_removedLines.Count != 0)
                        _message += "You cannot remove or re-select these lines because incentive has already been received against them:"
                                    + Environment.NewLine + Environment.NewLine
                                    + string.Join(Environment.NewLine, _removedLines)
                                    + Environment.NewLine + Environment.NewLine
                                    + "Close this screen and open the JV again to restore these lines."
                                    + Environment.NewLine + Environment.NewLine;

                    throw new Exception(_message + "Lines without any receipt can still be edited.");
                }
            }
            #endregion

            var _result = _mapper.Map<VoucherHeaderVM>(await _headerRepo.Update(_Entity));

            #region KEEP_THE_INCENTIVE_SNAPSHOT_IN_LINE_WITH_A_HAND_EDITED_BOOKING_JV
            //Incentive booking JVs are edited from their own module. The incentive reports read the snapshot,
            //so the snapshot has to follow the edit - otherwise a zeroed JV keeps showing up as booked & pending.
            //Any JV that is not an incentive booking JV is ignored inside the repo.
            if (Entity.Type == TransactionType.JVR && _result != null)
                await _bookedIncentiveHistoryRepo.ResyncSnapshotWithJV(_result.Id, Entity.UserName ?? "");
            #endregion

            return _result;
        }

        public async Task<List<VoucherHeaderVM>> InsertAutomatedJVForEmployeeAllCommission(CommissionAutoJVVM header)
        {
            List<VoucherHeaderVM> vouchers = new();

            Dictionary<string, string> accountHeads = new();

            #region Turnover Commission
            VoucherHeaderVM turnOverCommissionJVR = new();
            turnOverCommissionJVR.Type = TransactionType.JVR;
            turnOverCommissionJVR.Status = (int)Status.Active;
            turnOverCommissionJVR.BranchCode = header.EmployeeCommissionAutoJVVMs.FirstOrDefault().BranchCode;
            turnOverCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            turnOverCommissionJVR.Total = header.EmployeeCommissionAutoJVVMs.Sum(x => x.TurnOverCommissionAmt) ?? 0;
            turnOverCommissionJVR.Remarks = $"TURNOVER COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (turnOverCommissionJVR.Total != 0)
            {
                var _positive_TurnOverCommissionAmt = header.EmployeeCommissionAutoJVVMs.Where(x => x.TurnOverCommissionAmt > 0).Sum(x => x.TurnOverCommissionAmt);
                var _negative_TurnOverCommissionAmt = header.EmployeeCommissionAutoJVVMs.Where(x => x.TurnOverCommissionAmt <= 0).Sum(x => x.TurnOverCommissionAmt);

                if (_positive_TurnOverCommissionAmt > 0)
                {
                    turnOverCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = "22-01-001",
                        DebitAmount = _positive_TurnOverCommissionAmt ?? 0,
                        CreditAmount = 0,
                        Description = turnOverCommissionJVR.Remarks,
                    });
                }

                if (_negative_TurnOverCommissionAmt < 0)
                {
                    turnOverCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = "22-01-001",
                        DebitAmount = 0,
                        CreditAmount = (-1) * _negative_TurnOverCommissionAmt ?? 0,
                        Description = turnOverCommissionJVR.Remarks,
                    });
                }

                if (!accountHeads.ContainsKey("22-01-001"))
                    accountHeads.Add("22-01-001", "22-01-001");

                foreach (var employee in header.EmployeeCommissionAutoJVVMs)
                {
                    turnOverCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = $"22-07-{employee.EmpCode}",
                        DebitAmount = ((employee.TurnOverCommissionAmt < 0) ? ((-1) * employee.TurnOverCommissionAmt) : 0) ?? 0,
                        CreditAmount = ((employee.TurnOverCommissionAmt > 0) ? employee.TurnOverCommissionAmt : 0) ?? 0,
                        Description = turnOverCommissionJVR.Remarks,
                    });

                    if (!accountHeads.ContainsKey($"22-07-{employee.EmpCode}"))
                        accountHeads.Add($"22-07-{employee.EmpCode}", $"22-07-{employee.EmpCode}");
                }
                vouchers.Add(turnOverCommissionJVR);
            }

            #endregion

            #region Fix Commission
            VoucherHeaderVM fixCommissionJVR = new();
            fixCommissionJVR.Type = TransactionType.JVR;
            fixCommissionJVR.Status = (int)Status.Active;
            fixCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            fixCommissionJVR.BranchCode = header.EmployeeCommissionAutoJVVMs.FirstOrDefault().BranchCode;
            fixCommissionJVR.Total = header.EmployeeCommissionAutoJVVMs.Sum(x => x.FixCommissionAmt) ?? 0;
            fixCommissionJVR.Remarks = $"FIX COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (fixCommissionJVR.Total != 0)
            {
                var _positive_FixCommissionAmt = header.EmployeeCommissionAutoJVVMs.Where(x => x.FixCommissionAmt > 0).Sum(x => x.FixCommissionAmt);
                var _negative_FixCommissionAmt = header.EmployeeCommissionAutoJVVMs.Where(x => x.FixCommissionAmt < 0).Sum(x => x.FixCommissionAmt);

                if (_positive_FixCommissionAmt > 0)
                {
                    fixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = "22-01-001",
                        DebitAmount = _positive_FixCommissionAmt ?? 0,
                        CreditAmount = 0,
                        Description = fixCommissionJVR.Remarks,
                    });
                }

                if (_negative_FixCommissionAmt < 0)
                {
                    fixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = "22-01-001",
                        DebitAmount = 0,
                        CreditAmount = (-1) * _negative_FixCommissionAmt ?? 0,
                        Description = fixCommissionJVR.Remarks,
                    });
                }

                if (!accountHeads.ContainsKey("22-01-001"))
                    accountHeads.Add("22-01-001", "22-01-001");

                foreach (var employee in header.EmployeeCommissionAutoJVVMs)
                {
                    fixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = $"22-07-{employee.EmpCode}",
                        DebitAmount = ((employee.FixCommissionAmt < 0) ? (-1) * employee.FixCommissionAmt : 0) ?? 0,
                        CreditAmount = ((employee.FixCommissionAmt > 0) ? employee.FixCommissionAmt : 0) ?? 0,
                        Description = fixCommissionJVR.Remarks,
                    });

                    if (!accountHeads.ContainsKey($"22-07-{employee.EmpCode}"))
                        accountHeads.Add($"22-07-{employee.EmpCode}", $"22-07-{employee.EmpCode}");
                }
                vouchers.Add(fixCommissionJVR);
            }

            #endregion

            #region Greater Than Fix Commission
            VoucherHeaderVM greaterThanfixCommissionJVR = new();
            greaterThanfixCommissionJVR.Type = TransactionType.JVR;
            greaterThanfixCommissionJVR.Status = (int)Status.Active;
            greaterThanfixCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            greaterThanfixCommissionJVR.BranchCode = header.EmployeeCommissionAutoJVVMs.FirstOrDefault().BranchCode;
            greaterThanfixCommissionJVR.Total = header.EmployeeCommissionAutoJVVMs.Sum(x => x.GreaterThanFixCommissionAmt) ?? 0;
            greaterThanfixCommissionJVR.Remarks = $"GREATER THAN FIX COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (greaterThanfixCommissionJVR.Total != 0)
            {
                var _positive_GreaterThanFixCommissionAmt = header.EmployeeCommissionAutoJVVMs.Where(x => x.GreaterThanFixCommissionAmt > 0).Sum(x => x.GreaterThanFixCommissionAmt);
                var _negative_GreaterThanFixCommissionAmt = header.EmployeeCommissionAutoJVVMs.Where(x => x.GreaterThanFixCommissionAmt < 0).Sum(x => x.GreaterThanFixCommissionAmt);

                //For Positive Value
                if (_positive_GreaterThanFixCommissionAmt > 0)
                {
                    greaterThanfixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = "71-03-001",
                        DebitAmount = _positive_GreaterThanFixCommissionAmt ?? 0,
                        CreditAmount = 0,
                        Description = greaterThanfixCommissionJVR.Remarks,
                    });
                }

                //For Negative Value
                if (_negative_GreaterThanFixCommissionAmt < 0)
                {
                    greaterThanfixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = "71-03-001",
                        DebitAmount = 0,
                        CreditAmount = ((-1) * _negative_GreaterThanFixCommissionAmt) ?? 0,
                        Description = greaterThanfixCommissionJVR.Remarks,
                    });
                }

                if (!accountHeads.ContainsKey("71-03-001"))
                    accountHeads.Add("71-03-001", "71-03-001");

                foreach (var employee in header.EmployeeCommissionAutoJVVMs)
                {
                    greaterThanfixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                    {
                        AccountCode = $"22-07-{employee.EmpCode}",
                        DebitAmount = ((employee.GreaterThanFixCommissionAmt < 0) ? ((-1) * employee.GreaterThanFixCommissionAmt) : 0) ?? 0,
                        CreditAmount = ((employee.GreaterThanFixCommissionAmt > 0) ? employee.GreaterThanFixCommissionAmt : 0) ?? 0,
                        Description = greaterThanfixCommissionJVR.Remarks,
                    });

                    if (!accountHeads.ContainsKey($"22-07-{employee.EmpCode}"))
                        accountHeads.Add($"22-07-{employee.EmpCode}", $"22-07-{employee.EmpCode}");
                }
                vouchers.Add(greaterThanfixCommissionJVR);
            }
            #endregion

            #region Sales Commission
            VoucherHeaderVM salesCommissionJVR = new();
            salesCommissionJVR.Type = TransactionType.JVR;
            salesCommissionJVR.Status = (int)Status.Active;
            salesCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            salesCommissionJVR.BranchCode = header.EmployeeCommissionAutoJVVMs.FirstOrDefault().BranchCode;
            salesCommissionJVR.Total = header.EmployeeCommissionAutoJVVMs.Sum(x => x.CashCommissionAmt + x.CreditCommissionAmt + x.InstallmentCommissionAmt) ?? 0;
            salesCommissionJVR.Remarks = $"SALES COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (salesCommissionJVR.Total != 0)
            {
                //Cash + Credit Commission
                foreach (var employee in header.EmployeeCommissionAutoJVVMs)
                {
                    if (employee.CashCommissionAmt + employee.CreditCommissionAmt != 0)
                    {
                        salesCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"71-03-{employee.EmpCode}",
                            DebitAmount = (((employee.CashCommissionAmt + employee.CreditCommissionAmt) > 0) ? (employee.CashCommissionAmt + employee.CreditCommissionAmt) : 0) ?? 0,
                            CreditAmount = (((employee.CashCommissionAmt + employee.CreditCommissionAmt) < 0) ? ((-1) * (employee.CashCommissionAmt + employee.CreditCommissionAmt)) : 0) ?? 0,
                            Description = "CS+CR " + salesCommissionJVR.Remarks,
                        });

                        if (!accountHeads.ContainsKey($"71-03-{employee.EmpCode}"))
                            accountHeads.Add($"71-03-{employee.EmpCode}", $"71-03-{employee.EmpCode}");

                        salesCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"22-07-{employee.EmpCode}",
                            DebitAmount = (((employee.CashCommissionAmt + employee.CreditCommissionAmt) < 0) ? ((-1) * (employee.CashCommissionAmt + employee.CreditCommissionAmt)) : 0) ?? 0,
                            CreditAmount = (((employee.CashCommissionAmt + employee.CreditCommissionAmt) > 0) ? (employee.CashCommissionAmt + employee.CreditCommissionAmt) : 0) ?? 0,
                            Description = "CS+CR " + salesCommissionJVR.Remarks,
                        });

                        if (!accountHeads.ContainsKey($"22-07-{employee.EmpCode}"))
                            accountHeads.Add($"22-07-{employee.EmpCode}", $"22-07-{employee.EmpCode}");
                    }
                }

                //Installment Commission
                foreach (var employee in header.EmployeeCommissionAutoJVVMs)
                {
                    if (employee.InstallmentCommissionAmt != 0)
                    {
                        salesCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"71-11-{employee.EmpCode}",
                            DebitAmount = ((employee.InstallmentCommissionAmt > 0) ? employee.InstallmentCommissionAmt : 0) ?? 0,
                            CreditAmount = ((employee.InstallmentCommissionAmt < 0) ? ((-1) * employee.InstallmentCommissionAmt) : 0) ?? 0,
                            Description = "INS " + salesCommissionJVR.Remarks,
                        });

                        if (!accountHeads.ContainsKey($"71-11-{employee.EmpCode}"))
                            accountHeads.Add($"71-11-{employee.EmpCode}", $"71-11-{employee.EmpCode}");

                        salesCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"22-07-{employee.EmpCode}",
                            DebitAmount = ((employee.InstallmentCommissionAmt < 0) ? ((-1) * employee.InstallmentCommissionAmt) : 0) ?? 0,
                            CreditAmount = ((employee.InstallmentCommissionAmt > 0) ? employee.InstallmentCommissionAmt : 0) ?? 0,
                            Description = "INS " + salesCommissionJVR.Remarks,
                        });

                        if (!accountHeads.ContainsKey($"22-07-{employee.EmpCode}"))
                            accountHeads.Add($"22-07-{employee.EmpCode}", $"22-07-{employee.EmpCode}");
                    }
                }
                vouchers.Add(salesCommissionJVR);
            }

            #endregion

            await _masterRepo.CheckChartOfAccountExist(accountHeads.Keys, header.EmployeeCommissionAutoJVVMs.FirstOrDefault().BranchCode);

            List<VoucherHeaderVM> voucherHeaders = new();

            foreach (var Entity in vouchers)
            {
                var _Entity = _mapper.Map<Header>(Entity);

                _Entity.CreatedBy = header.UserName;

                voucherHeaders.Add(_mapper.Map<VoucherHeaderVM>(await _headerRepo.Insert(_Entity)));
            }

            return voucherHeaders;
        }

        public async Task<List<VoucherHeaderVM>> InsertAutomatedJVForEmployeeAllCommission_BranchWise(CommissionAutoJVVM header)
        {
            List<VoucherHeaderVM> vouchers = new();

            #region BM Turnover Commission
            VoucherHeaderVM bMTurnOverCommissionJVR = new();
            bMTurnOverCommissionJVR.Type = TransactionType.JVR;
            bMTurnOverCommissionJVR.Status = (int)Status.Active;
            bMTurnOverCommissionJVR.BranchCode = Constants.HEADOFFICE;
            bMTurnOverCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            bMTurnOverCommissionJVR.Total = header.EmployeeCommissionAutoJVBranchWiseVMs.Sum(x => x.BMTurnOverCommissionAmt);
            bMTurnOverCommissionJVR.Remarks = $"BM TURNOVER COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (bMTurnOverCommissionJVR.Total != 0)
            {
                foreach (var branch in header.EmployeeCommissionAutoJVBranchWiseVMs)
                {
                    var lastCode = branch.BranchAccountCode.Split("-");

                    if (lastCode.Length < 3)
                        throw new Exception("Invalid A/C Code of Branch In Head Office!");

                    var lastPart = lastCode[2]; // e.g. "523"

                    var lastTwoDigits = lastPart.Substring(lastPart.Length - 2);

                    if (branch.BMTurnOverCommissionAmt != 0)
                    {
                        bMTurnOverCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"71-29-8{lastTwoDigits}",
                            DebitAmount = (branch.BMTurnOverCommissionAmt > 0) ? branch.BMTurnOverCommissionAmt : 0,
                            CreditAmount = (branch.BMTurnOverCommissionAmt < 0) ? ((-1) * branch.BMTurnOverCommissionAmt) : 0,
                            Description = bMTurnOverCommissionJVR.Remarks,
                        });

                        bMTurnOverCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = branch.BranchAccountCode,
                            DebitAmount = (branch.BMTurnOverCommissionAmt < 0) ? ((-1) * branch.BMTurnOverCommissionAmt) : 0,
                            CreditAmount = (branch.BMTurnOverCommissionAmt > 0) ? branch.BMTurnOverCommissionAmt : 0,
                            Description = bMTurnOverCommissionJVR.Remarks,
                        });
                    }
                }

                vouchers.Add(bMTurnOverCommissionJVR);
            }

            #endregion

            #region SM Turnover Commission
            VoucherHeaderVM turnOverCommissionJVR = new();
            turnOverCommissionJVR.Type = TransactionType.JVR;
            turnOverCommissionJVR.Status = (int)Status.Active;
            turnOverCommissionJVR.BranchCode = Constants.HEADOFFICE;
            turnOverCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            turnOverCommissionJVR.Total = header.EmployeeCommissionAutoJVBranchWiseVMs.Sum(x => x.TurnOverCommissionAmt);
            turnOverCommissionJVR.Remarks = $"SM TURNOVER COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (turnOverCommissionJVR.Total != 0)
            {
                foreach (var branch in header.EmployeeCommissionAutoJVBranchWiseVMs)
                {
                    var lastCode = branch.BranchAccountCode.Split("-");

                    if (lastCode.Length < 3)
                        throw new Exception("Invalid A/C Code of Branch In Head Office!");

                    var lastPart = lastCode[2]; // e.g. "523"

                    var lastTwoDigits = lastPart.Substring(lastPart.Length - 2);

                    if (branch.TurnOverCommissionAmt != 0)
                    {
                        turnOverCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"71-29-7{lastTwoDigits}",
                            DebitAmount = (branch.TurnOverCommissionAmt > 0) ? branch.TurnOverCommissionAmt : 0,
                            CreditAmount = (branch.TurnOverCommissionAmt < 0) ? ((-1) * branch.TurnOverCommissionAmt) : 0,
                            Description = turnOverCommissionJVR.Remarks,
                        });

                        turnOverCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = branch.BranchAccountCode,
                            DebitAmount = (branch.TurnOverCommissionAmt < 0) ? ((-1) * branch.TurnOverCommissionAmt) : 0,
                            CreditAmount = (branch.TurnOverCommissionAmt > 0) ? branch.TurnOverCommissionAmt : 0,
                            Description = turnOverCommissionJVR.Remarks,
                        });
                    }
                }

                vouchers.Add(turnOverCommissionJVR);
            }

            #endregion

            #region Fix Commission
            VoucherHeaderVM fixCommissionJVR = new();
            fixCommissionJVR.Type = TransactionType.JVR;
            fixCommissionJVR.Status = (int)Status.Active;
            fixCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            fixCommissionJVR.BranchCode = Constants.HEADOFFICE;
            fixCommissionJVR.Total = header.EmployeeCommissionAutoJVBranchWiseVMs.Sum(x => x.FixCommissionAmt);
            fixCommissionJVR.Remarks = $"FIX COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (fixCommissionJVR.Total != 0)
            {
                foreach (var branch in header.EmployeeCommissionAutoJVBranchWiseVMs)
                {
                    var lastCode = branch.BranchAccountCode.Split("-");

                    if (lastCode.Length == 0)
                        throw new Exception("Invalid A/C Code of Branch In Head Office!");

                    if (branch.FixCommissionAmt != 0)
                    {
                        fixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"71-29-{lastCode[2]}",
                            DebitAmount = (branch.FixCommissionAmt > 0) ? branch.FixCommissionAmt : 0,
                            CreditAmount = (branch.FixCommissionAmt < 0) ? ((-1) * branch.FixCommissionAmt) : 0,
                            Description = fixCommissionJVR.Remarks,
                        });

                        fixCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = branch.BranchAccountCode,
                            DebitAmount = (branch.FixCommissionAmt < 0) ? ((-1) * branch.FixCommissionAmt) : 0,
                            CreditAmount = (branch.FixCommissionAmt > 0) ? branch.FixCommissionAmt : 0,
                            Description = fixCommissionJVR.Remarks,
                        });
                    }
                }

                vouchers.Add(fixCommissionJVR);
            }


            #endregion

            #region Cash HO Commission
            VoucherHeaderVM cashHOCommissionJVR = new();
            cashHOCommissionJVR.Type = TransactionType.JVR;
            cashHOCommissionJVR.Status = (int)Status.Active;
            cashHOCommissionJVR.TransactionDate = header.ToDate ?? _DateTime.Now().Date;
            cashHOCommissionJVR.BranchCode = Constants.HEADOFFICE;
            cashHOCommissionJVR.Total = header.EmployeeCommissionAutoJVBranchWiseVMs.Sum(x => x.CashCommissionHoAmt);
            cashHOCommissionJVR.Remarks = $"CASH HO COM - {_DateTime.Now().AddMonths(-1).ToString("MMM").ToUpper()} - {_DateTime.Now().AddMonths(-1).ToString("yyyy")} ";

            if (fixCommissionJVR.Total != 0)
            {
                foreach (var branch in header.EmployeeCommissionAutoJVBranchWiseVMs)
                {
                    var lastCode = branch.BranchAccountCode.Split("-");

                    if (lastCode.Length == 0)
                        throw new Exception("Invalid A/C Code of Branch In Head Office!");

                    if (branch.CashCommissionHoAmt != 0)
                    {
                        cashHOCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = $"71-29-{lastCode[2]}",
                            DebitAmount = (branch.CashCommissionHoAmt > 0) ? branch.CashCommissionHoAmt : 0,
                            CreditAmount = (branch.CashCommissionHoAmt < 0) ? ((-1) * branch.CashCommissionHoAmt) : 0,
                            Description = cashHOCommissionJVR.Remarks,
                        });

                        cashHOCommissionJVR.Ledgers.Add(new VoucherDetailVM
                        {
                            AccountCode = branch.BranchAccountCode,
                            DebitAmount = (branch.CashCommissionHoAmt < 0) ? ((-1) * branch.CashCommissionHoAmt) : 0,
                            CreditAmount = (branch.CashCommissionHoAmt > 0) ? branch.CashCommissionHoAmt : 0,
                            Description = cashHOCommissionJVR.Remarks,
                        });
                    }
                }

                vouchers.Add(cashHOCommissionJVR);
            }
            #endregion

            List<VoucherHeaderVM> voucherHeaders = new();

            foreach (var Entity in vouchers)
            {
                var _Entity = _mapper.Map<Header>(Entity);

                _Entity.CreatedBy = header.UserName;

                voucherHeaders.Add(_mapper.Map<VoucherHeaderVM>(await _headerRepo.Insert(_Entity)));
            }

            return voucherHeaders;
        }

        public async Task<dynamic?> GetItemSaleDetailForCRV(GetSaleDetailParameters queryParameters)
        {
            return await _headerRepo.GetItemSaleDetailForCRV(queryParameters);
        }
        public async Task<List<VoucherHeaderVM>?> InsertAutomatedReceiveVoucher123(CRVWithPaymentModeVM Entity)
        {
            List<VoucherHeaderVM> vouchers = new List<VoucherHeaderVM>();
            List<VoucherHeaderVM> savedVouchers = new List<VoucherHeaderVM>();

            if (Entity.CashPaymentDetail != null)
            {
                VoucherHeaderVM payment = new VoucherHeaderVM();
                payment.BranchCode = Entity.BranchCode;
                payment.TransactionDate = DateTime.UtcNow;
                payment.Type = TransactionType.CRV;
                payment.CashPaymentDetail = Entity.CashPaymentDetail;
                payment.Remarks = $"CASH - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                payment.ReferenceCode = Entity.CashPaymentDetail.AccountCode;
                payment.Total = Entity.CashPaymentDetail.Amount ?? 0;
                payment.ReferenceTransactionId = Entity.InvoiceId;
                payment.Ledgers =
                [
                    //Debit Account
                    new VoucherDetailVM
                            {
                                AccountCode = Entity.CashPaymentDetail.AccountCode,
                                DebitAmount = Entity.CashPaymentDetail.Amount ?? 0,
                                CreditAmount = 0,
                                Description = payment.Remarks,
                            },
                            //Credit Account
                            new VoucherDetailVM
                            {
                                AccountCode = Entity.CreditAccountCode,
                                ReferenceCode = Entity.CashPaymentDetail.AccountCode,
                                DebitAmount = 0,
                                CreditAmount = Entity.CashPaymentDetail.Amount ?? 0,
                                TransactionStatus = Entity.CollectionType,
                                ReceiptNumber = string.IsNullOrEmpty(Entity.CashPaymentDetail.TransactionId?.Trim()) ? null : Entity.CashPaymentDetail.TransactionId?.Trim(),
                                Description = payment.Remarks,
                            },
                        ];

                vouchers.Add(payment);
            }
            if (Entity.OnlinePaymentDetail != null)
            {
                VoucherHeaderVM payment = new VoucherHeaderVM();
                payment.BranchCode = Entity.BranchCode;
                payment.TransactionDate = DateTime.UtcNow;
                payment.Type = TransactionType.CRV;
                payment.OnlinePaymentDetail = Entity.OnlinePaymentDetail;
                payment.Remarks = $"ONLINE - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                payment.ReferenceCode = Entity.OnlinePaymentDetail.AccountCode;
                payment.Total = Entity.OnlinePaymentDetail.Amount ?? 0;
                payment.ReferenceTransactionId = Entity.InvoiceId;
                payment.Ledgers =
                [
                    //Debit Account
                    new VoucherDetailVM
                            {
                                AccountCode = Entity.OnlinePaymentDetail.AccountCode,
                                DebitAmount = Entity.OnlinePaymentDetail.Amount ?? 0,
                                CreditAmount = 0,
                                Description = payment.Remarks,
                            },
                            //Credit Account
                            new VoucherDetailVM
                            {
                                AccountCode = Entity.CreditAccountCode,
                                ReferenceCode = Entity.OnlinePaymentDetail.AccountCode,
                                DebitAmount = 0,
                                CreditAmount = Entity.OnlinePaymentDetail.Amount ?? 0,
                                TransactionStatus = Entity.CollectionType,
                                Description = payment.Remarks,
                            },
                        ];

                vouchers.Add(payment);
            }
            if (Entity.ChequePaymentDetail != null)
            {
                VoucherHeaderVM payment = new VoucherHeaderVM();
                payment.BranchCode = Entity.BranchCode;
                payment.TransactionDate = DateTime.UtcNow;
                payment.Type = TransactionType.CRV;
                payment.ChequePaymentDetail = Entity.ChequePaymentDetail;
                payment.Remarks = $"CHEQUE - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                payment.ReferenceCode = Entity.ChequePaymentDetail.AccountCode;
                payment.Total = Entity.ChequePaymentDetail.Amount ?? 0;
                payment.ReferenceTransactionId = Entity.InvoiceId;
                payment.Ledgers =
                [
                    //Debit Account
                    new VoucherDetailVM
                            {
                                AccountCode = Entity.ChequePaymentDetail.AccountCode,
                                DebitAmount = Entity.ChequePaymentDetail.Amount ?? 0,
                                CreditAmount = 0,
                                Description = payment.Remarks,
                            },
                            //Credit Account
                            new VoucherDetailVM
                            {
                                AccountCode = Entity.CreditAccountCode,
                                ReferenceCode = Entity.ChequePaymentDetail.AccountCode,
                                DebitAmount = 0,
                                CreditAmount = Entity.ChequePaymentDetail.Amount ?? 0,
                                TransactionStatus = Entity.CollectionType,
                                Description = payment.Remarks,
                            },
                        ];

                vouchers.Add(payment);
            }
            if (Entity.CreditCardPaymentDetail != null)
            {
                var _employeeDetails = await _employeeRepo.GetEmployeeByCode(Entity.BranchCode, Entity.EmployeeCode, null);

                var _employeeCreditCardCode = _employeeDetails.GetType().GetProperty("CreditCardCode").GetValue(_employeeDetails, null);

                if (_employeeCreditCardCode == "" || _employeeCreditCardCode == null)
                {
                    throw new Exception($"Credit Card Code is not available of Employee - {Entity.EmployeeCode} ({_employeeDetails._employeeDetails.GetType().GetProperty("Name").GetValue(_employeeDetails, null)})");
                }

                VoucherHeaderVM payment = new VoucherHeaderVM();
                payment.BranchCode = Entity.BranchCode;
                payment.TransactionDate = DateTime.UtcNow;
                payment.Type = TransactionType.CRV;
                payment.CreditCardPaymentDetail = Entity.CreditCardPaymentDetail;
                payment.Remarks = $"CREDIT CARD - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                payment.ReferenceCode = Entity.CreditCardPaymentDetail.AccountCode;
                payment.Total = Entity.CreditCardPaymentDetail.Amount ?? 0;
                payment.ReferenceTransactionId = Entity.InvoiceId;
                payment.Ledgers =
                [
                    //Debit Account
                    new VoucherDetailVM
                            {
                                AccountCode = Entity.CreditCardPaymentDetail.AccountCode,
                                DebitAmount = Entity.CreditCardPaymentDetail.Amount - Math.Round(((Entity.CreditCardPaymentDetail.Amount * Entity.CreditCardPaymentDetail.CardChargesPercentage) / 100) ?? 0) ?? 0,
                                CreditAmount = 0,
                                Description = payment.Remarks + " - TID # " + Entity.CreditCardPaymentDetail.TransactionId,
                            },

                            //Debit Account
                            new VoucherDetailVM
                            {
                                AccountCode = _employeeCreditCardCode,
                                DebitAmount = Math.Round(((Entity.CreditCardPaymentDetail.Amount * Entity.CreditCardPaymentDetail.CardChargesPercentage) / 100) ?? 0),
                                CreditAmount = 0,
                                Description = payment.Remarks + " - TID # " + Entity.CreditCardPaymentDetail.TransactionId,
                            },

                            //Credit Account
                            new VoucherDetailVM
                            {
                                AccountCode = Entity.CreditAccountCode,
                                ReferenceCode = Entity.CreditCardPaymentDetail.AccountCode,
                                DebitAmount = 0,
                                CreditAmount = Entity.CreditCardPaymentDetail.Amount ?? 0,
                                TransactionStatus = Entity.CollectionType,
                                Description = payment.Remarks,
                            },
                        ];

                vouchers.Add(payment);
            }

            foreach (var voucher in vouchers)
            {
                var _Entity = _mapper.Map<Header>(voucher);

                _Entity.CreatedBy = Entity.UserName;

                var _result = _mapper.Map<VoucherHeaderVM>(await _headerRepo.Insert(_Entity));

                savedVouchers.Add(_result);

                #region Insert HO Payment

                if (_Entity.OnlinePaymentDetail != null && _Entity.OnlinePaymentDetail.Amount > 0 && _Entity.OnlinePaymentDetail.AccountCode == _result.ReferenceCode)
                {
                    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                    {
                        BranchCode = Entity.BranchCode,
                        Branch_CreditCode = Entity.OnlinePaymentDetail.AccountCode,
                        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                        HeadOffice_DebitCode = Entity.OnlinePaymentDetail.ToBankName,
                        ReferenceTransactionId = _result.Id,
                        Remarks = $"ONLINE - PAYMENT PAID AGAINST INV # {Entity.InvoiceNumber}",
                        Total = Entity.OnlinePaymentDetail.Amount ?? 0,
                        TransactionDate = _Entity.TransactionDate,
                        TrnId = Entity.OnlinePaymentDetail.TransactionId,
                    };

                    await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });
                }

                //if (_Entity.CreditCardPaymentDetail != null && _Entity.CreditCardPaymentDetail.Amount > 0 && _Entity.CreditCardPaymentDetail.AccountCode == _result.ReferenceCode)
                //{
                //    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                //    {
                //        BranchCode = Entity.BranchCode,
                //        Branch_CreditCode = Entity.CreditCardPaymentDetail.AccountCode,
                //        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                //        HeadOffice_DebitCode = Entity.CreditCardPaymentDetail.ToBankName,
                //        ReferenceTransactionId = _result.Id,
                //        Remarks = $"CREDIT CARD - PAYMENT PAID AGAINST INV # {Entity.InvoiceNumber}",
                //        Total = Entity.CreditCardPaymentDetail.Amount ?? 0,
                //        TransactionDate = _Entity.TransactionDate,
                //        TrnId = Entity.CreditCardPaymentDetail.TransactionId,
                //    };

                //    await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });
                //}

                #endregion
            }

            return savedVouchers;
        }
        public async Task<List<VoucherHeaderVM>?> InsertAutomatedReceiveVoucher(CRVWithPaymentModeVM Entity)
        {
            List<VoucherHeaderVM> vouchers = new List<VoucherHeaderVM>();
            List<VoucherHeaderVM> savedVouchers = new List<VoucherHeaderVM>();

            if (Entity.CashPaymentDetail != null)
            {
                VoucherHeaderVM payment = new VoucherHeaderVM();
                payment.BranchCode = Entity.BranchCode;
                payment.TransactionDate = DateTime.UtcNow;
                payment.Type = TransactionType.CRV;
                payment.CashPaymentDetail = Entity.CashPaymentDetail;
                payment.Remarks = $"CASH - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                payment.ReferenceCode = Entity.CashPaymentDetail.AccountCode;
                payment.Total = Entity.CashPaymentDetail.Amount ?? 0;
                payment.ReferenceTransactionId = Entity.InvoiceId;
                payment.Ledgers =
                [
                    //Debit Account
                    new VoucherDetailVM
                    {
                        AccountCode = Entity.CashPaymentDetail.AccountCode,
                        DebitAmount = Entity.CashPaymentDetail.Amount ?? 0,
                        CreditAmount = 0,
                        Description = payment.Remarks,
                    },
                    //Credit Account
                    new VoucherDetailVM
                    {
                        AccountCode = Entity.CreditAccountCode,
                        ReferenceCode = Entity.CashPaymentDetail.AccountCode,
                        DebitAmount = 0,
                        CreditAmount = Entity.CashPaymentDetail.Amount ?? 0,
                        TransactionStatus = Entity.CollectionType,
                        ReceiptNumber = string.IsNullOrEmpty(Entity.CashPaymentDetail.TransactionId?.Trim()) ? null : Entity.CashPaymentDetail.TransactionId?.Trim(),
                        Description = payment.Remarks,
                    },
                ];

                vouchers.Add(payment);
            }
            if (Entity.OnlinePaymentDetail != null)
            {
                foreach (var onlinePaymentDetail in GetPaymentModeEntries(Entity.OnlinePaymentDetail))
                {
                    VoucherHeaderVM payment = new VoucherHeaderVM();
                    payment.BranchCode = Entity.BranchCode;
                    payment.TransactionDate = DateTime.UtcNow;
                    payment.Type = TransactionType.CRV;
                    payment.OnlinePaymentDetail = GetPaymentModeDetail(onlinePaymentDetail);

                    payment.Remarks = $"ONLINE - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                    payment.ReferenceCode = onlinePaymentDetail.AccountCode;
                    payment.Total = onlinePaymentDetail.Amount ?? 0;
                    payment.ReferenceTransactionId = Entity.InvoiceId;
                    payment.TrnId = onlinePaymentDetail.TransactionId;
                    payment.FromBankName = onlinePaymentDetail.FromBankName;
                    payment.AccountTitle = onlinePaymentDetail.ChequeNumber;
                    payment.Ledgers =
                    [
                        //Debit Account
                        new VoucherDetailVM
                        {
                            AccountCode = onlinePaymentDetail.AccountCode,
                            DebitAmount = onlinePaymentDetail.Amount ?? 0,
                            CreditAmount = 0,
                            Description = payment.Remarks,
                        },
                        //Credit Account
                        new VoucherDetailVM
                        {
                            AccountCode = Entity.CreditAccountCode,
                            ReferenceCode = onlinePaymentDetail.AccountCode,
                            DebitAmount = 0,
                            CreditAmount = onlinePaymentDetail.Amount ?? 0,
                            TransactionStatus = Entity.CollectionType,
                            Description = payment.Remarks,
                        },
                    ];

                    vouchers.Add(payment);
                }
            }
            if (Entity.ChequePaymentDetail != null)
            {
                foreach (var chequePaymentDetail in GetPaymentModeEntries(Entity.ChequePaymentDetail))
                {
                    VoucherHeaderVM payment = new VoucherHeaderVM();
                    payment.BranchCode = Entity.BranchCode;
                    payment.TransactionDate = DateTime.UtcNow;
                    payment.Type = TransactionType.CRV;
                    payment.ChequePaymentDetail = GetPaymentModeDetail(chequePaymentDetail);
                    payment.Remarks = $"CHEQUE - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                    payment.ReferenceCode = chequePaymentDetail.AccountCode;
                    payment.Total = chequePaymentDetail.Amount ?? 0;
                    payment.ReferenceTransactionId = Entity.InvoiceId;
                    payment.ChequeNumber = chequePaymentDetail.ChequeNumber;
                    payment.FromBankName = chequePaymentDetail.FromBankName;
                    payment.Ledgers =
                    [
                        //Debit Account
                        new VoucherDetailVM
                        {
                            AccountCode = chequePaymentDetail.AccountCode,
                            DebitAmount = chequePaymentDetail.Amount ?? 0,
                            CreditAmount = 0,
                            Description = payment.Remarks,
                        },
                        //Credit Account
                        new VoucherDetailVM
                        {
                            AccountCode = Entity.CreditAccountCode,
                            ReferenceCode = chequePaymentDetail.AccountCode,
                            DebitAmount = 0,
                            CreditAmount = chequePaymentDetail.Amount ?? 0,
                            TransactionStatus = Entity.CollectionType,
                            Description = payment.Remarks,
                        },
                    ];

                    vouchers.Add(payment);
                }
            }
            if (Entity.CreditCardPaymentDetail != null)
            {
                var _employeeDetails = await _employeeRepo.GetEmployeeByCode(Entity.BranchCode, Entity.EmployeeCode, null);

                var _employeeCreditCardCode = _employeeDetails.GetType().GetProperty("CreditCardCode").GetValue(_employeeDetails, null);

                if (_employeeCreditCardCode == "" || _employeeCreditCardCode == null)
                {
                    throw new Exception($"Credit Card Code is not available of Employee - {Entity.EmployeeCode} ({_employeeDetails.GetType().GetProperty("Name").GetValue(_employeeDetails, null)})");
                }

                foreach (var creditCardPaymentDetail in GetPaymentModeEntries(Entity.CreditCardPaymentDetail))
                {
                    var _cardCharges = Math.Round(((creditCardPaymentDetail.Amount * creditCardPaymentDetail.CardChargesPercentage) / 100) ?? 0);

                    VoucherHeaderVM payment = new VoucherHeaderVM();
                    payment.BranchCode = Entity.BranchCode;
                    payment.TransactionDate = DateTime.UtcNow;
                    payment.Type = TransactionType.CRV;
                    payment.CreditCardPaymentDetail = GetPaymentModeDetail(creditCardPaymentDetail);
                    payment.Remarks = $"CREDIT CARD - PAYMENT RECEIVED AGAINST INV # {Entity.InvoiceNumber}";
                    payment.ReferenceCode = creditCardPaymentDetail.AccountCode;
                    payment.Total = creditCardPaymentDetail.Amount ?? 0;
                    payment.ReferenceTransactionId = Entity.InvoiceId;
                    payment.TrnId = creditCardPaymentDetail.TransactionId;
                    payment.Ledgers =
                    [
                        //Debit Account
                        new VoucherDetailVM
                        {
                            AccountCode = creditCardPaymentDetail.AccountCode,
                            DebitAmount = creditCardPaymentDetail.Amount - _cardCharges ?? 0,
                            CreditAmount = 0,
                            Description = payment.Remarks + " - TID # " + creditCardPaymentDetail.TransactionId,
                        },

                        //Debit Account
                        new VoucherDetailVM
                        {
                            AccountCode = Convert.ToString(_employeeCreditCardCode),
                            DebitAmount = _cardCharges,
                            CreditAmount = 0,
                            Description = payment.Remarks + " - TID # " + creditCardPaymentDetail.TransactionId,
                        },

                        //Credit Account
                        new VoucherDetailVM
                        {
                            AccountCode = Entity.CreditAccountCode,
                            ReferenceCode = creditCardPaymentDetail.AccountCode,
                            DebitAmount = 0,
                            CreditAmount = creditCardPaymentDetail.Amount ?? 0,
                            TransactionStatus = Entity.CollectionType,
                            Description = payment.Remarks,
                        },
                    ];

                    vouchers.Add(payment);
                }
            }

            #region PRE FLIGHT VALIDATION

            //Every voucher below is saved by its own SaveChanges call and there is no wrapping DB transaction,
            //so whatever can throw inside that loop has to be validated here first. Otherwise the vouchers of the
            //earlier rows stay committed while the API returns an error and the user saves the same payment again.

            var _accountCodes = vouchers.SelectMany(x => x.Ledgers)
                                        .Select(x => x.AccountCode)
                                        .Where(x => !string.IsNullOrEmpty(x?.Trim()))
                                        .ToList();

            var _onlinePaymentEntries = vouchers.Where(x => x.OnlinePaymentDetail != null && x.OnlinePaymentDetail.Amount > 0)
                                                .SelectMany(x => x.OnlinePaymentDetail.SaleTypeDetails ?? new List<SaleTypeDetailsVM>())
                                                .ToList();

            //Account used by the HO Payment (CPV) that every online voucher creates after it is saved
            if (_onlinePaymentEntries.Count > 0)
                _accountCodes.Add(Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES);

            if (_accountCodes.Count > 0)
                await _headerRepo.CheckChartOfAccountExist(_accountCodes.Distinct(), Entity.BranchCode);

            await _headerRepo.ValidateOnlinePaymentEntries(_onlinePaymentEntries);

            #endregion

            foreach (var voucher in vouchers)
            {
                var _Entity = _mapper.Map<Header>(voucher);
                _Entity.ReferenceTransaction = null;
                _Entity.CreatedBy = Entity.UserName;

                var _result = _mapper.Map<VoucherHeaderVM>(await _headerRepo.Insert(_Entity));

                savedVouchers.Add(_result);

                #region Insert HO Payment

                if (_Entity.OnlinePaymentDetail != null && _Entity.OnlinePaymentDetail.Amount > 0 && _Entity.OnlinePaymentDetail.AccountCode == _result.ReferenceCode)
                {
                    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                    {
                        BranchCode = Entity.BranchCode,
                        Branch_CreditCode = _result.OnlinePaymentDetail.AccountCode,
                        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                        HeadOffice_DebitCode = _result.OnlinePaymentDetail.ToBankName,
                        ReferenceTransactionId = _result.Id,
                        Remarks = $"ONLINE - PAYMENT PAID AGAINST INV # {Entity.InvoiceNumber}",
                        Total = _result.OnlinePaymentDetail.Amount ?? 0,
                        TransactionDate = _Entity.TransactionDate,
                        TrnId = _result.OnlinePaymentDetail.TransactionId,
                        FromBankName = _result.OnlinePaymentDetail.FromBankName,
                        AccountTitle = _result.OnlinePaymentDetail.ChequeNumber,
                    };

                    await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });
                }

                #endregion
            }

            return savedVouchers;
        }


        private static List<SaleTypeDetailsVM> GetPaymentModeEntries(SaleTypeHeaderVM paymentDetail)
        {
            if (paymentDetail.SaleTypeDetails != null && paymentDetail.SaleTypeDetails.Count > 0)
            {
                //foreach (var entry in paymentDetail.SaleTypeDetails.Where(x => string.IsNullOrEmpty(x.AccountCode?.Trim())))
                //{
                //    entry.AccountCode = paymentDetail.AccountCode;
                //}

                return paymentDetail.SaleTypeDetails;
            }

            return
            [
                new SaleTypeDetailsVM
                {
                    AccountCode = paymentDetail.AccountCode,
                    Amount = paymentDetail.Amount,
                    ChequeNumber = paymentDetail.ChequeNumber,
                    FromBankName = paymentDetail.FromBankName,
                    ToBankName = paymentDetail.ToBankName,
                    TransactionId = paymentDetail.TransactionId,
                    CardChargesPercentage = paymentDetail.CardChargesPercentage,
                }
            ];
        }

        private static SaleTypeHeaderVM GetPaymentModeDetail(SaleTypeDetailsVM paymentModeEntry)
        {
            var saleTypeDetail = new SaleTypeDetailsVM
            {
                AccountCode = paymentModeEntry.AccountCode,
                Amount = paymentModeEntry.Amount,
                ChequeNumber = paymentModeEntry.ChequeNumber,
                FromBankName = paymentModeEntry.FromBankName,
                ToBankName = paymentModeEntry.ToBankName,
                TransactionId = paymentModeEntry.TransactionId,
                CardChargesPercentage = paymentModeEntry.CardChargesPercentage,
            };

            return new SaleTypeHeaderVM
            {
                AccountCode = saleTypeDetail.AccountCode,
                Amount = saleTypeDetail.Amount,
                ChequeNumber = saleTypeDetail.ChequeNumber,
                FromBankName = saleTypeDetail.FromBankName,
                ToBankName = saleTypeDetail.ToBankName,
                TransactionId = saleTypeDetail.TransactionId,
                CardChargesPercentage = saleTypeDetail.CardChargesPercentage,
                SaleTypeDetails = [saleTypeDetail],
            };
        }
        #endregion

        #region ITEM MOVEMENT METHODS
        public async Task<List<ItemMovementHeaderVM>> GetItemMovement(QueryParameters queryParameters)
        {
            return _mapper.Map<List<ItemMovementHeaderVM>>(await _headerRepo.GetItemMovement(queryParameters));
        }

        public async Task<ItemMovementHeaderVM> GetItemMovementReceiveById(ItemMovementReceiveQueryParameters queryParameters)
        {
            return _mapper.Map<ItemMovementHeaderVM>(await _headerRepo.GetItemMovementReceiveById(queryParameters));
        }

        public async Task<List<ItemMovementItemWiseVM>> GetItemMovementReceive(QueryParameters queryParameters)
        {
            return _mapper.Map<List<ItemMovementItemWiseVM>>(await _headerRepo.GetItemMovementReceive(queryParameters));
        }

        public async Task<int> ItemMovementReceiveAcknowledge(int receivingEntryId, UserSessionVM userSession)
        {
            return await _headerRepo.ItemMovementReceiveAcknowledge(receivingEntryId, userSession);
        }

        public async Task<ItemMovementHeaderVM?> InsertItemMovement(ItemMovementHeaderVM Entity)
        {
            var _stockEntities = Entity.Transactions
                .Where(x => x.IssueQuantity > 0 && x.StoreCode != Constants.STOCK_IN_TRANSIT_STORE)
                .GroupBy(x => new { x.ItemCode, x.StoreCode })
                .Select(x => new ItemStockCheckingVM
                {
                    ItemCode = x.Key.ItemCode,
                    Quantity = x.Sum(x => x.IssueQuantity),
                    StoreCode = x.Key.StoreCode
                })
                .ToDictionary(x => x.ItemCode + x.StoreCode);

            await _itemRepo.StockChecking(_stockEntities, Entity.BranchCode, Entity.TransactionDate);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<ItemMovementHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<ItemMovementHeaderVM?> UpdateItemMovement(ItemMovementHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<ItemMovementHeaderVM>(await _headerRepo.Update(_Entity));
        }
        #endregion

        #region PURCHASE ORDER METHODS
        public async Task<PurchaseOrderHeaderVM?> InsertPurchaseOrder(PurchaseOrderHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<PurchaseOrderHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<PurchaseOrderHeaderVM?> UpdatePurchaseOrder(PurchaseOrderHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<PurchaseOrderHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<PurchaseOrderHeaderVM>> GetPurchaseOrder(QueryParameters queryParameters)
        {
            return _mapper.Map<List<PurchaseOrderHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<dynamic> GetPurchaseOrderStatus(GetDetailParameters queryParameters)
        {
            return await _headerRepo.GetPurchaseOrderStatus(queryParameters);
        }

        public async Task<dynamic> GetPurchaseOrderToGRNStatus(GetDetailParameters queryParameters)
        {
            return await _headerRepo.GetPurchaseOrderToGRNStatus(queryParameters);
        }

        public async Task<dynamic> GetGRNToPurchaseStatus(GetDetailParameters queryParameters)
        {
            return await _headerRepo.GetGRNToPurchaseStatus(queryParameters);
        }

        #endregion

        #region SALE ORDER METHODS
        public async Task<SaleOrderHeaderVM?> InsertSaleOrder(SaleOrderHeaderVM Entity)
        {
            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Details)
            {
                if (transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<SaleOrderHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<SaleOrderHeaderVM?> UpdateSaleOrder(SaleOrderHeaderVM Entity)
        {
            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Details)
            {
                if ((transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                    && (transaction.BMTurnoverPercentage_Part2 == null || transaction.BMTurnoverPercentage_Part2 == 0) //Restrict to not update on every update
                    )
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<SaleOrderHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<SaleOrderHeaderVM>> GetSaleOrder(QueryParameters queryParameters)
        {
            return _mapper.Map<List<SaleOrderHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<SaleOrderHeaderVM> GetSaleOrderDetail(QueryParameters queryParameters)
        {
            return _mapper.Map<SaleOrderHeaderVM>(await _headerRepo.GetSaleOrderDetail(queryParameters));
        }

        #endregion

        #region SALE ORDER METHODS - MULTI PAYMENT METHODS
        public async Task<ICollection<Common.ViewModel.Header.LedgerVM>> GenerateLedgerEntriesForSaleOrder(SaleOrderHeaderMPMVM Entity, string? Login_UserName)
        {
            Entity.Ledgers =
            [
                //Credit Side
                new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.ReferenceCode,
                    Description = Entity.CustomerName,
                    DebitAmount = 0,
                    CreditAmount = Entity.CashReceived ?? 0,
                }
            ];



            if (Entity.CashPaymentDetail != null && Entity.CashPaymentDetail.Amount > 0)
            {
                //Debit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.CashPaymentDetail.AccountCode,
                    Description = Entity.CustomerName,
                    DebitAmount = Entity.CashPaymentDetail.Amount ?? 0,
                    CreditAmount = 0,
                });
            }

            if (Entity.ChequePaymentDetail != null && Entity.ChequePaymentDetail.Amount > 0)
            {

                foreach (var chequePaymentDetail in Entity.ChequePaymentDetail.SaleTypeDetails)
                {
                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = chequePaymentDetail.AccountCode,
                        //Each cheque entry's own number - without it two equal cheques into the same account give identical
                        //rows, and the ledger update then collapses them into one (Debit & Credit no longer equal).
                        Description = Entity.CustomerName + " - CHQ # " + chequePaymentDetail.ChequeNumber,
                        DebitAmount = chequePaymentDetail.Amount ?? 0,
                        CreditAmount = 0,
                    });
                }
            }

            if (Entity.CreditCardPaymentDetail != null && Entity.CreditCardPaymentDetail.Amount > 0)
            {
                var _employeeDetails = await _employeeRepo.GetEmployeeByCode(Entity.BranchCode, Entity.EmployeeCode, null);

                var _employeeCreditCardCode = _employeeDetails.GetType().GetProperty("CreditCardCode").GetValue(_employeeDetails, null);

                if (_employeeCreditCardCode == "" || _employeeCreditCardCode == null)
                {
                    throw new Exception($"Credit Card Code is not available of Employee - {Entity.EmployeeCode} ({_employeeDetails._employeeDetails.GetType().GetProperty("Name").GetValue(_employeeDetails, null)})");
                }

                foreach (var creditCardPaymentDetail in Entity.CreditCardPaymentDetail.SaleTypeDetails)
                {
                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = creditCardPaymentDetail.AccountCode,
                        Description = Entity.CustomerName + " - TID # " + creditCardPaymentDetail.TransactionId,
                        DebitAmount = creditCardPaymentDetail.Amount - Math.Round(((creditCardPaymentDetail.Amount * creditCardPaymentDetail.CardChargesPercentage) / 100) ?? 0) ?? 0,
                        CreditAmount = 0,
                    });

                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = _employeeCreditCardCode,
                        //Each card entry's own TID - the header TID joins all of them, which made the charge rows of
                        //two equal card payments identical, and the ledger update then collapsed them into one.
                        Description = Entity.Remarks + " - TID # " + creditCardPaymentDetail.TransactionId,
                        DebitAmount = Math.Round(((creditCardPaymentDetail.Amount * creditCardPaymentDetail.CardChargesPercentage) / 100) ?? 0),
                        CreditAmount = 0,
                    });
                }
            }

            if (Entity.OnlinePaymentDetail != null && Entity.OnlinePaymentDetail.Amount > 0)
            {
                foreach (var onlinePaymentDetail in Entity.OnlinePaymentDetail.SaleTypeDetails)
                {
                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = onlinePaymentDetail.AccountCode,
                        Description = Entity.CustomerName + " - TID # " + onlinePaymentDetail.TransactionId,
                        DebitAmount = onlinePaymentDetail.Amount ?? 0,
                        CreditAmount = 0,
                    });
                }
            }

            return Entity.Ledgers;
        }

        public async Task<SaleOrderMPMVM?> InsertSaleOrder_MPM(SaleOrderHeaderMPMVM Entity)
        {
            SaleOrderMPMVM response = new SaleOrderMPMVM();

            Entity.Ledgers = await GenerateLedgerEntriesForSaleOrder(Entity, Entity.UserName);

            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Details)
            {
                if (transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            var _result = _mapper.Map<SaleOrderHeaderMPMVM>(await _headerRepo.Insert(_Entity));

            #region Insert HO Payment

            if (_result.OnlinePaymentDetail != null && _result.OnlinePaymentDetail.Amount > 0)
            {
                foreach (var onlinePaymentDetail in _result.OnlinePaymentDetail.SaleTypeDetails)
                {
                    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                    {
                        BranchCode = Entity.BranchCode,
                        Branch_CreditCode = onlinePaymentDetail.AccountCode,
                        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                        HeadOffice_DebitCode = onlinePaymentDetail.ToBankName,
                        ReferenceTransactionId = _result.Id,
                        Remarks = $"ONLINE - PAYMENT PAID AGAINST SOR # {_result.TransactionNumber}",
                        Total = onlinePaymentDetail.Amount ?? 0,
                        TransactionDate = Entity.TransactionDate,
                        TrnId = onlinePaymentDetail.TransactionId,
                        FromBankName = onlinePaymentDetail.FromBankName,
                        AccountTitle = onlinePaymentDetail.ChequeNumber,
                    };

                    var _addedVoucher = await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });

                    onlinePaymentDetail.ReferenceTransactionId = _addedVoucher.Id;

                    response.OnlinePaymentVouchers.Add(_addedVoucher);
                }
            }

            await _headerRepo.UpdateHeaderFieldsForCashSale(_result.Id, _result.OnlinePaymentDetail);

            #endregion

            response.SaleOrder = _result;

            return response;
        }

        public async Task<SaleOrderMPMVM?> UpdateSaleOrder_MPM(SaleOrderHeaderMPMVM Entity)
        {
            SaleOrderMPMVM response = new SaleOrderMPMVM();

            Entity.Ledgers = await GenerateLedgerEntriesForSaleOrder(Entity, Entity.UserName);

            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Details)
            {
                if ((transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                    && (transaction.BMTurnoverPercentage_Part2 == null || transaction.BMTurnoverPercentage_Part2 == 0) //Restrict to not update on every update
                    )
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            #region UPDATE AUTOMATED CPV
            var _existingInvoiceDetails = await GetSaleOrderHeaderDetail_MPM(new GetDetailParameters
            {
                BranchCode = Entity.BranchCode,
                TransactionNumber = Entity.TransactionNumber,
                Type = TransactionType.SOR,
                TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate),
                UpOrDown = 0
            });

            var _BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE = await _externalSystemRepo.GetKeyValue(Constants.BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE);

            if (string.IsNullOrEmpty(_BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE))
                throw new Exception("BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE KEY NOT FOUND!");

            var paymentAccountsForSale = JsonConvert.DeserializeObject<List<PaymentAccount>>(_BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE);

            if (paymentAccountsForSale == null)
                throw new Exception("BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE KEY NOT FOUND!");

            List<Header> _existingOnlinePaymentVouchers = new();
            List<Header> _creditCardPaymentVouchers = new();

            //Case 1: BEFORE OnlinePaymentDetail was Empty But Now User Add OnlinePayment Details
            if (_existingInvoiceDetails.OnlinePaymentDetail == null && Entity.OnlinePaymentDetail != null)
            {
                #region Add Newly Added Vouchers
                var _newlyAddedPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.Where(x => x.ReferenceTransactionId == null);

                foreach (var onlinePaymentDetail in _newlyAddedPaymentDetail)
                {
                    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                    {
                        BranchCode = Entity.BranchCode,
                        Branch_CreditCode = onlinePaymentDetail.AccountCode,
                        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                        HeadOffice_DebitCode = onlinePaymentDetail.ToBankName,
                        ReferenceTransactionId = Entity.Id,
                        Remarks = $"ONLINE - PAYMENT PAID AGAINST SOR # {Entity.TransactionNumber}",
                        Total = onlinePaymentDetail.Amount ?? 0,
                        TransactionDate = Entity.TransactionDate,
                        TrnId = onlinePaymentDetail.TransactionId,
                        FromBankName = onlinePaymentDetail.FromBankName,
                        AccountTitle = onlinePaymentDetail.ChequeNumber,
                    };

                    var _addedVoucher = await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });

                    onlinePaymentDetail.ReferenceTransactionId = _addedVoucher.Id;

                    response.OnlinePaymentVouchers.Add(_addedVoucher);
                }
                #endregion
            }

            //Case 2: BEFORE OnlinePaymentDetail was Present But Now User made OnlinePaymentDetail Empty
            if (_existingInvoiceDetails.OnlinePaymentDetail != null && Entity.OnlinePaymentDetail == null)
            {
                var _onlineAccount = paymentAccountsForSale.FirstOrDefault(x => x.Description == Constants.ONLINE);

                _existingOnlinePaymentVouchers = (await _headerRepo.GetVoucherByInvoiceId(new VoucherQueryParameters
                {
                    Type = TransactionType.CPV,
                    InvoiceId = _existingInvoiceDetails.Id,
                    AccountCode = _onlineAccount.AccountCode,
                }));

                //Making All Deleted 
                //This will help to update the existing CPV
                foreach (var existingOnlinePaymentVoucher in _existingOnlinePaymentVouchers)
                {
                    //This case will run when any user that edit the CPV which is generated through HO Payment and also received in HeadOffice
                    if (!await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(existingOnlinePaymentVoucher.TransactionNumber, existingOnlinePaymentVoucher.BranchCode, existingOnlinePaymentVoucher.TransactionYear))
                        throw new Exception($"You cannot edit Amount Rs. {existingOnlinePaymentVoucher.Total} because it has already been received against ONLINE PAYMENT # {existingOnlinePaymentVoucher.TransactionNumber} at Head Office!");

                    existingOnlinePaymentVoucher.Status = (int)Status.Deleted;
                    existingOnlinePaymentVoucher.ModifiedBy = Entity.UserName;
                }
            }

            //Case 3: BEFORE OnlinePaymentDetail was Present But Now User made Changes in OnlinePaymentDetail
            if (_existingInvoiceDetails.OnlinePaymentDetail != null && Entity.OnlinePaymentDetail != null)
            {
                if (OnlinePaymentDetailsChanged(_existingInvoiceDetails.OnlinePaymentDetail, Entity.OnlinePaymentDetail))
                {
                    var _onlineAccount = paymentAccountsForSale.FirstOrDefault(x => x.Description == Constants.ONLINE);

                    _existingOnlinePaymentVouchers = (await _headerRepo.GetVoucherByInvoiceId(new VoucherQueryParameters
                    {
                        Type = TransactionType.CPV,
                        InvoiceId = _existingInvoiceDetails.Id,
                        AccountCode = _onlineAccount.AccountCode,
                    }));

                    //First of All Make All Entries Delete
                    //Then We will check one by one Entry and make the status Active
                    //At the end, if the status still Deleted its mean there is issue in that entry and we'll delete that entry.
                    foreach (var voucher in _existingOnlinePaymentVouchers)
                    {
                        voucher.Status = (int)Status.Deleted;
                    }

                    #region Update Existing Voucher (CPV)
                    foreach (var existingOnlinePaymentVoucher in _existingOnlinePaymentVouchers)
                    {
                        #region TO_RESTRICT_THE_USER_TO_UPDATE_ALREADY_RECEIVED_HO_CPV
                        var _requiredPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.FirstOrDefault(x => x.ReferenceTransactionId == existingOnlinePaymentVoucher.Id);

                        if (_requiredPaymentDetail != null)
                        {
                            existingOnlinePaymentVoucher.ModifiedBy = Entity.UserName;
                            existingOnlinePaymentVoucher.Status = (int)Status.Active;

                            if (existingOnlinePaymentVoucher.Total != _requiredPaymentDetail.Amount ||
                                existingOnlinePaymentVoucher.HOCode != _requiredPaymentDetail.ToBankName ||
                                existingOnlinePaymentVoucher.TrnId != _requiredPaymentDetail.TransactionId)
                            {
                                //This case will run when any user that edit the CPV which is generated through HO Payment and also received in HeadOffice
                                if (!await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(existingOnlinePaymentVoucher.TransactionNumber, existingOnlinePaymentVoucher.BranchCode, existingOnlinePaymentVoucher.TransactionYear))
                                    throw new Exception($"You cannot edit Amount Rs. {existingOnlinePaymentVoucher.Total} because it has already been received against ONLINE PAYMENT # {existingOnlinePaymentVoucher.TransactionNumber} at Head Office!");

                                if (_requiredPaymentDetail.Amount != 0 && existingOnlinePaymentVoucher.Total != _requiredPaymentDetail.Amount)
                                {
                                    existingOnlinePaymentVoucher.Total = _requiredPaymentDetail.Amount ?? 0;
                                    existingOnlinePaymentVoucher.HOCode = _requiredPaymentDetail.ToBankName;
                                    existingOnlinePaymentVoucher.TrnId = _requiredPaymentDetail.TransactionId;

                                    foreach (var ledger in existingOnlinePaymentVoucher.Ledgers)
                                    {
                                        if (ledger.DebitAmount != 0)
                                            ledger.DebitAmount = _requiredPaymentDetail.Amount ?? 0;

                                        if (ledger.CreditAmount != 0)
                                            ledger.CreditAmount = _requiredPaymentDetail.Amount ?? 0;
                                    }

                                    response.OnlinePaymentVouchers.Add(_mapper.Map<HeaderVM>(existingOnlinePaymentVoucher));
                                }
                            }
                        }
                        #endregion
                    }
                    #endregion

                    #region Add Newly Added Vouchers If Any
                    var _newlyAddedPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.Where(x => x.ReferenceTransactionId == null);

                    foreach (var onlinePaymentDetail in _newlyAddedPaymentDetail)
                    {
                        HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                        {
                            BranchCode = Entity.BranchCode,
                            Branch_CreditCode = onlinePaymentDetail.AccountCode,
                            Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                            HeadOffice_DebitCode = onlinePaymentDetail.ToBankName,
                            ReferenceTransactionId = Entity.Id,
                            Remarks = $"ONLINE - PAYMENT PAID AGAINST SOR # {Entity.TransactionNumber}",
                            Total = onlinePaymentDetail.Amount ?? 0,
                            TransactionDate = Entity.TransactionDate,
                            TrnId = onlinePaymentDetail.TransactionId,
                            FromBankName = onlinePaymentDetail.FromBankName,
                            AccountTitle = onlinePaymentDetail.ChequeNumber,
                        };

                        var _addedVoucher = await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });

                        onlinePaymentDetail.ReferenceTransactionId = _addedVoucher.Id;

                        response.OnlinePaymentVouchers.Add(_addedVoucher);
                    }
                    #endregion
                }
            }

            #endregion

            response.SaleOrder = _mapper.Map<SaleOrderHeaderMPMVM>(await _headerRepo.Update(_Entity));

            #region Update In DB CPV

            foreach (var voucher in _existingOnlinePaymentVouchers)
            {
                voucher.ModifiedBy = Entity.UserName;

                if (voucher.Status == (int)Status.Deleted)
                {
                    if (voucher.Total != 0)
                        voucher.Remarks += " {WRONG ENTRY}";

                    voucher.Status = (int)Status.Active;

                    if (voucher.Ledgers != null)
                    {
                        foreach (var ledger in voucher.Ledgers)
                        {
                            if (ledger.DebitAmount != 0)
                                ledger.DebitAmount = 0;

                            if (ledger.CreditAmount != 0)
                                ledger.CreditAmount = 0;
                        }

                        voucher.Total = 0;
                    }
                }

                await _headerRepo.Update(voucher);
            }
            #endregion

            return response;
        }

        public async Task<List<SaleOrderHeaderMPMVM>> GetSaleOrder_MPM(QueryParameters queryParameters)
        {
            return _mapper.Map<List<SaleOrderHeaderMPMVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<SaleOrderHeaderMPMVM> GetSaleOrderHeaderDetail_MPM(GetDetailParameters queryParameters)
        {
            return _mapper.Map<SaleOrderHeaderMPMVM>(await _headerRepo.GetDetail(queryParameters));
        }

        #endregion

        #region BRANCH PURCHASE METHODS
        public async Task<BranchPurchaseHeaderVM?> InsertBranchPurchase(BranchPurchaseHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<BranchPurchaseHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<BranchPurchaseHeaderVM?> UpdateBranchPurchase(BranchPurchaseHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<BranchPurchaseHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<BranchPurchaseHeaderVM>> GetBranchPurchase(QueryParameters queryParameters)
        {
            return _mapper.Map<List<BranchPurchaseHeaderVM>>(await _headerRepo.Get(queryParameters));
        }
        #endregion

        #region HEADOFFICE GOOD RECEIVE NOTE METHODS
        public async Task<HeadOfficeGoodsReceiveNoteHeaderVM?> InsertHeadOfficeGRN(HeadOfficeGoodsReceiveNoteHeaderVM Entity)
        {
            var _EntityForGRN = _mapper.Map<Header>(Entity);

            _EntityForGRN.CreatedBy = Entity.UserName;


            var _grnEntity = _mapper.Map<HeadOfficeGoodsReceiveNoteHeaderVM>(await _headerRepo.Insert(_EntityForGRN));

            #region INSERT PURCHASE ENTRY
            var _EntityForPurchase = _mapper.Map<Header>(Entity);

            _EntityForPurchase.Transactions = _mapper.Map<List<Transaction>>(Entity.Details);

            _EntityForPurchase.Id = 0;
            _EntityForPurchase.GRNNumber = _grnEntity.TransactionNumber;
            _EntityForPurchase.GRNDate = _grnEntity.TransactionDate;
            _EntityForPurchase.InvDate = _grnEntity.TransactionDate;

            _EntityForPurchase.GSTInv = _grnEntity.GSTInv;
            _EntityForPurchase.ReferenceDescription = _grnEntity.ReferenceDescription;

            _EntityForPurchase.OrderNumber = _grnEntity.OrderNumber;
            _EntityForPurchase.OrderDate = _grnEntity.OrderDate;

            _EntityForPurchase.SalaryCode = Constants.YES; //To make Incentive YES
            _EntityForPurchase.Type = TransactionType.BIL;

            foreach (var transaction in _EntityForPurchase.Transactions)
            {
                transaction.Id = 0;
                transaction.HeaderId = 0;
                transaction.Type = TransactionType.BIL;
            }

            //Clear Details
            _EntityForPurchase.Details = new List<Detail>();

            //Also Add Purchase
            _EntityForPurchase = await _headerRepo.AddIncentivePolicyAccordingToDates(_EntityForPurchase);

            //Ledger Entries
            _EntityForPurchase.Ledgers.Add(new Ledger
            {
                AccountCode = _EntityForPurchase.ReferenceCode,
                Description = _EntityForPurchase.Remarks,
                DebitAmount = 0,
                CreditAmount = _EntityForPurchase.Transactions.Sum(x => x.CreditAmount),
            });

            _EntityForPurchase.Ledgers.Add(new Ledger
            {
                AccountCode = Accounts.PURCHASE_ACCOUNT,
                Description = _EntityForPurchase.Remarks,
                DebitAmount = _EntityForPurchase.Transactions.Sum(x => x.CreditAmount),
                CreditAmount = 0,
            });

            _EntityForPurchase.Total = _EntityForPurchase.Transactions.Sum(x => x.CreditAmount);

            var _purchaseEntry = _mapper.Map<HeadOfficePurchaseHeaderVM>(await _headerRepo.Insert(_EntityForPurchase));
            #endregion

            return _grnEntity;
        }

        public async Task<HeadOfficeGoodsReceiveNoteHeaderVM?> UpdateHeadOfficeGRN(HeadOfficeGoodsReceiveNoteHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            //NOTE: In Update Case, the purchase will not update automatically.

            return _mapper.Map<HeadOfficeGoodsReceiveNoteHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<HeadOfficeGoodsReceiveNoteHeaderVM>> GetHeadOfficeGRN(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeadOfficeGoodsReceiveNoteHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<HeadOfficeGoodsReceiveNoteHeaderVM> GetGRNDetailsByPO(string PurchaseOrderNumber, string FinancialYear)
        {
            return _mapper.Map<HeadOfficeGoodsReceiveNoteHeaderVM>(await _headerRepo.GetGRNDetailsByPO(PurchaseOrderNumber, FinancialYear));
        }

        public async Task<HeadOfficeGoodsReceiveNoteHeaderVM> GetItemGRNDetail(GetSaleDetailParameters queryParameters)
        {
            return _mapper.Map<HeadOfficeGoodsReceiveNoteHeaderVM>(await _headerRepo.GetItemGRNDetailOptimized(queryParameters));
        }
        #endregion

        #region HEADOFFICE PURCHASE METHODS
        public async Task<HeadOfficePurchaseHeaderVM?> InsertHeadOfficePurchase(HeadOfficePurchaseHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            if (Entity.IsIncentiveApplicable == Constants.NO)
            {
                foreach (var item in _Entity.Transactions)
                {
                    item.SalesmanCommission = 0;
                    item.EarlyPaymentDiscount = 0;
                    item.RebateDiscount = 0;
                    item.SpecialDiscount = 0;
                    item.SlabDiscount = 0;
                    item.SellInIncentive = 0;
                    item.SellOutIncentive = 0;
                    item.QuarterDiscount = 0;
                    item.TourDiscount = 0;
                    item.Other1 = 0;
                    item.Other2 = 0;
                    item.Other3 = 0;
                    item.Other4 = 0;
                    item.Other5 = 0;
                    item.AnnualIncentive = 0;
                    item.HeadOfficeOverhead = 0;
                }
            }
            else
            {
                _Entity = await _headerRepo.AddIncentivePolicyAccordingToDates(_Entity);
            }

            return _mapper.Map<HeadOfficePurchaseHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<HeadOfficePurchaseHeaderVM?> UpdateHeadOfficePurchase(HeadOfficePurchaseHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            if (Entity.IsIncentiveApplicable == Constants.NO)
            {
                foreach (var item in _Entity.Transactions)
                {
                    item.SalesmanCommission = 0;
                    item.EarlyPaymentDiscount = 0;
                    item.RebateDiscount = 0;
                    item.SpecialDiscount = 0;
                    item.SlabDiscount = 0;
                    item.SellInIncentive = 0;
                    item.SellOutIncentive = 0;
                    item.QuarterDiscount = 0;
                    item.TourDiscount = 0;
                    item.Other1 = 0;
                    item.Other2 = 0;
                    item.Other3 = 0;
                    item.Other4 = 0;
                    item.Other5 = 0;
                    item.AnnualIncentive = 0;
                    item.HeadOfficeOverhead = 0;
                }
            }
            else
            {
                _Entity = await _headerRepo.AddIncentivePolicyAccordingToDates(_Entity);
            }

            return _mapper.Map<HeadOfficePurchaseHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<HeadOfficePurchaseHeaderVM>> GetHeadOfficePurchase(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeadOfficePurchaseHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<HeadOfficePurchaseHeaderVM> GetPurchaseDetailsByPO(string PurchaseOrderNumber, string FinancialYear)
        {
            return _mapper.Map<HeadOfficePurchaseHeaderVM>(await _headerRepo.GetPurchaseDetailsByPO(PurchaseOrderNumber, FinancialYear));
        }

        public async Task<HeadOfficePurchaseHeaderVM> GetPurchaseDetailsByGRN(string GRNNumber, string FinancialYear)
        {
            return _mapper.Map<HeadOfficePurchaseHeaderVM>(await _headerRepo.GetPurchaseDetailsByGRN(GRNNumber, FinancialYear));
        }

        public async Task<HeadOfficePurchaseHeaderVM> GetItemPurchaseDetail(GetSaleDetailParameters queryParameters)
        {
            return _mapper.Map<HeadOfficePurchaseHeaderVM>(await _headerRepo.GetItemPurchaseDetailOptimized(queryParameters));
        }

        #endregion

        #region HEADOFFICE PURCHASE RETURN METHODS
        public async Task<HeadOfficePurchaseReturnHeaderVM?> InsertHeadOfficePurchaseReturn(HeadOfficePurchaseReturnHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            if (Entity.IsIncentiveApplicable == Constants.NO)
            {
                foreach (var item in _Entity.Transactions)
                {
                    item.SalesmanCommission = 0;
                    item.EarlyPaymentDiscount = 0;
                    item.RebateDiscount = 0;
                    item.SpecialDiscount = 0;
                    item.SlabDiscount = 0;
                    item.SellInIncentive = 0;
                    item.SellOutIncentive = 0;
                    item.QuarterDiscount = 0;
                    item.TourDiscount = 0;
                    item.Other1 = 0;
                    item.Other2 = 0;
                    item.Other3 = 0;
                    item.Other4 = 0;
                    item.Other5 = 0;
                    item.AnnualIncentive = 0;
                    item.HeadOfficeOverhead = 0;
                }
            }
            else
            {
                if (Entity.IncentiveNotApplicableReason == IncentiveType.AS_PER_SELECTED_DATE)
                {
                    _Entity = await _headerRepo.AddIncentivePolicyAccordingToDates(_Entity);
                }
                else if (Entity.IncentiveNotApplicableReason == IncentiveType.SAME_AS_ON_PURCHASE)
                {
                    if (Entity.PurchaseId == null || Entity.PurchaseId == 0)
                        throw new Exception("Please Add Purchase Number!");

                    _Entity = await _headerRepo.AddIncentivePolicyAccordingToPurchase(_Entity);
                }
            }

            return _mapper.Map<HeadOfficePurchaseReturnHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<HeadOfficePurchaseReturnHeaderVM?> UpdateHeadOfficePurchaseReturn(HeadOfficePurchaseReturnHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            if (Entity.IsIncentiveApplicable == Constants.NO)
            {
                foreach (var item in _Entity.Transactions)
                {
                    item.SalesmanCommission = 0;
                    item.EarlyPaymentDiscount = 0;
                    item.RebateDiscount = 0;
                    item.SpecialDiscount = 0;
                    item.SlabDiscount = 0;
                    item.SellInIncentive = 0;
                    item.SellOutIncentive = 0;
                    item.QuarterDiscount = 0;
                    item.TourDiscount = 0;
                    item.Other1 = 0;
                    item.Other2 = 0;
                    item.Other3 = 0;
                    item.Other4 = 0;
                    item.Other5 = 0;
                    item.AnnualIncentive = 0;
                    item.HeadOfficeOverhead = 0;
                }
            }
            else
            {
                if (Entity.IncentiveNotApplicableReason == IncentiveType.AS_PER_SELECTED_DATE)
                {
                    _Entity = await _headerRepo.AddIncentivePolicyAccordingToDates(_Entity);
                }
                else if (Entity.IncentiveNotApplicableReason == IncentiveType.SAME_AS_ON_PURCHASE)
                {
                    if (Entity.PurchaseId == null || Entity.PurchaseId == 0)
                        throw new Exception("Please Add Purchase Number!");

                    _Entity = await _headerRepo.AddIncentivePolicyAccordingToPurchase(_Entity);
                }
            }

            return _mapper.Map<HeadOfficePurchaseReturnHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<HeadOfficePurchaseReturnHeaderVM>> GetHeadOfficePurchaseReturn(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeadOfficePurchaseReturnHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<HeadOfficePurchaseReturnHeaderVM?> GetHeadOfficePurchaseReturnDetail(GetDetailParameters queryParameters)
        {
            return _mapper.Map<HeadOfficePurchaseReturnHeaderVM>(await _headerRepo.GetDetail(queryParameters));
        }

        public async Task<HeadOfficePurchaseReturnHeaderVM> GetPurchaseReturnDetailsByPUR(QueryParameters queryParameters)
        {
            return _mapper.Map<HeadOfficePurchaseReturnHeaderVM>(await _headerRepo.GetPurchaseReturnDetailsByPUR(queryParameters));
        }
        #endregion

        #region BRANCH ITEM ISSUE METHODS
        public async Task<BranchItemIssueHeaderVM?> InsertBranchItemIssue(BranchItemIssueHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<BranchItemIssueHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<BranchItemIssueHeaderVM?> UpdateBranchItemIssue(BranchItemIssueHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            if (!await _headerRepo.HeadOffice_ItemReceiveDuplicateChecker(Entity.TransactionNumber, Entity.BranchCode))
                throw new Exception("Item Issue is already received. You cannot edit this transaction!");

            //if (!string.IsNullOrEmpty(Entity.TrnId?.Trim()) && Entity.TrnId?.Trim() == TransactionType.SRN)
            //    throw new Exception("You cannot edit Item Issue which is created against Sale Return!");

            return _mapper.Map<BranchItemIssueHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<BranchItemIssueHeaderVM>> GetBranchItemIssue(QueryParameters queryParameters)
        {
            return _mapper.Map<List<BranchItemIssueHeaderVM>>(await _headerRepo.Get(queryParameters));
        }
        #endregion

        #region GODOWN STATUS SCREENS - REFUSE A SAVE BUILT FROM A DOCUMENT THE BRANCH HAS SINCE CHANGED
        //Sale Status, Sale Return Status and Item Receive Auto load their list once and save the lines exactly as
        //listed. A branch could edit or delete the sale / demand / return / issue while the godown screen was open,
        //and the godown then delivered the old lines (STM-1362, STM-1365). The list now carries a fingerprint of each
        //document's lines; the screen sends it back and the save is refused when the document no longer matches.
        //Only these screens send a stamp - every other caller of these saves is unaffected.

        private async Task EnsureGodownSourceUnchanged(string? SourceStamp, string SourceType, string? Number, string? BranchCode,
                                                       string? FinancialYear, string? StoreCode, IEnumerable<GodownSourceLine> SubmittedLines)
        {
            if (string.IsNullOrWhiteSpace(SourceStamp) || string.IsNullOrWhiteSpace(Number) || string.IsNullOrWhiteSpace(BranchCode) ||
                string.IsNullOrWhiteSpace(FinancialYear) || string.IsNullOrWhiteSpace(StoreCode))
                return;

            var (_exists, _headerStoreCode, _lines) = await _headerRepo.GetGodownSourceLines(SourceType, Number, BranchCode, FinancialYear);

            //A demand belongs to the godown on its header; sales, returns and issues are split per line
            var _linesOfThisGodown = SourceType == TransactionType.DMD
                ? (_headerStoreCode == StoreCode ? _lines : new List<GodownSourceLine>())
                : _lines.Where(x => x.StoreCode == StoreCode).ToList();

            if (_exists && GodownSourceStamp.Compute(_linesOfThisGodown) == SourceStamp)
                return;

            var _label = SourceType switch
            {
                TransactionType.DMD => "Demand",
                TransactionType.SRN => "Sale Return",
                TransactionType.ISS => "Issue",
                _ => "Sale"
            };

            var _changes = new List<string>();

            if (!_exists)
                _changes.Add("it has been deleted");
            else if (SourceType == TransactionType.DMD && _headerStoreCode != StoreCode)
                _changes.Add($"it was moved to godown {_headerStoreCode}");
            else
            {
                var _before = SubmittedLines.GroupBy(x => x.ItemCode).ToDictionary(x => x.Key, x => x.Sum(y => y.Quantity));
                var _now = _linesOfThisGodown.GroupBy(x => x.ItemCode).ToDictionary(x => x.Key, x => x.Sum(y => y.Quantity));

                foreach (var item in _before)
                {
                    if (!_now.TryGetValue(item.Key, out var _quantity))
                        _changes.Add(_lines.Any(x => x.ItemCode == item.Key) ? $"{item.Key} moved to another godown" : $"{item.Key} removed");
                    else if (_quantity != item.Value)
                        _changes.Add($"{item.Key} quantity {item.Value} → {_quantity}");
                }

                foreach (var item in _now.Where(x => !_before.ContainsKey(x.Key)))
                    _changes.Add($"{item.Key} added ({item.Value})");

                if (_changes.Count == 0)
                    _changes.Add("its items were changed");
            }

            var _summary = string.Join(", ", _changes.Take(5)) + (_changes.Count > 5 ? $" and {_changes.Count - 5} more" : "");

            throw new GodownSourceChangedException(
                $"{_label} # {Number} of branch {BranchCode} was changed after this screen was opened: {_summary}. " +
                "The list has been refreshed - please check it and try again.");
        }

        /// <summary>Sale Status → Issue / Resolve: the sale (INV) or demand (DMD) must still match the listed lines.</summary>
        private Task EnsureHeadOfficeIssueSourceUnchanged(HeadOfficeItemIssueHeaderVM Entity)
        {
            var _isDemand = !string.IsNullOrEmpty(Entity.IssueNumber);

            return EnsureGodownSourceUnchanged(
                Entity.SourceStamp,
                _isDemand ? TransactionType.DMD : TransactionType.INV,
                _isDemand ? Entity.IssueNumber : Entity.OrderNumber,
                Entity.BranchCode1,
                Entity.SourceYear ?? _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate),
                Entity.StoreCode,
                Entity.Transactions.Select(x => new GodownSourceLine(x.ItemCode ?? "", x.StoreCode ?? "", x.Quantity)));
        }

        /// <summary>Sale Return Status / Item Receive Auto → Receive: the sale return (SRN) or branch issue (ISS) must still match.</summary>
        public Task EnsureHeadOfficeReceiveSourceUnchanged(HeadOfficeItemReceiveHeaderVM Entity)
        {
            var _isSaleReturn = !string.IsNullOrEmpty(Entity.FromTransactionNumber);

            return EnsureGodownSourceUnchanged(
                Entity.SourceStamp,
                _isSaleReturn ? TransactionType.SRN : TransactionType.ISS,
                _isSaleReturn ? Entity.FromTransactionNumber : Entity.IssueNumber,
                Entity.BranchCode1,
                Entity.SourceYear ?? _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate),
                //Item Receive Auto leaves the header godown empty - its lines carry it
                Entity.StoreCode ?? Entity.Transactions.Select(x => x.StoreCode).FirstOrDefault(x => !string.IsNullOrEmpty(x)),
                Entity.Transactions.Select(x => new GodownSourceLine(x.ItemCode ?? "", x.StoreCode ?? "", x.Quantity)));
        }
        #endregion

        /// <summary>Head Office Sale / Issue rate checks are on unless the setting is explicitly "N".</summary>
        private async Task<bool> IsHeadOfficeSaleRateCheckEnabled()
        {
            return await _externalSystemRepo.GetKeyValue(Constants.IS_HO_SALE_RATE_CHECK_ENABLED_KEY) != Constants.NO;
        }

        #region HEADOFFICE ITEM ISSUE METHODS
        public async Task<HeadOfficeItemIssueHeaderVM?> InsertHeadOfficeItemIssue(HeadOfficeItemIssueHeaderVM Entity)
        {
            //One delivery per sale / demand per godown at a time - a second tab waits here, then the duplicate check below stops it
            await using var _lock = await _headerRepo.LockGodownDocument(HeadOfficeIssueLockKey(Entity));

            await EnsureHeadOfficeIssueSourceUnchanged(Entity);

            //Only the items on this issue - loading (and tracking) the whole item master with company and category
            //took most of the save time (21k+ items) and only the rates below are read
            var _itemDictionary = await _itemRepo.GetItemsDictionary(Entity.Transactions.Select(x => x.ItemCode).Distinct().ToList());

            #region Rate Updation
            var _isRateCheckEnabled = await IsHeadOfficeSaleRateCheckEnabled();

            foreach (var item in Entity.Transactions)
            {
                if (!_itemDictionary.ContainsKey(item.ItemCode))
                    throw new Exception($"Item {item.ItemCode} Not Found!");

                var requiredItem = _itemDictionary[item.ItemCode];

                var _isSalemanRateMissing = item.SalemanRate == 0 || item.SalemanRate == null;

                if (_isSalemanRateMissing && _isRateCheckEnabled)
                {
                    throw new Exception($"Cannot save this transaction because SM Rate is zero of Item {item.ItemCode}!");
                }

                //It will run for both Inv / Dmd
                //A line saved without an SM rate (checks off) has no price history to look up
                if (!_isSalemanRateMissing && requiredItem.SalemanRate != item.SalemanRate)
                {
                    var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode(item.ItemCode, item.SalemanRate, Entity.TransactionDate);
                    item.PurchaseRate = _previousRate.PurchaseRate;
                    item.SaleRate = _previousRate.RetailRate;
                    item.SalemanRate = _previousRate.SalemanRate;
                    item.FixRate = _previousRate.FixRate;
                    item.ActualRate = _previousRate.ActualRate;
                    item.HalafRate = _previousRate.HalafRate;

                    //Discount Rates
                    item.SalesmanCommission = _previousRate.SalesmanCommission ?? 0;
                    item.EarlyPaymentDiscount = _previousRate.EarlyPaymentDiscount ?? 0;
                    item.RebateDiscount = _previousRate.RebateDiscount ?? 0;
                    item.SpecialDiscount = _previousRate.SpecialDiscount ?? 0;
                    item.SlabDiscount = _previousRate.SlabDiscount ?? 0;
                    item.SellInIncentive = _previousRate.SellInIncentive ?? 0;
                    item.QuarterDiscount = _previousRate.QuarterDiscount ?? 0;
                    item.TourDiscount = _previousRate.TourDiscount ?? 0;
                    item.SellOutIncentive = _previousRate.SellOutIncentive ?? 0;
                    item.Other1 = _previousRate.Other1 ?? 0;
                    item.Other2 = _previousRate.Other2 ?? 0;
                    item.Other3 = _previousRate.Other3 ?? 0;
                    item.Other4 = _previousRate.Other4 ?? 0;
                    item.Other5 = _previousRate.Other5 ?? 0;
                    item.AnnualIncentive = _previousRate.AnnualIncentive ?? 0;
                    item.HeadOfficeOverhead = _previousRate.HeadOfficeOverhead ?? 0;

                    // These are not Required in Head Office Item Issue
                    //item.CashCommission = requiredItem.CashCommision;
                    //item.FixCommission = requiredItem.FixCommision;

                }
                //We dont need to update rates because rates are already save in Sale Voucher
                //else
                //{
                //    item.PurchaseRate = requiredItem.PurchaseRate;
                //    item.SaleRate = requiredItem.RetailRate;
                //    item.SalemanRate = requiredItem.SalemanRate;
                //    item.FixRate = requiredItem.FixRate;
                //    item.ActualRate = requiredItem.ActualRate;
                //    item.HalafRate = requiredItem.HalafRate;

                //    //Discount Rates
                //    item.EarlyPaymentDiscount = requiredItem.EarlyPaymentDiscount ?? 0;
                //    item.SpecialDiscount = requiredItem.SpecialDiscount ?? 0;
                //    item.SlabDiscount = requiredItem.SlabDiscount ?? 0;
                //    item.SellInIncentive = requiredItem.SellInIncentive ?? 0;
                //    item.SellOutIncentive = requiredItem.SellOutIncentive ?? 0;
                //    item.Other1 = requiredItem.Other1 ?? 0;
                //    item.Other2 = requiredItem.Other2 ?? 0;
                //    item.AnnualIncentive = requiredItem.AnnualIncentive ?? 0;
                //    item.HeadOfficeOverhead = requiredItem.HeadOfficeOverhead ?? 0;

                //    item.CashCommission = requiredItem.CashCommision;
                //    item.FixCommission = requiredItem.FixCommision;
                //}

                //If Item is Against Demand then we need to add DiscountRates
                else if (!string.IsNullOrEmpty(Entity.IssueNumber) && requiredItem.SalemanRate == item.SalemanRate)
                {
                    item.PurchaseRate = requiredItem.PurchaseRate;
                    item.SaleRate = requiredItem.RetailRate;
                    item.SalemanRate = requiredItem.SalemanRate;
                    item.FixRate = requiredItem.FixRate;
                    item.ActualRate = requiredItem.ActualRate;
                    item.HalafRate = requiredItem.HalafRate;

                    //Discount Rates
                    item.SalesmanCommission = requiredItem.SalesmanCommission ?? 0;
                    item.EarlyPaymentDiscount = requiredItem.EarlyPaymentDiscount ?? 0;
                    item.RebateDiscount = requiredItem.RebateDiscount ?? 0;
                    item.SpecialDiscount = requiredItem.SpecialDiscount ?? 0;
                    item.SlabDiscount = requiredItem.SlabDiscount ?? 0;
                    item.SellInIncentive = requiredItem.SellInIncentive ?? 0;
                    item.QuarterDiscount = requiredItem.QuarterDiscount ?? 0;
                    item.TourDiscount = requiredItem.TourDiscount ?? 0;
                    item.SellOutIncentive = requiredItem.SellOutIncentive ?? 0;
                    item.Other1 = requiredItem.Other1 ?? 0;
                    item.Other2 = requiredItem.Other2 ?? 0;
                    item.Other3 = requiredItem.Other3 ?? 0;
                    item.Other4 = requiredItem.Other4 ?? 0;
                    item.Other5 = requiredItem.Other5 ?? 0;
                    item.AnnualIncentive = requiredItem.AnnualIncentive ?? 0;
                    item.HeadOfficeOverhead = requiredItem.HeadOfficeOverhead ?? 0;
                }
            }
            #endregion

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            if ((Entity.IssueNumber != null || Entity.OrderNumber != null) && Entity.BranchCode1 != null &&
                !await _headerRepo.HeadOffice_ItemIssueDuplicateChecker(Entity.IssueNumber, Entity.OrderNumber, Entity.BranchCode1, Entity.StoreCode))
                throw new GodownAlreadySavedException(
                    $"{(string.IsNullOrEmpty(Entity.IssueNumber) ? "Sale" : "Demand")} # {(string.IsNullOrEmpty(Entity.IssueNumber) ? Entity.OrderNumber : Entity.IssueNumber)} " +
                    $"of branch {Entity.BranchCode1} has already been delivered from this godown (possibly from another tab or by another user). Nothing was saved.");

            var _stockEntities = _Entity.Transactions
                .GroupBy(x => new { x.ItemCode, x.StoreCode })
                .Select(x => new ItemStockCheckingVM
                {
                    ItemCode = x.Key.ItemCode,
                    Quantity = x.Sum(x => x.Quantity),
                    StoreCode = x.Key.StoreCode
                })
                .ToDictionary(x => x.ItemCode + x.StoreCode);

            await _itemRepo.StockChecking(_stockEntities, Entity.BranchCode, Entity.TransactionDate);

            var _result = _mapper.Map<HeadOfficeItemIssueHeaderVM>(await _headerRepo.Insert(_Entity));

            #region UpdateSerialNumber

            var type = string.IsNullOrEmpty(Entity.IssueNumber) ? TransactionType.INV : TransactionType.DMD;

            var existingEntity = await _headerRepo.GetRequiredTransaction(Entity.OrderNumber, Entity.BranchCode1, _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate), type);
            //OLD LOGIC
            //if(existingEntity != null)
            //{
            //    if (existingEntity.Transactions.Count > 0)
            //    {
            //        foreach (var item in existingEntity.Transactions)
            //        {
            //            var requiredItem = _Entity.Transactions.Where(x => x.ItemCode == item.ItemCode && x.StoreCode == item.StoreCode).FirstOrDefault();

            //            if (requiredItem != null && requiredItem.SerialNumbers != null)
            //            {
            //                item.SerialNumbers = requiredItem.SerialNumbers;
            //            }
            //        }
            //    }

            //    if (existingEntity.Details.Count > 0)
            //    {
            //        foreach (var item in existingEntity.Details)
            //        {
            //            var requiredItem = _Entity.Transactions.Where(x => x.ItemCode == item.ItemCode && x.StoreCode == item.StoreCode).FirstOrDefault();

            //            if (requiredItem != null && requiredItem.SerialNumbers != null)
            //            {
            //                item.SerialNumbers = requiredItem.SerialNumbers;
            //            }
            //        }
            //    }

            //    existingEntity.ModifiedBy = Constants.ERP_SOFTWARE + " - " + Entity.UserName;

            //    await _headerRepo.Update(existingEntity);
            //}

            if (existingEntity != null)
            {
                // ===============================
                // Build lookup from incoming entity
                // ===============================
                var incomingLookup = _Entity.Transactions
                    .Where(x => x.SerialNumbers != null)
                    .GroupBy(x => new { x.ItemCode, x.StoreCode })
                    .ToDictionary(
                        g => g.Key,
                        g => new Queue<Transaction>(g)
                    );

                // ===============================
                // Update Transactions
                // ===============================
                foreach (var existingTransaction in existingEntity.Transactions)
                {
                    var key = new
                    {
                        existingTransaction.ItemCode,
                        existingTransaction.StoreCode
                    };

                    if (incomingLookup.TryGetValue(key, out var queue) && queue.Count > 0)
                    {
                        var matchedIncoming = queue.Dequeue();
                        existingTransaction.SerialNumbers = matchedIncoming.SerialNumbers;
                    }
                }

                // ===============================
                // Update Details
                // ===============================
                foreach (var detail in existingEntity.Details)
                {
                    var key = new
                    {
                        detail.ItemCode,
                        detail.StoreCode
                    };

                    if (incomingLookup.TryGetValue(key, out var queue) && queue.Count > 0)
                    {
                        var matchedIncoming = queue.Dequeue();
                        detail.SerialNumbers = matchedIncoming.SerialNumbers;
                    }
                }

                // ===============================
                // Audit Info
                // ===============================
                existingEntity.ModifiedBy =
                    Constants.ERP_SOFTWARE + " - " + Entity.UserName;

                await _headerRepo.Update(existingEntity);
            }
            #endregion

            return _result;
        }

        public async Task<HeadOfficeItemIssueHeaderVM?> UpdateHeadOfficeItemIssue(HeadOfficeItemIssueHeaderVM Entity)
        {
            await EnsureHeadOfficeIssueSourceUnchanged(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            if (!await _headerRepo.Branch_ItemReceiveDuplicateChecker(Entity.TransactionNumber, Entity.BranchCode1))
                throw new Exception("Item Received is already added against this Item Issue. You cannot edit this transaction!");

            var _result = _mapper.Map<HeadOfficeItemIssueHeaderVM>(await _headerRepo.Update(_Entity));

            #region UpdateSerialNumber

            var type = string.IsNullOrEmpty(Entity.IssueNumber) ? TransactionType.INV : TransactionType.DMD;

            var existingEntity = await _headerRepo.GetRequiredTransaction(Entity.OrderNumber, Entity.BranchCode1, _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate), type);

            if (existingEntity != null)
            {
                // ===============================
                // Build lookup from incoming entity
                // ===============================
                var incomingLookup = _Entity.Transactions
                    .Where(x => x.SerialNumbers != null)
                    .GroupBy(x => new { x.ItemCode, x.StoreCode })
                    .ToDictionary(
                        g => g.Key,
                        g => new Queue<Transaction>(g)
                    );

                // ===============================
                // Update Transactions
                // ===============================
                foreach (var existingTransaction in existingEntity.Transactions)
                {
                    var key = new
                    {
                        existingTransaction.ItemCode,
                        existingTransaction.StoreCode
                    };

                    if (incomingLookup.TryGetValue(key, out var queue) && queue.Count > 0)
                    {
                        var matchedIncoming = queue.Dequeue();
                        existingTransaction.SerialNumbers = matchedIncoming.SerialNumbers;
                    }
                }

                // ===============================
                // Update Details
                // ===============================
                foreach (var detail in existingEntity.Details)
                {
                    var key = new
                    {
                        detail.ItemCode,
                        detail.StoreCode
                    };

                    if (incomingLookup.TryGetValue(key, out var queue) && queue.Count > 0)
                    {
                        var matchedIncoming = queue.Dequeue();
                        detail.SerialNumbers = matchedIncoming.SerialNumbers;
                    }
                }

                // ===============================
                // Audit Info
                // ===============================
                existingEntity.ModifiedBy =
                    Constants.ERP_SOFTWARE + " - " + Entity.UserName;

                await _headerRepo.Update(existingEntity);
            }
            #endregion

            return _result;
        }

        public async Task<List<HeadOfficeItemIssueHeaderVM>> GetHeadOfficeItemIssue(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeadOfficeItemIssueHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<dynamic> GetItemSaleStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear)
        {
            return await _headerRepo.GetItemSaleStatus_HeadOffice(From, To, Type, Search, StoreCode, FinancialYear);
        }

        #endregion

        #region HEADOFFICE ITEM RECEIVE METHODS
        public async Task<HeadOfficeItemReceiveHeaderVM?> InsertHeadOfficeItemReceive(HeadOfficeItemReceiveHeaderVM Entity)
        {
            //One receive per branch issue / sale return at a time (the sale return controller already holds it - re-entrant)
            await using var _lock = await LockHeadOfficeReceive(Entity);

            await EnsureHeadOfficeReceiveSourceUnchanged(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            await EnsureHeadOfficeReceiveNotDuplicate(Entity);

            return _mapper.Map<HeadOfficeItemReceiveHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        /// <summary>Takes the per-document save lock for a Head Office receive (sale return or branch issue). Dispose to release.</summary>
        public Task<IAsyncDisposable> LockHeadOfficeReceive(HeadOfficeItemReceiveHeaderVM Entity)
        {
            return _headerRepo.LockGodownDocument(HeadOfficeReceiveLockKey(Entity));
        }

        /// <summary>
        /// Refuses a second receive of the same sale return (per godown) or branch issue. The sale return controller calls
        /// it before it writes the branch issue, so a repeated receive no longer leaves an extra branch issue behind.
        /// </summary>
        public async Task EnsureHeadOfficeReceiveNotDuplicate(HeadOfficeItemReceiveHeaderVM Entity)
        {
            if (string.IsNullOrEmpty(Entity.BranchCode1))
                return;

            //Against a sale return. (Its IssueNumber is the branch issue written just before - always new.)
            if (!string.IsNullOrEmpty(Entity.FromTransactionNumber))
            {
                if (!await _headerRepo.HeadOffice_SaleReturnStatus_ItemReceiveDuplicateChecker(Entity.FromTransactionNumber, Entity.BranchCode1, Entity.StoreCode))
                    throw new GodownAlreadySavedException(
                        $"Sale Return # {Entity.FromTransactionNumber} of branch {Entity.BranchCode1} has already been received in this godown " +
                        "(possibly from another tab or by another user). Nothing was saved.");
                return;
            }

            //Against a branch issue
            if (!string.IsNullOrEmpty(Entity.IssueNumber) &&
                !await _headerRepo.HeadOffice_ItemReceiveDuplicateChecker(Entity.IssueNumber, Entity.BranchCode1))
                throw new GodownAlreadySavedException(
                    $"Issue # {Entity.IssueNumber} of branch {Entity.BranchCode1} has already been received " +
                    "(possibly from another tab or by another user). Nothing was saved.");
        }

        private static string? HeadOfficeReceiveLockKey(HeadOfficeItemReceiveHeaderVM Entity)
        {
            if (string.IsNullOrEmpty(Entity.BranchCode1))
                return null;

            //Sale return first: in the sale return flow IssueNumber is filled in with the new branch issue later on
            if (!string.IsNullOrEmpty(Entity.FromTransactionNumber))
                return $"REC|SRN|{Entity.BranchCode1}|{Entity.FromTransactionNumber}|{Entity.StoreCode}";

            if (!string.IsNullOrEmpty(Entity.IssueNumber))
                return $"REC|ISS|{Entity.BranchCode1}|{Entity.IssueNumber}";

            return null;
        }

        private static string? HeadOfficeIssueLockKey(HeadOfficeItemIssueHeaderVM Entity)
        {
            if (string.IsNullOrEmpty(Entity.BranchCode1))
                return null;

            if (!string.IsNullOrEmpty(Entity.IssueNumber))
                return $"ISS|DMD|{Entity.BranchCode1}|{Entity.IssueNumber}|{Entity.StoreCode}";

            if (!string.IsNullOrEmpty(Entity.OrderNumber))
                return $"ISS|INV|{Entity.BranchCode1}|{Entity.OrderNumber}|{Entity.StoreCode}";

            return null;
        }

        public async Task<HeadOfficeItemReceiveHeaderVM?> UpdateHeadOfficeItemReceive(HeadOfficeItemReceiveHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<HeadOfficeItemReceiveHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<HeadOfficeItemReceiveHeaderVM>> GetHeadOfficeItemReceive(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeadOfficeItemReceiveHeaderVM>>(await _headerRepo.Get(queryParameters));
        }
        public async Task<dynamic> GetItemReceiveAuto_HeadOffice(string Type, string Search, string StoreCode, string? FinancialYear)
        {
            return await _headerRepo.GetItemReceiveAuto_HeadOffice(Type, Search, StoreCode, FinancialYear);
        }

        public async Task<dynamic> GetItemSaleReturnStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear)
        {
            return await _headerRepo.GetItemSaleReturnStatus_HeadOffice(From, To, Type, Search, StoreCode, FinancialYear);
        }
        #endregion

        #region BRANCH ITEM RECEIVE METHODS
        public async Task<BranchItemReceiveHeaderVM?> InsertBranchItemReceive(BranchItemReceiveHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            if (Entity.IssueNumber != null && Entity.BranchCode != null &&
                !await _headerRepo.Branch_ItemReceiveDuplicateChecker(Entity.IssueNumber, Entity.BranchCode))
                throw new Exception($"Item Receive Already Added Against Issue # {Entity.IssueNumber}!");

            return _mapper.Map<BranchItemReceiveHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<BranchItemReceiveHeaderVM?> UpdateBranchItemReceive(BranchItemReceiveHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<BranchItemReceiveHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<BranchItemReceiveHeaderVM>> GetBranchItemReceive(QueryParameters queryParameters)
        {
            return _mapper.Map<List<BranchItemReceiveHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<dynamic> GetItemReceiveAuto_Branch(string Type, string Search, string BranchCode1, string? FinancialYear)
        {
            return await _headerRepo.GetItemReceiveAuto_Branch(Type, Search, BranchCode1, FinancialYear);
        }

        #endregion

        #region HEADOFFICE ITEM SALE METHODS
        public async Task<ICollection<Common.ViewModel.Header.LedgerVM>> GenerateLedgerEntriesForHeadOfficeSale(HeadOfficeItemSaleHeaderVM Entity)
        {
            Entity.Ledgers =
            [
                //Debit Side - REFERENCE CODE
                new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.ReferenceCode,
                    Description = Entity.Remarks,
                    DebitAmount = Entity.Total,
                    CreditAmount = 0,
                },

                //Credit Side - HEADOFFICE_SALES_ACCOUNT
                 new Common.ViewModel.Header.LedgerVM
                 {
                    AccountCode =  Accounts.HEADOFFICE_SALES_ACCOUNT,
                    ReferenceCode =  Entity.ReferenceCode,
                    Description = Entity.Remarks,
                    DebitAmount = 0,
                    CreditAmount = Entity.Total,
                 },
            ];

            return Entity.Ledgers;
        }

        public async Task<HeadOfficeItemSaleHeaderVM?> InsertHeadOfficeItemSale(HeadOfficeItemSaleHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForHeadOfficeSale(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            var _stockEntities = _Entity.Transactions
                .GroupBy(x => new { x.ItemCode, x.StoreCode })
                .Select(x => new ItemStockCheckingVM
                {
                    ItemCode = x.Key.ItemCode,
                    Quantity = x.Sum(x => x.Quantity),
                    StoreCode = x.Key.StoreCode
                })
                .ToDictionary(x => x.ItemCode + x.StoreCode);

            await _itemRepo.StockChecking(_stockEntities, Entity.BranchCode, Entity.TransactionDate);

            #region MRP CHECKING

            var itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();
            if (itemCodeList.Count == 0)
                throw new Exception("Item Count can not be Zero!");

            var _itemDictionary = await _itemRepo.GetItemsDictionary(itemCodeList);
            var _isRateCheckEnabled = await IsHeadOfficeSaleRateCheckEnabled();

            foreach (var item in Entity.Transactions)
            {
                if (!_itemDictionary.ContainsKey(item.ItemCode))
                    throw new Exception($"Item {item.ItemCode} Not Found!");

                if (!_isRateCheckEnabled)
                    continue;

                if (_itemDictionary[item.ItemCode].RetailRate != item.RetailRate && (item.RetailRate != item.SaleRate))
                {
                    throw new Exception($"Invalid MRP of Item {item.ItemCode}");
                }

                if (item.SalemanRate == null || item.SalemanRate == 0)
                {
                    throw new Exception($"Salesman Rate Cannot be zero of Item {item.ItemCode}. Please update the Saleman rate!");
                }

                if (_itemDictionary[item.ItemCode].ActualRate != item.ActualRate)
                {
                    throw new Exception($"Invalid Actual Rate of Item {item.ItemCode}");
                }

                if (_itemDictionary[item.ItemCode].PurchaseRate != item.PurchaseRate)
                {
                    throw new Exception($"Invalid PurchaseRate of Item {item.ItemCode}");
                }

                if (_itemDictionary[item.ItemCode].SalemanRate != item.SalemanRate)
                {
                    throw new Exception($"Invalid Saleman Rate of Item {item.ItemCode}");
                }
            }
            #endregion

            return _mapper.Map<HeadOfficeItemSaleHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<HeadOfficeItemSaleHeaderVM?> UpdateHeadOfficeItemSale(HeadOfficeItemSaleHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForHeadOfficeSale(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            var _stockEntities = _Entity.Transactions
               .GroupBy(x => new { x.ItemCode, x.StoreCode })
               .Select(x => new ItemStockCheckingVM
               {
                   ItemCode = x.Key.ItemCode,
                   Quantity = x.Sum(x => x.Quantity),
                   StoreCode = x.Key.StoreCode
               })
               .ToDictionary(x => x.ItemCode + x.StoreCode);

            return _mapper.Map<HeadOfficeItemSaleHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<HeadOfficeItemSaleHeaderVM>> GetHeadOfficeItemSale(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeadOfficeItemSaleHeaderVM>>(await _headerRepo.Get(queryParameters));
        }
        #endregion

        #region HEADOFFICE ITEM SALE RETURN METHODS
        public async Task<ICollection<Common.ViewModel.Header.LedgerVM>> GenerateLedgerEntriesForHeadOfficeSaleReturn(HeadOfficeItemSaleReturnHeaderVM Entity)
        {
            Entity.Ledgers =
            [
                //Debit Side - HEADOFFICE_SALES_ACCOUNT
                 new Common.ViewModel.Header.LedgerVM
                 {
                    AccountCode =  Accounts.HEADOFFICE_SALES_ACCOUNT,
                    ReferenceCode =  Entity.ReferenceCode,
                    Description = Entity.Remarks,
                    DebitAmount = Entity.Total,
                    CreditAmount = 0,
                 },
              
                //Credit Side - ReferenceCode
                  new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.ReferenceCode,
                    Description = Entity.Remarks,
                    DebitAmount = 0,
                    CreditAmount = Entity.Total,
                },
            ];

            return Entity.Ledgers;
        }

        public async Task<HeadOfficeItemSaleReturnHeaderVM?> InsertHeadOfficeItemSaleReturn(HeadOfficeItemSaleReturnHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForHeadOfficeSaleReturn(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<HeadOfficeItemSaleReturnHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<HeadOfficeItemSaleReturnHeaderVM?> UpdateHeadOfficeItemSaleReturn(HeadOfficeItemSaleReturnHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForHeadOfficeSaleReturn(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<HeadOfficeItemSaleReturnHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<HeadOfficeItemSaleReturnHeaderVM>> GetHeadOfficeItemSaleReturn(QueryParameters queryParameters)
        {
            return _mapper.Map<List<HeadOfficeItemSaleReturnHeaderVM>>(await _headerRepo.Get(queryParameters));
        }
        #endregion

        #region BRANCH ITEM DEMAND METHODS
        public async Task<BranchItemDemandHeaderVM?> InsertBranchItemDemand(BranchItemDemandHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<BranchItemDemandHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<BranchItemDemandHeaderVM?> UpdateBranchItemDemand(BranchItemDemandHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            var _existingEntity = await _headerRepo.GetTransactionByHeaderId(Entity.Id);

            if (_existingEntity == null)
            {
                throw new Exception("Demand Not Found!");
            }

            if (!await _headerRepo.HeadOffice_ItemIssueDuplicateChecker(Entity.TransactionNumber, Entity.TransactionNumber, Entity.BranchCode, _existingEntity.StoreCode))
                throw new Exception("Demand is already issued. You cannot edit this transaction!");

            return _mapper.Map<BranchItemDemandHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<BranchItemDemandHeaderVM>> GetBranchItemDemand(QueryParameters queryParameters)
        {
            return _mapper.Map<List<BranchItemDemandHeaderVM>>(await _headerRepo.Get(queryParameters));
        }
        #endregion

        #region BRANCH ITEM SALE METHODS

        public async Task<ICollection<Common.ViewModel.Header.LedgerVM>> GenerateLedgerEntriesForSale(BranchItemSaleHeaderVM Entity, string? Login_UserName)
        {
            Entity.Ledgers =
            [
                //Debit Side - REFERENCE CODE
                new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.ReferenceCode,
                    Description = Entity.CustomerName,
                    DebitAmount = Entity.Total - Entity.CardCharges,
                    CreditAmount = 0,
                },
            ];

            var _sales_tax = Entity.Transactions.Sum(x => x.TaxAmount);

            if (_sales_tax != 0)
            {
                //Credit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Accounts.HEADOFFICE_GST_SALES_ACCOUNT,
                    Description = Entity.ReferenceAccountName,
                    DebitAmount = 0,
                    CreditAmount = _sales_tax,
                });
            }

            // Credit Card Sale
            if (Entity.ReferenceCode.StartsWith(SaleCode.Cash_CreditCard))
            {
                var _employeeDetails = await _employeeRepo.GetEmployeeByCode(Entity.BranchCode, Entity.EmployeeCode, null);

                var _employeeCreditCardCode = _employeeDetails.GetType().GetProperty("CreditCardCode").GetValue(_employeeDetails, null);

                if (_employeeCreditCardCode == "" || _employeeCreditCardCode == null)
                {
                    throw new Exception($"Credit Card Code is not available of Employee - {Entity.EmployeeCode} ({_employeeDetails._employeeDetails.GetType().GetProperty("Name").GetValue(_employeeDetails, null)})");
                }

                //Debit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = _employeeCreditCardCode,
                    Description = Entity.Remarks,
                    DebitAmount = Entity.CardCharges,
                    CreditAmount = 0,
                });

                //Credit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Accounts.HEADOFFICE_SALES_ACCOUNT,
                    Description = Entity.CustomerName,
                    DebitAmount = 0,
                    CreditAmount = Entity.Total - _sales_tax,
                });
            }
            else // Cash Sale && Credit Sale
            {
                //Credit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Accounts.HEADOFFICE_SALES_ACCOUNT,
                    Description = Entity.CustomerName,
                    DebitAmount = 0,
                    CreditAmount = Entity.Total - _sales_tax,
                });
            }

            return Entity.Ledgers;
        }

        public async Task<BranchItemSaleHeaderVM?> InsertBranchItemSale(BranchItemSaleHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForSale(Entity, Entity.UserName);

            #region PRICE CHECKING
            var itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();
            if (itemCodeList.Count == 0)
                throw new Exception("Item Count can not be Zero!");

            var _itemDictionary = await _itemRepo.GetItemsDictionary(itemCodeList);

            foreach (var transaction in Entity.Transactions)
            {
                if (!_itemDictionary.ContainsKey(transaction.ItemCode))
                    throw new Exception($"Item {transaction.ItemCode} Not Found!");

                //SalesmanRate Check
                //If it is correct or not
                if (_itemDictionary[transaction.ItemCode].SalemanRate != transaction.SalemanRate)
                {
                    if (Entity.OrderNumber != null)
                    {
                        var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode(transaction.ItemCode, transaction.SalemanRate, Entity.TransactionDate);

                        if (_previousRate == null || _previousRate.SalemanRate != transaction.SalemanRate)
                        {
                            throw new Exception($"Invalid Salesman Rate of Item {transaction.ItemCode}");
                        }
                    }
                    else
                    {
                        throw new Exception($"Invalid Salesman Rate of Item {transaction.ItemCode}");
                    }
                }

                //MRP Rate Check
                //If it is correct or not
                if (_itemDictionary[transaction.ItemCode].RetailRate != transaction.RetailRate && (transaction.RetailRate != transaction.SaleRate))
                {
                    if (Entity.OrderNumber != null)
                    {
                        var requiredItem = _itemDictionary[transaction.ItemCode];

                        var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode_ForMRP(transaction.ItemCode, transaction.RetailRate, Entity.TransactionDate);

                        if (_previousRate == null || _previousRate.RetailRate != transaction.RetailRate)
                        {
                            throw new Exception($"Invalid MRP of Item {transaction.ItemCode}");
                        }
                    }
                    else
                    {
                        throw new Exception($"Invalid MRP of Item {transaction.ItemCode}");
                    }
                }

                if (transaction.SalemanRate == null || transaction.SalemanRate == 0)
                {
                    throw new Exception($"Salesman Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Salesman Rate!");
                }

                if (transaction.ActualRate == null || transaction.ActualRate == 0)
                {
                    throw new Exception($"Actual Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Actual Rate!");
                }
            }
            #endregion

            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Transactions)
            {
                if ((transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                    && (transaction.BMTurnoverPercentage_Part2 == null || transaction.BMTurnoverPercentage_Part2 == 0) //Restrict to not update on every update
                    )
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _data = _mapper.Map<Header>(Entity);

            _data.CreatedBy = Entity.UserName;

            return _mapper.Map<BranchItemSaleHeaderVM>(await _headerRepo.Insert(_data));
        }

        public async Task<BranchItemSaleHeaderVM?> UpdateBranchItemSale(BranchItemSaleHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            #region SALE SAVED WITH MULTIPLE PAYMENT METHODS
            //This screen does not know payment methods. Saving such a sale from here would rebuild its advance as one cash
            //entry, and the repository update would clear every payment method the request does not carry - so it is blocked.
            //Checked first, before the ledger is built, so the user gets this message and not a "Cash Code" one.
            if (Entity.Id != 0)
            {
                var _savedSale = await _headerRepo.GetTransactionByHeaderId(Entity.Id);

                if (_savedSale != null && HasPaymentMethods(_savedSale.CashPaymentDetail, _savedSale.ChequePaymentDetail, _savedSale.OnlinePaymentDetail, _savedSale.CreditCardPaymentDetail))
                {
                    throw new Exception("This sale was saved with multiple payment methods and cannot be edited from this screen.");
                }
            }
            #endregion

            //Lines the godown has already issued may not be changed any more. Checked before
            //anything is written so a rejected edit leaves nothing behind.
            await EnsureIssuedLinesAreUnchanged(Entity.TransactionNumber, Entity.BranchCode,
                                                _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate),
                                                Entity.Transactions);

            Entity.Ledgers = await GenerateLedgerEntriesForSale(Entity, Entity.UserName);

            //Not Need in Update Case
            //It causing error in case of update store after SM is update
            //If Sale is not Added from Sale Order then it will not check the previous rate

            //#region PRICE CHECKING

            //var itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();
            //if (itemCodeList.Count == 0)
            //    throw new Exception("Item Count can not be Zero!");

            //var _itemDictionary = await _itemRepo.GetItemsDictionary(itemCodeList);

            //foreach (var transaction in Entity.Transactions)
            //{
            //    if (!_itemDictionary.ContainsKey(transaction.ItemCode))
            //        throw new Exception($"Item {transaction.ItemCode} Not Found!");

            //    //SalesmanRate Check
            //    //If it is correct or not
            //    if (_itemDictionary[transaction.ItemCode].SalemanRate != transaction.SalemanRate)
            //    {
            //        if (Entity.OrderNumber != null)
            //        {
            //            var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode(transaction.ItemCode, transaction.SalemanRate, Entity.TransactionDate);

            //            if (_previousRate == null || _previousRate.SalemanRate != transaction.SalemanRate)
            //            {
            //                throw new Exception($"Invalid Salesman Rate of Item {transaction.ItemCode}. Try to remove this item and add it again!");
            //            }
            //        }
            //        else
            //        {
            //            throw new Exception($"Invalid Salesman Rate of Item {transaction.ItemCode}. Try to remove this item and add it again!");
            //        }
            //    }

            //    //MRP Rate Check
            //    //If it is correct or not
            //    if (_itemDictionary[transaction.ItemCode].RetailRate != transaction.RetailRate && (transaction.RetailRate != transaction.SaleRate))
            //    {
            //        if (Entity.OrderNumber != null)
            //        {
            //            var requiredItem = _itemDictionary[transaction.ItemCode];

            //            var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode_ForMRP(transaction.ItemCode, transaction.RetailRate, Entity.TransactionDate);

            //            if (_previousRate == null || _previousRate.RetailRate != transaction.RetailRate)
            //            {
            //                throw new Exception($"Invalid MRP of Item {transaction.ItemCode}. Try to remove this item and add it again!");
            //            }
            //        }
            //        else
            //        {
            //            throw new Exception($"Invalid MRP of Item {transaction.ItemCode}. Try to remove this item and add it again!");
            //        }
            //    }

            //    if (transaction.SalemanRate == null || transaction.SalemanRate == 0)
            //    {
            //        throw new Exception($"Salesman Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Salesman Rate!");
            //    }

            //    if (transaction.ActualRate == null || transaction.ActualRate == 0)
            //    {
            //        throw new Exception($"Actual Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Actual Rate!");
            //    }
            //}
            //#endregion

            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Transactions)
            {
                if ((transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                    && (transaction.BMTurnoverPercentage_Part2 == null || transaction.BMTurnoverPercentage_Part2 == 0) //Restrict to not update on every update
                    )
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _data = _mapper.Map<Header>(Entity);

            _data.ModifiedBy = Entity.UserName;

            return _mapper.Map<BranchItemSaleHeaderVM>(await _headerRepo.Update(_data));
        }

        public async Task<List<BranchItemSaleHeaderVM>> GetBranchItemSale(QueryParameters queryParameters)
        {
            return _mapper.Map<List<BranchItemSaleHeaderVM>>(await _headerRepo.GetItemSale(queryParameters));
        }

        public async Task<BranchItemSaleHeaderVM> GetItemSaleDetail(GetSaleDetailParameters queryParameters)
        {
            var _result = _mapper.Map<BranchItemSaleHeaderVM>(await _headerRepo.GetItemSaleDetailOptimized(queryParameters));

            await MarkIssuedLines(_result?.TransactionNumber, _result?.BranchCode, queryParameters.TransactionYear, _result?.Transactions);

            return _result;
        }

        #region ITEM ISSUE LOCK (SALE)

        /// <summary>
        /// Item/store codes reach us trimmed from the view models but raw from the issue rows,
        /// and an absent code can arrive as either null or "". Normalising both sides keeps a
        /// stray space from reading as "this line changed" and blocking a valid edit.
        /// </summary>
        private static string NormalizeCode(string? Code) => (Code ?? "").Trim();

        /// <summary>
        /// Blocks edits to invoice lines Head Office has already issued from a godown.
        ///
        /// Compared per (ItemCode, StoreCode) rather than per invoice, because one invoice can
        /// draw from several godowns and only the godowns that actually issued should lock.
        /// Quantity must match exactly - the godown's pending list matches an issue to an
        /// invoice line on exact quantity, so raising a delivered line's quantity would flip it
        /// back to "not delivered" and get the whole lot issued a second time.
        /// </summary>
        private async Task EnsureIssuedLinesAreUnchanged(string? TransactionNumber, string? BranchCode, string? TransactionYear,
                                                         ICollection<BranchItemSaleDetailVM>? IncomingLines)
        {
            if (string.IsNullOrEmpty(TransactionNumber) || string.IsNullOrEmpty(BranchCode) || string.IsNullOrEmpty(TransactionYear))
                return;

            var _issuedLines = await _headerRepo.GetIssuedQuantitiesAgainstSale(TransactionNumber, BranchCode, TransactionYear);

            if (_issuedLines.Count == 0)
                return;

            foreach (var issuedLine in _issuedLines)
            {
                //Deleting the line, moving it to another godown or changing its quantity all
                //show up here as the new total no longer matching what was issued.
                var _newQuantity = IncomingLines?
                                    .Where(x => NormalizeCode(x.ItemCode) == NormalizeCode(issuedLine.ItemCode)
                                             && NormalizeCode(x.StoreCode) == NormalizeCode(issuedLine.StoreCode))
                                    .Sum(x => x.Quantity) ?? 0;

                if (_newQuantity != issuedLine.Quantity)
                    throw new Exception($"Item {issuedLine.ItemCode} is already issued from GD {issuedLine.StoreCode} (Issue # {issuedLine.IssueNumbers}). You cannot change or remove this item!");
            }
        }

        /// <summary>
        /// Flags the lines a godown has already issued so the screen can lock them before the
        /// user starts typing. Shares <see cref="IHeaderRepo.GetIssuedQuantitiesAgainstSale"/>
        /// with the update guard so the two can never disagree.
        /// </summary>
        private async Task MarkIssuedLines(string? TransactionNumber, string? BranchCode, string? TransactionYear,
                                           ICollection<BranchItemSaleDetailVM>? Lines)
        {
            if (Lines == null || Lines.Count == 0
                || string.IsNullOrEmpty(TransactionNumber) || string.IsNullOrEmpty(BranchCode) || string.IsNullOrEmpty(TransactionYear))
                return;

            var _issuedLines = await _headerRepo.GetIssuedQuantitiesAgainstSale(TransactionNumber, BranchCode, TransactionYear);

            if (_issuedLines.Count == 0)
                return;

            foreach (var line in Lines)
            {
                var _issuedLine = _issuedLines.FirstOrDefault(x => NormalizeCode(x.ItemCode) == NormalizeCode(line.ItemCode)
                                                               && NormalizeCode(x.StoreCode) == NormalizeCode(line.StoreCode));

                if (_issuedLine == null)
                    continue;

                line.IsIssued = true;
                line.IssueNumber = _issuedLine.IssueNumbers;
            }
        }

        #endregion

        #endregion

        #region SALE PAYMENT METHODS

        /// <summary>
        /// True when a sale holds any payment method (cash / cheque / online / credit card details).
        /// </summary>
        private static bool HasPaymentMethods(SaleTypeHeaderVM? Cash, SaleTypeHeaderVM? Cheque, SaleTypeHeaderVM? Online, SaleTypeHeaderVM? CreditCard)
            => Cash != null || Cheque != null || Online != null || CreditCard != null;

        #endregion

        #region BRANCH ITEM CASH SALE METHODS
        public async Task<ICollection<Common.ViewModel.Header.LedgerVM>> GenerateLedgerEntriesForCashSale(BranchItemCashSaleHeaderVM Entity, string? Login_UserName)
        {
            var _sales_tax = Entity.Transactions.Sum(x => x.TaxAmount);

            Entity.Ledgers =
            [
                //Credit Side
                new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Accounts.HEADOFFICE_SALES_ACCOUNT,
                    Description = Entity.CustomerName,
                    DebitAmount = 0,
                    CreditAmount = Entity.Total - _sales_tax,
                }
            ];

            if (_sales_tax != 0)
            {
                //Credit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Accounts.HEADOFFICE_GST_SALES_ACCOUNT,
                    Description = Entity.ReferenceAccountName,
                    DebitAmount = 0,
                    CreditAmount = _sales_tax,
                });
            }

            if (Entity.CashPaymentDetail != null && Entity.CashPaymentDetail.Amount > 0)
            {
                //Debit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.CashPaymentDetail.AccountCode,
                    Description = Entity.CustomerName,
                    DebitAmount = Entity.CashPaymentDetail.Amount ?? 0,
                    CreditAmount = 0,
                });
            }

            if (Entity.ChequePaymentDetail != null && Entity.ChequePaymentDetail.Amount > 0)
            {

                foreach (var chequePaymentDetail in Entity.ChequePaymentDetail.SaleTypeDetails)
                {
                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = chequePaymentDetail.AccountCode,
                        //Each cheque entry's own number - without it two equal cheques into the same account give identical
                        //rows, and the ledger update then collapses them into one (Debit & Credit no longer equal).
                        Description = Entity.CustomerName + " - CHQ # " + chequePaymentDetail.ChequeNumber,
                        DebitAmount = chequePaymentDetail.Amount ?? 0,
                        CreditAmount = 0,
                    });
                }

                ////Debit Side
                //Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                //{
                //    AccountCode = Entity.ChequePaymentDetail.AccountCode,
                //    Description = Entity.CustomerName,
                //    DebitAmount = Entity.ChequePaymentDetail.Amount ?? 0,
                //    CreditAmount = 0,
                //});
            }

            if (Entity.CreditCardPaymentDetail != null && Entity.CreditCardPaymentDetail.Amount > 0)
            {
                var _employeeDetails = await _employeeRepo.GetEmployeeByCode(Entity.BranchCode, Entity.EmployeeCode, null);

                var _employeeCreditCardCode = _employeeDetails.GetType().GetProperty("CreditCardCode").GetValue(_employeeDetails, null);

                if (_employeeCreditCardCode == "" || _employeeCreditCardCode == null)
                {
                    throw new Exception($"Credit Card Code is not available of Employee - {Entity.EmployeeCode} ({_employeeDetails._employeeDetails.GetType().GetProperty("Name").GetValue(_employeeDetails, null)})");
                }

                foreach (var creditCardPaymentDetail in Entity.CreditCardPaymentDetail.SaleTypeDetails)
                {
                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = creditCardPaymentDetail.AccountCode,
                        Description = Entity.CustomerName + " - TID # " + creditCardPaymentDetail.TransactionId,
                        DebitAmount = creditCardPaymentDetail.Amount - Math.Round(((creditCardPaymentDetail.Amount * creditCardPaymentDetail.CardChargesPercentage) / 100) ?? 0) ?? 0,
                        CreditAmount = 0,
                    });

                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = _employeeCreditCardCode,
                        //Each card entry's own TID - the header TID joins all of them, which made the charge rows of
                        //two equal card payments identical, and the ledger update then collapsed them into one.
                        Description = Entity.Remarks + " - TID # " + creditCardPaymentDetail.TransactionId,
                        DebitAmount = Math.Round(((creditCardPaymentDetail.Amount * creditCardPaymentDetail.CardChargesPercentage) / 100) ?? 0),
                        CreditAmount = 0,
                    });
                }

                ////Debit Side
                //Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                //{
                //    AccountCode = Entity.CreditCardPaymentDetail.AccountCode,
                //    Description = Entity.CustomerName + " - TID # " + Entity.CreditCardPaymentDetail.TransactionId,
                //    DebitAmount = Entity.CreditCardPaymentDetail.Amount - Entity.CardCharges ?? 0,
                //    CreditAmount = 0,
                //});

                ////Debit Side
                //Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                //{
                //    AccountCode = _employeeCreditCardCode,
                //    Description = Entity.Remarks + " - TID # " + Entity.CreditCardPaymentDetail.TransactionId,
                //    DebitAmount = Entity.CardCharges,
                //    CreditAmount = 0,
                //});
            }

            if (Entity.OnlinePaymentDetail != null && Entity.OnlinePaymentDetail.Amount > 0)
            {
                foreach (var onlinePaymentDetail in Entity.OnlinePaymentDetail.SaleTypeDetails)
                {
                    //Debit Side
                    Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                    {
                        AccountCode = onlinePaymentDetail.AccountCode,
                        Description = Entity.CustomerName + " - TID # " + onlinePaymentDetail.TransactionId,
                        DebitAmount = onlinePaymentDetail.Amount ?? 0,
                        CreditAmount = 0,
                    });
                }

                ////Debit Side
                //Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                //{
                //    AccountCode = Entity.OnlinePaymentDetail.AccountCode,
                //    Description = Entity.CustomerName + " - TID # " + Entity.OnlinePaymentDetail.TransactionId,
                //    DebitAmount = Entity.OnlinePaymentDetail.Amount ?? 0,
                //    CreditAmount = 0,
                //});
            }

            if (Entity.TemporaryPaymentDetail != null && Entity.TemporaryPaymentDetail.Amount > 0)
            {
                //Debit Side
                Entity.Ledgers.Add(new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.TemporaryPaymentDetail.AccountCode,
                    Description = Entity.CustomerName,
                    DebitAmount = Entity.TemporaryPaymentDetail.Amount ?? 0,
                    CreditAmount = 0,
                });
            }

            return Entity.Ledgers;
        }

        public async Task<BranchItemCashSaleVM?> InsertBranchItemCashSale(BranchItemCashSaleHeaderVM Entity)
        {
            BranchItemCashSaleVM response = new BranchItemCashSaleVM();

            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForCashSale(Entity, Entity.UserName);

            #region PRICE CHECKING

            var itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();
            if (itemCodeList.Count == 0)
                throw new Exception("Item Count can not be Zero!");

            var _itemDictionary = await _itemRepo.GetItemsDictionary(itemCodeList);

            foreach (var transaction in Entity.Transactions)
            {
                if (!_itemDictionary.ContainsKey(transaction.ItemCode))
                    throw new Exception($"Item {transaction.ItemCode} Not Found!");

                //SalesmanRate Check
                //If it is correct or not
                if (_itemDictionary[transaction.ItemCode].SalemanRate != transaction.SalemanRate)
                {
                    if (Entity.OrderNumber != null)
                    {
                        var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode(transaction.ItemCode, transaction.SalemanRate, Entity.TransactionDate);

                        if (_previousRate == null || _previousRate.SalemanRate != transaction.SalemanRate)
                        {
                            throw new Exception($"Invalid Salesman Rate of Item {transaction.ItemCode}. Try to remove this item and add it again!");
                        }
                    }
                    else
                    {
                        throw new Exception($"Invalid Salesman Rate of Item {transaction.ItemCode}. Try to remove this item and add it again!");
                    }
                }

                //MRP Rate Check
                //If it is correct or not
                if (_itemDictionary[transaction.ItemCode].RetailRate != transaction.RetailRate && (transaction.RetailRate != transaction.SaleRate))
                {
                    if (Entity.OrderNumber != null)
                    {
                        var requiredItem = _itemDictionary[transaction.ItemCode];

                        var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode_ForMRP(transaction.ItemCode, transaction.RetailRate, Entity.TransactionDate);

                        if (_previousRate == null || _previousRate.RetailRate != transaction.RetailRate)
                        {
                            throw new Exception($"Invalid MRP of Item {transaction.ItemCode}. Try to remove this item and add it again!");
                        }
                    }
                    else
                    {
                        throw new Exception($"Invalid MRP of Item {transaction.ItemCode}. Try to remove this item and add it again!");
                    }
                }

                if (transaction.SalemanRate == null || transaction.SalemanRate == 0)
                {
                    throw new Exception($"Salesman Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Salesman Rate!");
                }

                if (transaction.ActualRate == null || transaction.ActualRate == 0)
                {
                    throw new Exception($"Actual Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Actual Rate!");
                }
            }
            #endregion

            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Transactions)
            {
                if ((transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                    && (transaction.BMTurnoverPercentage_Part2 == null || transaction.BMTurnoverPercentage_Part2 == 0) //Restrict to not update on every update
                    )
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _data = _mapper.Map<Header>(Entity);

            _data.CreatedBy = Entity.UserName;

            var _result = _mapper.Map<Header>(await _headerRepo.Insert(_data));

            #region Insert HO Payment

            if (_result.OnlinePaymentDetail != null && _result.OnlinePaymentDetail.Amount > 0)
            {
                foreach (var onlinePaymentDetail in _result.OnlinePaymentDetail.SaleTypeDetails)
                {
                    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                    {
                        BranchCode = Entity.BranchCode,
                        Branch_CreditCode = onlinePaymentDetail.AccountCode,
                        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                        HeadOffice_DebitCode = onlinePaymentDetail.ToBankName,
                        ReferenceTransactionId = _result.Id,
                        Remarks = $"ONLINE - PAYMENT PAID AGAINST INV # {_result.TransactionNumber}",
                        Total = onlinePaymentDetail.Amount ?? 0,
                        TransactionDate = Entity.TransactionDate,
                        TrnId = onlinePaymentDetail.TransactionId,
                        FromBankName = onlinePaymentDetail.FromBankName,
                        AccountTitle = onlinePaymentDetail.ChequeNumber,
                    };

                    var _addedVoucher = await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });

                    onlinePaymentDetail.ReferenceTransactionId = _addedVoucher.Id;

                    response.OnlinePaymentVouchers.Add(_addedVoucher);
                }
            }

            await _headerRepo.UpdateHeaderFieldsForCashSale(_result.Id, _result.OnlinePaymentDetail);

            //var _updatedResult = _mapper.Map<Header>(_result);

            //_updatedResult.ModifiedBy = Entity.UserName;

            //_result = _mapper.Map<BranchItemCashSaleHeaderVM>(await _headerRepo.Update(_updatedResult));

            //if (Entity.CreditCardPaymentDetail != null && Entity.CreditCardPaymentDetail.Amount > 0)
            //{
            //    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
            //    {
            //        BranchCode = Entity.BranchCode,
            //        Branch_CreditCode = Entity.CreditCardPaymentDetail.AccountCode,
            //        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
            //        HeadOffice_DebitCode = Entity.CreditCardPaymentDetail.ToBankName,
            //        ReferenceTransactionId = _result.Id,
            //        Remarks = $"CREDIT CARD - PAYMENT PAID AGAINST INV # {_result.TransactionNumber}",
            //        Total = Entity.CreditCardPaymentDetail.Amount ?? 0,
            //        TransactionDate = Entity.TransactionDate,
            //        TrnId = Entity.CreditCardPaymentDetail.TransactionId,
            //    };

            //    await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });
            //}

            #endregion

            response.Sale = _mapper.Map<BranchItemCashSaleHeaderVM>(_result);

            return response;
        }

        public async Task<BranchItemCashSaleVM?> UpdateBranchItemCashSale(BranchItemCashSaleHeaderVM Entity)
        {
            BranchItemCashSaleVM response = new BranchItemCashSaleVM();

            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            //Lines the godown has already issued may not be changed any more. Checked up front
            //so a rejected edit never reaches the automated CPV/CRV voucher handling below.
            await EnsureIssuedLinesAreUnchanged(Entity.TransactionNumber, Entity.BranchCode,
                                                _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate),
                                                Entity.Transactions);

            Entity.Ledgers = await GenerateLedgerEntriesForCashSale(Entity, Entity.UserName);

            #region PRICE CHECKING

            var itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();
            if (itemCodeList.Count == 0)
                throw new Exception("Item Count can not be Zero!");

            var _itemDictionary = await _itemRepo.GetItemsDictionary(itemCodeList);

            foreach (var transaction in Entity.Transactions)
            {
                if (!_itemDictionary.ContainsKey(transaction.ItemCode))
                    throw new Exception($"Item {transaction.ItemCode} Not Found!");

                //SalesmanRate Check
                //If it is correct or not
                if (_itemDictionary[transaction.ItemCode].SalemanRate != transaction.SalemanRate)
                {
                    var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode(transaction.ItemCode, transaction.SalemanRate, Entity.TransactionDate);

                    if (_previousRate == null || _previousRate.SalemanRate != transaction.SalemanRate)
                    {
                        throw new Exception($"Invalid Salesman Rate of Item {transaction.ItemCode}!");
                    }
                }

                //MRP Rate Check
                //If it is correct or not
                if (_itemDictionary[transaction.ItemCode].RetailRate != transaction.RetailRate && (transaction.RetailRate != transaction.SaleRate))
                {
                    var requiredItem = _itemDictionary[transaction.ItemCode];

                    var _previousRate = await _priceChangeRepo.GetItemPriceListByItemCode_ForMRP(transaction.ItemCode, transaction.RetailRate, Entity.TransactionDate);

                    if (_previousRate == null || _previousRate.RetailRate != transaction.RetailRate)
                    {
                        throw new Exception($"Invalid MRP of Item {transaction.ItemCode}!");
                    }
                }

                if (transaction.SalemanRate == null || transaction.SalemanRate == 0)
                {
                    throw new Exception($"Salesman Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Salesman Rate!");
                }

                if (transaction.ActualRate == null || transaction.ActualRate == 0)
                {
                    throw new Exception($"Actual Rate Cannot be zero of Item {transaction.ItemCode}. Please update the Actual Rate!");
                }
            }
            #endregion

            #region Set BM Turnover Part2
            var _branchDetails = await _branchRepo.GetBranchByCode(Entity.BranchCode);
            foreach (var transaction in Entity.Transactions)
            {
                if ((transaction.BMTurnoverPercentage_Part1 != null || transaction.BMTurnoverPercentage_Part1 != 0)
                    && (transaction.BMTurnoverPercentage_Part2 == null || transaction.BMTurnoverPercentage_Part2 == 0) //Restrict to not update on every update
                    )
                {
                    transaction.BMTurnoverPercentage_Part2 = _branchDetails.BMTurnoverPercentage_Part2;
                }
            }
            #endregion

            var _data = _mapper.Map<Header>(Entity);

            _data.ModifiedBy = Entity.UserName;

            #region UPDATE AUTOMATED CPV
            var _existingInvoiceDetails = await GetItemCashSaleDetail(new GetSaleDetailParameters
            {
                BranchCode = Entity.BranchCode,
                TransactionNumber = Entity.TransactionNumber,
                SaleType = SaleCode.Cash_Sales,
                TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate),
                UpOrDown = 0
            });

            var _BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE = await _externalSystemRepo.GetKeyValue(Constants.BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE);

            if (string.IsNullOrEmpty(_BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE))
                throw new Exception("BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE KEY NOT FOUND!");

            var paymentAccountsForSale = JsonConvert.DeserializeObject<List<PaymentAccount>>(_BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE);

            if (paymentAccountsForSale == null)
                throw new Exception("BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE KEY NOT FOUND!");

            List<Header> _existingOnlinePaymentVouchers = new();
            List<Header> _creditCardPaymentVouchers = new();

            //Case 1: BEFORE OnlinePaymentDetail was Empty But Now User Add OnlinePayment Details
            if (_existingInvoiceDetails.OnlinePaymentDetail == null && Entity.OnlinePaymentDetail != null)
            {
                #region Add Newly Added Vouchers
                var _newlyAddedPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.Where(x => x.ReferenceTransactionId == null);

                foreach (var onlinePaymentDetail in _newlyAddedPaymentDetail)
                {
                    HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                    {
                        BranchCode = Entity.BranchCode,
                        Branch_CreditCode = onlinePaymentDetail.AccountCode,
                        Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                        HeadOffice_DebitCode = onlinePaymentDetail.ToBankName,
                        ReferenceTransactionId = Entity.Id,
                        Remarks = $"ONLINE - PAYMENT PAID AGAINST INV # {Entity.TransactionNumber}",
                        Total = onlinePaymentDetail.Amount ?? 0,
                        TransactionDate = Entity.TransactionDate,
                        TrnId = onlinePaymentDetail.TransactionId,
                        FromBankName = onlinePaymentDetail.FromBankName,
                        AccountTitle = onlinePaymentDetail.ChequeNumber,
                    };

                    var _addedVoucher = await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });

                    onlinePaymentDetail.ReferenceTransactionId = _addedVoucher.Id;

                    response.OnlinePaymentVouchers.Add(_addedVoucher);
                }
                #endregion
            }

            //Case 2: BEFORE OnlinePaymentDetail was Present But Now User made OnlinePaymentDetail Empty
            if (_existingInvoiceDetails.OnlinePaymentDetail != null && Entity.OnlinePaymentDetail == null)
            {
                var _onlineAccount = paymentAccountsForSale.FirstOrDefault(x => x.Description == Constants.ONLINE);

                _existingOnlinePaymentVouchers = (await _headerRepo.GetVoucherByInvoiceId(new VoucherQueryParameters
                {
                    Type = TransactionType.CPV,
                    InvoiceId = _existingInvoiceDetails.Id,
                    AccountCode = _onlineAccount.AccountCode,
                }));

                //Making All Deleted 
                //This will help to update the existing CPV
                foreach (var existingOnlinePaymentVoucher in _existingOnlinePaymentVouchers)
                {
                    //This case will run when any user that edit the CPV which is generated through HO Payment and also received in HeadOffice
                    if (!await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(existingOnlinePaymentVoucher.TransactionNumber, existingOnlinePaymentVoucher.BranchCode, existingOnlinePaymentVoucher.TransactionYear))
                        throw new Exception($"You cannot edit Amount Rs. {existingOnlinePaymentVoucher.Total} because it has already been received against ONLINE PAYMENT # {existingOnlinePaymentVoucher.TransactionNumber} at Head Office!");

                    existingOnlinePaymentVoucher.Status = (int)Status.Deleted;
                    existingOnlinePaymentVoucher.ModifiedBy = Entity.UserName;
                }
            }

            //Case 3: BEFORE OnlinePaymentDetail was Present But Now User made Changes in OnlinePaymentDetail
            if (_existingInvoiceDetails.OnlinePaymentDetail != null && Entity.OnlinePaymentDetail != null)
            {
                if (OnlinePaymentDetailsChanged(_existingInvoiceDetails.OnlinePaymentDetail, Entity.OnlinePaymentDetail))
                {
                    var _onlineAccount = paymentAccountsForSale.FirstOrDefault(x => x.Description == Constants.ONLINE);

                    _existingOnlinePaymentVouchers = (await _headerRepo.GetVoucherByInvoiceId(new VoucherQueryParameters
                    {
                        Type = TransactionType.CPV,
                        InvoiceId = _existingInvoiceDetails.Id,
                        AccountCode = _onlineAccount.AccountCode,
                    }));

                    //First of All Make All Entries Delete
                    //Then We will check one by one Entry and make the status Active
                    //At the end, if the status still Deleted its mean there is issue in that entry and we'll delete that entry.
                    foreach (var voucher in _existingOnlinePaymentVouchers)
                    {
                        voucher.Status = (int)Status.Deleted;
                    }

                    #region Update Existing Voucher (CPV)
                    foreach (var existingOnlinePaymentVoucher in _existingOnlinePaymentVouchers)
                    {
                        #region TO_RESTRICT_THE_USER_TO_UPDATE_ALREADY_RECEIVED_HO_CPV
                        var _requiredPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.FirstOrDefault(x => x.ReferenceTransactionId == existingOnlinePaymentVoucher.Id);

                        if (_requiredPaymentDetail != null)
                        {
                            existingOnlinePaymentVoucher.ModifiedBy = Entity.UserName;
                            existingOnlinePaymentVoucher.Status = (int)Status.Active;

                            if (existingOnlinePaymentVoucher.Total != _requiredPaymentDetail.Amount ||
                                existingOnlinePaymentVoucher.HOCode != _requiredPaymentDetail.ToBankName ||
                                existingOnlinePaymentVoucher.TrnId != _requiredPaymentDetail.TransactionId)
                            {
                                //This case will run when any user that edit the CPV which is generated through HO Payment and also received in HeadOffice
                                if (!await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(existingOnlinePaymentVoucher.TransactionNumber, existingOnlinePaymentVoucher.BranchCode, existingOnlinePaymentVoucher.TransactionYear))
                                    throw new Exception($"You cannot edit Amount Rs. {existingOnlinePaymentVoucher.Total} because it has already been received against ONLINE PAYMENT # {existingOnlinePaymentVoucher.TransactionNumber} at Head Office!");

                                if (_requiredPaymentDetail.Amount != 0 && existingOnlinePaymentVoucher.Total != _requiredPaymentDetail.Amount)
                                {
                                    existingOnlinePaymentVoucher.Total = _requiredPaymentDetail.Amount ?? 0;
                                    existingOnlinePaymentVoucher.HOCode = _requiredPaymentDetail.ToBankName;
                                    existingOnlinePaymentVoucher.TrnId = _requiredPaymentDetail.TransactionId;

                                    foreach (var ledger in existingOnlinePaymentVoucher.Ledgers)
                                    {
                                        if (ledger.DebitAmount != 0)
                                            ledger.DebitAmount = _requiredPaymentDetail.Amount ?? 0;

                                        if (ledger.CreditAmount != 0)
                                            ledger.CreditAmount = _requiredPaymentDetail.Amount ?? 0;
                                    }

                                    response.OnlinePaymentVouchers.Add(_mapper.Map<HeaderVM>(existingOnlinePaymentVoucher));
                                }
                            }
                        }
                        #endregion
                    }
                    #endregion

                    #region Add Newly Added Vouchers If Any
                    var _newlyAddedPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.Where(x => x.ReferenceTransactionId == null);

                    foreach (var onlinePaymentDetail in _newlyAddedPaymentDetail)
                    {
                        HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
                        {
                            BranchCode = Entity.BranchCode,
                            Branch_CreditCode = onlinePaymentDetail.AccountCode,
                            Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
                            HeadOffice_DebitCode = onlinePaymentDetail.ToBankName,
                            ReferenceTransactionId = Entity.Id,
                            Remarks = $"ONLINE - PAYMENT PAID AGAINST INV # {Entity.TransactionNumber}",
                            Total = onlinePaymentDetail.Amount ?? 0,
                            TransactionDate = Entity.TransactionDate,
                            TrnId = onlinePaymentDetail.TransactionId,
                            FromBankName = onlinePaymentDetail.FromBankName,
                            AccountTitle = onlinePaymentDetail.ChequeNumber,
                        };

                        var _addedVoucher = await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });

                        onlinePaymentDetail.ReferenceTransactionId = _addedVoucher.Id;

                        response.OnlinePaymentVouchers.Add(_addedVoucher);
                    }
                    #endregion
                }
            }

            #region Previous Code For Online Detail and Credit Card
            //Previous Code
            //if (OnlinePaymentDetailsChanged(_existingInvoiceDetails.OnlinePaymentDetail, Entity.OnlinePaymentDetail))
            //{
            //    var _onlineAccount = paymentAccountsForSale.FirstOrDefault(x => x.Description == Constants.ONLINE);

            //    _existingOnlinePaymentVouchers = (await _headerRepo.GetVoucherByInvoiceId(new VoucherQueryParameters
            //    {
            //        Type = TransactionType.CPV,
            //        InvoiceId = _existingInvoiceDetails.Id,
            //        AccountCode = _onlineAccount.AccountCode,
            //    }));

            //    //Making All Deleted 
            //    //This will help to update the existing CPV
            //    foreach (var voucher in _existingOnlinePaymentVouchers)
            //    {
            //        voucher.Status = (int)Status.Deleted;
            //    }

            //    #region Update Existing Voucher (CPV)
            //    foreach (var existing_CPV in _existingOnlinePaymentVouchers)
            //    {
            //        #region TO_RESTRICT_THE_USER_TO_UPDATE_ALREADY_RECEIVED_HO_CPV
            //        //This case will run when any user that edit the CPV which is generated through HO Payment and also received in HeadOffice
            //        if (!await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(existing_CPV.TransactionNumber, existing_CPV.BranchCode, existing_CPV.TransactionYear))
            //            throw new Exception($"You cannot edit Amount Rs. {existing_CPV.Total} because it has already been received against ONLINE PAYMENT # {existing_CPV.TransactionNumber} at Head Office!");

            //        var _requiredPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.FirstOrDefault(x => x.ReferenceTransactionId == existing_CPV.Id);

            //        if (_requiredPaymentDetail != null)
            //        {
            //            existing_CPV.ModifiedBy = Entity.UserName;
            //            existing_CPV.Status = (int)Status.Active;

            //            existing_CPV.Total = _requiredPaymentDetail.Amount ?? 0;
            //            existing_CPV.HOCode = _requiredPaymentDetail.ToBankName;
            //            existing_CPV.TrnId = _requiredPaymentDetail.TransactionId;

            //            foreach (var ledger in existing_CPV.Ledgers)
            //            {
            //                if (ledger.DebitAmount != 0)
            //                    ledger.DebitAmount = _requiredPaymentDetail.Amount ?? 0;

            //                if (ledger.CreditAmount != 0)
            //                    ledger.CreditAmount = _requiredPaymentDetail.Amount ?? 0;
            //            }
            //        }
            //        #endregion
            //    }
            //    #endregion

            //    #region Add Newly Added Vouchers
            //    var _newlyAddedPaymentDetail = Entity.OnlinePaymentDetail.SaleTypeDetails?.Where(x => x.ReferenceTransactionId == null);

            //    foreach (var onlinePaymentDetail in _newlyAddedPaymentDetail)
            //    {
            //        HOPaymentVM OnlinePaymentEntity = new HOPaymentVM
            //        {
            //            BranchCode = Entity.BranchCode,
            //            Branch_CreditCode = onlinePaymentDetail.AccountCode,
            //            Branch_DebitCode = Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES,
            //            HeadOffice_DebitCode = onlinePaymentDetail.ToBankName,
            //            ReferenceTransactionId = Entity.Id,
            //            Remarks = $"ONLINE - PAYMENT PAID AGAINST INV # {Entity.TransactionNumber}",
            //            Total = onlinePaymentDetail.Amount ?? 0,
            //            TransactionDate = Entity.TransactionDate,
            //            TrnId = onlinePaymentDetail.TransactionId,
            //        };

            //        var _addedVoucher = await HOPaymentInsert(OnlinePaymentEntity, new UserSessionVM { UserName = Entity.UserName });

            //        onlinePaymentDetail.ReferenceTransactionId = _addedVoucher.Id;
            //    }
            //    #endregion
            //}

            //if (_existingInvoiceDetails.CreditCardPaymentDetail != null)
            //{
            //    if (Entity.CreditCardPaymentDetail == null || 
            //        Entity.CreditCardPaymentDetail.Amount != _existingInvoiceDetails.CreditCardPaymentDetail.Amount || 
            //        Entity.CreditCardPaymentDetail.ToBankName != _existingInvoiceDetails.CreditCardPaymentDetail.ToBankName || 
            //        Entity.CreditCardPaymentDetail.TransactionId != _existingInvoiceDetails.CreditCardPaymentDetail.TransactionId)
            //    {
            //        var _creditCardAccount = paymentAccountsForSale.FirstOrDefault(x => x.Description == Constants.CREDIT_CARD);

            //        _creditCardPaymentVouchers = (await _headerRepo.GetVoucherByInvoiceId(new VoucherQueryParameters
            //        {
            //            Type = TransactionType.CPV,
            //            InvoiceId = _existingInvoiceDetails.Id,
            //            AccountCode = _creditCardAccount.AccountCode
            //        }));

            //        foreach (var cpv in _creditCardPaymentVouchers)
            //        {
            //            #region TO_RESTRICT_THE_USER_TO_UPDATE_ALREADY_RECEIVED_HO_CPV
            //            //This case will run when any user that edit the CPV which is generated through HO Payment and also received in HeadOffice
            //            if (!await _headerRepo.HeadOffice_PaymentReceiveDuplicateChecker(cpv.TransactionNumber, cpv.BranchCode, cpv.TransactionYear))
            //                throw new Exception($"You cannot edit this transaction because payment already received against CREDIT CARD PAYMENT # {cpv.TransactionNumber} in Head Office!");

            //            cpv.Total = Entity.CreditCardPaymentDetail.Amount ?? 0;
            //            cpv.HOCode = Entity.CreditCardPaymentDetail.ToBankName;
            //            cpv.TrnId = Entity.CreditCardPaymentDetail.TransactionId;

            //            foreach (var ledger in cpv.Ledgers)
            //            {
            //                if (ledger.DebitAmount != 0)
            //                    ledger.DebitAmount = Entity.CreditCardPaymentDetail.Amount ?? 0;

            //                if (ledger.CreditAmount != 0)
            //                    ledger.CreditAmount = Entity.CreditCardPaymentDetail.Amount ?? 0;
            //            }
            //            #endregion
            //        }
            //    }
            //}
            #endregion

            #endregion

            response.Sale = _mapper.Map<BranchItemCashSaleHeaderVM>(await _headerRepo.Update(_data));

            #region Update In DB CPV

            foreach (var voucher in _existingOnlinePaymentVouchers)
            {
                voucher.ModifiedBy = Entity.UserName;

                if (voucher.Status == (int)Status.Deleted)
                {
                    if (voucher.Total != 0)
                        voucher.Remarks += " {WRONG ENTRY}";

                    voucher.Status = (int)Status.Active;

                    if (voucher.Ledgers != null)
                    {
                        foreach (var ledger in voucher.Ledgers)
                        {
                            if (ledger.DebitAmount != 0)
                                ledger.DebitAmount = 0;

                            if (ledger.CreditAmount != 0)
                                ledger.CreditAmount = 0;
                        }

                        voucher.Total = 0;
                    }
                }

                await _headerRepo.Update(voucher);
            }

            //foreach (var voucher in _creditCardPaymentVouchers)
            //{
            //    await _headerRepo.Update(voucher);
            //}
            #endregion

            return response;
        }

        private bool OnlinePaymentDetailsChanged(SaleTypeHeaderVM? existing, SaleTypeHeaderVM? current)
        {
            if (existing == null && current == null) return false;
            if (existing == null || current == null) return true;

            // Compare header-level properties
            if (existing.AccountCode != current.AccountCode) return true;
            if (existing.Amount != current.Amount) return true;
            if (existing.ChequeNumber != current.ChequeNumber) return true;
            if (existing.FromBankName != current.FromBankName) return true;
            if (existing.ToBankName != current.ToBankName) return true;
            if (existing.TransactionId != current.TransactionId) return true;

            // Compare list counts
            if (existing.SaleTypeDetails?.Count != current.SaleTypeDetails?.Count) return true;

            // Compare list items (order-independent)
            if (existing.SaleTypeDetails != null && current.SaleTypeDetails != null)
            {
                var sortedExisting = existing.SaleTypeDetails
                    .OrderBy(x => x.AccountCode)
                    .ThenBy(x => x.TransactionId)
                    .ToList();

                var sortedCurrent = current.SaleTypeDetails
                    .OrderBy(x => x.AccountCode)
                    .ThenBy(x => x.TransactionId)
                    .ToList();

                for (int i = 0; i < sortedExisting.Count; i++)
                {
                    var oldItem = sortedExisting[i];
                    var newItem = sortedCurrent[i];

                    if (oldItem.AccountCode != newItem.AccountCode) return true;
                    if (oldItem.Amount != newItem.Amount) return true;
                    if (oldItem.ChequeNumber != newItem.ChequeNumber) return true;
                    if (oldItem.FromBankName != newItem.FromBankName) return true;
                    if (oldItem.ToBankName != newItem.ToBankName) return true;
                    if (oldItem.TransactionId != newItem.TransactionId) return true;

                }
            }

            return false;
        }


        public async Task<List<BranchItemCashSaleHeaderVM>> GetBranchItemCashSale(QueryParameters queryParameters)
        {
            return _mapper.Map<List<BranchItemCashSaleHeaderVM>>(await _headerRepo.GetItemSale(queryParameters));
        }

        public async Task<BranchItemCashSaleHeaderVM> GetItemCashSaleDetail(GetSaleDetailParameters queryParameters)
        {
            var _result = _mapper.Map<BranchItemCashSaleHeaderVM>(await _headerRepo.GetItemSaleDetailOptimized(queryParameters));

            await MarkIssuedLines(_result?.TransactionNumber, _result?.BranchCode, queryParameters.TransactionYear, _result?.Transactions);

            return _result;
        }
        #endregion

        #region BRANCH ITEM SALE RETURN METHODS

        public async Task<ICollection<Common.ViewModel.Header.LedgerVM>> GenerateLedgerEntriesForSaleReturn(BranchItemSaleReturnHeaderVM Entity)
        {
            Entity.Ledgers =
            [
                //Debit Side - SALES ACCOUNT
                new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode =  Accounts.HEADOFFICE_SALES_ACCOUNT,
                    Description = Entity.CustomerName,
                    DebitAmount = Entity.Total,
                    CreditAmount = 0,
                },
                //Credit Side - REFERENCE CODE
                new Common.ViewModel.Header.LedgerVM
                {
                    AccountCode = Entity.ReferenceCode,
                    Description = Entity.CustomerName,
                    DebitAmount = 0,
                    CreditAmount = Entity.Total,
                },
            ];

            return Entity.Ledgers;
        }

        public async Task<BranchItemSaleReturnHeaderVM?> InsertBranchItemSaleReturn(BranchItemSaleReturnHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForSaleReturn(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<BranchItemSaleReturnHeaderVM>(await _headerRepo.Insert(_Entity));
        }

        public async Task<BranchItemSaleReturnHeaderVM?> UpdateBranchItemSaleReturn(BranchItemSaleReturnHeaderVM Entity)
        {
            if (Entity.Total == 0)
                throw new Exception("Total Amount Cannot be Zero!");

            Entity.Ledgers = await GenerateLedgerEntriesForSaleReturn(Entity);

            var _Entity = _mapper.Map<Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<BranchItemSaleReturnHeaderVM>(await _headerRepo.Update(_Entity));
        }

        public async Task<List<BranchItemSaleReturnHeaderVM>> GetBranchItemSaleReturn(QueryParameters queryParameters)
        {
            return _mapper.Map<List<BranchItemSaleReturnHeaderVM>>(await _headerRepo.Get(queryParameters));
        }

        public async Task<BranchItemSaleReturnHeaderVM> GetSaleReturnDetailsByINV(QueryParameters queryParameters)
        {
            return _mapper.Map<BranchItemSaleReturnHeaderVM>(await _headerRepo.GetSaleReturnDetailsByINV(queryParameters));
        }


        public async Task<BranchItemSaleReturnHeaderVM?> GetBranchItemSaleReturnDetail(GetDetailParameters queryParameters)
        {
            return _mapper.Map<BranchItemSaleReturnHeaderVM>(await _headerRepo.GetDetail(queryParameters));
        }
        #endregion

        #region SALARIES METHOD
        public async Task<SalaryVM> CalculateSalary(SalaryVM Entity)
        {
            var _employeeList = (await _employeeRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 0,
                OrderBy = "creationDate",
                Skip = 0,
                PageCount = 999999,
                FilterDescription = "null",
                ReportType = Entity.BranchCode,
            })).ToDictionary(x => x.Code + x.BranchCode);

            #region INCENTIVE
            foreach (var item in Entity.Details.Where(x => x.IncentiveAmount > 0))
            {
                if (!_employeeList.ContainsKey(item.EmployeeCode + Entity.BranchCode))
                    throw new Exception($"Employee {item.EmployeeCode} Not Found!");

                if (string.IsNullOrEmpty(_employeeList[item.EmployeeCode + Entity.BranchCode].IncentiveCode?.Trim()) ||
                  (_employeeList[item.EmployeeCode + Entity.BranchCode].IncentiveCode == "10-00-000"))
                    throw new Exception($"Incentive Code of Employee {item.EmployeeCode} Not Found!");

                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = _employeeList[item.EmployeeCode + Entity.BranchCode].IncentiveCode,
                    DebitAmount = item.IncentiveAmount ?? 0,
                    CreditAmount = 0,
                    Description = Constants.INCENTIVE + " " + _employeeList[item.EmployeeCode + Entity.BranchCode].Name,
                });
            }
            #endregion

            #region ADVANCE DEDUCTION
            foreach (var item in Entity.Details.Where(x => x.AdvanceAmount > 0))
            {
                if (!_employeeList.ContainsKey(item.EmployeeCode + Entity.BranchCode))
                    throw new Exception($"Employee {item.EmployeeCode} Not Found!");

                if (string.IsNullOrEmpty(_employeeList[item.EmployeeCode + Entity.BranchCode].AdvanceCode?.Trim()) ||
                  (_employeeList[item.EmployeeCode + Entity.BranchCode].AdvanceCode == "10-00-000"))
                    throw new Exception($"AdvanceCode Code of Employee {item.EmployeeCode} Not Found!");

                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = _employeeList[item.EmployeeCode + Entity.BranchCode].AdvanceCode,
                    DebitAmount = 0,
                    CreditAmount = item.AdvanceAmount ?? 0,
                    Description = Constants.ADVANCE_DEDUCTION + " " + _employeeList[item.EmployeeCode + Entity.BranchCode].Name,
                });
            }
            #endregion

            #region LOAN DEDUCTION
            foreach (var item in Entity.Details.Where(x => x.LoanDeduction > 0))
            {
                if (!_employeeList.ContainsKey(item.EmployeeCode + Entity.BranchCode))
                    throw new Exception($"Employee {item.EmployeeCode} Not Found!");

                if (string.IsNullOrEmpty(_employeeList[item.EmployeeCode + Entity.BranchCode].LoanCode?.Trim()) ||
                  (_employeeList[item.EmployeeCode + Entity.BranchCode].LoanCode == "10-00-000"))
                    throw new Exception($"LoanCode Code of Employee {item.EmployeeCode} Not Found!");

                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = _employeeList[item.EmployeeCode + Entity.BranchCode].LoanCode,
                    DebitAmount = 0,
                    CreditAmount = item.LoanDeduction ?? 0,
                    Description = Constants.LOAN_DEDUCTION + " " + _employeeList[item.EmployeeCode + Entity.BranchCode].Name,
                });
            }
            #endregion

            //SALARY PAYABLE
            var NET_SALARY_AMOUNT = Entity.Details.Sum(x => x.NetAmount);
            if (NET_SALARY_AMOUNT > 0)
            {
                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = Accounts.SALARY_PAYABLE_TO_STAFF,
                    CreditAmount = NET_SALARY_AMOUNT,
                    DebitAmount = 0,
                    Description = Entity.Remarks,
                });
            }

            //EOBI Payable
            var EOBI_AMOUNT = Entity.Details.Sum(x => x.EOBAmount);
            if (EOBI_AMOUNT > 0)
            {
                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = Accounts.EOBI,
                    CreditAmount = EOBI_AMOUNT ?? 0,
                    DebitAmount = 0,
                    Description = Entity.Remarks,
                });
            }

            //INSURANCE Payable
            var INSURANCE_AMOUNT = Entity.Details.Sum(x => x.InsuranceAmount);
            if (INSURANCE_AMOUNT > 0)
            {
                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = Accounts.INSURANCE,
                    CreditAmount = INSURANCE_AMOUNT ?? 0,
                    DebitAmount = 0,
                    Description = Entity.Remarks,
                });
            }

            //OTHER_DEDUCTION Payable
            var OTHER_DEDUCTION_AMOUNT = Entity.Details.Sum(x => x.OtherDeduction);
            if (OTHER_DEDUCTION_AMOUNT > 0)
            {
                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = Accounts.OTHER_DEDUCTION,
                    CreditAmount = OTHER_DEDUCTION_AMOUNT ?? 0,
                    DebitAmount = 0,
                    Description = Entity.Remarks,
                });
            }

            //TAX PAYABLE
            var TAX_AMOUNT = Entity.Details.Sum(x => x.TaxAmount);
            if (TAX_AMOUNT > 0)
            {
                Entity.Ledgers.Add(new SalaryLedgerVM
                {
                    AccountCode = Accounts.SALARY_TAX_PAYABLE,
                    CreditAmount = TAX_AMOUNT,
                    DebitAmount = 0,
                    Description = Entity.Remarks,
                });
            }

            //EXPENSE
            if (Entity.BranchCode == Constants.HEADOFFICE)
            {
                //SALARY EXPENSE
                var SALARY_AMOUNT = Entity.Details.Sum(x => x.SalaryAmount);
                if (SALARY_AMOUNT > 0)
                {
                    Entity.Ledgers.Add(new SalaryLedgerVM
                    {
                        AccountCode = Entity.SalaryCode,
                        CreditAmount = 0,
                        DebitAmount = SALARY_AMOUNT ?? 0,
                        Description = Entity.Remarks,
                    });
                }

                //SALARY EXPENSE
                var OVERTIME_AMOUNT = Entity.Details.Sum(x => x.OverTime);
                if (OVERTIME_AMOUNT > 0)
                {
                    Entity.Ledgers.Add(new SalaryLedgerVM
                    {
                        AccountCode = Entity.OvertimeCode,
                        CreditAmount = 0,
                        DebitAmount = OVERTIME_AMOUNT ?? 0,
                        Description = Entity.Remarks,
                    });
                }
            }
            else
            {
                //SALARY EXPENSE
                var SALARY_AMOUNT = Entity.Details.Sum(x => x.SalaryAmount);
                if (SALARY_AMOUNT > 0)
                {
                    Entity.Ledgers.Add(new SalaryLedgerVM
                    {
                        AccountCode = Entity.SalaryCode,
                        CreditAmount = 0,
                        DebitAmount = SALARY_AMOUNT ?? 0,
                        Description = Entity.Remarks,
                    });
                }

                //SALARY EXPENSE
                var OVERTIME_AMOUNT = Entity.Details.Sum(x => x.OverTime);
                if (OVERTIME_AMOUNT > 0)
                {
                    Entity.Ledgers.Add(new SalaryLedgerVM
                    {
                        AccountCode = Entity.OvertimeCode,
                        CreditAmount = 0,
                        DebitAmount = OVERTIME_AMOUNT ?? 0,
                        Description = Entity.Remarks,
                    });
                }
            }

            return Entity;
        }
        public async Task<List<SalaryVM>> GetSalaries(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            var _employeeList = (await _employeeRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 0,
                OrderBy = "creationDate",
                Skip = 0,
                PageCount = 999999,
                FilterDescription = "null",
                ReportType = _queryParams[0],
            }))
            .Where(x => !string.IsNullOrEmpty(x.Code.Trim()))
            .ToDictionary(x => x.Code + x.BranchCode);

            var _existingSalaries = _mapper.Map<List<SalaryVM>>(await _headerRepo.Get(queryParameters));

            foreach (var salary in _existingSalaries)
            {
                //To Removed Chart of Account Entries
                salary.Ledgers = [];

                //To Add EmployeeName
                foreach (var item in salary.Details)
                {
                    if (_employeeList.ContainsKey(item.EmployeeCode + _queryParams[0]))
                    {
                        item.EmployeeName = _employeeList[item.EmployeeCode + _queryParams[0]].Name;
                        item.MonthlySalaryAmount = _employeeList[item.EmployeeCode + _queryParams[0]].Salary;
                        item.AccountNumber = _employeeList[item.EmployeeCode + _queryParams[0]].BankAccount;
                        item.AccountTitle = _employeeList[item.EmployeeCode + _queryParams[0]].AccountTitle;
                        item.AccountNumber2 = _employeeList[item.EmployeeCode + _queryParams[0]].BankAccount2;
                        item.AccountTitle2 = _employeeList[item.EmployeeCode + _queryParams[0]].AccountTitle2;
                        item.CNIC = _employeeList[item.EmployeeCode + _queryParams[0]].NICNumber;
                        item.IncentiveCode = _employeeList[item.EmployeeCode + _queryParams[0]].IncentiveCode;
                        item.AdvanceCode = _employeeList[item.EmployeeCode + _queryParams[0]].AdvanceCode;
                        item.LoanCode = _employeeList[item.EmployeeCode + _queryParams[0]].LoanCode;
                    }
                }
            }

            return _existingSalaries;
        }
        public async Task<SalaryVM?> InsertSalary(SalaryVM Entity)
        {
            var _employeeList = (await _employeeRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 0,
                OrderBy = "creationDate",
                Skip = 0,
                PageCount = 999999,
                FilterDescription = "null",
                ReportType = Entity.BranchCode,
            })).ToDictionary(x => x.Code + x.BranchCode);

            Header headerVM = _mapper.Map<Header>(await CalculateSalary(Entity));

            //Set the transaction year because I'm not getting it from frontend
            headerVM.TransactionYear = _FinancialYear.GetCurrentFinancialYear();

            //Set the Salary Type
            headerVM.SalaryType = SalaryType.SLY;

            headerVM.CreatedBy = Entity.UserName;

            #region VERIFY TAX CALCULATION
            var _employeeSalaryTaxVM = Entity.Details.Select(x => new SalaryTaxVM
            {
                BranchCode = Entity.BranchCode,
                EmployeeCode = x.EmployeeCode,
                GrossAmount = x.GrossAmount,
                TaxAmount = x.TaxAmount
            }).ToList();

            await _employeeRepo.IsTaxCalculationCorrect(Entity.BranchCode, _employeeSalaryTaxVM, _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate), Entity.GroupId ?? 0, headerVM.Id);
            #endregion

            var _result = _mapper.Map<SalaryVM>(await _headerRepo.Insert(headerVM));

            //To Removed Chart of Account Entries
            _result.Ledgers = null;

            foreach (var detail in _result.Details)
            {
                detail.EmployeeName = _employeeList[detail.EmployeeCode + Entity.BranchCode].Name;
            }

            return _result;
        }
        public async Task<SalaryVM?> UpdateSalary(SalaryVM Entity)
        {
            var _employeeList = (await _employeeRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 0,
                OrderBy = "creationDate",
                Skip = 0,
                PageCount = 999999,
                FilterDescription = "null",
                ReportType = Entity.BranchCode,
            })).ToDictionary(x => x.Code + x.BranchCode);

            Header headerVM = _mapper.Map<Header>(await CalculateSalary(Entity));

            //Set the transaction year because I'm not getting it from frontend
            headerVM.TransactionYear = _FinancialYear.GetCurrentFinancialYear();

            headerVM.ModifiedBy = Entity.UserName;

            #region VERIFY TAX CALCULATION
            var _employeeSalaryTaxVM = Entity.Details.Select(x => new SalaryTaxVM
            {
                BranchCode = Entity.BranchCode,
                EmployeeCode = x.EmployeeCode,
                GrossAmount = x.GrossAmount,
                TaxAmount = x.TaxAmount
            }).ToList();

            await _employeeRepo.IsTaxCalculationCorrect(Entity.BranchCode, _employeeSalaryTaxVM, _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate), Entity.GroupId ?? 0, headerVM.Id);
            #endregion

            var _result = _mapper.Map<SalaryVM>(await _headerRepo.Update(headerVM));

            //To Removed Chart of Account Entries
            _result.Ledgers = null;

            foreach (var detail in _result.Details)
            {
                detail.EmployeeName = _employeeList[detail.EmployeeCode + Entity.BranchCode].Name;
            }

            return _result;
        }

        #endregion

        #region SALARIES WELFARE METHOD
        public async Task<double?> GetHeadOfficeSale(string MonthName)
        {
            // Parse the month name to get the corresponding month value
            int month = DateTime.ParseExact(MonthName, "MMMM", System.Globalization.CultureInfo.InvariantCulture).Month;
            DateTime startDate;

            //Last Year
            if ((month >= 7 && month <= 12) && !(DateTime.Now.Month >= 7 && DateTime.Now.Month <= 12))
            {
                // Get the starting date of the month
                startDate = new DateTime(DateTime.Now.Year - 1, month, 1);
            }
            //Current Year
            else
            {
                // Get the starting date of the month
                startDate = new DateTime(DateTime.Now.Year, month, 1);
            }

            // Get the end date of the month
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            return -1 * await _ledgerRepo.GetTotalAmountOfAccount(startDate, endDate, Constants.HEADOFFICE, Accounts.HEADOFFICE_SALES_ACCOUNT);
        }
        public async Task<SalaryWelfareVM?> InsertSalaryWelfare(SalaryWelfareVM Entity)
        {
            Header headerVM = _mapper.Map<Header>(Entity);

            //Set the transaction year because I'm not getting it from frontend
            headerVM.TransactionYear = _FinancialYear.GetCurrentFinancialYear();
            //Set the Salary Type
            headerVM.SalaryType = SalaryType.WELFARE;
            //Set the BranchCode
            headerVM.BranchCode = Constants.HEADOFFICE;

            headerVM.CreatedBy = Entity.UserName;

            return _mapper.Map<SalaryWelfareVM>(await _headerRepo.Insert(headerVM));
        }
        public async Task<SalaryWelfareVM?> UpdateSalaryWelfare(SalaryWelfareVM Entity)
        {
            Header headerVM = _mapper.Map<Header>(Entity);

            //Set the transaction year because I'm not getting it from frontend
            headerVM.TransactionYear = _FinancialYear.GetCurrentFinancialYear();
            //Set the BranchCode
            headerVM.BranchCode = Constants.HEADOFFICE;

            headerVM.ModifiedBy = Entity.UserName;

            return _mapper.Map<SalaryWelfareVM>(await _headerRepo.Update(headerVM));
        }
        public async Task<List<SalaryWelfareVM>> GetSalariesWelfare(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            var _employeeList = (await _employeeRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 0,
                OrderBy = "creationDate",
                Skip = 0,
                PageCount = 999999,
                FilterDescription = "null",
                ReportType = _queryParams[0],
            }))
           .Where(x => !string.IsNullOrEmpty(x.Code.Trim()))
           .ToDictionary(x => x.Code + x.BranchCode);

            var _existingWelfare = _mapper.Map<List<SalaryWelfareVM>>(await _headerRepo.Get(queryParameters));

            foreach (var salary in _existingWelfare)
            {
                //To Add CNIC
                foreach (var item in salary.Ledgers)
                {
                    if (_employeeList.ContainsKey(item.EmployeeCode + _queryParams[0]))
                        item.CNIC = _employeeList[item.EmployeeCode + _queryParams[0]].NICNumber;
                }
            }

            return _existingWelfare;
        }
        #endregion

        #region SALARIES EXTRA WELFARE METHOD
        public async Task<SalaryExtraWelfareVM?> InsertSalaryExtraWelfare(SalaryExtraWelfareVM Entity)
        {
            Header headerVM = _mapper.Map<Header>(Entity);

            //Set the transaction year because I'm not getting it from frontend
            headerVM.TransactionYear = _FinancialYear.GetCurrentFinancialYear();
            //Set the Salary Type
            headerVM.SalaryType = SalaryType.EXTRA_WELFARE;
            //Set the BranchCode
            headerVM.BranchCode = Constants.HEADOFFICE;

            headerVM.CreatedBy = Entity.UserName;

            return _mapper.Map<SalaryExtraWelfareVM>(await _headerRepo.Insert(headerVM));
        }
        public async Task<SalaryExtraWelfareVM?> UpdateSalaryExtraWelfare(SalaryExtraWelfareVM Entity)
        {
            Header headerVM = _mapper.Map<Header>(Entity);

            //Set the transaction year because I'm not getting it from frontend
            headerVM.TransactionYear = _FinancialYear.GetCurrentFinancialYear();
            //Set the BranchCode
            headerVM.BranchCode = Constants.HEADOFFICE;

            headerVM.ModifiedBy = Entity.UserName;

            return _mapper.Map<SalaryExtraWelfareVM>(await _headerRepo.Update(headerVM));
        }
        #endregion

        #region Document Posting
        public async Task<List<TransactionPostingVM>> GetDocumentPostingData(DateTime From, DateTime To, string Type, string Search, string BranchCode, string Nature)
        {
            return await _headerRepo.GetDocumentPostingData(From, To, Type, Search, BranchCode, Nature);
        }

        public async Task<int> UpdateDocumentPostingData(List<TransactionPostingVM> transactions)
        {
            return await _headerRepo.UpdateDocumentPostingData(transactions);
        }
        #endregion


        #region FINANCIAL YEAR CLOSING
        public async Task<int> CloseFinancialYear(string FinancialYear)
        {
            return await _ledgerRepo.CloseFinancialYear(FinancialYear);
        }
        #endregion


    }
}
