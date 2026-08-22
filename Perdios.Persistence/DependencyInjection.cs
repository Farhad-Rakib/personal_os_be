using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Perdios.Persistence.Context;
using Perdios.Persistence.Repositories;
using Perdios.Persistence.Seeding;
using Perdios.Application.Menu;

namespace Perdios.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            var provider = GetProvider(configuration);
            if (provider == "postgres")
            {
                options.UseNpgsql(GetConnectionString(configuration, "PostgresConnection"));
            }
            else
            {
                throw new InvalidOperationException($"Unsupported database provider '{provider}'. Supported values: postgres, sqlserver.");
            }
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<ISiteSettingRepository, SiteSettingRepository>();
        services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<IRbacSeeder, RbacSeeder>();
        services.AddScoped<IDatabaseBootstrapper, EfCoreDatabaseBootstrapper>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<IVaultSettingsRepository, VaultSettingsRepository>();
        services.AddScoped<IVaultAuditLogRepository, VaultAuditLogRepository>();
        services.AddScoped<IBankAccountRepository, BankAccountRepository>();
        services.AddScoped<IBankAccountBalanceHistoryRepository, BankAccountBalanceHistoryRepository>();
        services.AddScoped<ICardRepository, CardRepository>();
        services.AddScoped<IPasswordEntryRepository, PasswordEntryRepository>();
        services.AddScoped<IPropertyDocumentRepository, PropertyDocumentRepository>();
        services.AddScoped<IDocumentAttachmentRepository, DocumentAttachmentRepository>();
        services.AddScoped<IFinanceCategoryRepository, FinanceCategoryRepository>();
        services.AddScoped<IFinanceTransactionRepository, FinanceTransactionRepository>();
        services.AddScoped<IRecurringTransactionTemplateRepository, RecurringTransactionTemplateRepository>();
        services.AddScoped<IInvestmentRepository, InvestmentRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IInvoiceLineItemRepository, InvoiceLineItemRepository>();
        services.AddScoped<ILearningItemRepository, LearningItemRepository>();
        services.AddScoped<ITaskItemRepository, TaskItemRepository>();
        services.AddScoped<ILearningProgressNoteRepository, LearningProgressNoteRepository>();
        services.AddScoped<IBlogPostRepository, BlogPostRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IPortfolioProjectRepository, PortfolioProjectRepository>();
        services.AddScoped<IAboutPageContentRepository, AboutPageContentRepository>();
        services.AddScoped<ICvProfileRepository, CvProfileRepository>();
        services.AddScoped<IWorkExperienceRepository, WorkExperienceRepository>();
        services.AddScoped<ISkillCategoryRepository, SkillCategoryRepository>();
        services.AddScoped<IEducationEntryRepository, EducationEntryRepository>();
        services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IAttentionCheckLogRepository, AttentionCheckLogRepository>();
        services.AddScoped<IVaultRotatable, BankAccountRepository>();
        services.AddScoped<IVaultRotatable, CardRepository>();
        services.AddScoped<IVaultRotatable, PasswordEntryRepository>();

        return services;
    }

    private static string GetProvider(IConfiguration configuration)
    {
        var provider = (configuration["Database:Provider"] ?? "postgres").ToLowerInvariant();
        if (provider is not ("postgres" or "sqlserver"))
        {
            throw new InvalidOperationException($"Unsupported database provider '{provider}'. Supported values: postgres, sqlserver.");
        }

        return provider;
    }

    private static string GetConnectionString(IConfiguration configuration, string key)
    {
        return configuration.GetConnectionString(key)
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException($"Missing connection string: {key}.");
    }
}
