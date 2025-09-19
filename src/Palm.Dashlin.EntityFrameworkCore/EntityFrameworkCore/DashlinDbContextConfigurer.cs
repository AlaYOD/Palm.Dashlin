using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Palm.Dashlin.EntityFrameworkCore;

public static class DashlinDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<DashlinDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<DashlinDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
