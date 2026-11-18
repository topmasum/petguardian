using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using PetGuardian.API.Authentication;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.API.Configuration;

/// <summary>Policy names used in [Authorize(Policy = ...)].</summary>
public static class Policies
{
    public const string ActiveUser = "ActiveUser";   // logged in + not suspended
    public const string Onboarded = "Onboarded";     // ...and has chosen a role
    public const string Owner = "Owner";
    public const string Caregiver = "Caregiver";
    public const string Admin = "Admin";
}

public static class AuthSetup
{
    public static IServiceCollection AddPetGuardianAuth(
        this IServiceCollection services, IConfiguration configuration)
    {
        var supabase = configuration.GetSection(SupabaseAuthOptions.SectionName).Get<SupabaseAuthOptions>();
        if (supabase is null || string.IsNullOrWhiteSpace(supabase.Url))
        {
            throw new InvalidOperationException("Configuration 'Supabase:Url' is missing.");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Keep claim names exactly as in the token ("sub", not a long Microsoft URI).
                options.MapInboundClaims = false;

                // Public keys come from Supabase's JWKS endpoint (cached, auto-refreshed).
                options.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                    supabase.JwksUrl,
                    new SupabaseJwksRetriever(),
                    new HttpDocumentRetriever { RequireHttps = true });

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = supabase.Issuer,
                    ValidateAudience = true,
                    ValidAudience = supabase.JwtAudience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    ValidateIssuerSigningKey = true,
                    ValidAlgorithms = [SecurityAlgorithms.EcdsaSha256, SecurityAlgorithms.RsaSha256],
                    NameClaimType = "sub"
                };
            });

        services.AddHttpContextAccessor();
        services.AddScoped<IClaimsTransformation, UserAccessClaimsTransformation>();
        services.AddScoped<ICurrentUser, CurrentUser>();

        var activeUser = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireAssertion(ctx => AccessClaims.IsActive(ctx.User))
            .Build();

        services.AddAuthorizationBuilder()
            .SetDefaultPolicy(activeUser)    // used by a plain [Authorize]
            .SetFallbackPolicy(activeUser)   // used when an endpoint has NO attribute: secure by default
            .AddPolicy(Policies.ActiveUser, activeUser)
            .AddPolicy(Policies.Onboarded, p => p
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx => AccessClaims.IsActive(ctx.User) && AccessClaims.GetRole(ctx.User) is not null))
            .AddPolicy(Policies.Owner, p => p
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx => AccessClaims.HasRole(ctx.User, UserRole.Owner)))
            .AddPolicy(Policies.Caregiver, p => p
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx => AccessClaims.HasRole(ctx.User, UserRole.Caregiver)))
            .AddPolicy(Policies.Admin, p => p
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx => AccessClaims.HasRole(ctx.User, UserRole.Admin)));

        return services;
    }
}
