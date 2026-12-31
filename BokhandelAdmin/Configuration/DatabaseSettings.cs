using Microsoft.Extensions.Configuration;

namespace BokhandelAdmin.Configuration;

public static class DatabaseSettings
{
    public static string ConnectionString
    {
        get
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            return configuration.GetConnectionString("BokhandelDB")
                ?? throw new InvalidOperationException(
                    "Anslutningssträngen BokhandelDB saknas i appsettings.json.");
        }
    }
}