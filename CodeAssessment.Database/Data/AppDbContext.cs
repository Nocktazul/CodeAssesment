using CodeAssessment.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeAssessment.Database.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) 
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Stk");
    }

    public DbSet<Product> Products { get; set; }
}