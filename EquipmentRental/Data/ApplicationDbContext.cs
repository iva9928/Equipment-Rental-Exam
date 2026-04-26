using EquipmentRental.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<EquipmentItem> EquipmentItems { get; set; }
    public DbSet<RentalRequest> RentalRequests { get; set; }
    public DbSet<RentalRequestItem> RentalRequestItems { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RentalRequestItem>()
            .HasKey(x => new { x.RentalRequestId, x.EquipmentItemId });

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "admin-role", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "1" },
            new IdentityRole { Id = "user-role", Name = "User", NormalizedName = "USER", ConcurrencyStamp = "2" }
        );

        builder.Entity<EquipmentItem>().HasData(
    new EquipmentItem
    {
        Id = 1,
        Name = "Washing Machine",
        Description = "Front load washing machine",
        Quantity = 3,
        ImageUrl = "https://cdncloudcart.com/402/products/images/132687/peralna-crown-lw-86t--6-00-kg-800-ob-min--d--bal-63b3dd803a3f2_800x800.jpeg?1672732063",
        Condition = "New"
    },
    new EquipmentItem
    {
        Id = 2,
        Name = "Refrigerator",
        Description = "Energy efficient fridge",
        Quantity = 2,
        ImageUrl = "https://cdncloudcart.com/402/products/images/160364/hladilnik-side-by-side-samsung-rh68dg853ds9ef-682d9916cd514_800x800.jpeg?1747818800",
        Condition = "Used"
    }
);


    }
}