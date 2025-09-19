using Abp.Zero.EntityFrameworkCore;
using Palm.Dashlin.Authorization.Roles;
using Palm.Dashlin.Authorization.Users;
using Palm.Dashlin.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace Palm.Dashlin.EntityFrameworkCore;

public class DashlinDbContext : AbpZeroDbContext<Tenant, Role, User, DashlinDbContext>
{
    /* Define a DbSet for each entity of the application */

    public DashlinDbContext(DbContextOptions<DashlinDbContext> options)
        : base(options)
    {
    }
}
