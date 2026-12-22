using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Lernzeit.Api.OpenApi;

/// <summary>
/// Adds the bearer token to the OpenAPI document, so swagger UI shows an Authorize button
/// and sends the token with every request.
/// </summary>
public class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    private const string SchemeName = "Bearer";

    /// <summary>
    /// Adds the bearer security scheme and requires it for all endpoints of the document.
    /// </summary>
    /// <param name="document">The OpenAPI document to change.</param>
    /// <param name="context">Information about the document.</param>
    /// <param name="cancellationToken">Cancels the change.</param>
    /// <returns>A completed task.</returns>
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents(); //Short declaration if null
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                Description = "Token from the Microsoft sign-in, without the word Bearer"
            };
            
            document.Security ??= [];
            document.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(SchemeName, document)] = []
                });    
        
        return Task.CompletedTask;
        
    }
}