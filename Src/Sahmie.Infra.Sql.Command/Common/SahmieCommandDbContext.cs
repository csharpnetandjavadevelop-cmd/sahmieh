using Microsoft.EntityFrameworkCore;
using Maad.Infra.Data.Sql.Commands;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Infra.Sql.Command.Common;

public class SahmieCommandDbContext : BaseCommandDbContext
{
    #region DI & Ctor
    public SahmieCommandDbContext(DbContextOptions<SahmieCommandDbContext> options) : base(options)
    {
    }
    #endregion

    #region DbSets

    public DbSet<Organ> Organs { get; set; }
    public DbSet<Period> Periods { get; set; }
    //public DbSet<ConfigAction> ConfigActions { get; set; }
    //public DbSet<Service> Services { get; set; }
    //public DbSet<Controller> Controllers { get; set; }
    //public DbSet<Core.Domain.Services.Entities.Action> Actions { get; set; } 
    //public DbSet<UserAction> UserActions { get; set; }
    //public DbSet<User> Users { get; set; }
    //public DbSet<Country> Countries { get; set; }
    //public DbSet<Province> Provinces { get; set; }
    //public DbSet<City> Cities { get; set; }
    #endregion

    #region OnModelCreating
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        base.OnModelCreating(builder);
    }
    #endregion
}
