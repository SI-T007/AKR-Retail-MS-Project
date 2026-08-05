using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class EasyLoadService
    {
        private readonly EasyLoadRepository _repo = new();
        private const decimal LowBalanceThreshold = 500m;

        public List<EasyLoadNetwork> GetAllNetworks() => _repo.GetAllNetworks();

        public (bool Success, string Message) AddBalance(int networkId, decimal amount)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");
            _repo.UpdateBalance(networkId, amount, "Add");
            return (true, $"Rs. {amount:N2} added successfully.");
        }

        public (bool Success, string Message) SellLoad(int networkId, decimal amount, string networkName)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");
            var networks = _repo.GetAllNetworks();
            var network  = networks.FirstOrDefault(n => n.NetworkId == networkId);
            if (network == null) return (false, "Network not found.");
            if (network.Balance < amount) return (false, $"Insufficient balance.\n{networkName} Balance: Rs. {network.Balance:N2}");
            _repo.UpdateBalance(networkId, amount, "Sale");

            string msg = $"Rs. {amount:N2} sold from {networkName}.";
            if ((network.Balance - amount) < LowBalanceThreshold)
                msg += $"\n⚠️ Warning: {networkName} balance is low (Rs. {network.Balance - amount:N2})!";
            return (true, msg);
        }

        public List<EasyLoadTransaction> GetTransactions(int networkId = 0)
            => _repo.GetTransactions(networkId);

        public bool IsAnyNetworkLow()
            => _repo.GetAllNetworks().Any(n => n.Balance < LowBalanceThreshold);
    }
}
