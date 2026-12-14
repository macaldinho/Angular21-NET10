using Carter;

namespace Api;

internal static class DependencyInjection
{
    internal static WebApplication ConfigureWebApplication(this WebApplication app)
    {
        app.MapCarter();

        return app;
    }
}