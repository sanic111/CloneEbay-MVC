using Repositories;
using Services;
using Services.Email;
using Services.Integration;
using Services.Security;

namespace CloneEbay.Web;

/// <summary>Central place where every repository / service is registered.
/// Add one line here when you create a new repository or service.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddCloneEbayRepositories(this IServiceCollection services)
    {
        // implemented by hand (Member 1 / 2)
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IBidRepository, BidRepository>();
        services.AddScoped<IBuyingActivityRepository, BuyingActivityRepository>();
        services.AddScoped<IOfferRepository, OfferRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // generated skeletons (generic CRUD only - extend them)
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<ICartItemRepository, CartItemRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderEmailRepository, OrderEmailRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IReturnRequestRepository, ReturnRequestRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IShippingInfoRepository, ShippingInfoRepository>();
        return services;
    }

    public static IServiceCollection AddCloneEbayServices(this IServiceCollection services)
    {
        // cross-cutting infrastructure
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IEmailService, SmtpEmailService>();
        services.AddScoped<IOrderEmailService, OrderEmailService>();
        services.AddHostedService<CloneEbay.Web.Background.OrderEmailWorker>();

        // implemented by hand (Member 1 / 2)
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IBidService, BidService>();
        services.AddScoped<IBuyingActivityService, BuyingActivityService>();
        services.AddScoped<IOfferService, OfferService>();
        services.AddHostedService<CloneEbay.Web.Background.OfferExpiryWorker>();
        services.AddHostedService<CloneEbay.Web.Background.AuctionClosingWorker>();
        services.AddScoped<ICategoryService, CategoryService>();

        // payment plug-ins (Member 4): simulated PayPal + COD
        services.AddSingleton<IPaymentGateway, SimulatedPayPalGateway>();
        services.AddSingleton<IPaymentGateway, CashOnDeliveryGateway>();

        // generated skeleton services
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReturnRequestService, ReturnRequestService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<INotificationService, NotificationService>();
        return services;
    }
}
