using Serilog;

namespace Presentation.IServiceCollectionExtensions;

public static class SerilogExtentions
{
    // Levels and sinks come from the "Serilog" section. The console sink is in appsettings.json,
    // so production writes logs too; appsettings.Development.json adds the file sink.
    public static void AddSerilogConfiguration(this ConfigureHostBuilder hostBuilder)
    {
        hostBuilder.UseSerilog(
            (context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));
    }
}
