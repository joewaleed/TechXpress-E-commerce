using Lamasat.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lamasat.Application.Interfaces
{
    public interface ISellerRepository : IGenericRepository<Seller>
    {
        Task<Seller?> GetSellerWithWithdrawalsAsync(int sellerId);
        Task<decimal> GetTotalEarningsAsync(int sellerId);
        Task<IEnumerable<Withdrawal>> GetPendingWithdrawalsAsync(int sellerId);
        Task<bool> HasPendingOrdersAsync(int sellerId);
        Task<Seller?> GetSellerByUserIdAsync(int userId);  
        Task<IEnumerable<Seller>> GetVerifiedSellersAsync();  
        Task<IEnumerable<Seller>> GetPendingVerificationSellersAsync();
    }
}
