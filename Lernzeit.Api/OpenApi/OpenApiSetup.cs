namespace Lernzeit.Api.OpenApi;

public static class OpenApiSetup
{
    private const string DocumentPath = "/openapi/v1.json";

    /// <summary>
    /// Registers the OpenApi document, including the bearer token for Swagger UI.
    /// </summary>
    /// <param name="services">The service of the application.</param>
    /// <returns>The same services, so further calls can be chained.</returns>
    public static IServiceCollection AddLernzeitOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
        return services;
    }
    
    /// <summary>
    /// Serves the OpenAPI document at /openapi/v1.json and Swagger UI at /swagger, both without sign-in.
    /// Does nothing unless the environment is Development or Swagger:Enabled is true.
    /// Must be called before UseAuthentication, so the Swagger UI files are not blocked.
    /// </summary>
    /// <param name="app">The application.</param>
    /// <returns>The same application, so further calls can be chained.</returns>
    public static WebApplication UseLernzeitOpenApi(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment() && !app.Configuration.GetValue<bool>("Swagger:Enabled"))
        {
            return app;
        }

        app.MapOpenApi().AllowAnonymous();
        app.UseSwaggerUI(options => options.SwaggerEndpoint(DocumentPath, "Lernzeit API"));
        return app;
    }
}