namespace Light.Easy.Epos.Domain.Messaging
{
    using System;
    using System.IO;
    using MassTransit;

    public interface IEposRequestBasicMessage
    {
        public string Filename { get; set; }

        public string Requestor { get; set; }

        public MessageData<Stream> Xml { get; set; }

        public DateTime InputCreated { get; set; }
    }

    public interface IEposRequestMessage : IEposRequestBasicMessage
    {
        /// <summary>
        /// Unique key for the file used for storage. For epos EPOSID-ORDERID.
        /// </summary>
        public string FileId { get; set; }
    }
}
