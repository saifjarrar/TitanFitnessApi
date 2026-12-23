using Microsoft.EntityFrameworkCore;
using Npgsql;
using TitanFitnessApi.Data;

namespace TitanFitnessApi;

internal static class PortalDatabase
{
    public static void AddPortalDatabase(this WebApplicationBuilder builder)
    {
        var settings = builder.Configuration;
        var runtime = settings["DATABASE_URL"];
        var direct = settings["DATABASE_URL_UNPOOLED"];
        if (builder.Environment.IsDevelopment() && runtime is null)
        {
            var root = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, ".."));
            var file = new[] { ".env.local", ".env" }.Select(name => Path.Combine(root, name))
                .FirstOrDefault(File.Exists);
            if (file is not null)
            {
                var variables = File.ReadLines(file).Select(line => line.Split('=', 2))
                    .Where(pair => pair.Length == 2 && pair[0] is "DATABASE_URL" or "DATABASE_URL_UNPOOLED")
                    .ToDictionary(pair => pair[0], pair => pair[1].Trim().Trim('"', (char)39));
                runtime = variables.GetValueOrDefault("DATABASE_URL");
                direct ??= variables.GetValueOrDefault("DATABASE_URL_UNPOOLED");
            }
        }

        if (runtime is null && direct is null)
        {
            builder.Services.AddDbContext<AppDBContext>(options =>
                options.UseSqlServer(settings.GetConnectionString("DefaultConnection")));
            return;
        }

        var connection = Parse(EF.IsDesignTime ? direct : runtime);
        builder.Services.AddDbContext<NeonDbContext>(options =>
            options.UseNpgsql(connection, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", NeonDbContext.Schema)));
        builder.Services.AddScoped<AppDBContext>(services => services.GetRequiredService<NeonDbContext>());
    }

    private static string Parse(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var url) ||
            url.Scheme is not ("postgresql" or "postgres") || string.IsNullOrEmpty(url.Host) ||
            url.UserInfo.Split(':', 2) is not [var username, var password] || url.AbsolutePath.Length < 2)
            throw new InvalidOperationException("Set DATABASE_URL and DATABASE_URL_UNPOOLED with neon deploy.");

        return new NpgsqlConnectionStringBuilder
        {
            Host = url.Host,
            Port = url.IsDefaultPort ? 5432 : url.Port,
            Username = Uri.UnescapeDataString(username),
            Password = Uri.UnescapeDataString(password),
            Database = Uri.UnescapeDataString(url.AbsolutePath[1..]),
            SslMode = SslMode.VerifyFull,
            ChannelBinding = ChannelBinding.Require,
            ApplicationName = "Titan Fitness"
        }.ConnectionString;
    }
}
