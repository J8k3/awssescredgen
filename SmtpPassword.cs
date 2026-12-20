using System;
using System.Security.Cryptography;
using System.Text;

namespace AWS.SMTP.CredentialGenerator
{
    /// <summary>
    /// Converts an IAM secret access key into an Amazon SES SMTP password, using the
    /// version 4 algorithm in the SES Developer Guide:
    /// https://docs.aws.amazon.com/ses/latest/dg/smtp-credentials.html
    /// The password is specific to the AWS Region it will be used in.
    /// </summary>
    public static class SmtpPassword
    {
        // Fixed inputs defined by the SES algorithm. Do not change them.
        private const string Date = "11111111";
        private const string Service = "ses";
        private const string Terminal = "aws4_request";
        private const string Message = "SendRawEmail";
        private const byte Version = 0x04;

        public static string Derive(string secretAccessKey, string region)
        {
            if (string.IsNullOrWhiteSpace(secretAccessKey))
            {
                throw new ArgumentException("A secret access key is required.", nameof(secretAccessKey));
            }
            if (string.IsNullOrWhiteSpace(region))
            {
                throw new ArgumentException("An AWS Region is required.", nameof(region));
            }

            byte[] signature = Sign(Encoding.UTF8.GetBytes("AWS4" + secretAccessKey), Date);
            signature = Sign(signature, region.Trim());
            signature = Sign(signature, Service);
            signature = Sign(signature, Terminal);
            signature = Sign(signature, Message);

            byte[] signatureAndVersion = new byte[signature.Length + 1];
            signatureAndVersion[0] = Version;
            Buffer.BlockCopy(signature, 0, signatureAndVersion, 1, signature.Length);
            return Convert.ToBase64String(signatureAndVersion);
        }

        private static byte[] Sign(byte[] key, string message)
        {
            using (HMACSHA256 hmac = new HMACSHA256(key))
            {
                return hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
            }
        }
    }
}
