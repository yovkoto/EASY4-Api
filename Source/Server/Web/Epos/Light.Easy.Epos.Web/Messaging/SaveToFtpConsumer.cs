namespace Light.Easy.Epos.Web.Messaging
{
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using System.Threading.Tasks;
    using Renci.SshNet;
    using System.IO;
    using System.Text;
    using System;
    using Microsoft.Extensions.Options;

    public class SaveToFtpConsumer : IConsumer<ISaveToFtpMessage>
    {
        private readonly EposSettings settings;

        public SaveToFtpConsumer(IOptionsMonitor<EposSettings> settings)
        {
            this.settings = settings.CurrentValue;
        }

        public async Task Consume(ConsumeContext<ISaveToFtpMessage> context)
        {
            var stream = await context.Message.Xml.Value;

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(this.settings.CopySettings.SftpPrivateKey));

            // TODO FIX PRIVATE KEY FORMAT in appSettings.json CAUSE ITS NOT SUPPORTED by this version

            var connectionInfo = new ConnectionInfo(
                this.settings.CopySettings.SftpUrl,
                this.settings.CopySettings.SftpPort,
                this.settings.CopySettings.Username,
                new PrivateKeyAuthenticationMethod(this.settings.CopySettings.Username,
                    new PrivateKeyFile[] { new PrivateKeyFile(ms, this.settings.CopySettings.SftpPrivateKeyPass) }));

            // Upload File
            using var sftp = new SftpClient(connectionInfo);
            sftp.Connect();
            sftp.ChangeDirectory(this.settings.CopySettings.SftpPath);
            sftp.UploadFile(stream, $"{Guid.NewGuid()}.xml", false);
            sftp.Disconnect();
        }
    }
}
