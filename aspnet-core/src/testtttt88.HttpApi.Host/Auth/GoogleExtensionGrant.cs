using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.OpenIddict;
using Volo.Abp.OpenIddict.ExtensionGrantTypes;
using Volo.Abp.Uow;
using IdentityUser = Volo.Abp.Identity.IdentityUser;
using SignInResult = Microsoft.AspNetCore.Mvc.SignInResult;

namespace testtttt88.Auth;

public class GoogleTokenGrantHandler : ITokenExtensionGrant
{
    public const string ExtensionGrantName = "google";
    public string Name => ExtensionGrantName;

    public async Task<IActionResult> HandleAsync(ExtensionGrantContext context)
    {
        var idToken = context.Request.GetParameter("id_token")?.ToString();
        if (string.IsNullOrWhiteSpace(idToken))
        {
            return ForbidError(OpenIddictConstants.Errors.InvalidRequest, "Thiếu Google id_token.");
        }

        var services = context.HttpContext.RequestServices;
        var httpClientFactory = services.GetRequiredService<IHttpClientFactory>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var userManager = services.GetRequiredService<IdentityUserManager>();
        var claimsFactory = services.GetRequiredService<IUserClaimsPrincipalFactory<IdentityUser>>();
        var openIddictClaimsManager = services.GetRequiredService<AbpOpenIddictClaimsPrincipalManager>();
        var scopeManager = services.GetRequiredService<IOpenIddictScopeManager>();
        var guidGenerator = services.GetRequiredService<IGuidGenerator>();
        var currentTenant = services.GetRequiredService<ICurrentTenant>();
        var unitOfWorkManager = services.GetRequiredService<IUnitOfWorkManager>();

        GoogleTokenPayload? googleInfo;
        try
        {
            var client = httpClientFactory.CreateClient();
            var resp = await client.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(idToken)}");
            if (!resp.IsSuccessStatusCode)
            {
                return ForbidError(OpenIddictConstants.Errors.InvalidGrant, "Google token không hợp lệ hoặc đã hết hạn.");
            }

            var json = await resp.Content.ReadAsStringAsync();
            googleInfo = JsonSerializer.Deserialize<GoogleTokenPayload>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch
        {
            return ForbidError(OpenIddictConstants.Errors.ServerError, "Không thể kết nối máy chủ Google để xác thực.");
        }

        if (googleInfo == null || string.IsNullOrWhiteSpace(googleInfo.Email) || string.IsNullOrWhiteSpace(googleInfo.Sub))
        {
            return ForbidError(OpenIddictConstants.Errors.InvalidGrant, "Không đọc được thông tin email từ Google.");
        }

        if (!string.Equals(googleInfo.EmailVerified, "true", StringComparison.OrdinalIgnoreCase))
        {
            return ForbidError(OpenIddictConstants.Errors.InvalidGrant, "Email Google chưa được xác minh.");
        }

        var expectedClientId = configuration["GoogleAuth:ClientId"];
        if (!string.IsNullOrWhiteSpace(expectedClientId) &&
            !string.Equals(googleInfo.Aud, expectedClientId, StringComparison.Ordinal))
        {
            return ForbidError(OpenIddictConstants.Errors.InvalidGrant, "Google token không khớp ClientId của hệ thống.");
        }

        using var uow = unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);

        var email = googleInfo.Email.Trim().ToLowerInvariant();
        var user = await userManager.FindByLoginAsync("Google", googleInfo.Sub)
                   ?? await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            var baseUserName = email.Split('@')[0];
            var candidate = baseUserName;
            var suffix = 1;
            while (await userManager.FindByNameAsync(candidate) != null)
            {
                candidate = $"{baseUserName}_{suffix++}";
            }

            user = new IdentityUser(guidGenerator.Create(), candidate, email, currentTenant.Id)
            {
                Name = string.IsNullOrWhiteSpace(googleInfo.Name) ? candidate : googleInfo.Name.Trim()
            };
            user.SetEmailConfirmed(true);

            var createRes = await userManager.CreateAsync(user);
            if (!createRes.Succeeded)
            {
                return ForbidError(OpenIddictConstants.Errors.ServerError, "Không thể khởi tạo tài khoản từ Google.");
            }

            await userManager.AddLoginAsync(user, new UserLoginInfo("Google", googleInfo.Sub, "Google"));
        }
        else
        {
            if (await userManager.IsLockedOutAsync(user))
            {
                return ForbidError(OpenIddictConstants.Errors.InvalidGrant, "Tài khoản này đã bị khóa.");
            }

            var existingLogins = await userManager.GetLoginsAsync(user);
            var hasGoogle = false;
            foreach (var l in existingLogins)
            {
                if (l.LoginProvider == "Google" && l.ProviderKey == googleInfo.Sub)
                {
                    hasGoogle = true;
                    break;
                }
            }
            if (!hasGoogle)
            {
                await userManager.AddLoginAsync(user, new UserLoginInfo("Google", googleInfo.Sub, "Google"));
            }
        }

        var principal = await claimsFactory.CreateAsync(user);
        principal.SetScopes(context.Request.GetScopes());
        var resources = new List<string>();
        await foreach (var resource in scopeManager.ListResourcesAsync(principal.GetScopes()))
        {
            resources.Add(resource);
        }
        if (!resources.Contains("testtttt88"))
        {
            resources.Add("testtttt88");
        }
        principal.SetResources(resources);
        await openIddictClaimsManager.HandleAsync(context.Request, principal);

        await uow.CompleteAsync();

        return new SignInResult(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme, principal);
    }

    private static ForbidResult ForbidError(string error, string description)
    {
        var properties = new AuthenticationProperties(new Dictionary<string, string?>
        {
            [OpenIddictServerAspNetCoreConstants.Properties.Error] = error,
            [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = description
        });
        return new ForbidResult(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme, properties);
    }

    private sealed class GoogleTokenPayload
    {
        public string? Sub { get; set; }
        public string? Email { get; set; }
        [JsonPropertyName("email_verified")]
        public string? EmailVerified { get; set; }
        public string? Name { get; set; }
        public string? Aud { get; set; }
    }
}
