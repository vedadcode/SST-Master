using System.Security.Cryptography;
using System.Text;

namespace iSoftScienceTech.Pages.Mandate
{
    public class AesEncryptionHelper
    {
        private string key = string.Empty;
        private string signKey = string.Empty;

        public AesEncryptionHelper(string key, string signKey)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new Exception("set secret key please.");
            }
            if (string.IsNullOrEmpty(signKey))
            {
                throw new Exception("set sign key please.");
            }
            this.key = key;
            this.signKey = signKey;
        }

        public string Sign(string content)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(this.signKey)))
            {
                return hmac.ComputeHash(Encoding.UTF8.GetBytes(content)).ToHexString();
            }
        }

        public bool Verify(string content, string sign)
        {
            return sign == this.Sign(content);
        }

        public string Encrypt(string input)
        {
            if (input != null && input.Length > 0)
            {
                int size = 16; // Block size for AES-128 in ECB mode is always 16 bytes
                input = this.Pkcs5Pad(input, size);

                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(this.key);
                    aes.Mode = CipherMode.ECB;
                    aes.Padding = PaddingMode.None;

                    var encryptor = aes.CreateEncryptor();
                    var encrypted = encryptor.TransformFinalBlock(Encoding.UTF8.GetBytes(input), 0, input.Length);
                    return BitConverter.ToString(encrypted).Replace("-", "");
                }
            }
            return string.Empty;
        }

        private string Pkcs5Pad(string text, int blockSize)
        {
            int padding = blockSize - (text.Length % blockSize);
            return text + new string((char)padding, padding);
        }

        public string Decrypt(string sStr)
        {
            byte[] encrypted = this.HexToBytes(sStr);

            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(this.key);
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.None;

                var decryptor = aes.CreateDecryptor();
                var decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
                int padding = decrypted[decrypted.Length - 1];
                return Encoding.UTF8.GetString(decrypted, 0, decrypted.Length - padding);
            }
        }

        private string CreateLinkString(SortedDictionary<string, string> para, bool encode)
        {
            StringBuilder linkString = new StringBuilder();
            foreach (var pair in para)
            {
                if (encode)
                {
                    linkString.Append($"{pair.Key}={Uri.EscapeDataString(pair.Value)}&");
                }
                else
                {
                    linkString.Append($"{pair.Key}={pair.Value}&");
                }
            }
            return linkString.ToString().TrimEnd('&');
        }

        private byte[] HexToBytes(string hexString)
        {
            int numberChars = hexString.Length;
            byte[] bytes = new byte[numberChars / 2];
            for (int i = 0; i < numberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }
            return bytes;
        }

        public string GenerateChecksum(string customerAccountNumber, string startDate, string expiryDate, string debitAmount, string maxAmount)
        {
            // Concatenate parameters with delimiter
            string checksumString = $"{customerAccountNumber}|{startDate}|{expiryDate}|{debitAmount}|{maxAmount}";

            // Apply SHA-256 hash function
            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(checksumString));
                return BitConverter.ToString(hashBytes).Replace("-", "");
            }
        }
    }

    public static class Extensions
    {
        public static string ToHexString(this byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("X2"));
            }
            return sb.ToString();
        }
    }

}