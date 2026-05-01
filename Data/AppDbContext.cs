using Microsoft.EntityFrameworkCore;
using TalentBoard.API.Models;

namespace TalentBoard.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

    public DbSet<Talent> Talents => Set<Talent>();
    public DbSet<Campus> Campuses => Set<Campus>();
}