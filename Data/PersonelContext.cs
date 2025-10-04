using Microsoft.EntityFrameworkCore;
using PersonelProje.Models;

namespace PersonelProje.Data;

public class PersonelContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=personel.db");

    }
    public DbSet<Personel> personels { get; set; }
}