namespace Light.Easy.EposParser.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Xml.Subhandy.Errors;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public static class VfParserHelper
    {
        public static ProcessDTO MapToProcessDTO(ResponseVfGroupGet responseVfGroup, SubHandyVf subHandy, OperationContext operationContext)
        {
            CustomerDTO customerDTO = operationContext.Model as CustomerDTO;
            BrandDTO brand = GetBrandInformation();
            List<VodafoneProductSub> moeglicherTarifs = ParseTarifs(subHandy.SubHandy.Tarife);

            VodafoneProductSub productSub = VodafoneProductSub.Parse(subHandy.SubHandy.Vertragsdaten.Tarifoption);
            List<string> filteredTarifsIds = moeglicherTarifs.Where(x => x.Id == productSub.Id).Select(x => x.Id).ToList();

            ProductDTO bookedProduct = brand.Products.FirstOrDefault(product => filteredTarifsIds.Contains(product.Id));
            List<ProductDTO> bookableProducts = GetBookableProducts(moeglicherTarifs, brand.Products);

            return new ProcessDTO
            {
                Id = operationContext.Id,
                Creator = operationContext.PrincipalDTO.IdentityName,
                Created = DateTime.Now,
                BusinessCase = EBusinessCase.login,
                Customer = new CustomerDTO
                {
                    ConnectionId = customerDTO.ConnectionId,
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
                        }
                    }
                }
            };
        }

        public static AntwortenForSubError TryParseError(string errorMessage)
        {
            try
            {
                return XmlSerializerExtensions.Deserialize<AntwortenForSubError>(errorMessage);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static BrandDTO GetBrandInformation()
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

        private static List<ProductDTO> GetBookableProducts(List<VodafoneProductSub> moeglicherTarifs, List<ProductDTO> products)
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

        private static List<VodafoneProductSub> ParseTarifs(List<MoeglicherTarif> moeglicherTarifs) => moeglicherTarifs
                .Select(tarif => VodafoneProductSub.Parse(tarif.Tarif))
                .ToList();
    }
}
