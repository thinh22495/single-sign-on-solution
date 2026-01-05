namespace Utilities
{
    public class EmailSettings
    {
        public string Email { get; set; }
        public string EmailName { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string KeyApplication { get; set; }
        public int MaxSubmit { get; set; }
    }
    public class EmailType
    {
        public const string Html = "html"; 
        public const string Enriched = "enriched"; 
        public const string Plain = "plain";
    }
}
