using Microsoft.EntityFrameworkCore;

namespace ToolsApi.Api
{
    public class ToolsDbContext(DbContextOptions<ToolsDbContext> options) : DbContext(options)
    {
        public DbSet<Tool> Tools => Set<Tool>();
    }
}
