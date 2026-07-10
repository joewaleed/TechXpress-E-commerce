using AutoMapper;
using Lamasat.Application.DTOs.Seller;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Domain;

namespace Lamasat.Application.Services
{
    public class SellerService : ISellerService
    {
        private readonly ISellerRepository _sellerRepository;
        private readonly IWithdrawalRepository _withdrawalRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public SellerService(
            ISellerRepository sellerRepository,
            IWithdrawalRepository withdrawalRepository,
            IUserRepository userRepository,
            IMapper mapper)
        {
            _sellerRepository = sellerRepository;
            _withdrawalRepository = withdrawalRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<SellerDto?> GetSellerByIdAsync(int sellerId)
        {
            var seller = await _sellerRepository.GetByIdAsync(sellerId);
            return seller == null ? null : _mapper.Map<SellerDto>(seller);
        }

        public async Task<SellerDto?> GetSellerByUserIdAsync(int userId)
        {
            var seller = await _sellerRepository.GetSellerByUserIdAsync(userId);
            return seller == null ? null : _mapper.Map<SellerDto>(seller);
        }

        public async Task<SellerDto?> GetSellerWithWithdrawalsAsync(int sellerId)
        {
            var seller = await _sellerRepository.GetSellerWithWithdrawalsAsync(sellerId);
            return seller == null ? null : _mapper.Map<SellerDto>(seller);
        }

        public async Task<IEnumerable<SellerDto>> GetAllSellersAsync()
        {
            var sellers = await _sellerRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<SellerDto>>(sellers);
        }

        public async Task<IEnumerable<SellerDto>> GetVerifiedSellersAsync()
        {
            var sellers = await _sellerRepository.GetVerifiedSellersAsync();
            return _mapper.Map<IEnumerable<SellerDto>>(sellers);
        }

        public async Task<IEnumerable<SellerDto>> GetPendingVerificationSellersAsync()
        {
            var sellers = await _sellerRepository.GetPendingVerificationSellersAsync();
            return _mapper.Map<IEnumerable<SellerDto>>(sellers);
        }

        public async Task<SellerDto> CreateSellerAsync(CreateSellerDto createDto)
        {
            // Check if user exists
            var user = await _userRepository.GetByIdAsync(createDto.UserId);
            if (user == null)
                throw new Exception($"User with ID {createDto.UserId} not found");

            // Check if user already has a seller account
            var existingSeller = await _sellerRepository.GetSellerByUserIdAsync(createDto.UserId);
            if (existingSeller != null)
                throw new Exception("User already has a seller account");

            var seller = _mapper.Map<Seller>(createDto);
            seller.Balance = 0;
            seller.VerificationStatus = "Pending";
            seller.CreatedAt = DateTime.UtcNow;

            await _sellerRepository.AddAsync(seller);
            await _sellerRepository.SaveChangesAsync();

            return _mapper.Map<SellerDto>(seller);
        }

        public async Task<SellerDto?> UpdateSellerAsync(UpdateSellerDto updateDto)
        {
            var seller = await _sellerRepository.GetByIdAsync(updateDto.SellerId);
            if (seller == null)
                return null;

            _mapper.Map(updateDto, seller);
            await _sellerRepository.SaveChangesAsync();

            return _mapper.Map<SellerDto>(seller);
        }

        public async Task<bool> VerifySellerAsync(int sellerId)
        {
            var seller = await _sellerRepository.GetByIdAsync(sellerId);
            if (seller == null)
                return false;

            seller.VerificationStatus = "Verified";
            await _sellerRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectSellerAsync(int sellerId, string? reason = null)
        {
            var seller = await _sellerRepository.GetByIdAsync(sellerId);
            if (seller == null)
                return false;

            seller.VerificationStatus = "Rejected";
            await _sellerRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSellerAsync(int sellerId)
        {
            var seller = await _sellerRepository.GetByIdAsync(sellerId);
            if (seller == null)
                return false;

            // Check if seller has pending orders
            var hasPendingOrders = await _sellerRepository.HasPendingOrdersAsync(sellerId);
            if (hasPendingOrders)
                return false;

            _sellerRepository.Delete(seller);
            await _sellerRepository.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetTotalEarningsAsync(int sellerId)
        {
            return await _sellerRepository.GetTotalEarningsAsync(sellerId);
        }

        public async Task<IEnumerable<WithdrawalDto>> GetPendingWithdrawalsAsync(int sellerId)
        {
            var withdrawals = await _sellerRepository.GetPendingWithdrawalsAsync(sellerId);
            return _mapper.Map<IEnumerable<WithdrawalDto>>(withdrawals);
        }

        public async Task<WithdrawalDto> RequestWithdrawalAsync(CreateWithdrawalDto createDto)
        {
            var seller = await _sellerRepository.GetByIdAsync(createDto.SellerId);
            if (seller == null)
                throw new Exception($"Seller with ID {createDto.SellerId} not found");

            if (seller.Balance < createDto.Amount)
                throw new Exception("Insufficient balance");

            var withdrawal = _mapper.Map<Withdrawal>(createDto);
            withdrawal.RequestedAt = DateTime.UtcNow;
            withdrawal.Status = "Pending";

            await _withdrawalRepository.AddAsync(withdrawal);
            await _withdrawalRepository.SaveChangesAsync();

            return _mapper.Map<WithdrawalDto>(withdrawal);
        }

        public async Task<bool> ProcessWithdrawalAsync(int withdrawalId, string status)
        {
            var withdrawal = await _withdrawalRepository.GetByIdAsync(withdrawalId);
            if (withdrawal == null)
                return false;

            if (withdrawal.Status != "Pending")
                return false;

            withdrawal.Status = status;
            withdrawal.ProcessedAt = DateTime.UtcNow;

            // If approved, deduct from seller balance
            if (status == "Approved")
            {
                var seller = await _sellerRepository.GetByIdAsync(withdrawal.SellerId);
                if (seller != null)
                {
                    seller.Balance -= withdrawal.Amount;
                }
            }

            await _withdrawalRepository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<WithdrawalDto>> GetSellerWithdrawalsAsync(int sellerId)
        {
            var withdrawals = await _withdrawalRepository.GetWithdrawalsBySellerAsync(sellerId);
            return _mapper.Map<IEnumerable<WithdrawalDto>>(withdrawals);
        }

        public async Task<decimal> GetSellerBalanceAsync(int sellerId)
        {
            var seller = await _sellerRepository.GetByIdAsync(sellerId);
            return seller?.Balance ?? 0;
        }

        public async Task<IEnumerable<SellerDto>> GetPendingSellersAsync() {
            // Implementation matching your repository
            var sellers = await _sellerRepository.GetPendingVerificationSellersAsync();
            return _mapper.Map<IEnumerable<SellerDto>>(sellers);
        }

        public async Task<bool> UpdateVerificationStatusAsync(int sellerId, string status) {
            var seller = await _sellerRepository.GetByIdAsync(sellerId);
            if (seller == null) return false;
            seller.VerificationStatus = status;
            await _sellerRepository.SaveChangesAsync();
            return true;
        }
    }
}