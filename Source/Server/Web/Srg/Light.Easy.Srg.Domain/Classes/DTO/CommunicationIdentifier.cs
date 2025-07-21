namespace Light.Easy.Srg.Domain.Classes.DTO
{
    using Microsoft.Extensions.Logging;
    using System;

    public class CommunicationIdentifier
    {
        public string WindowId { get; set; }
        public string CommunicationChainId { get; set; }

        public string UniqueKey { get; }

        public CommunicationIdentifier(string windowId, string communicationChainId)
        {
            this.WindowId = windowId;
            this.CommunicationChainId = communicationChainId;

            this.UniqueKey = $"{windowId}_{communicationChainId}";
        }

        public void LogInformation(ILogger logger, string message)
        {
            logger.LogInformation($"{this.UniqueKey}: {message}");
        }

        public void LogError(ILogger logger, string message)
        {
            logger.LogError($"{this.UniqueKey}: {message}");
        }

        public void LogException(ILogger logger, string message, Exception ex)
        {
            logger.LogError(ex, $"{this.UniqueKey}: {message}");
        }
    }
}
