namespace src.Modules.ValueObjects
{
    public sealed record EncryptedPassword
    {
        public string CipherText { get; }
        public string Iv { get; }

        private EncryptedPassword(string cipherText, string iv)
        {
            CipherText = cipherText;
            Iv = iv;
        }

        public static EncryptedPassword FromPersisted(string cipherText, string iv)
            => new(cipherText, iv);

        public static EncryptedPassword FromEncrypted(string cipherText, string iv)
            => new(cipherText, iv);
    }
}