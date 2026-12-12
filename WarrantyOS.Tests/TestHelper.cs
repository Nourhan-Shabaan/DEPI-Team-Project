using DataAccess.Contexts;
using DataAccess.Repositories.Classes;
using DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WarrantyOS.Tests;

public static class TestHelper
{
    // Database وهمية جديدة (اسم فريد) لكل Test
    public static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    public static IUnitOfWork CreateUnitOfWork(ApplicationDbContext context)
        => new UnitOfWork(context);
}