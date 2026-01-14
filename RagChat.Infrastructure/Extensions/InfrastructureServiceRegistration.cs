using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MassTransit;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Storage;
using RagChat.Application.Common.Settings;
using RagChat.Domain.Entities.Identity;
using RagChat.Infrastructure.Interceptors;
using RagChat.Infrastructure.Persistence;
using RagChat.Infrastructure.Repositories;
using RagChat.Infrastructure.Services;
using RagChat.Infrastructure.Services.Storage;
using RagChat.Infrastructure.Messaging;
using RagChat.Infrastructure.Settings;
using RagChat.Infrastructure.Persistence.Seed;
using StackExchange.Redis;
using RagChat.Application.Interfaces.Caching;
using RagChat.Infrastructure.Services.Caching;

namespace RagChat.Infrastructure.Extensions;

public static class InfrastructureServiceRegistration
{ 
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<RagChatDbContext>((sp, options) =>
        {
            var auditableInterceptor = sp.GetRequiredService<AuditableEntityInterceptor>();

            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"), npgsqlOptions =>
            {
                npgsqlOptions.UseVector();
            })
            .AddInterceptors(auditableInterceptor);
        });

        services.AddIdentity<User, Domain.Entities.Identity.Role>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<RagChatDbContext>()
        .AddDefaultTokenProviders();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<OllamaSettings>(configuration.GetSection(OllamaSettings.SectionName));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IReadRepository<,>), typeof(ReadRepository<,>));
        services.AddScoped(typeof(IWriteRepository<,>), typeof(WriteRepository<,>));
        services.AddScoped<DataSeeder>();

        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<ITextExtractionService, PdfTextExtractionService>();
        
        services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<OllamaSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.Timeout = TimeSpan.FromMinutes(3); 
        });

        services.AddHttpClient<ILlmService, OllamaLlmService>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<OllamaSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.Timeout = TimeSpan.FromMinutes(10); 
        });

        services.AddScoped<IVectorSearchService, VectorSearchService>();
        services.AddScoped<IDocumentProcessor, DocumentProcessor>(); 

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IChatNotifier, SignalRChatNotifier>();

        services.AddMassTransit(x =>
        {
            x.AddConsumer<DocumentProcessingConsumer>();
            x.AddConsumer<DocumentProcessingFaultConsumer>();
            x.AddConsumer<NotificationConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitHost = configuration["RabbitMQ:Host"] ?? "localhost";
                var rabbitUser = configuration["RabbitMQ:Username"] ?? "guest";
                var rabbitPass = configuration["RabbitMQ:Password"] ?? "guest";

                cfg.Host(rabbitHost, "/", h =>
                {
                    h.Username(rabbitUser);
                    h.Password(rabbitPass);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis") ?? "localhost:6379";
            options.InstanceName = "RagChat_";
        });

        services.AddSingleton<IConnectionMultiplexer>(sp => 
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis") ?? "localhost:6379"));

        services.AddScoped<ICacheService, CacheService>();

        return services;
    }
}