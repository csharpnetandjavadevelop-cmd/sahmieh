using Microsoft.EntityFrameworkCore;
using Maad.Infra.Data.Sql.Queries; 
using Sahmie.Infra.Sql.Query.Periods.Entities;
using Sahmie.Infra.Sql.Query.Organs.Entities;

namespace Sahmie.Infra.Sql.Query.Common;

public class SahmieQueryDbContext : BaseQueryDbContext
{
    #region Constructor & DI
    public SahmieQueryDbContext(DbContextOptions<SahmieQueryDbContext> options) : base(options)
    {
    }
    #endregion

    public DbSet<Organ> Organs { get; set; }
    public DbSet<Period> Periods { get; set; }
    //public DbSet<ConfigAction> ConfigActions { get; set; }
    //public DbSet<Service> Services { get; set; }
    //public DbSet<Controller> Controllers { get; set; }
    //public DbSet<Action> Actions { get; set; }
    //public DbSet<UserAction> UserActions { get; set; } 
    //public DbSet<User> Users { get; set; }
    //public DbSet<Country> Countries { get; set; }
    //public DbSet<Province> Provinces { get; set; }
    //public DbSet<City> Cities { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
