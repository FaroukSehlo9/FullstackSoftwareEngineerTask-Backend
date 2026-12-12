using Microsoft.EntityFrameworkCore;
namespace FullstackSoftwareEngineerTask.Infrastructure.Persistence;
public sealed class DBContext(DbContextOptions<DBContext> options) : DbContext(options);
