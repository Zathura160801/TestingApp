using TestingApp.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TestingApp.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class TestingAppController : AbpControllerBase
{
    protected TestingAppController()
    {
        LocalizationResource = typeof(TestingAppResource);
    }
}
