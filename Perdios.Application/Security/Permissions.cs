namespace Perdios.Application.Security;

public static class Permissions
{
    public const string UsersRead = "users.read";
    public const string UsersCreate = "users.create";
    public const string UsersUpdate = "users.update";
    public const string UsersDelete = "users.delete";
    public const string RolesRead = "roles.read";
    public const string RolesCreate = "roles.create";
    public const string RolesUpdate = "roles.update";
    public const string RolesDelete = "roles.delete";
    public const string PermissionsRead = "permissions.read";
    public const string PermissionsCreate = "permissions.create";
    public const string PermissionsUpdate = "permissions.update";
    public const string PermissionsDelete = "permissions.delete";
    public const string UserRolesRead = "user-roles.read";
    public const string UserRolesCreate = "user-roles.create";
    public const string UserRolesUpdate = "user-roles.update";
    public const string UserRolesDelete = "user-roles.delete";
    public const string RolePermissionsRead = "role-permissions.read";
    public const string RolePermissionsCreate = "role-permissions.create";
    public const string RolePermissionsUpdate = "role-permissions.update";
    public const string RolePermissionsDelete = "role-permissions.delete";
    public const string SystemEndpointsRead = "system.endpoints.read";
    public const string SystemCacheRead = "system.cache.read";
    public const string SystemCacheFlush = "system.cache.flush";
    public const string MenusRead = "menus.read";
    public const string MenusCreate = "menus.create";
    public const string MenusUpdate = "menus.update";
    public const string MenusDelete = "menus.delete";
    public const string ReportsRead = "reports.read";
    public const string SiteSettingsRead = "site-settings.read";
    public const string SiteSettingsCreate = "site-settings.create";
    public const string SiteSettingsUpdate = "site-settings.update";
    public const string SiteSettingsDelete = "site-settings.delete";
    public const string BankAccountsRead = "bank-accounts.read";
    public const string BankAccountsCreate = "bank-accounts.create";
    public const string BankAccountsUpdate = "bank-accounts.update";
    public const string BankAccountsDelete = "bank-accounts.delete";
    public const string BankAccountsReveal = "bank-accounts.reveal";
    public const string CardsRead = "cards.read";
    public const string CardsCreate = "cards.create";
    public const string CardsUpdate = "cards.update";
    public const string CardsDelete = "cards.delete";
    public const string CardsReveal = "cards.reveal";
    public const string PasswordEntriesRead = "password-entries.read";
    public const string PasswordEntriesCreate = "password-entries.create";
    public const string PasswordEntriesUpdate = "password-entries.update";
    public const string PasswordEntriesDelete = "password-entries.delete";
    public const string PasswordEntriesReveal = "password-entries.reveal";
    public const string PropertyDocumentsRead = "property-documents.read";
    public const string PropertyDocumentsCreate = "property-documents.create";
    public const string PropertyDocumentsUpdate = "property-documents.update";
    public const string PropertyDocumentsDelete = "property-documents.delete";
    public const string FinanceTransactionsRead = "finance-transactions.read";
    public const string FinanceTransactionsCreate = "finance-transactions.create";
    public const string FinanceTransactionsUpdate = "finance-transactions.update";
    public const string FinanceTransactionsDelete = "finance-transactions.delete";
    public const string FinanceCategoriesRead = "finance-categories.read";
    public const string FinanceCategoriesCreate = "finance-categories.create";
    public const string FinanceCategoriesUpdate = "finance-categories.update";
    public const string FinanceCategoriesDelete = "finance-categories.delete";
    public const string RecurringTemplatesRead = "recurring-templates.read";
    public const string RecurringTemplatesCreate = "recurring-templates.create";
    public const string RecurringTemplatesUpdate = "recurring-templates.update";
    public const string RecurringTemplatesDelete = "recurring-templates.delete";
    public const string FinanceReportsRead = "finance-reports.read";
    public const string InvestmentsRead = "investments.read";
    public const string InvestmentsCreate = "investments.create";
    public const string InvestmentsUpdate = "investments.update";
    public const string InvestmentsDelete = "investments.delete";
    public const string ClientsRead = "clients.read";
    public const string ClientsCreate = "clients.create";
    public const string ClientsUpdate = "clients.update";
    public const string ClientsDelete = "clients.delete";
    public const string ProjectsRead = "projects.read";
    public const string ProjectsCreate = "projects.create";
    public const string ProjectsUpdate = "projects.update";
    public const string ProjectsDelete = "projects.delete";
    public const string InvoicesRead = "invoices.read";
    public const string InvoicesCreate = "invoices.create";
    public const string InvoicesUpdate = "invoices.update";
    public const string InvoicesDelete = "invoices.delete";
    public const string LearningItemsRead = "learning-items.read";
    public const string LearningItemsCreate = "learning-items.create";
    public const string LearningItemsUpdate = "learning-items.update";
    public const string LearningItemsDelete = "learning-items.delete";
    public const string TasksRead = "tasks.read";
    public const string TasksCreate = "tasks.create";
    public const string TasksUpdate = "tasks.update";
    public const string TasksDelete = "tasks.delete";
    public const string BlogPostsRead = "blog-posts.read";
    public const string BlogPostsCreate = "blog-posts.create";
    public const string BlogPostsUpdate = "blog-posts.update";
    public const string BlogPostsDelete = "blog-posts.delete";
    public const string PortfolioProjectsRead = "portfolio-projects.read";
    public const string PortfolioProjectsCreate = "portfolio-projects.create";
    public const string PortfolioProjectsUpdate = "portfolio-projects.update";
    public const string PortfolioProjectsDelete = "portfolio-projects.delete";
    public const string AboutPageUpdate = "about-page.update";
    public const string CvUpdate = "cv.update";
    public const string ContactMessagesRead = "contact-messages.read";
    public const string ContactMessagesDelete = "contact-messages.delete";
    public const string DashboardRead = "dashboard.read";

    public static readonly string[] All =
    [
        UsersRead,
        UsersCreate,
        UsersUpdate,
        UsersDelete,
        RolesRead,
        RolesCreate,
        RolesUpdate,
        RolesDelete,
        PermissionsRead,
        PermissionsCreate,
        PermissionsUpdate,
        PermissionsDelete,
        UserRolesRead,
        UserRolesCreate,
        UserRolesUpdate,
        UserRolesDelete,
        RolePermissionsRead,
        RolePermissionsCreate,
        RolePermissionsUpdate,
        RolePermissionsDelete,
        MenusRead,
        MenusCreate,
        MenusUpdate,
        MenusDelete,
        ReportsRead,
        SiteSettingsRead,
        SiteSettingsCreate,
        SiteSettingsUpdate,
        SiteSettingsDelete,
        BankAccountsRead,
        BankAccountsCreate,
        BankAccountsUpdate,
        BankAccountsDelete,
        BankAccountsReveal,
        CardsRead,
        CardsCreate,
        CardsUpdate,
        CardsDelete,
        CardsReveal,
        PasswordEntriesRead,
        PasswordEntriesCreate,
        PasswordEntriesUpdate,
        PasswordEntriesDelete,
        PasswordEntriesReveal,
        PropertyDocumentsRead,
        PropertyDocumentsCreate,
        PropertyDocumentsUpdate,
        PropertyDocumentsDelete,
        FinanceTransactionsRead,
        FinanceTransactionsCreate,
        FinanceTransactionsUpdate,
        FinanceTransactionsDelete,
        FinanceCategoriesRead,
        FinanceCategoriesCreate,
        FinanceCategoriesUpdate,
        FinanceCategoriesDelete,
        RecurringTemplatesRead,
        RecurringTemplatesCreate,
        RecurringTemplatesUpdate,
        RecurringTemplatesDelete,
        FinanceReportsRead,
        InvestmentsRead,
        InvestmentsCreate,
        InvestmentsUpdate,
        InvestmentsDelete,
        ClientsRead,
        ClientsCreate,
        ClientsUpdate,
        ClientsDelete,
        ProjectsRead,
        ProjectsCreate,
        ProjectsUpdate,
        ProjectsDelete,
        InvoicesRead,
        InvoicesCreate,
        InvoicesUpdate,
        InvoicesDelete,
        LearningItemsRead,
        LearningItemsCreate,
        LearningItemsUpdate,
        LearningItemsDelete,
        TasksRead,
        TasksCreate,
        TasksUpdate,
        TasksDelete,
        BlogPostsRead,
        BlogPostsCreate,
        BlogPostsUpdate,
        BlogPostsDelete,
        PortfolioProjectsRead,
        PortfolioProjectsCreate,
        PortfolioProjectsUpdate,
        PortfolioProjectsDelete,
        AboutPageUpdate,
        CvUpdate,
        ContactMessagesRead,
        ContactMessagesDelete,
        DashboardRead,
        SystemEndpointsRead,
        SystemCacheRead,
        SystemCacheFlush
    ];
}
