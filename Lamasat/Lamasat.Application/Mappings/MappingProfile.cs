using AutoMapper;
using Lamasat.Application.DTOs.Category;
using Lamasat.Application.DTOs.Order;
using Lamasat.Application.DTOs.Product;
using Lamasat.Application.DTOs.Review;
using Lamasat.Application.DTOs.Seller;
using Lamasat.Application.DTOs.User;
using Lamasat.Domain;

namespace Lamasat.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Product mappings
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Seller.StoreName))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.NameEn))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.NameAr))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Reviews.Any() ? src.Reviews.Average(r => r.Rating) : 0))
                .ForMember(dest => dest.ReviewsCount, opt => opt.MapFrom(src => src.Reviews.Count))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ImageUrl));

            CreateMap<CreateProductDto, Product>()
            .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Name));
            CreateMap<UpdateProductDto, Product>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Category mappings
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count));
            CreateMap<CreateCategoryDto, Category>();

            // Order mappings
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"))
                .ForMember(dest => dest.SellerEarnings, opt => opt.MapFrom(src => src.TotalAmount - src.PlatformCut));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductTitle, opt => opt.MapFrom(src => src.Product.Title));

            //  Payment mappings
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Order.TotalAmount))
                .ForMember(dest => dest.Method, opt => opt.MapFrom(src => src.Method ?? "Unknown"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status ?? "Pending"))
                .ForMember(dest => dest.TransactionDate, opt => opt.MapFrom(src => src.TransactionDate ?? DateTime.UtcNow));

            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<UpdateUserDto, User>();
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            // Review mappings
            CreateMap<UpdateReviewDto, Review>();
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"))
                .ForMember(dest => dest.ProductTitle, opt => opt.MapFrom(src => src.Product.Title));

            CreateMap<CreateReviewDto, Review>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Seller mappings
            CreateMap<CreateSellerDto, Seller>();
            CreateMap<UpdateSellerDto, Seller>();
            CreateMap<Seller, SellerDto>()
                .ForMember(dest => dest.TotalEarnings, opt => opt.MapFrom(src => src.Balance));

            // Withdrawal mappings
            CreateMap<CreateWithdrawalDto, Withdrawal>();
        }
    }
}