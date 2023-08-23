namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;

    public class EposOutputMessageConsumer : IConsumer<EposOutputMessage>
    {
        private readonly IHubContext<PortalHub> portalHub;
        private readonly ICache cache;
        private readonly IBookingService bookingService;

        private static readonly SemaphoreSlim _messageSemaphore = new SemaphoreSlim(1);
        private static List<EposOutputMessage> _messageBuffer = new List<EposOutputMessage>();
        private static DateTime _lastProcessedTime = DateTime.MinValue;

        public EposOutputMessageConsumer(IHubContext<PortalHub> portalHub, ICache cache, IBookingService bookingService)
        {
            this.portalHub = portalHub;
            this.cache = cache;
            this.bookingService = bookingService;
        }

        public async Task Consume(ConsumeContext<EposOutputMessage> context)
        {
            await _messageSemaphore.WaitAsync(); // Wait for semaphore to be available

            try
            {
                _messageBuffer.Add(context.Message);

                if (_messageBuffer.Count >= 2 && (DateTime.UtcNow - _lastProcessedTime).TotalMilliseconds > 1000)
                {
                    CustomerLogin customerLogin = _messageBuffer[0].UpdatedLoginData;

                    string xmlsyncRetrieveGroupInformation = Encoding.UTF8.GetString(_messageBuffer[0].XML);
                    ResponseVfGroupGet syncRetrieveGroupInformationResponse = XmlSerializerExtensions.Deserialize<ResponseVfGroupGet>(xmlsyncRetrieveGroupInformation);

                    string xmlVF = Encoding.UTF8.GetString(_messageBuffer[1].XML);
                    SubHandyVf vfReponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlVF);

                    ProcessDTO process = this.MapToProcessDTO(syncRetrieveGroupInformationResponse, vfReponse, customerLogin);
                    await this.bookingService.Auto(process);

                    await this.cache.RemoveAsync("LoginData");
                    await this.portalHub.Clients.All.SendAsync("ReceiveCustomerLoginInformation", process);
                    _lastProcessedTime = DateTime.UtcNow;
                    _messageBuffer.Clear();
                }
            }
            catch (Exception)
            {
                _messageBuffer.Clear();
            }
            finally
            {
                if (_messageBuffer.Count >= 2)
                    _messageBuffer.Clear();

                _messageSemaphore.Release(); // Release the semaphore
            }
        }

        private ProcessDTO MapToProcessDTO(ResponseVfGroupGet responseVfGroup, SubHandyVf subHandy, CustomerLogin login) => new ProcessDTO
        {
            Id = Guid.NewGuid(),
            OperationId = Guid.NewGuid(),
            BusinessCase = EBusinessCase.login,
            Changed = DateTime.UtcNow,
            Created = DateTime.UtcNow,
            Customer = new CustomerDTO
            {
                Firstname = subHandy.SubHandy.Kundendaten.Kundenadresse.Vorname,
                Surname = subHandy.SubHandy.Kundendaten.Kundenadresse.Name,
                Login = login,
                Email = subHandy.SubHandy.Kundendaten.Kundenadresse.EmailAdresse,
                Password = subHandy.SubHandy.Kennwort,
                CustomerId = subHandy.SubHandy.Kundendaten.Kundennummer,
                Market = EMarket.PUC,
            },
            Orders = GetOrders(),
        };

        private List<OrderDTO> GetOrders()
        {
            return new List<OrderDTO>();
        }
    }
}
