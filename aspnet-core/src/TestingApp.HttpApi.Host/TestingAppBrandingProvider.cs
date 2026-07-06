using Microsoft.Extensions.Localization;
using TestingApp.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace TestingApp;

[Dependency(ReplaceServices = true)]
public class TestingAppBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TestingAppResource> _localizer;

    public TestingAppBrandingProvider(IStringLocalizer<TestingAppResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
