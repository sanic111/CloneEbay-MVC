using Microsoft.Extensions.Configuration;

namespace DataAccessLayer;

/// <summary>
/// Singleton that loads appsettings.json (+ appsettings.{Environment}.json + environment variables) once.
/// The connection string always comes from configuration - never hard-coded.
/// Environment variables win, e.g. ConnectionStrings__DefaultConnection (Docker / Kubernetes).
/// </summary>
public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());
    private readonly IConfigurationRoot _config;

    private AppConfig()
    {
        var basePath = Directory.GetCurrentDirectory();
        if (!File.Exists(Path.Combine(basePath, "appsettings.json")))
            basePath = AppContext.BaseDirectory;

        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

        if (!string.IsNullOrWhiteSpace(env))
            builder.AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: false);

        builder.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

        _config = builder.AddEnvironmentVariables().Build();
    }

    public static AppConfig Instance => _instance.Value;

    public string ConnectionString =>
        _config["ConnectionStrings:DefaultConnection"]
        ?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in appsettings.json");
}
