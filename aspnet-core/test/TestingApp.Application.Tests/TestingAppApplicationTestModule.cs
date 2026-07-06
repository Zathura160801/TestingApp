using Volo.Abp.Modularity;

namespace TestingApp;

[DependsOn(
    typeof(TestingAppApplicationModule),
    typeof(TestingAppDomainTestModule)
)]
public class TestingAppApplicationTestModule : AbpModule
{

}
