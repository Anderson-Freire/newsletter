using System;
using System.Net.Mail;

namespace src.Modules.Common.Validators
{
    public static class EmailValidator
    {
        public static bool IsValid(string email)
        {
            try
            {
                _ = new MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void Validate(string email)
        {
            if (!IsValid(email))
                throw new ArgumentException($"Invalid email address: {email}");
        }
    }
}