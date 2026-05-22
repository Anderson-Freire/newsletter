using System;
using System.Security.Cryptography;
using System.Text;
using src.Services.Interfaces.Newsletter;

namespace src.Services.Newsletter
{
    public sealed class AesGcmEncryptionService : IEncryptionService, IDisposable
    {
        private readonly AesGcm _aesGcm;
        private const int NonceSizeBytes = 12;
        private const int TagSizeBytes = 16;

        public AesGcmEncryptionService(string base64Key)
        {
            var keyBytes = Convert.FromBase64String(base64Key);
            if(keyBytes.Length != 32)
                throw new InvalidOperationException("AppKey deve ter exatamente 32 bytes em Base64."); 
            _aesGcm = new AesGcm(keyBytes, TagSizeBytes);
        }

        public (string CipherText, string Iv) Encrypt(string plainText)
        {
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var nonce = new byte[NonceSizeBytes];
            var cipherBytes = new byte[plainBytes.Length];
            var tag = new byte[TagSizeBytes];

            RandomNumberGenerator.Fill(nonce);
            _aesGcm.Encrypt(nonce, plainBytes, cipherBytes, tag);

            var cipherWithTag = new byte[cipherBytes.Length + TagSizeBytes];
            cipherBytes.CopyTo(cipherWithTag, 0);
            tag.CopyTo(cipherWithTag, cipherBytes.Length);

            return (Convert.ToBase64String(cipherWithTag), Convert.ToBase64String(nonce));
        }

        public string Decrypt(string cipherText, string iv)
        {
            var cipherWithTag = Convert.FromBase64String(cipherText);
            var nonce = Convert.FromBase64String(iv);
            var cipherBytes = cipherWithTag[..^TagSizeBytes];
            var tag = cipherWithTag[^TagSizeBytes..];
            var plainBytes = new byte[cipherBytes.Length];

            _aesGcm.Decrypt(nonce, cipherBytes, tag, plainBytes);
            return Encoding.UTF8.GetString(plainBytes);
        }

        public void Dispose() => _aesGcm.Dispose();
    }
}