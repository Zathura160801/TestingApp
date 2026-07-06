using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace TestingApp.Data;

/* This is used if database provider does't define
 * ITestingAppDbSchemaMigrator implementation.
 */
public class NullTestingAppDbSchemaMigrator : ITestingAppDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
