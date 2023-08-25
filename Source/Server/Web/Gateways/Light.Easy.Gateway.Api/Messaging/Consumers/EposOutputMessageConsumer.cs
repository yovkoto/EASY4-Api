namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using Newtonsoft.Json;

    public class EposOutputMessageConsumer : IConsumer<EposOutputMessage>
    {
        private readonly IHubContext<PortalHub> portalHub;
        private readonly ICache cache;
        private readonly IBookingService bookingService;
        private readonly ICustomerService customerService;

        private static readonly SemaphoreSlim messageSemaphore = new SemaphoreSlim(1);
        private static readonly List<EposOutputMessage> messageBuffer = new List<EposOutputMessage>();
        private static DateTime lastProcessedTime = DateTime.MinValue;

        public EposOutputMessageConsumer(
            IHubContext<PortalHub> portalHub,
            ICache cache,
            ICustomerService customerService,
            IBookingService bookingService)
        {
            this.portalHub = portalHub;
            this.cache = cache;
            this.bookingService = bookingService;
            this.customerService = customerService;
        }

        public async Task Consume(ConsumeContext<EposOutputMessage> context)
        {
            await messageSemaphore.WaitAsync(); // Wait for semaphore to be available

            try
            {
                messageBuffer.Add(context.Message);

                if (messageBuffer.Count >= 2 && (DateTime.UtcNow - lastProcessedTime).TotalMilliseconds > 1000)
                {
                    OperationContextTyped<CustomerDTO> operationContextTyped = JsonConvert.DeserializeObject<OperationContextTyped<CustomerDTO>>(messageBuffer[0].UpdatedLoginData);
                    operationContextTyped.Unwrap();

                    string xmlsyncRetrieveGroupInformation = Encoding.UTF8.GetString(messageBuffer[0].XML);
                    ResponseVfGroupGet syncRetrieveGroupInformationResponse = XmlSerializerExtensions.Deserialize<ResponseVfGroupGet>(xmlsyncRetrieveGroupInformation);

                    string xmlVF = Encoding.UTF8.GetString(messageBuffer[1].XML);
                    SubHandyVf vfReponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlVF);

                    ProcessDTO process = this.MapToProcessDTO(syncRetrieveGroupInformationResponse, vfReponse, operationContextTyped);
                    // maybe it will be better to create your own interface with accept the xmls and the context
                    // await this.customerService.LoginAsync(operationContextTyped);
                    await this.bookingService.Auto(process);

                    await this.cache.RemoveAsync("LoginData");
                    await this.portalHub.Clients.All.SendAsync("ReceiveCustomerLoginInformation", process);
                    lastProcessedTime = DateTime.UtcNow;
                    messageBuffer.Clear();
                }
            }
            catch (Exception)
            {
                messageBuffer.Clear();
            }
            finally
            {
                if (messageBuffer.Count >= 2)
                    messageBuffer.Clear();

                messageSemaphore.Release(); // Release the semaphore
            }
        }

        private ProcessDTO MapToProcessDTO(ResponseVfGroupGet responseVfGroup, SubHandyVf subHandy, OperationContext operationContext)
        {
            CustomerDTO customerDTO = operationContext.Model as CustomerDTO;

            return new ProcessDTO
            {
                Id = operationContext.Id,
                Creator = operationContext.PrincipalDTO.IdentityName,
                Created = DateTime.Now,
                BusinessCase = EBusinessCase.login,
                Customer = new CustomerDTO
                {
                    Firstname = subHandy.SubHandy.Kundendaten.Kundenadresse.Vorname,
                    Surname = subHandy.SubHandy.Kundendaten.Kundenadresse.Name,
                    Login = customerDTO.Login,
                    Email = subHandy.SubHandy.Kundendaten.Kundenadresse.EmailAdresse,
                    Password = subHandy.SubHandy.Kennwort,
                    CustomerId = subHandy.SubHandy.Kundendaten.Kundennummer,
                    Market = EMarket.PUC,
                },
                Orders = this.GetOrders(),
            };
        }

        private List<OrderDTO> GetOrders()
        {
            return new List<OrderDTO>();
        }
    }
}
