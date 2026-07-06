using System;
using System.Collections.Generic;
using System.Text;
using TestingApp.Localization;
using Volo.Abp.Application.Services;

namespace TestingApp;

/* Inherit your application services from this class.
 */
public abstract class TestingAppAppService : ApplicationService
{
    protected TestingAppAppService()
    {
        LocalizationResource = typeof(TestingAppResource);
    }
}
