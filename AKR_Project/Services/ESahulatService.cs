using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class ESahulatService
    {
        private readonly ESahulatRepository _repo = new();

        // ── Service Types ─────────────────────────────────────────────────────
        public List<ESahulatServiceType> GetServiceTypes() => _repo.GetServiceTypes();

        public (bool Success, string Message) AddServiceType(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Service type name is required.");
            _repo.AddServiceType(name);
            return (true, $"Service type '{name}' added.");
        }

        public (bool Success, string Message) UpdateServiceType(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
            _repo.UpdateServiceType(id, name);
            return (true, "Updated.");
        }

        public (bool Success, string Message) DeleteServiceType(int id)
        {
            _repo.DeleteServiceType(id);
            return (true, "Deleted.");
        }

        // ── Deposits ──────────────────────────────────────────────────────────
        public (bool Success, string Message) AddDeposit(decimal amount, string description)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");
            _repo.AddDeposit(amount, description);
            return (true, $"Rs. {amount:N2} deposited to E-Sahulat wallet.");
        }

        public decimal GetTotalDeposits() => _repo.GetTotalDeposits();

        public List<ESahulatDeposit> GetDeposits(DateTime? from = null, DateTime? to = null)
            => _repo.GetDeposits(from, to);

        // ── Customer Entries ──────────────────────────────────────────────────
        public (bool Success, string Message) AddEntry(ESahulatEntry entry)
        {
            if (string.IsNullOrWhiteSpace(entry.CustomerName)) return (false, "Customer name is required.");
            if (string.IsNullOrWhiteSpace(entry.ServiceType))  return (false, "Service type is required.");
            if (entry.Fee < 0)    return (false, "Fee cannot be negative.");
            if (entry.GovtFee < 0) return (false, "Govt fee cannot be negative.");
            _repo.AddEntry(entry);
            return (true, $"Entry for '{entry.CustomerName}' saved.");
        }

        public List<ESahulatEntry> GetEntries(DateTime? from = null, DateTime? to = null, string search = "")
            => _repo.GetEntries(from, to, search);

        public decimal GetTotalIncome(DateTime? from = null, DateTime? to = null)
            => _repo.GetTotalIncome(from, to);

        public decimal GetTodayIncome()
            => _repo.GetTotalIncome(DateTime.Today, DateTime.Today);

        public int GetTodayEntryCount()
            => _repo.GetEntries(DateTime.Today, DateTime.Today).Count;
    }
}
