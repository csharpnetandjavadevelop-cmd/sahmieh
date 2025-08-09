using Microsoft.EntityFrameworkCore;
using Maad.Infra.Data.Sql.Commands;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Entities;
using Sahmie.Core.Domain.Users.Entities;
using Sahmie.Core.Domain.Roles.Entities;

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
    public DbSet<TypesOrgan> TypesOrgans { get; set; }
    public DbSet<Period> Periods { get; set; }
    public DbSet<SubPeriod> SubPeriods { get; set; }
    public DbSet<Sarfasl> Sarfasls { get; set; }
    public DbSet<OrganSarfasl> OrganSarfasls { get; set; }
    public DbSet<SahmieCertificate> Sahmies { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UsersInRole> UsersInRoles { get; set; }
    public DbSet<Core.Domain.Exceptions.Entities.Exception> Exceptions { get; set; }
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
