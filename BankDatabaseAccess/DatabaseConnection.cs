using Microsoft.EntityFrameworkCore;
using System;

namespace BankDatabaseAccess
{
    public class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options)
        {
        }

        // DbSet properties for entities would go here
    }

    public static class DatabaseConnection
    {
        public enum Error
        {
            UsernameExist = 4001
        }

        private static readonly Lazy<BankDbContext> _context = new Lazy<BankDbContext>(() =>
        {
            var optionsBuilder = new DbContextOptionsBuilder<BankDbContext>();
            var connectionString = Environment.GetEnvironmentVariable("BANK_DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("BANK_DB_CONNECTION environment variable is not configured.");
            }

            optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure();
            });

            return new BankDbContext(optionsBuilder.Options);
        });

        public static BankDbContext Context => _context.Value;

        public static int Execute(string query)
        {
            throw new NotSupportedException("Direct SQL execution is not supported. Use Entity Framework Core DbContext instead.");
        }
    }
}
