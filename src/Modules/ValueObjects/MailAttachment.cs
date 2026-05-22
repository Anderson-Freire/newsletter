namespace src.Modules.ValueObjects
{
    public sealed class MailAttachment
    {
        public string FileName { get; }
        public byte[] Content { get; }
        public string ContentType { get; }

        private MailAttachment(string filename, byte[] content, string contentType)
        {
            FileName = filename;
            Content = content;
            ContentType = contentType;

        }

        public static MailAttachment Create(string filename, byte[] content, string contentType)
            => new(filename, content, contentType); 
    }
}