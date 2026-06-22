using Microsoft.EntityFrameworkCore;
using dotNetlab2.Models;

namespace dotNetlab2.Data;

public class ViesDbContext : DbContext
{
    public DbSet<ViesCompany> Companies { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=ViesData.db");
    }
}