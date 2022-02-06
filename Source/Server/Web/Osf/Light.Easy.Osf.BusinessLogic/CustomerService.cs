using Light.Easy.Domain.Common.Extensions;
using Light.Easy.Models.DTO.Booking;
using Light.Easy.Osf.BusinessLogic.Abstractions;
using Light.Easy.Osf.Domain.CustomerSearchModels;
using Light.Easy.Osf.Domain.Settings;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Osf.BusinessLogic
{
    public class CustomerService
    {
        private readonly IHttpHelperService httpHelperService;

        private readonly OsfSettings settings;

        public void Load(CustomerDTO customer)
        {
        }

        private async Task LoadCustomerForBrand(string brand, CustomerDTO customer)
        {
            CustomerRequestModel modelCS = new CustomerRequestModel()
            {
                phoneNumber = customer.Contracts[0].Msisdn, //API is ok even if the number might be witha  separated area code e.g. 0171  12345
                givenName = customer.Firstname,
                familyName = customer.Surname,
                city = customer.Address.City,
                postalCode = customer.Address.Zip,
                birthDate = customer.Birthday?.ToString("yyyy-MM-dd"),
                //parentOperationId = mainOperationId
            };

            var endPoint = "/search";

            var resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, settings.CustomerSearch, endPoint);

            if (resp.Ok)
            {
                CustomerResponseModel respModel = JsonConvert.DeserializeObject<CustomerResponseModel>(resp.Data.ToString());

                Customer customerFromCustomerSearch = new Customer();

                if (brand != null && brand == BrandKeys.Dsl)
                {
                    customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].Type == EAccountType.Fixed);

                    if (string.IsNullOrEmpty(customer.CustomerId))
                    {
                        customer.CustomerId = customerFromCustomerSearch.id.ToNummericString();
                    }
                }
                else
                {
                    customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].Type == EAccountType.Mobile);
                }

                if (customerFromCustomerSearch != null && customerFromCustomerSearch.contactMedium != null)
                {
                    var addressFromCustomerSearch = customerFromCustomerSearch.contactMedium.FirstOrDefault(x => x.mediumType == "Address");

                    if (addressFromCustomerSearch != null)
                    {
                        customer.Address.Id = addressFromCustomerSearch.characteristic.ToList().Select(x => x.id).First();
                        //osfCustomerId = customerFromCustomerSearch.id;
                    }
                }
            }
        }
    }

    public class CustomerServiceResultModel
    {
        public string AddressId { get; set; }

        public string CustomerId { get; set; }
    }
}
