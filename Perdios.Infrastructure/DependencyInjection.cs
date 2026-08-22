using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Interfaces.Security;
using Perdios.Application.Common.Interfaces.Services;
using Perdios.Application.Security;
using Perdios.Application.Common.Interfaces;
using Perdios.Infrastructure.Authentication;
using Perdios.Infrastructure.Email;
using Perdios.Infrastructure.Pdf;
using Perdios.Infrastructure.Scheduling;
using Perdios.Infrastructure.Security;
using Perdios.Infrastructure.Storage;

namespace Perdios.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.Configure<VaultOptions>(configuration.GetSection(VaultOptions.SectionName));
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.Configure<SchedulingOptions>(configuration.GetSection(SchedulingOptions.SectionName));

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddScoped<IPasswordResetTokenGenerator, PasswordResetTokenGenerator>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<IVaultCryptoProvider, VaultCryptoProvider>();
        services.AddScoped<IVaultEncryptionService, VaultEncryptionService>();
        services.AddScoped<ILocalFileStorageService, LocalFileStorageService>();
        services.AddScoped<IInvoicePdfGenerator, QuestPdfInvoiceGenerator>();
        services.AddHostedService<PeriodicHostedService>();

        return services;
    }
}
