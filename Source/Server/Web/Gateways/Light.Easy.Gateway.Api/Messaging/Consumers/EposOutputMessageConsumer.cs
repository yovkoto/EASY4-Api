namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class EposOutputMessageConsumer : IConsumer<EposOutputMessage>
    {
        private static readonly SemaphoreSlim MessageSemaphore = new SemaphoreSlim(1);
        private static readonly List<EposOutputMessage> MessageBuffer = new List<EposOutputMessage>();
        private static DateTime lastProcessedTime = DateTime.MinValue;

        private readonly IHubContext<PortalHub> portalHub;
        private readonly ICache cache;
        private readonly IBookingService bookingService;

        public EposOutputMessageConsumer(
            IHubContext<PortalHub> portalHub,
            ICache cache,
            IBookingService bookingService)
        {
            this.portalHub = portalHub;
            this.cache = cache;
            this.bookingService = bookingService;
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
                    SubHandyVf vfResponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlVF);

                    ProcessDTO process = this.MapToProcessDTO(syncRetrieveGroupInformationResponse, vfResponse, operationContextTyped);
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
            BrandDTO brand = this.GetBrandInformation();
            //here in brand i have Id which i need to compare to productSub.Id if something is found i take that product fill the hardware,options and other stuff in it
            List<VodafoneProductSub> moeglicherTarifs = this.ParseTarifs(subHandy.SubHandy.Tarife);

            string option = subHandy.SubHandy.Vertragsdaten.Tarifoption;
            VodafoneProductSub productSub = VodafoneProductSub.Parse(option);

            brand.BookableProducts = this.FilterBookableProducts(moeglicherTarifs, productSub.Id);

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
                    Contracts = new List<ContractDTO>
                    {
                        new ContractDTO
                        {
                            Created = DateTime.Now,
                            Msisdn = responseVfGroup.data.sharingGroupInformationList.groups[0].members[0].subscriberNumber.MSISDN,
                            ContractId = subHandy.SubHandy.ContractId,
                            BookableProducts = brand.BookableProducts,
                            ContractStartDate = subHandy.SubHandy.weitereVertragsdaten.VertragsbeginnnDate.Value,
                        }
                    }
                }
            };
        }

        private BrandDTO GetBrandInformation()
        {
            EasyContainer vfBase = ContainerContext.Current.Configuration.Global.Containers.Where(connection => connection.Key == Containers.Vodafone).First();
            NetResult res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{vfBase.Url}/portfolio",
                Headers = new Dictionary<string, string>
                {
                    {
                        HttpHeaders.Authorization,
                        $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                    }
                },
            });

            return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
        }

        private List<ProductDTO> FilterBookableProducts(List<VodafoneProductSub> moeglicherTarifs, string id)
        {
            List<VodafoneProductSub> filteredTarifs = moeglicherTarifs.Where(x => x.Id == id).ToList();
            return new List<ProductDTO>();
        }

        private List<VodafoneProductSub> ParseTarifs(List<MoeglicherTarif> moeglicherTarifs) => moeglicherTarifs
                .Select(tarif => VodafoneProductSub.Parse(tarif.Tarif))
                .ToList();
    }
}
