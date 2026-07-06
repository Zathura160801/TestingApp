using TestingApp.Samples;
using Xunit;

namespace TestingApp.EntityFrameworkCore.Applications;

[Collection(TestingAppTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<TestingAppEntityFrameworkCoreTestModule>
{

}
