namespace ERP.Repository
{
    public interface IBankTransactionRepo
    {
        public Task<int> InsertOrUpdate(BankTransaction bankTransaction);
        public Task<int> CheckBankTransactionDuplication(string AccountTitle, double Amount, string ReferenceNumber, string FromBank, string ToBank);
    }
}
