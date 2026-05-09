using System.Security.Cryptography;
using System.Text;

namespace SecureAuthApp.Services
{
    public class EncryptionService
    {
        /// <summary>
        /// Encrypts plain text using AES-256.
        /// Returns (cipherTextBase64, keyBase64, ivBase64).
        /// </summary>
        public (string CipherText, string Key, string IV) Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.KeySize = 256;
            aes.GenerateKey();
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            return (
                Convert.ToBase64String(cipherBytes),
                Convert.ToBase64String(aes.Key),
                Convert.ToBase64String(aes.IV)
            );
        }

        /// <summary>
        /// Decrypts AES-256 cipher text using the provided key and IV (all base64).
        /// </summary>
        public string Decrypt(string cipherTextBase64, string keyBase64, string ivBase64)
        {
            using var aes = Aes.Create();
            aes.Key = Convert.FromBase64String(keyBase64);
            aes.IV  = Convert.FromBase64String(ivBase64);

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            byte[] cipherBytes = Convert.FromBase64String(cipherTextBase64);
            byte[] plainBytes  = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}
