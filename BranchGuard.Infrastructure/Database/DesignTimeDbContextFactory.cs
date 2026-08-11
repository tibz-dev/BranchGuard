using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BranchGuard.Infrastructure.Database;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<BranchGuardDbContext>
{
    public BranchGuardDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BranchGuardDbContext>();
        optionsBuilder.UseSqlite("Data Source=branchguard.db");
        return new BranchGuardDbContext(optionsBuilder.Options);
    }
}