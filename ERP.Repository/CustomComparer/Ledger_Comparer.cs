using System.Diagnostics.CodeAnalysis;

namespace ERP.Repository
{
    public class Ledger_Comparer : IEqualityComparer<Ledger>
    {
        public bool Equals(Ledger? x, Ledger? y)
        {
            // Compare the required fields here
            return
                   x.Id == y.Id &&

                   x.TransactionDate == y.TransactionDate &&

                   x.AccountCode == y.AccountCode &&
                   x.ReferenceCode == y.ReferenceCode &&
                   x.Description == y.Description &&
                   x.DebitAmount == y.DebitAmount &&
                   x.CreditAmount == y.CreditAmount &&

                   x.ReceiptNumber == y.ReceiptNumber &&
                   x.TransactionStatus == y.TransactionStatus &&
                   x.TaxPercentage == y.TaxPercentage &&

                   x.GrossAmount == y.GrossAmount &&
                   x.TaxAmount == y.TaxAmount &&
                   x.NetAmount == y.NetAmount &&

                   x.ChequeNumber == y.ChequeNumber &&
                   x.ChequeDate == y.ChequeDate &&

                   x.InstallmentCode == y.InstallmentCode &&
                   x.InstallmentAmount == y.InstallmentAmount &&

                   x.AccountTitle == y.AccountTitle &&
                   x.BankAccount == y.BankAccount &&

                   x.SalaryAmount == y.SalaryAmount &&
                   x.EmployeeCode == y.EmployeeCode &&
                   x.BranchCode1 == y.BranchCode1 &&

                   x.IncentiveType == y.IncentiveType &&
                   x.IncentiveCategory == y.IncentiveCategory &&

                   x.Status == y.Status;
        }

        public int GetHashCode([DisallowNull] Ledger obj)
        {
            // Define the hash code calculation based on the specific fields used in the Equals method
            return obj.Id.GetHashCode();
        }
    }
}
