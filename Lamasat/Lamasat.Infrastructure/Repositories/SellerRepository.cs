using Lamasat.Application.Interfaces;
using Lamasat.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lamasat.Infrastructure.Repositories
{
    public class SellerRepository : GenericRepository<Seller>, ISellerRepository
    {
        public SellerRepository(AppDbContext context) : base(context) { }

        public async Task<Seller?> GetSellerWithWithdrawalsAsync(int sellerId)
        {
            return await _context.Sellers
                .Include(s => s.Withdrawals) 
                .FirstOrDefaultAsync(s => s.SellerId == sellerId);
        }

        public async Task<decimal> GetTotalEarningsAsync(int sellerId)
        {
            var seller = await _context.Sellers.FindAsync(sellerId);
            return seller?.Balance ?? 0;
        }

        public async Task<IEnumerable<Withdrawal>> GetPendingWithdrawalsAsync(int sellerId)
        {
            return await _context.Withdrawals
                .Where(w => w.SellerId == sellerId && w.Status == "Pending")
                .ToListAsync();
        }

        public async Task<bool> HasPendingOrdersAsync(int sellerId)
        {
            return await _context.Orders
                .AnyAsync(o => o.OrderItems.Any(oi => oi.Product.SellerId == sellerId)
                    && (o.Status == "Pending" || o.Status == "Processing"));
        }

        public async Task<Seller?> GetSellerByUserIdAsync(int userId)
        {
            return await _context.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<IEnumerable<Seller>> GetVerifiedSellersAsync()
        {
            return await _context.Sellers
                .Where(s => s.VerificationStatus == "Verified")
                .Include(s => s.User)
                .Include(s => s.Products)
                .ToListAsync();
        }

        public async Task<IEnumerable<Seller>> GetPendingVerificationSellersAsync()
        {
            return await _context.Sellers
                .Where(s => s.VerificationStatus == "Pending")
                .Include(s => s.User)
                .ToListAsync();
        }
    }
}
