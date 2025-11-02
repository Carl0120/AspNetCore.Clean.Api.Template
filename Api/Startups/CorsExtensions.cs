namespace Api.Startups;

public static class CorsExtensions
{
    public static WebApplicationBuilder ConfigCors(this WebApplicationBuilder app)
    {
        app.Services.AddCors(options =>
            options.AddDefaultPolicy(policy => policy
                .AllowAnyHeader()
                .AllowAnyMethod()
                .SetIsOriginAllowed(_ => true)
            ));
        return app;
    }
}
