using System;
using System.Collections.Generic;
using System.Net.Mail;
using src.Modules.Common.Validators;

namespace src.Modules.ValueObjects
{
    public sealed class MailMessage
    {
        public IReadOnlyList<string> To { get; }
        public string Subject { get; }
        public string Body { get; }
        public string BodyText { get; }
        public bool IsHtml { get; }
        public string ReplyTo { get; }
        public string FromName { get; }
        public string FromAddress { get; }
        public IReadOnlyList<string> Cc { get; }
        public IReadOnlyList<string> Bcc { get; }
        public IReadOnlyList<MailAttachment> Attachments { get; }

        private MailMessage(
            IReadOnlyList<string> to,
            string subject,
            string body,
            string bodyText,
            bool isHtml,
            string replyTo,
            string fromName,
            string fromAddress,
            IReadOnlyList<string> cc,
            IReadOnlyList<string> bcc,
            IReadOnlyList<MailAttachment> attachments)
        {
            To = to;
            Subject = subject;
            Body = body;
            BodyText = bodyText;
            IsHtml = isHtml;
            ReplyTo = replyTo;
            FromName = fromName;
            FromAddress = fromAddress;
            Cc = cc;
            Bcc = bcc;
            Attachments = attachments;
        }

        public static Builder New(string subject, string body) => new(subject, body);

        public sealed class Builder
        {
            private readonly string _subject;
            private readonly string _body;
            private string _bodyText;
            private bool _isHtml = true;
            private string _replyTo;
            private string _fromName;
            private string _fromAddress;
            private readonly List<string> _to = new();
            private readonly List<string> _cc = new();
            private readonly List<string> _bcc = new();
            private readonly List<MailAttachment> _attachments = new();

            internal Builder(string subject, string body)
            {
                _subject = subject;
                _body = body;
            }

            public Builder To(string email)
            {
                ValidateEmail(email);
                _to.Add(email);
                return this;
            }

            public Builder WithBodyText(string bodyText)
            {
                _bodyText = bodyText;
                return this;
            }

            public Builder AsPlainText()
            {
                _isHtml = false;
                return this;
            }

            public Builder WithReplyTo(string email)
            {
                ValidateEmail(email);
                _replyTo = email;
                return this;
            }

            public Builder WithFrom(string address, string name)
            {
                ValidateEmail(address);
                _fromAddress = address;
                _fromName = name;
                return this;
            }

            public Builder WithCc(string email)
            {
                ValidateEmail(email);
                _cc.Add(email);
                return this;
            }

            public Builder WithBcc(string email)
            {
                ValidateEmail(email);
                _bcc.Add(email);
                return this;
            }

            public Builder WithAttachment(MailAttachment attachment)
            {
                _attachments.Add(attachment);
                return this;
            }

            public MailMessage Build()
            {
                if (_to.Count == 0)
                    throw new InvalidOperationException("At least one recipient is required.");

                return new MailMessage(
                    _to.AsReadOnly(),
                    _subject,
                    _body,
                    _bodyText,
                    _isHtml,
                    _replyTo,
                    _fromName,
                    _fromAddress,
                    _cc.AsReadOnly(),
                    _bcc.AsReadOnly(),
                    _attachments.AsReadOnly());
            }

            private static void ValidateEmail(string email)
            {
                EmailValidator.Validate(email);
            }
        }
    }
}