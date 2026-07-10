using Lamasat.Application.Common;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Application.Mappings;
using Lamasat.Application.Services;
using Lamasat.Application.Settings;
using Lamasat.Domain;
using Lamasat.Infrastructure;
using Lamasat.Infrastructure.Repositories;
using Lamasat.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace Lamasat_MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ========================================
            // 1. Add services to the container
            // ========================================

            builder.Services.AddControllersWithViews()
             .AddViewLocalization()
             .AddDataAnnotationsLocalization(options => {
                 options.DataAnnotationLocalizerProvider = (type, factory) =>
                     factory.Create(typeof(SharedResource));
             });

            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            builder.Services.Configure<RequestLocalizationOptions>(options => {
                var supportedCultures = new[] { "ar", "en" };

                options.SetDefaultCulture(supportedCultures[0])
                       .AddSupportedCultures(supportedCultures)
                       .AddSupportedUICultures(supportedCultures);

                options.RequestCultureProviders.Clear();

                options.RequestCultureProviders.Add(new CookieRequestCultureProvider());
            });

            // ========================================
            // 2. Session Configuration
            // ========================================

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.Name = "Lamasat.Session";
            });

            // ========================================
            // 3. CORS Configuration
            // ========================================

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
            });

            // ========================================
            // 4. Database Context
            // ========================================

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ========================================
            // 5. Cookie Authentication (for MVC)
            // ========================================

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.LogoutPath = "/Auth/Logout";
                    options.AccessDeniedPath = "/Auth/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    options.SlidingExpiration = true;
                    options.Cookie.Name = "Lamasat.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                });

            builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));
            builder.Services.AddScoped<IPhotoService, PhotoService>();
            builder.Services.AddScoped<ISellerService, SellerService>();
            builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();

            // ========================================
            // 6. JWT Configuration (Optional - for API)
            // ========================================

            var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

            if (jwtSettings != null && !string.IsNullOrEmpty(jwtSettings.SecretKey))
            {
                var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

                builder.Services.AddAuthentication()
                    .AddJwtBearer("Bearer", options =>
                    {
                        options.RequireHttpsMetadata = false;
                        options.SaveToken = true;
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(key),
                            ValidateIssuer = true,
                            ValidIssuer = jwtSettings.Issuer ?? "LamasatAPI",
                            ValidateAudience = true,
                            ValidAudience = jwtSettings.Audience ?? "LamasatClient",
                            ValidateLifetime = true,
                            ClockSkew = TimeSpan.Zero
                        };
                    });
            }

            // ========================================
            // 7. Authorization Policies
            // ========================================

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("SellerOnly", policy => policy.RequireRole("Seller", "Admin"));
                options.AddPolicy("BuyerOnly", policy => policy.RequireRole("Buyer", "Admin"));
            });

            // ========================================
            // 8. Register Repositories
            // ========================================

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ISellerRepository, SellerRepository>();
            builder.Services.AddScoped<IWithdrawalRepository, WithdrawalRepository>();

            // ========================================
            // 9. AutoMapper
            // ========================================

            builder.Services.AddAutoMapper(cfg => { }, typeof(Lamasat.Application.Mappings.MappingProfile).Assembly);

            // ========================================
            // 10. Register Services
            // ========================================

            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<ISellerService, SellerService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IJwtService, JwtService>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            // ========================================
            // 11. Password Hasher
            // ========================================

            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            // ========================================
            // 12. HttpContext Accessor
            // ========================================

            builder.Services.AddHttpContextAccessor();

            // ========================================
            // 13. Swagger/OpenAPI (Optional - for API documentation)
            // ========================================

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Lamasat API",
                    Version = "v1",
                    Description = "Lamasat E-Commerce API",
                    Contact = new OpenApiContact
                    {
                        Name = "Lamasat Team",
                        Email = "support@lamasat.com"
                    }
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your token"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            // ========================================
            // 14. Build the app
            // ========================================

            var app = builder.Build();

            // ========================================
            // 15. Configure the HTTP request pipeline
            // ========================================

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Lamasat API v1");
                });
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseRequestLocalization();

            // ========================================
            // 16. Session - Important order!
            // ========================================

            app.UseSession();

            // ========================================
            // 17. CORS
            // ========================================

            app.UseCors("AllowAll");

            // ========================================
            // 18. Authentication & Authorization
            // ========================================

            app.UseAuthentication();
            app.UseAuthorization();

            // ========================================
            // 19. Map endpoints
            // ========================================

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            // ========================================
            // 20. Run the app
            // ========================================

            app.Run();
        }
    }
}