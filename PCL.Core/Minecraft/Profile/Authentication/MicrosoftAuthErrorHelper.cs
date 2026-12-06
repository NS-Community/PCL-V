using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using PCL.Core.App.Localization;
using PCL.Core.Minecraft.IdentityModel;

namespace PCL.Core.Minecraft.Profile.Authentication;

/// <summary>把微软/OAuth/Xbox 的原始错误码翻译成用户能看懂的中文提示。</summary>
public static class MicrosoftAuthErrorHelper
{
    public static string Describe(Exception ex)
    {
        var text = _Flatten(ex);
        if (string.IsNullOrWhiteSpace(text)) return Lang.Text("Launch.Account.Error.Friendly", "未知错误");

        if (text.Contains("AADSTS700016", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.Aadsts700016");
        if (text.Contains("AADSTS65001", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.Aadsts65001");
        if (text.Contains("AADSTS50076", StringComparison.OrdinalIgnoreCase)
            || text.Contains("AADSTS50079", StringComparison.OrdinalIgnoreCase)
            || text.Contains("AADSTS53003", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.Aadsts50076");
        if (text.Contains("AADSTS50126", StringComparison.OrdinalIgnoreCase)
            || text.Contains("AADSTS70068", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.Aadsts50126");
        if (text.Contains("invalid_grant", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.InvalidGrant");
        if (text.Contains("access_denied", StringComparison.OrdinalIgnoreCase)
            || text.Contains("authorization_declined", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.AccessDenied");
        if (text.Contains("expired_token", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.ExpiredToken");
        if (text.Contains("xsts_", StringComparison.OrdinalIgnoreCase)
            || text.Contains("Xbox", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.Xsts");
        if (text.Contains("not owned", StringComparison.OrdinalIgnoreCase)
            || text.Contains("does not own", StringComparison.OrdinalIgnoreCase))
            return Lang.Text("Launch.Account.Error.NotOwned");

        // 去掉常见噪音前缀，只留下最像人话的一句。
        var message = Regex.Replace(text, @"\s+", " ").Trim();
        if (message.Length > 160) message = message[..160] + "…";
        return Lang.Text("Launch.Account.Error.Friendly", message);
    }

    private static string _Flatten(Exception ex)
    {
        var parts = new List<string>();
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (!string.IsNullOrWhiteSpace(current.Message)) parts.Add(current.Message);
            if (current is IdentityModelAuthenticationException identity
                && !string.IsNullOrWhiteSpace(identity.ErrorDescription))
                parts.Add(identity.ErrorDescription);
        }
        return string.Join(" ", parts);
    }
}
