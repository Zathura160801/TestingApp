using TestingApp.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace TestingApp.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(TestingAppEntityFrameworkCoreModule),
    typeof(TestingAppApplicationContractsModule)
    )]
public class TestingAppDbMigratorModule : AbpModule
{
}
