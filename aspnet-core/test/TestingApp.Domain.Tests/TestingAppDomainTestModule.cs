using Volo.Abp.Modularity;

namespace TestingApp;

[DependsOn(
    typeof(TestingAppDomainModule),
    typeof(TestingAppTestBaseModule)
)]
public class TestingAppDomainTestModule : AbpModule
{

}
