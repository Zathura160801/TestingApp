using Xunit;

namespace TestingApp.EntityFrameworkCore;

[CollectionDefinition(TestingAppTestConsts.CollectionDefinitionName)]
public class TestingAppEntityFrameworkCoreCollection : ICollectionFixture<TestingAppEntityFrameworkCoreFixture>
{

}
