using Infrastructure.Repository;
using Infrastructure.Repository.PolicyClaims;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure( this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<SqlConnectionFactory>();
            services.AddScoped<PolicyClaimsRepository>();
            return services;
        }
    }
}
