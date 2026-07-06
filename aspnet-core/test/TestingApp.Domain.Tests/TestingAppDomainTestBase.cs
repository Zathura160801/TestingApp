using Volo.Abp.Modularity;

namespace TestingApp;

/* Inherit from this class for your domain layer tests. */
public abstract class TestingAppDomainTestBase<TStartupModule> : TestingAppTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
