using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace UserApplication;

public static class JwtAuthenticationExtensions
{
    private const string JsonContentType = "application/json";

    private static readonly JsonSerializerOptions JwtJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false,
        Converters = { new JsonStringEnumConverter() }
    };

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtConfig = new JwtConfiguration();
        configuration.GetSection(JwtConfiguration.ConfigName).Bind(jwtConfig);

        services.AddAuthentication(ConfigureAuthenticationOptions)
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options => ConfigureJwtBearerOptions(options, configuration));

        services.AddAuthorization();

        return services;
    }

    private static void ConfigureAuthenticationOptions(AuthenticationOptions options)
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultSignOutScheme = JwtBearerDefaults.AuthenticationScheme;
    }

    private static void ConfigureJwtBearerOptions(JwtBearerOptions options, IConfiguration configuration)
    {
        var jwtConfig = new JwtConfiguration();
        configuration.GetSection(JwtConfiguration.ConfigName).Bind(jwtConfig);

        ValidateJwtConfiguration(jwtConfig);

        var key = Encoding.UTF8.GetBytes(jwtConfig.SecretKey);

        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = CreateTokenValidationParameters(jwtConfig, key);
    }

    private static TokenValidationParameters CreateTokenValidationParameters(JwtConfiguration jwtConfig, byte[] key)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtConfig.Issuer,
            ValidAudience = jwtConfig.Audience,
            ClockSkew = TimeSpan.FromMinutes(1),
            IssuerSigningKey = new SymmetricSecurityKey(key),
            RequireExpirationTime = true,
            RequireSignedTokens = true
        };
    }

    private static void ValidateJwtConfiguration(JwtConfiguration jwtConfig)
    {
        if (string.IsNullOrWhiteSpace(jwtConfig.SecretKey))
            throw new InvalidOperationException("JWT SecretKey is not configured or is empty.");

        if (jwtConfig.SecretKey.Length < 32)
            throw new InvalidOperationException("JWT SecretKey must be at least 32 characters long.");

        if (string.IsNullOrWhiteSpace(jwtConfig.Issuer))
            throw new InvalidOperationException("JWT Issuer is not configured.");

        if (string.IsNullOrWhiteSpace(jwtConfig.Audience))
            throw new InvalidOperationException("JWT Audience is not configured.");
    }
}