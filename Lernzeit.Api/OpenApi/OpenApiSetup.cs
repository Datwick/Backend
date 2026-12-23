namespace Lernzeit.Api.OpenApi;

/// <summary>
/// Sets up the OpenAPI document and Swagger UI. Both are only reachable in Development or when Swagger:Enabled is true in the configuration.
/// </summary>
public static class OpenApiSetup
{
    //private const string SignInHint = "[Sign in with Microsoft](/api/auth/login?returnUrl=/swagger/index.html) to use the protected endpoints. The session cookie is then sent automatically.";
    private const string DocumentPath = "/openapi/v1.json";
    private const string SessionScriptPath = "/swagger/session.js";
    
    /// <summary>
    /// Registers the OpenAPI document, including the bearer token for Swagger UI.
    /// </summary>
    /// <param name="services">The service of the application.</param>
    /// <returns>The same services, so further calls can be chained.</returns>
    public static IServiceCollection AddLernzeitOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
        return services;
    }
    
    /// <summary>
    /// Serves the OpenAPI document at /openapi/v1.json and Swagger UI at /swagger, both without sign-in.
    /// The script in wwwroot/swagger adds a bar to Swagger UI that shows who is signed in and signs the user in or out.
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
        app.UseStaticFiles();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(DocumentPath, "Lernzeit API");
            options.InjectJavascript(SessionScriptPath, "module");
        });
        return app;
    }
}