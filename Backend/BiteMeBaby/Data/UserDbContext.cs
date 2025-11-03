using Microsoft.EntityFrameworkCore;
using BiteMeBaby.Models;

namespace BiteMeBaby.Data
{
    public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<OrderTracker> OrderTrackers { get; set; }
        public DbSet<Fileupload> FileUploads { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<EmailVerification> EmailVerifications { get; set; }

    }
}
