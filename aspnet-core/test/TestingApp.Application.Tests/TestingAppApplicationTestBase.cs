using Volo.Abp.Modularity;

namespace TestingApp;

public abstract class TestingAppApplicationTestBase<TStartupModule> : TestingAppTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
