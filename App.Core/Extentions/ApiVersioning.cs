using Asp.Versioning;
using Microsoft.Extensions.DependencyInjection;

namespace App.Core.Extentions
{
    public static class ApiVersioning
    {
        public static void AddAspApiVersioning(
            this IServiceCollection services, 
            ApiVersion apiVersion = default!)
        {
            services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = ApiVersionReader.Combine(
                   new QueryStringApiVersionReader("api-version"),
                   new HeaderApiVersionReader("X-Version"),
                   new MediaTypeApiVersionReader("ver"),
                   new UrlSegmentApiVersionReader()
               );
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV"; // e.g., v1, v1.1
                options.SubstituteApiVersionInUrl = true;
                options.DefaultApiVersion = apiVersion ?? new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
            });
        }
    }
}
