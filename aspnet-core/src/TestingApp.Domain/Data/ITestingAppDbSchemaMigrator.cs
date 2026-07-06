using System.Threading.Tasks;

namespace TestingApp.Data;

public interface ITestingAppDbSchemaMigrator
{
    Task MigrateAsync();
}
