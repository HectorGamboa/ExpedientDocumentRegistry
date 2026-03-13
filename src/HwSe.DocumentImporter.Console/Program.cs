using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Serilog;
using HwSe.DocumentImporter.Application.Interfaces;
using HwSe.DocumentImporter.Infrastructure.Services;
using HwSe.DocumentImporter.Application.Options;
using HwSe.DocumentImporter.Infrastructure.Persistence;
using HwSe.DocumentImporter.Infrastructure.Providers;

namespace HwSe.DocumentImporter.ConsoleApp;

public class Program
{
    public static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File("logs/importer-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        try
        {
            var host = CreateHostBuilder(args).Build();
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;

            var logger = services.GetRequiredService<ILogger<Program>>();
            var importer = services.GetRequiredService<IImporterService>();
            var config = services.GetRequiredService<IConfiguration>();

            // Command line arguments parsing
            string? curpFilter = GetArgValue(args, "--curp");
            int? maxEmployees = int.TryParse(GetArgValue(args, "--max-employees"), out var max) ? max : null;
            bool dryRunArg = bool.TryParse(GetArgValue(args, "--dry-run"), out var dr) && dr;

            if (dryRunArg)
            {
                logger.LogInformation("Dry run enabled via command line.");
                var options = services.GetRequiredService<Microsoft.Extensions.Options.IOptions<ImportOptions>>().Value;
                options.DryRun = true;
            }

            logger.LogInformation("Application started.");

            await importer.RunImportAsync(curpFilter, maxEmployees);

            logger.LogInformation("Application finished. Press any key to exit.");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Host terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .UseSerilog()
            .ConfigureServices((hostContext, services) =>
            {
                var configuration = hostContext.Configuration;

                services.Configure<RemoteFileSourceOptions>(
                    configuration.GetSection(RemoteFileSourceOptions.SectionName));
                services.Configure<ImportOptions>(
                    configuration.GetSection(ImportOptions.SectionName));

                services.AddDbContext<DocumentImporterDbContext>(options =>
                    options.UseSqlServer(configuration.GetConnectionString("HwSeDb")));

                services.AddScoped<IRemoteFileProvider, LocalRemoteFileProvider>();
                services.AddScoped<IImporterService, ImporterService>();
            });

    private static string? GetArgValue(string[] args, string name)
    {
        foreach (var arg in args)
        {
            if (arg.StartsWith(name + "=", StringComparison.OrdinalIgnoreCase))
            {
                return arg.Substring(name.Length + 1);
            }
        }
        return null;
    }
}
