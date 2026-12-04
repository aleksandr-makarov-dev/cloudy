using Amazon.Runtime;
using Amazon.S3;
using Cloudy.Application.Abstract.Persistence;
using Cloudy.Application.Abstract.Storage;
using Cloudy.Infrastructure.Persistence;
using Cloudy.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Cloudy.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddOptions<MinioOptions>()
            .BindConfiguration(MinioOptions.SectionName);

        services.AddSingleton<IAmazonS3>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<MinioOptions>>();

            var config = new AmazonS3Config
            {
                ServiceURL = options.Value.ServiceUrl,
                ForcePathStyle = true,
                UseHttp = true,
            };

            var credentials = new BasicAWSCredentials(options.Value.AccessKey, options.Value.SecretKey);

            return new AmazonS3Client(credentials, config);
        });
        services.AddScoped<IStorage, MinioStorage>();
    }
}