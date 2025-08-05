using Microsoft.EntityFrameworkCore;
using Maad.Infra.Data.Sql.Queries;
using Sahmie.Infra.Sql.Query.Periods.Entities;
using Sahmie.Infra.Sql.Query.Organs.Entities;
using Sahmie.Infra.Sql.Query.Roles.Entities;
using Sahmie.Infra.Sql.Query.Users.Entities;
using Sahmie.Infra.Sql.Query.SahmiehCerts.Entities;
using Sahmie.Infra.Sql.Query.Provinces.Entities;
using Sahmie.Infra.Sql.Query.Countries.Entities;
using Sahmie.Infra.Sql.Query.Cities.Entities;

namespace Sahmie.Infra.Sql.Query.Common;

public class SahmieQueryDbContext : BaseQueryDbContext
{
    #region Constructor & DI
    public SahmieQueryDbContext(DbContextOptions<SahmieQueryDbContext> options) : base(options)
    {
    }
    #endregion

    public DbSet<Organ> Organs { get; set; }
    public DbSet<TypesOrgan> TypesOrgans { get; set; }
    public DbSet<Period> Periods { get; set; }
    public DbSet<SubPeriod> SubPeriods { get; set; }
    public DbSet<Sarfasl> Sarfasls { get; set; }
    public DbSet<OrganSarfasl> OrganSarfasls { get; set; }
    public DbSet<SahmiehCerts.Entities.Sahmie> Sahmies { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserInRole> UsersInRoles { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Province> Provinces { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Exceptions.Entities.Exception> Exceptions { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
