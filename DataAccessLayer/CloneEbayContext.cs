using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>
/// EF Core context for CloneEbayDB. The database columns are camelCase (userId, avatarURL ...),
/// the C# properties are PascalCase - a naming rule at the end of OnModelCreating maps them automatically,
/// so a new entity only needs ToTable(...) here.
/// </summary>
public class CloneEbayContext : DbContext
{
    public CloneEbayContext() { }

    public CloneEbayContext(DbContextOptions<CloneEbayContext> options) : base(options) { }

    public virtual DbSet<User> Users => Set<User>();
    public virtual DbSet<Address> Addresses => Set<Address>();
    public virtual DbSet<Category> Categories => Set<Category>();
    public virtual DbSet<Product> Products => Set<Product>();
    public virtual DbSet<Bid> Bids => Set<Bid>();
    public virtual DbSet<AuctionResult> AuctionResults => Set<AuctionResult>();
    public virtual DbSet<Offer> Offers => Set<Offer>();
    public virtual DbSet<Order> Orders => Set<Order>();
    public virtual DbSet<OrderEmailOutbox> OrderEmails => Set<OrderEmailOutbox>();
    public virtual DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public virtual DbSet<Payment> Payments => Set<Payment>();
    public virtual DbSet<ShippingInfo> ShippingInfos => Set<ShippingInfo>();
    public virtual DbSet<ReturnRequest> ReturnRequests => Set<ReturnRequest>();
    public virtual DbSet<Review> Reviews => Set<Review>();
    public virtual DbSet<Coupon> Coupons => Set<Coupon>();
    public virtual DbSet<Inventory> Inventories => Set<Inventory>();
    public virtual DbSet<Store> Stores => Set<Store>();
    public virtual DbSet<CartItem> CartItems => Set<CartItem>();
    public virtual DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        optionsBuilder.UseSqlServer(AppConfig.Instance.ConnectionString, sql =>
        {
            // transient failures (failover, network blips) are retried automatically
            sql.EnableRetryOnFailure(maxRetryCount: 3);
        });
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // ---- table names ----
        mb.Entity<User>().ToTable("User");
        mb.Entity<Address>().ToTable("Address");
        mb.Entity<Category>().ToTable("Category");
        mb.Entity<Product>().ToTable("Product");
        mb.Entity<Bid>().ToTable("Bid");
        mb.Entity<AuctionResult>().ToTable("AuctionResult").HasKey(a => a.ProductId);
        mb.Entity<AuctionResult>().Property(a => a.ProductId).ValueGeneratedNever();
        mb.Entity<AuctionResult>().Property(a => a.Outcome).HasMaxLength(20);
        mb.Entity<Offer>().ToTable("Offer");
        mb.Entity<Offer>().Property(o => o.Status).HasMaxLength(20);
        mb.Entity<Order>().ToTable("OrderTable");
        mb.Entity<OrderEmailOutbox>().ToTable("OrderEmailOutbox").HasKey(x => x.OrderId);
        mb.Entity<OrderEmailOutbox>().Property(x => x.OrderId).ValueGeneratedNever();
        mb.Entity<OrderEmailOutbox>().Property(x => x.Recipient).HasMaxLength(254);
        mb.Entity<OrderEmailOutbox>().Property(x => x.Status).HasMaxLength(20);
        mb.Entity<OrderEmailOutbox>().Property(x => x.FailureReason).HasMaxLength(200);
        mb.Entity<OrderItem>().ToTable("OrderItem");
        mb.Entity<OrderItem>().Property(x => x.PurchaseType).HasMaxLength(20);
        mb.Entity<Payment>().ToTable("Payment");
        mb.Entity<ShippingInfo>().ToTable("ShippingInfo");
        mb.Entity<ReturnRequest>().ToTable("ReturnRequest");
        mb.Entity<Review>().ToTable("Review");
        mb.Entity<Coupon>().ToTable("Coupon");
        mb.Entity<Inventory>().ToTable("Inventory");
        mb.Entity<Store>().ToTable("Store");
        mb.Entity<CartItem>().ToTable("CartItem");
        mb.Entity<Notification>().ToTable("Notification");

        // ---- relationships with navigation properties (add yours here) ----
        mb.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
        mb.Entity<Product>().HasOne(p => p.Seller).WithMany(u => u.Products).HasForeignKey(p => p.SellerId);
        mb.Entity<Review>().HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductId);
        mb.Entity<Review>().HasOne(r => r.Reviewer).WithMany().HasForeignKey(r => r.ReviewerId);
        mb.Entity<Inventory>().HasOne(i => i.Product).WithMany(p => p.Inventories).HasForeignKey(i => i.ProductId);

        // ---- global conventions (must stay at the end) ----
        foreach (var entity in mb.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                // Id -> id, UserId -> userId, AvatarURL -> avatarURL
                var name = property.Name;
                property.SetColumnName(char.ToLowerInvariant(name[0]) + name.Substring(1));

                var type = property.ClrType;
                if (type == typeof(decimal) || type == typeof(decimal?))
                {
                    int precision = 10, scale = 2;
                    if (name == "DiscountPercent" || name == "PositiveRate") { precision = 5; scale = 2; }
                    if (name == "AverageRating") { precision = 3; scale = 2; }
                    if (name is "ShipCostRating" or "ShipSpeedRating" or "CommRating") { precision = 3; scale = 1; }
                    property.SetPrecision(precision);
                    property.SetScale(scale);
                }
                else if (type == typeof(DateTime) || type == typeof(DateTime?))
                {
                    property.SetColumnType("datetime");
                }
            }

            // never cascade-delete through EF: deletes are decided by the service layer
            foreach (var fk in entity.GetForeignKeys())
                fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
