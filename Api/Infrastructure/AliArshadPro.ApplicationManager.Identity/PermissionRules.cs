using AliArshadPro.ApplicationManager.Identity.Permissions;

namespace AliArshadPro.ApplicationManager.Identity;

public static class PermissionRules
{
    public static Dictionary<string, string> Rules = new()
    {
        // Application Role Permissions
        {"ApplicationRolePermissions.List", ApplicationRolePermissions.List},
        {"ApplicationRolePermissions.View", ApplicationRolePermissions.View},
        {"ApplicationRolePermissions.Create",ApplicationRolePermissions.Create},
        {"ApplicationRolePermissions.Edit",ApplicationRolePermissions.Edit},
        {"ApplicationRolePermissions.Delete",ApplicationRolePermissions.Delete},
        {"ApplicationRolePermissions.AssignRolePermission",ApplicationRolePermissions.AssignRolePermission},
        {"ApplicationRolePermissions.RemoveRolePermission",ApplicationRolePermissions.RemoveRolePermission},

        // Application User Permissions
        {"ApplicationUserPermissions.List",ApplicationUserPermissions.List},
        {"ApplicationUserPermissions.View",ApplicationUserPermissions.View},
        {"ApplicationUserPermissions.Create",ApplicationUserPermissions.Create},
        {"ApplicationUserPermissions.Edit",ApplicationUserPermissions.Edit},
        {"ApplicationUserPermissions.Delete",ApplicationUserPermissions.Delete},
        {"ApplicationUserPermissions.ChangePassword",ApplicationUserPermissions.ChangePassword},
        {"ApplicationUserPermissions.AssignRole",ApplicationUserPermissions.AssignRole},
        {"ApplicationUserPermissions.RemoveRole",ApplicationUserPermissions.RemoveRole},
        
        // Application Tenant Permissions
        {"ApplicationTenantPermissions.List", ApplicationTenantPermissions.List},
        {"ApplicationTenantPermissions.View", ApplicationTenantPermissions.View},
        {"ApplicationTenantPermissions.Create", ApplicationTenantPermissions.Create},
        {"ApplicationTenantPermissions.Edit", ApplicationTenantPermissions.Edit},
        {"ApplicationTenantPermissions.Delete", ApplicationTenantPermissions.Delete},

        // Application Permissions
        {"ApplicationApplicationPermissions.List", ApplicationApplicationPermissions.List},
        {"ApplicationApplicationPermissions.View", ApplicationApplicationPermissions.View},
        {"ApplicationApplicationPermissions.Create", ApplicationApplicationPermissions.Create},
        {"ApplicationApplicationPermissions.Edit", ApplicationApplicationPermissions.Edit},
        {"ApplicationApplicationPermissions.Delete", ApplicationApplicationPermissions.Delete},

        // Service Permissions
        {"ApplicationServicePermissions.List", ApplicationServicePermissions.List},
        {"ApplicationServicePermissions.View", ApplicationServicePermissions.View},
        {"ApplicationServicePermissions.Create", ApplicationServicePermissions.Create},
        {"ApplicationServicePermissions.Edit", ApplicationServicePermissions.Edit},
        {"ApplicationServicePermissions.Delete", ApplicationServicePermissions.Delete},

        // Subscription Plan Permissions
        {"ApplicationSubscriptionPlanPermissions.List", ApplicationSubscriptionPlanPermissions.List},
        {"ApplicationSubscriptionPlanPermissions.View", ApplicationSubscriptionPlanPermissions.View},
        {"ApplicationSubscriptionPlanPermissions.Create", ApplicationSubscriptionPlanPermissions.Create},
        {"ApplicationSubscriptionPlanPermissions.Edit", ApplicationSubscriptionPlanPermissions.Edit},
        {"ApplicationSubscriptionPlanPermissions.Delete", ApplicationSubscriptionPlanPermissions.Delete},

        // Tenant Subscription Permissions
        {"ApplicationTenantSubscriptionPermissions.List", ApplicationTenantSubscriptionPermissions.List},
        {"ApplicationTenantSubscriptionPermissions.View", ApplicationTenantSubscriptionPermissions.View},
        {"ApplicationTenantSubscriptionPermissions.Create", ApplicationTenantSubscriptionPermissions.Create},
        {"ApplicationTenantSubscriptionPermissions.Edit", ApplicationTenantSubscriptionPermissions.Edit},
        {"ApplicationTenantSubscriptionPermissions.Delete", ApplicationTenantSubscriptionPermissions.Delete},

        // Proxy (Clusters)
        {"ApplicationProxyPermissions.ClusterList", ApplicationProxyPermissions.ClusterList},
        {"ApplicationProxyPermissions.ClusterView", ApplicationProxyPermissions.ClusterView},
        {"ApplicationProxyPermissions.ClusterCreate", ApplicationProxyPermissions.ClusterCreate},
        {"ApplicationProxyPermissions.ClusterEdit", ApplicationProxyPermissions.ClusterEdit},
        {"ApplicationProxyPermissions.ClusterDelete", ApplicationProxyPermissions.ClusterDelete},

        // Proxy (Routes)
        {"ApplicationProxyPermissions.RouteList", ApplicationProxyPermissions.RouteList},
        {"ApplicationProxyPermissions.RouteView", ApplicationProxyPermissions.RouteView},
        {"ApplicationProxyPermissions.RouteCreate", ApplicationProxyPermissions.RouteCreate},
        {"ApplicationProxyPermissions.RouteEdit", ApplicationProxyPermissions.RouteEdit},
        {"ApplicationProxyPermissions.RouteDelete", ApplicationProxyPermissions.RouteDelete},

        // Lookup Permissions
        {"ApplicationLookupPermissions.Tenants", ApplicationLookupPermissions.Tenants},
        {"ApplicationLookupPermissions.Roles", ApplicationLookupPermissions.Roles},
        {"ApplicationLookupPermissions.Permissions", ApplicationLookupPermissions.Permissions},
        {"ApplicationLookupPermissions.Applications", ApplicationLookupPermissions.Applications},
        {"ApplicationLookupPermissions.Services", ApplicationLookupPermissions.Services},
        {"ApplicationLookupPermissions.SubscriptionPlans", ApplicationLookupPermissions.SubscriptionPlans},
        {"ApplicationLookupPermissions.TenantSubscriptions", ApplicationLookupPermissions.TenantSubscriptions},
        {"ApplicationLookupPermissions.PermissionsGrouped", ApplicationLookupPermissions.PermissionsGrouped},
        {"ApplicationLookupPermissions.ServicesGrouped", ApplicationLookupPermissions.ServicesGrouped},
    };
}
