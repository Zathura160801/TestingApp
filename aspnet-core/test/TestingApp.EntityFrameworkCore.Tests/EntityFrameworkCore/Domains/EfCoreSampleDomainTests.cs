using TestingApp.Samples;
using Xunit;

namespace TestingApp.EntityFrameworkCore.Domains;

[Collection(TestingAppTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<TestingAppEntityFrameworkCoreTestModule>
{

}
