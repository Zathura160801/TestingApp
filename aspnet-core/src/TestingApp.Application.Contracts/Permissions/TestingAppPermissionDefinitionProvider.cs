using TestingApp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TestingApp.Permissions;

public class TestingAppPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TestingAppPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(TestingAppPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TestingAppResource>(name);
    }
}
