using Microsoft.AspNetCore.Mvc;

namespace GymlioAPI.Extenstions;

public static class ApiRoutes
{
    public static void MapApiRoutes(this WebApplication app)
    {
        app.MapGet("/", () => "Hello World!").RequireAuthorization();
    }
}