using Microsoft.EntityFrameworkCore;
using ProductClientsHub.API.Entities;
using SQLitePCL;
namespace ProductClientsHub.API.Infrastructure;

public class ProductClientHubDbContext : DbContext
{
  static ProductClientHubDbContext()
  {
    Batteries_V2.Init();
  }

  private static readonly ILoggerFactory _loggerFactory =
    LoggerFactory.Create(builder => builder.AddConsole());

  public DbSet<Client> Clients { get; set; } = default!;
  public DbSet<Product> Products { get; set; }  = default!;

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    if (!optionsBuilder.IsConfigured)
    {
      optionsBuilder.UseSqlite(
        "Data Source=/Users/luisafonsocaputo/Documents/back-end/_c#/ProductClientsHub.API/ProductClientsHub.Comunication/Database/ProductClientHub.db"
      )
      .UseLoggerFactory(_loggerFactory)
      .EnableSensitiveDataLogging()
      .EnableDetailedErrors();   
    }
  }
}