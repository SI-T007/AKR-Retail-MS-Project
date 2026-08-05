using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class BankService
    {
        private readonly BankRepository _repo = new();

        public List<BankAccount> GetAllBanks() => _repo.GetAllBanks();

        public (bool Success, string Message) AddBank(BankAccount bank)
        {
            if (string.IsNullOrWhiteSpace(bank.BankName)) return (false, "Bank name is required.");
            if (bank.OpeningBalance < 0)                  return (false, "Opening balance cannot be negative.");
            _repo.AddBank(bank);
            return (true, $"Bank '{bank.BankName}' added successfully.");
        }

        public (bool Success, string Message) UpdateBank(BankAccount bank)
        {
            if (string.IsNullOrWhiteSpace(bank.BankName)) return (false, "Bank name is required.");
            bool ok = _repo.UpdateBank(bank);
            return ok ? (true, "Bank updated successfully.") : (false, "Update failed.");
        }

        public (bool Success, string Message) DeleteBank(int bankId)
        {
            try
            {
                bool ok = _repo.DeleteBank(bankId);
                return ok ? (true, "Bank deleted.") : (false, "Delete failed.");
            }
            catch (InvalidOperationException ex) { return (false, ex.Message); }
        }

        public (bool Success, string Message) CashIn(int bankId, decimal amount, string description)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");
            _repo.CashIn(bankId, amount, description);
            return (true, $"Rs. {amount:N2} Cash In recorded successfully.");
        }

        public (bool Success, string Message) CashOut(int bankId, decimal amount, string description)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");
            var banks  = _repo.GetAllBanks();
            var bank   = banks.FirstOrDefault(b => b.BankId == bankId);
            if (bank == null)           return (false, "Bank not found.");
            if (bank.Balance < amount)  return (false, $"Insufficient balance.\n{bank.BankName} Balance: Rs. {bank.Balance:N2}");
            _repo.CashOut(bankId, amount, description);
            return (true, $"Rs. {amount:N2} Cash Out recorded successfully.");
        }

        public List<BankTransaction> GetTransactions(int bankId = 0, DateTime? from = null, DateTime? to = null)
            => _repo.GetTransactions(bankId, from, to);

        public decimal GetTotalBalance() => _repo.GetAllBanks().Sum(b => b.Balance);
    }
}
