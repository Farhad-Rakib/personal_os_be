using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.AboutPage;
using Perdios.Application.Auth;
using Perdios.Application.BankAccounts;
using Perdios.Application.BlogPosts;
using Perdios.Application.Cards;
using Perdios.Application.Clients;
using Perdios.Application.Cv;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Contact;
using Perdios.Application.Dashboard;
using Perdios.Application.FinanceCategories;
using Perdios.Application.FinanceReports;
using Perdios.Application.FinanceTransactions;
using Perdios.Application.Investments;
using Perdios.Application.Invoices;
using Perdios.Application.LearningItems;
using Perdios.Application.Menu;
using Perdios.Application.Notifications;
using Perdios.Application.Permissions;
using Perdios.Application.PasswordEntries;
using Perdios.Application.PortfolioProjects;
using Perdios.Application.Projects;
using Perdios.Application.PropertyDocuments;
using Perdios.Application.Public;
using Perdios.Application.RecurringTransactionTemplates;
using Perdios.Application.Roles;
using Perdios.Application.SiteSettings;
using Perdios.Application.Tasks;
using Perdios.Application.Users;
using Perdios.Application.Vault;

namespace Perdios.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<ISiteSettingService, SiteSettingService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IVaultService, VaultService>();
        services.AddScoped<IBankAccountService, BankAccountService>();
        services.AddScoped<ICardService, CardService>();
        services.AddScoped<IPasswordEntryService, PasswordEntryService>();
        services.AddScoped<IPasswordGeneratorService, PasswordGeneratorService>();
        services.AddScoped<IPropertyDocumentService, PropertyDocumentService>();
        services.AddScoped<IFinanceCategoryService, FinanceCategoryService>();
        services.AddScoped<IFinanceTransactionService, FinanceTransactionService>();
        services.AddScoped<IRecurringTransactionTemplateService, RecurringTransactionTemplateService>();
        services.AddScoped<IFinanceReportService, FinanceReportService>();
        services.AddSingleton<IScheduledJob, RecurringTransactionGenerationJob>();
        services.AddScoped<IInvestmentService, InvestmentService>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<ILearningItemService, LearningItemService>();
        services.AddScoped<ITaskItemService, TaskItemService>();
        services.AddScoped<IBlogPostService, BlogPostService>();
        services.AddScoped<IPortfolioProjectService, PortfolioProjectService>();
        services.AddScoped<IAboutPageService, AboutPageService>();
        services.AddScoped<ICvProfileService, CvProfileService>();
        services.AddScoped<IWorkExperienceService, WorkExperienceService>();
        services.AddScoped<ISkillCategoryService, SkillCategoryService>();
        services.AddScoped<IEducationEntryService, EducationEntryService>();
        services.AddScoped<IPublicBlogService, PublicBlogService>();
        services.AddScoped<IPublicPortfolioService, PublicPortfolioService>();
        services.AddScoped<IPublicAboutService, PublicAboutService>();
        services.AddScoped<IPublicCvService, PublicCvService>();
        services.AddScoped<IContactMessageService, ContactMessageService>();
        services.AddScoped<IPublicContactService, PublicContactService>();
        services.AddScoped<IRssFeedService, RssFeedService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAttentionService, AttentionService>();
        services.AddScoped<INetWorthService, NetWorthService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddSingleton<IScheduledJob, AttentionNotificationJob>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
