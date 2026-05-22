namespace src.Services.Interfaces.Newsletter
{
    public interface IEncryptionService
    {
        (string CipherText, string Iv) Encrypt(string PlainText);
        string Decrypt(string cipherText, string iv);
    }
}