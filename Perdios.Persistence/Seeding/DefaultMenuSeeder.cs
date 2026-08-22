using Microsoft.EntityFrameworkCore;
using Perdios.Application.Security;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Seeding
{
    public static class DefaultMenuSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext dbContext)
        {
            await UpsertMenuAsync(dbContext, "Dashboard", "/dashboard", "dashboard", Permissions.DashboardRead, null);
            await UpsertMenuAsync(dbContext, "Bank Accounts", "/bank-accounts", "Landmark", Permissions.BankAccountsRead, null);
            await UpsertMenuAsync(dbContext, "Cards", "/cards", "CreditCard", Permissions.CardsRead, null);
            await UpsertMenuAsync(dbContext, "Password Vault", "/passwords", "KeyRound", Permissions.PasswordEntriesRead, null);
            await UpsertMenuAsync(dbContext, "Documents", "/documents", "FolderOpen", Permissions.PropertyDocumentsRead, null);
            var finance = await UpsertMenuAsync(dbContext, "Finance", null, "Wallet", null, null);
            await UpsertMenuAsync(dbContext, "Transactions", "/finance/transactions", "ArrowLeftRight", Permissions.FinanceTransactionsRead, finance);
            await UpsertMenuAsync(dbContext, "Categories", "/finance/categories", "Tags", Permissions.FinanceCategoriesRead, finance);
            await UpsertMenuAsync(dbContext, "Recurring", "/finance/recurring", "Repeat", Permissions.RecurringTemplatesRead, finance);
            await UpsertMenuAsync(dbContext, "Monthly Report", "/finance/report", "PieChart", Permissions.FinanceReportsRead, finance);
            await UpsertMenuAsync(dbContext, "Investments", "/investments", "LineChart", Permissions.InvestmentsRead, null);
            await UpsertMenuAsync(dbContext, "Portfolio Summary", "/investments/portfolio-summary", "PieChart", Permissions.InvestmentsRead, null);
            var freelance = await UpsertMenuAsync(dbContext, "Freelance", null, "Briefcase", null, null);
            await UpsertMenuAsync(dbContext, "Clients", "/freelance/clients", "Users", Permissions.ClientsRead, freelance);
            await UpsertMenuAsync(dbContext, "Projects", "/freelance/projects", "FolderKanban", Permissions.ProjectsRead, freelance);
            await UpsertMenuAsync(dbContext, "Invoices", "/freelance/invoices", "FileText", Permissions.InvoicesRead, freelance);
            await UpsertMenuAsync(dbContext, "Learning Tracker", "/learning", "GraduationCap", Permissions.LearningItemsRead, null);
            await UpsertMenuAsync(dbContext, "Tasks", "/tasks", "ListTodo", Permissions.TasksRead, null);
            var content = await UpsertMenuAsync(dbContext, "Blog & Portfolio", null, "Newspaper", null, null);
            await UpsertMenuAsync(dbContext, "Blog Posts", "/blog-admin/posts", "FileText", Permissions.BlogPostsRead, content);
            await UpsertMenuAsync(dbContext, "Portfolio", "/blog-admin/portfolio", "Briefcase", Permissions.PortfolioProjectsRead, content);
            await UpsertMenuAsync(dbContext, "About Page", "/blog-admin/about", "UserCircle", Permissions.AboutPageUpdate, content);
            await UpsertMenuAsync(dbContext, "CV", "/blog-admin/cv", "FileBadge", Permissions.CvUpdate, content);
            await UpsertMenuAsync(dbContext, "Contact Messages", "/blog-admin/contact-messages", "Mail", Permissions.ContactMessagesRead, content);
            var configuration = await UpsertMenuAsync(dbContext, "Configuration", null, "settings", null, null);

            await UpsertMenuAsync(dbContext, "Users", "/users", "users", Permissions.UsersRead, configuration);
            await UpsertMenuAsync(dbContext, "Roles", "/roles", "roles", Permissions.RolesRead, configuration);
            await UpsertMenuAsync(dbContext, "Permissions", "/permissions", "permissions", Permissions.PermissionsRead, configuration);
            await UpsertMenuAsync(dbContext, "User Roles", "/users/roles", "user-roles", Permissions.UserRolesRead, configuration);
            await UpsertMenuAsync(dbContext, "Role Permissions", "/roles/permissions", "role-permissions", Permissions.RolePermissionsRead, configuration);
            // Example additional menu: Reports (requires reports.read permission)
            await UpsertMenuAsync(dbContext, "Reports", "/reports", "chart-bar", Permissions.ReportsRead, configuration);

            await dbContext.SaveChangesAsync();
        }

        private static async Task<Menu> UpsertMenuAsync(
            ApplicationDbContext dbContext,
            string title,
            string? url,
            string? icon,
            string? requiredPermission,
            Menu? parentMenu)
        {
            var menu = await dbContext.Menus.FirstOrDefaultAsync(existing => existing.Title == title);
            if (menu is null)
            {
                menu = new Menu { Title = title };
                dbContext.Menus.Add(menu);
            }

            menu.Url = url;
            menu.Icon = icon;
            menu.RequiredPermission = requiredPermission;
            menu.ParentMenu = parentMenu;
            menu.ParentMenuId = parentMenu?.Id;

            return menu;
        }
    }
}
