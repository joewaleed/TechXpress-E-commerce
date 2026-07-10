using Lamasat.Application.DTOs.Seller;

namespace Lamasat.Application.Interfaces.IService
{
    public interface ISellerService
    {
        Task<SellerDto?> GetSellerByIdAsync(int sellerId);
        Task<SellerDto?> GetSellerByUserIdAsync(int userId);
        Task<SellerDto?> GetSellerWithWithdrawalsAsync(int sellerId);
        Task<IEnumerable<SellerDto>> GetAllSellersAsync();
        Task<IEnumerable<SellerDto>> GetVerifiedSellersAsync();
        Task<IEnumerable<SellerDto>> GetPendingVerificationSellersAsync();
        Task<SellerDto> CreateSellerAsync(CreateSellerDto createDto);
        Task<SellerDto?> UpdateSellerAsync(UpdateSellerDto updateDto);
        Task<bool> VerifySellerAsync(int sellerId);
        Task<bool> RejectSellerAsync(int sellerId, string? reason = null);
        Task<bool> DeleteSellerAsync(int sellerId);
        Task<decimal> GetTotalEarningsAsync(int sellerId);
        Task<IEnumerable<WithdrawalDto>> GetPendingWithdrawalsAsync(int sellerId);
        Task<WithdrawalDto> RequestWithdrawalAsync(CreateWithdrawalDto createDto);
        Task<bool> ProcessWithdrawalAsync(int withdrawalId, string status);
        Task<IEnumerable<WithdrawalDto>> GetSellerWithdrawalsAsync(int sellerId);
        Task<decimal> GetSellerBalanceAsync(int sellerId);
        Task<IEnumerable<SellerDto>> GetPendingSellersAsync();
        Task<bool> UpdateVerificationStatusAsync(int sellerId, string status);
    }
}