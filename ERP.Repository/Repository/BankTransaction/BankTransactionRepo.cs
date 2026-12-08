using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    public class BankTransactionRepo : IBankTransactionRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;

        public BankTransactionRepo(DbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<int> InsertOrUpdate(BankTransaction bankTransaction)
        {
            var _duplicateCheck = await _dbContext.BankTransactions
                                        .Where(x =>
                                        x.AccountTitle == bankTransaction.AccountTitle &&
                                        x.Amount == bankTransaction.Amount &&
                                        x.ReferenceNumber == bankTransaction.ReferenceNumber &&
                                        x.FromBank == bankTransaction.FromBank &&
                                        x.ToBank == bankTransaction.ToBank)
                                        .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.AccountTitle = bankTransaction.AccountTitle;
                _duplicateCheck.Amount = bankTransaction.Amount;
                _duplicateCheck.ReferenceNumber = bankTransaction.ReferenceNumber;
                _duplicateCheck.FromBank = bankTransaction.FromBank;
                _duplicateCheck.ToBank = bankTransaction.ToBank;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                bankTransaction.CreationDate = DateTime.UtcNow;
                _dbContext.BankTransactions.Add(bankTransaction);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> CheckBankTransactionDuplication(string AccountTitle, double Amount, string ReferenceNumber, string FromBank, string ToBank)
        {
            var _duplicateCheck = await _dbContext.BankTransactions
                                        .Where(x =>
                                        x.AccountTitle == AccountTitle &&
                                        x.Amount == Amount &&
                                        x.ReferenceNumber == ReferenceNumber &&
                                        x.FromBank == FromBank &&
                                        x.ToBank == ToBank)
                                        .Include(x => x.Invoice)
                                        .Include(x => x.Invoice.Branch)
                                        .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                throw new Exception($"SCAM ALERT! This Payment is already received against {_duplicateCheck.Invoice.Type} - {_duplicateCheck.Invoice.TransactionNumber} on Branch {_duplicateCheck.Invoice.Branch.Name.Trim()} ");
            }

            return 1;
        }
    }
}
