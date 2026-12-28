using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace App.Core.Extentions
{
    public static class SwaggerGen
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services, string name, OpenApiInfo info, OpenApiSecurityScheme openApiSecurityScheme)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(
                    name,
                    new OpenApiInfo
                    {
                        Title = info.Title,
                        Version = info.Version,
                        Description = info.Description
                    });

                options.AddSecurityDefinition("Bearer", openApiSecurityScheme ?? new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste your JWT access_token from /connect/token (without the 'Bearer ' prefix)."
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            return services;
        }

        public static WebApplication UseSwagger(this WebApplication app)
        {
            app.UseSwagger(options =>
            {
                options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_2;
            });

            app.UseSwaggerUI(options =>
            {
                var descriptions = app.DescribeApiVersions();
                foreach (var description in descriptions)
                {
                    options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
                }
            });

            return app;
        }
    }
}
