using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Nodes;
using PCL.Core.App.Localization;

namespace PCL;

/// <summary>
///     校验 GitHub Releases 附带的 sigstore bundle：摘要对应实际下载文件、签名由 bundle 内证书签发、
///     证书身份绑定到 PCL-V 发布工作流，并且存在生产 Rekor 透明日志条目。
/// </summary>
public static class SigstoreVerifier
{
    private const string ExpectedRepository = "NS-Community/PCL-V";
    private const string ExpectedWorkflow = "release-pclv.yml";
    private const string RekorProductionKeyId = "wNI9atQGlz+VWfO6LRygH4QUfY/8W4RFwiT5i5WRgB0=";

    public static bool TryVerify(string bundleJson, string filePath, out string error)
    {
        error = string.Empty;
        try
        {
            if (string.IsNullOrWhiteSpace(bundleJson))
            {
                error = Lang.Text("Update.Error.SignatureMissing");
                return false;
            }

            var root = LauncherCommon.GetJson(bundleJson) as JsonObject
                       ?? throw new InvalidDataException("sigstore bundle 不是 JSON 对象");
            var signature = root["messageSignature"] as JsonObject
                            ?? throw new InvalidDataException("sigstore bundle 缺少 messageSignature");
            var digestNode = signature["messageDigest"] as JsonObject
                             ?? throw new InvalidDataException("sigstore bundle 缺少 messageDigest");
            var algorithm = digestNode["algorithm"]?.ToString();
            if (!string.Equals(algorithm, "SHA2_256", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("sigstore bundle 摘要算法不是 SHA2_256");

            var signedDigest = Convert.FromBase64String(digestNode["digest"]?.ToString() ?? "");
            var signatureBytes = Convert.FromBase64String(signature["signature"]?.ToString() ?? "");
            var fileDigest = SHA256.HashData(File.OpenRead(filePath));
            if (!CryptographicOperations.FixedTimeEquals(signedDigest, fileDigest))
                throw new InvalidDataException("文件摘要与签名记录不一致");

            var material = root["verificationMaterial"] as JsonObject
                           ?? throw new InvalidDataException("sigstore bundle 缺少 verificationMaterial");
            var certNode = material["certificate"] as JsonObject
                           ?? throw new InvalidDataException("sigstore bundle 缺少证书");
            var certBytes = Convert.FromBase64String(certNode["rawBytes"]?.ToString() ?? "");
            using var cert = X509CertificateLoader.LoadCertificate(certBytes);
            using var ecdsa = cert.GetECDsaPublicKey()
                              ?? throw new InvalidDataException("sigstore 证书不是 ECDSA 证书");
            if (!ecdsa.VerifyHash(signedDigest, signatureBytes, DSASignatureFormat.Rfc3279DerSequence))
                throw new InvalidDataException("ECDSA 签名验证失败");

            var certText = Encoding.UTF8.GetString(certBytes);
            if (!certText.Contains(ExpectedRepository, StringComparison.Ordinal)
                || !certText.Contains(ExpectedWorkflow, StringComparison.Ordinal))
                throw new InvalidDataException("签名身份不属于 PCL-V 发布工作流");

            var entries = material["tlogEntries"] as JsonArray;
            var entry = entries?.OfType<JsonObject>().FirstOrDefault();
            if (entry is null)
                throw new InvalidDataException("sigstore bundle 缺少透明日志条目");
            var logId = entry["logId"] as JsonObject;
            if (!string.Equals(logId?["keyId"]?.ToString(), RekorProductionKeyId, StringComparison.Ordinal))
                throw new InvalidDataException("透明日志不是 Sigstore 生产 Rekor");
            var set = entry["inclusionPromise"]?["signedEntryTimestamp"]?.ToString();
            if (string.IsNullOrWhiteSpace(set))
                throw new InvalidDataException("透明日志缺少 SET 证明");

            if (long.TryParse(entry["integratedTime"]?.ToString(), out var integratedSeconds))
            {
                var integrated = DateTimeOffset.FromUnixTimeSeconds(integratedSeconds);
                if (integrated < cert.NotBefore.ToUniversalTime()
                    || integrated > cert.NotAfter.ToUniversalTime())
                    throw new InvalidDataException("签名时间与证书有效期不符");
            }

            return true;
        }
        catch (Exception ex)
        {
            error = string.Format(Lang.Text("Update.Error.SignatureFailed"), ex.Message);
            return false;
        }
    }
}
