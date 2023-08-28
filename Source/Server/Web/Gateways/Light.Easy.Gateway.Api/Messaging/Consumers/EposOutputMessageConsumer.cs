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
        private static readonly SemaphoreSlim MessageSemaphore = new SemaphoreSlim(1);
        private static readonly List<EposOutputMessage> MessageBuffer = new List<EposOutputMessage>();
        private static DateTime lastProcessedTime = DateTime.MinValue;

        private readonly IHubContext<PortalHub> portalHub;
        private readonly ICache cache;
        private readonly IBookingService bookingService;
        private readonly Vf.BusinessLogic.Abstractions.ICustomerService customerService;

        public EposOutputMessageConsumer(
            IHubContext<PortalHub> portalHub,
            ICache cache,
            Vf.BusinessLogic.Abstractions.ICustomerService customerService,
            IBookingService bookingService)
        {
            this.portalHub = portalHub;
            this.cache = cache;
            this.bookingService = bookingService;
            this.customerService = customerService;
        }

        public async Task Consume(ConsumeContext<EposOutputMessage> context)
        {
            await MessageSemaphore.WaitAsync(); // Wait for semaphore to be available

            try
            {
                MessageBuffer.Add(context.Message);

                if (MessageBuffer.Count >= 2 && (DateTime.UtcNow - lastProcessedTime).TotalMilliseconds > 1000)
                {
                    OperationContextTyped<CustomerDTO> operationContextTyped = JsonConvert.DeserializeObject<OperationContextTyped<CustomerDTO>>(MessageBuffer[0].UpdatedLoginData);
                    operationContextTyped.Unwrap();

                    string xmlsyncRetrieveGroupInformation = Encoding.UTF8.GetString(MessageBuffer[0].XML);
                    ResponseVfGroupGet syncRetrieveGroupInformationResponse = XmlSerializerExtensions.Deserialize<ResponseVfGroupGet>(xmlsyncRetrieveGroupInformation);

                    string xmlVF = Encoding.UTF8.GetString(MessageBuffer[1].XML);
                    SubHandyVf vfReponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlVF);

                    ProcessDTO process = this.MapToProcessDTO(syncRetrieveGroupInformationResponse, vfReponse, operationContextTyped);

                    // maybe it will be better to create your own interface with accept the xmls and the context
                    // await this.customerService.LoginAsync(operationContextTyped);
                    await this.bookingService.Auto(process);

                    await this.cache.RemoveAsync("LoginData");
                    await this.portalHub.Clients.All.SendAsync("ReceiveCustomerLoginInformation", process);
                    lastProcessedTime = DateTime.UtcNow;
                    MessageBuffer.Clear();
                }
            }
            catch (Exception)
            {
                MessageBuffer.Clear();
            }
            finally
            {
                if (MessageBuffer.Count >= 2)
                    MessageBuffer.Clear();

                MessageSemaphore.Release(); // Release the semaphore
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
                    Salutation = subHandy.SubHandy.Kundendaten.Kundenadresse.Anrede == "Herr" ? ESalutation.male : ESalutation.female,
                    Contracts = new List<Easy.Domain.Data.DTO.ContractDTO>
                    {
                        new Easy.Domain.Data.DTO.ContractDTO
                        {
                            Created = DateTime.Now,
                            Msisdn = responseVfGroup.data.sharingGroupInformationList.groups[0].members[0].subscriberNumber.MSISDN,
                            ContractId = subHandy.SubHandy.ContractId,
                            //already have the single productdto need to create GetPortfolioAsync in VfBrandService
                        }
                    }
                }
            };
        }
    }
}
