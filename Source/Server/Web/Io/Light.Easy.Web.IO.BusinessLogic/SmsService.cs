using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Web.IO.Api")]

namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using JamaaTech.Smpp.Net.Client;
    using JamaaTech.Smpp.Net.Lib;
    using JamaaTech.Smpp.Net.Lib.Protocol;
    using Light.Easy.Web.IO.Domain.Config;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    internal class SmsService : Abstractions.Services.ISmsService, IDisposable
    {
        private readonly ILogger logger;
        private readonly IDisposable settingsOnChangeListener;
        private SmppSettings smppSettings;
        private Smpp.SmppClient smppClient;

        public SmsService(IOptionsMonitor<SmppSettings> options, ILogger<SmsService> logger)
        {
            this.logger = logger;

            this.logger.LogInformation("Smpp settings init");
            this.CreateSmppClient(options.CurrentValue);

            this.settingsOnChangeListener = options.OnChange((smppNew) =>
            {
                lock (this)
                {
                    if (!smppNew.Equals(this.smppSettings))
                    {
                        this.CreateSmppClient(smppNew);
                        this.logger.LogInformation("Smpp settings changed");
                    }
                }
            });
        }

        public Task Send(string reciever, string text)
        {
            return Task.Run(() =>
            {
                // Send sms logic
                SubmitSm pdu = new SubmitSm(
                    this.smppClient.SmppEncodingService,
                    destAddress: new SmppAddress(TypeOfNumber.Unknown, NumberingPlanIndicator.Unknown, reciever),
                    srcAddress: new SmppAddress(TypeOfNumber.Unknown, NumberingPlanIndicator.Unknown, this.smppSettings.SystemId))
                {
                    ServiceType = "CMT",
                    EsmClass = EsmClass.DeliveryReceipt,
                    RegisteredDelivery = RegisteredDelivery.DeliveryReceipt // was RegisteredDelivery.None
                };

                pdu.SetMessageText(text, DataCoding.SMSCDefault);

                this.smppClient.SendPdu(pdu, 5000);
            });
        }

        public void Dispose()
        {
            this.settingsOnChangeListener.Dispose();
            this.smppClient.Dispose();
        }

        private void CreateSmppClient(SmppSettings settings)
        {
            if (this.smppClient != null)
            {
                this.smppClient.Dispose();
            }

            this.smppSettings = settings;

            var client = new Smpp.SmppClient
            {
                SmppEncodingService = new SmppEncodingService(Encoding.UTF8)
            };

            client.ConnectionStateChanged += new EventHandler<ConnectionStateChangedEventArgs>(this.Client_ConnectionStateChanged);
            client.StateChanged += new EventHandler<StateChangedEventArgs>(Client_StateChanged);
            client.MessageSent += new EventHandler<Smpp.MessageEventArgs>(Client_MessageSent);
            client.MessageDelivered += new EventHandler<Smpp.MessageEventArgs>(Client_MessageDelivered);
            client.MessageReceived += new EventHandler<Smpp.MessageEventArgs>(Client_MessageReceived);

            Smpp.SmppConnectionProperties properties = client.Properties;
            properties.SystemID = settings.SystemId;
            properties.Host = settings.Gateway;
            properties.Port = settings.Port;
            properties.Password = settings.Password;

            properties.UseSeparateConnections = false;

            properties.AddressTon = TypeOfNumber.Unknown;
            properties.AddressNpi = NumberingPlanIndicator.Unknown;
            properties.SourceAddress = settings.SystemId;

            properties.InterfaceVersion = InterfaceVersion.v34;
            properties.SystemType = settings.SystemType;

            properties.DefaultServiceType = "CMT";
            properties.DefaultEncoding = DataCoding.SMSCDefault;

            // Resume a lost connection after 30 seconds
            client.AutoReconnectDelay = settings.AutoReconnectDelay;

            // Send Enquire Link PDU every 15 seconds
            client.KeepAliveInterval = settings.KeepAliveInterval;

            client.Start();

            while (client.ConnectionState != SmppConnectionState.Connected)
            {
                Thread.Sleep(100);
            }

            this.smppClient = client;
        }

        private void Client_ConnectionStateChanged(object sender, ConnectionStateChangedEventArgs e)
        {
            var client = (Smpp.SmppClient)sender;
            this.logger.LogDebug("SMPP client {Name} - State {CurrentState}", client.Name, e.CurrentState);

            if (client.LastException != null)
            {
                this.logger.LogWarning("{Exception}", client.LastException.ToString());
            }

            switch (e.CurrentState)
            {
                case SmppConnectionState.Closed:
                    // Connection to the remote server is lost
                    // Do something here
                    {
                        this.logger.LogDebug("SMPP client {Name} - CLOSED", client.Name);
                        e.ReconnectInteval = this.smppSettings.ReconnectInteval; // Try to reconnect after Interval in seconds
                        break;
                    }

                case SmppConnectionState.Connected:
                    // A successful connection has been established
                    this.logger.LogDebug("SMPP client {Name} - CONNECTED", client.Name);
                    break;
                case SmppConnectionState.Connecting:
                    // A connection attemp is still on progress
                    this.logger.LogDebug("SMPP client {Name} - CONNECTING", client.Name);
                    break;
            }
        }

        private void Client_StateChanged(object sender, StateChangedEventArgs e)
        {
            var client = (Smpp.SmppClient)sender;
            this.logger.LogDebug("SMPP client {Name}: {Started}", client.Name, e.Started ? "STARTED" : "STOPPED");
        }

        private void Client_MessageSent(object sender, Smpp.MessageEventArgs e)
        {
            var client = (Smpp.SmppClient)sender;
            this.logger.LogDebug("SMPP client {Name} - Message Sent to: {DestinationAddress} {UserMessageReference}", client.Name, e.ShortMessage.DestinationAddress, e.ShortMessage.UserMessageReference);

            // CANDO: save sent sms
        }

        private void Client_MessageDelivered(object sender, Smpp.MessageEventArgs e)
        {
            var client = (Smpp.SmppClient)sender;

            // this.logger.LogDebug("SMPP client {0} Message Delivered to: {1}", client.Name, e.ShortMessage.DestinationAddress);
            this.logger.LogDebug("SMPP client {Name} - Message Delivered: MessageId: {MessageId}", client.Name, e.ShortMessage.UserMessageReference);

            // CANDO: save delivered sms
        }

        private void Client_MessageReceived(object sender, Smpp.MessageEventArgs e)
        {
            var client = (Smpp.SmppClient)sender;
            Smpp.TextMessage msg = e.ShortMessage as Smpp.TextMessage;
            this.logger.LogDebug("SMPP client {Name} - Message Received from: {SourceAddress}, msg: {Text}", client.Name, msg.SourceAddress, msg.Text);

            // CANDO: save received sms
        }

        private void Session_PduReceived(object sender, PduReceivedEventArgs e)
        {
            this.logger.LogInformation("{e}", System.Text.Json.JsonSerializer.Serialize(e));
        }

        private void Session_SessionClosed(object sender, SmppSessionClosedEventArgs e)
        {
            this.logger.LogInformation("{e}", System.Text.Json.JsonSerializer.Serialize(e));
        }
    }
}
