namespace Light.Easy.Epos.Domain.Configuration
{
    public class CopyResponseFileSettings
    {
        public string SftpUrl { get; set; }

        public int SftpPort { get; set; }

        public string Username { get; set; }

        public string SftpPrivateKey { get; set; }

        public string SftpPrivateKeyPass { get; set; }

        public string SftpPath { get; set; }
    }
}
