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
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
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

                if (MessageBuffer.Count == 2 && (DateTime.UtcNow - lastProcessedTime).TotalMilliseconds > 1000)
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
                //MessageBuffer.Clear();
            }
            finally
            {
                if (MessageBuffer.Count == 2)
                    MessageBuffer.Clear();

                MessageSemaphore.Release(); // Release the semaphore
            }
        }

        private ProcessDTO MapToProcessDTO(ResponseVfGroupGet responseVfGroup, SubHandyVf subHandy, OperationContext operationContext)
        {
            CustomerDTO customerDTO = operationContext.Model as CustomerDTO;
            BrandDTO brand = this.GetBrandInformation();
            List<VodafoneProductSub> moeglicherTarifs = this.ParseTarifs(subHandy.SubHandy.Tarife);

            VodafoneProductSub productSub = VodafoneProductSub.Parse(subHandy.SubHandy.Vertragsdaten.Tarifoption);
            List<string> filteredTarifsIds = moeglicherTarifs.Where(x => x.Id == productSub.Id).Select(x => x.Id).ToList();

            ProductDTO bookedProduct = brand.Products.Where(product => filteredTarifsIds.Contains(product.Id)).FirstOrDefault();
            List<ProductDTO> bookableProducts = this.GetBookableProducts(moeglicherTarifs, brand.Products);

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
                            BookableProducts = bookableProducts,
                            BookedProduct = bookedProduct,
                            ContractStartDate = subHandy.SubHandy.weitereVertragsdaten.VertragsbeginnnDate.Value,
                            //BookableOptions = brand.Options,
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

        private List<ProductDTO> GetBookableProducts(List<VodafoneProductSub> moeglicherTarifs, List<ProductDTO> products)
        {
            List<ProductDTO> productsDTO = new List<ProductDTO>();

            foreach (ProductDTO product in products)
            {
                if (moeglicherTarifs.Any(tarif => tarif.Id == product.Id))
                {
                    productsDTO.Add(product);
                }
            }

            return productsDTO;
        }

        private List<VodafoneProductSub> ParseTarifs(List<MoeglicherTarif> moeglicherTarifs) => moeglicherTarifs
                .Select(tarif => VodafoneProductSub.Parse(tarif.Tarif))
                .ToList();
    }
}
