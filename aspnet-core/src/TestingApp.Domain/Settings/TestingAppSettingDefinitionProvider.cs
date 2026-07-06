using Volo.Abp.Settings;

namespace TestingApp.Settings;

public class TestingAppSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(TestingAppSettings.MySetting1));
    }
}
