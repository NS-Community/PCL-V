using System;
using System.Threading;
using System.Threading.Tasks;
using PCL.Core.UI.Dialogs;

namespace PCL.Core.Minecraft.IdentityModel.OAuth;

/// <summary>
/// 支持由命令注入预期 state 的回调通道。手动回调场景下用户只粘贴授权码，
/// 无法像回环回调那样从网址带出 state，需由此接口回填以保持校验。
/// </summary>
public interface IStateAwareReceiver
{
    string? ExpectedState { get; set; }
}

/// <summary>
/// 手动授权码接收器：使用微软官方 Minecraft 启动器公开 Client ID 注册时绑定的
/// <c>https://login.live.com/oauth20_desktop.srf</c> 回调地址。该 ID 不支持 RFC 8252
/// 回环回调，因此用户在浏览器完成授权后，需从结果页/地址栏复制授权码并粘贴回启动器。
/// </summary>
public sealed class ManualAuthorizationCodeReceiver : IAuthorizationCodeReceiver, IStateAwareReceiver
{
    /// <summary>公开 Client ID 官方注册的回调地址。</summary>
    public const string DesktopRedirectUri = "https://login.live.com/oauth20_desktop.srf";

    public string RedirectUri => DesktopRedirectUri;

    /// <inheritdoc />
    public string? ExpectedState { get; set; }

    public void Dispose()
    {
    }

    public async Task<AuthorizationCallback> ReceiveAsync(CancellationToken token)
    {
        while (true)
        {
            var result = await DialogService.Instance.ShowAsync(new InputDialogRequest
            {
                Title = "完成微软授权",
                Content = "请在浏览器中完成微软账号登录与授权，然后将页面显示的授权码（或浏览器地址栏中的完整网址）粘贴到下方并点击确定。",
                HintText = "粘贴授权码或完整网址",
                Buttons = DialogButtons.From(
                    DialogButton.Create("确定"),
                    DialogButton.Create("取消"))
            }, token).ConfigureAwait(false);

            if (result.IsCanceled)
                throw new OperationCanceledException("用户取消了登录。");

            var input = result.InputText?.Trim();
            if (string.IsNullOrEmpty(input)) continue;

            var code = ExtractCode(input);
            if (code is null) continue; // 没解析出 code，继续让用户输入

            return new AuthorizationCallback(code, ExpectedState, Error: null, ErrorDescription: null);
        }
    }

    /// <summary>
    /// 从用户输入中提取授权码。支持直接粘贴 code，或粘贴带 code 参数的完整网址。
    /// </summary>
    private static string? ExtractCode(string input)
    {
        const string marker = "code=";

        var value = input;
        var index = value.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (index >= 0)
        {
            value = value[(index + marker.Length)..];
            var end = value.IndexOfAny(['&', '#', ' ', '\r', '\n']);
            if (end >= 0) value = value[..end];
        }

        value = Uri.UnescapeDataString(value).Trim();
        // 微软授权码通常以 M. 开头；长度过短或含明显非法字符的视为无效输入
        if (value.Length < 10 || value.Contains('?') || value.Contains('=')) return null;
        return value;
    }
}
