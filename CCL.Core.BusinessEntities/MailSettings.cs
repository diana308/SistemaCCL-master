namespace CCL.Core.BusinessEntities
{
    public class MailSettings
    {
        public string Host { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string Domain { get; set; }
        public string From { get; set; }
        public string Bcc { get; set; }
        public int Port { get; set; }
        public bool EnableSSL { get; set; }

    }
}