using CryptoPortfolioTracker.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CryptoPortfolioTracker.Repository.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<User>(options)
{
    public DbSet<CryptoAsset> CryptoAsset { get; set; }
    public DbSet<Portfolio> Portfolio { get; set; }
    public DbSet<Transaction> Transaction { get; set; }
    public DbSet<Wallet> Wallet { get; set; }
}