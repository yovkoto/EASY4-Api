namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class CustomerUi : Personal
    {
        public Contract contract { get; set; }

        public static CustomerUi FromDsl(SyncFixedNetGetCustomerData.SyncFixedNetGetCustomerData data,
            Action<CustomerUi> apply)
        {
            var pc = data.customerInformation.customerInformationData.customerAsIs.mainPrivateCustomer;

            var prod = data.customerInformation.productOfferingSubscription;

            if (prod == null)
            {
                if (data.responseStatus != null && data.responseStatus.backendHint != null && data.responseStatus.backendHint.hintText != null)
                    throw new Exception(data.responseStatus.backendHint.hintText);
                else
                    throw new Exception(ErrorCodes.App.CustomerProductMissing);
            }

            var ser = new List<string>();

            if (prod != null && prod.voice_ProductOfferingOccurrence != null) //v.g. 26.01.2022 with lovely epos u never know if these elements will even exist
                if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle != null)
                    if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product != null)
                        if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions != null)
                            if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions.Count > 0)
                                ser = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions.Select(serv => serv.code).ToList();

            var billing = data.customerInformation.customerInformationData.billingAccount.methodOfPayment;

            var c = new CustomerUi()
            {
                salutation = pc.individual.salutation == SalutationDe.Mr ? ESalutation.male : ESalutation.female,
                firstname = pc.individual.forename,
                surname = pc.individual.name,
                roleId = pc.individual.roleId,
                email = pc.contactMedium.emailAddress,
                birthday = DateTime.Parse(pc.individual.birthDate),
                password = data.customerInformation.customerInformationData.userPassword,
                payment = billing != null && billing.paymentMethod.ToLower() != "manual" ? new Payment()
                {
                    iban = billing.bankAccount.IBAN,
                    owner = billing.bankAccount.owner
                } : null,
                address = new CustomerAddress()
                {
                    street = pc.address.street,
                    nr = pc.address.streetNumber,
                    city = pc.address.city,
                    zip = pc.address.postalCode,
                    nre = pc.address.citySuffixName != null ? pc.address.citySuffixName : null
                },
                contract = new Contract()
                {
                    customerId = data.customerInformation.customerNumber,
                    brandKey = Easy.Domain.Common.Constants.BrandKeys.Dsl,
                    contractStart = DateTime.Parse(prod.contractStartDate),
                    contractEnd = DateTime.Parse(prod.contractDurationEnd),
                    contractFirstActivation = DateTime.Parse(prod.signDate),
                    bookedProduct = new CustomerProduct()
                    {
                        id = prod.productOfferingCode,
                        name = prod.productOfferingName,
                        sub = prod.hardware_ProductOfferingOccurrence != null && prod.hardware_ProductOfferingOccurrence.Count > 0 ? prod.hardware_ProductOfferingOccurrence[0].hw_Product.hwCode : null, //multiple hardwares?
                        services = ser,
                        serialNumber = prod.serialNumber,
                        minimumContractDuration = prod.minimumContractDuration,
                        voice_ProductOfferingOccurrence = JsonConvert.SerializeObject(prod.voice_ProductOfferingOccurrence),
                        internetFlat_ProductOfferingOccurrence = JsonConvert.SerializeObject(prod.internetFlat_ProductOfferingOccurrence),
                        hardware_ProductOfferingOccurrence = JsonConvert.SerializeObject(prod.hardware_ProductOfferingOccurrence),
                        security_ProductOfferingOccurrence = prod.security_ProductOfferingOccurrence != null ? JsonConvert.SerializeObject(prod.security_ProductOfferingOccurrence) : "",
                        masteredInAO = prod.masteredInAO,
                        lineType = data.lineType
                    },
                    contactMediumNumber = pc.contactMedium != null && pc.contactMedium.mobilePhoneNumber != null ? new MobilePhoneNumber()
                    {
                        prefix = pc.contactMedium.mobilePhoneNumber.prefix,
                        localNumber = pc.contactMedium.mobilePhoneNumber.localNumber
                    } : null,
                    contactMediumFestnetzNumber = pc.contactMedium != null && pc.contactMedium.fixedNetPhoneNumber != null ? new FixedNetPhoneNumber()
                    {
                        areaCode = pc.contactMedium.fixedNetPhoneNumber.areaCode,
                        localNumber = pc.contactMedium.fixedNetPhoneNumber.localNumber
                    } : null,
                    bookableProducts = new List<CustomerProduct> { },
                    bookableServices = new List<string>(),
                    actions = new List<CustomerAction>() { },
                    status = new CustomerStatus()
                    {
                        billingAccountStatus = new BillingAccountStatus()
                        {
                            accountNumber = data.customerInformation.customerInformationStatus.billingAccountStatus.accountNumber,
                            dunning = data.customerInformation.customerInformationStatus.billingAccountStatus.dunning,
                            dueDate = data.customerInformation.customerInformationStatus.billingAccountStatus.dueDate
                        },
                        customerType = new CustomerType()
                        {
                            category = data.customerInformation.customerInformationStatus.customerType.category,
                            serviceProvider = data.customerInformation.customerInformationStatus.customerType.serviceProvider
                        }
                    }
                },
            };

            CustomerAction action = new CustomerAction()
            {
                type = ECustomerActionType.undefined,
                name = "Tarifwechsel",
                at = EActivationType.updateContract,
                bc = EBusinessCase.tw,
                active = true,
                possibleFrom = new DateTime(1900, 1, 1), //FirstDate
                purchase = ECustomerActionPurchase.gelb
            };

            c.contract.actions.Add(action);

            if (ser.Count == 0)
                c.contract.bookableServices.Add("V0987"); //v.g.  hardcoded because of -> https://lightds.atlassian.net/jira/software/projects/EPS/boards/17?selectedIssue=EPS-193
            else
                if (ser.IndexOf("V0987") == -1)
                    c.contract.bookableServices.Add("V0987");

            if (
                prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle != null
                && prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product != null
                && prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber != null
                && prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber.Count > 0) //better safe than sorry...
            {
                c.contract.contactMediumFestnetzNumber = new FixedNetPhoneNumber()
                {
                    areaCode = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].areaCode,
                    localNumber = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].localNumber
                };

                c.number = new MobileNumber()
                {
                    NDC = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].areaCode,
                    MSISDN = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].localNumber
                };

            }

            c.contract.msisdn = c.number == null ? "n.a" : c.number.ToString();

            apply?.Invoke(c);

            return c;
        }
    }

    public class Personal
    {
        public string firstname { get; set; }

        public string surname { get; set; }

        public string email { get; set; }

        public string roleId { get; set; }

        public DateTime birthday { get; set; }

        public ESalutation salutation { get; set; }

        public CustomerAddress address { get; set; }

        public MobileNumber number { get; set; }

        public Payment payment { get; set; }

        public string customerType { get; set; }

        public string registerNumber { get; set; }

        public string password { get; set; } // in dsl case we log in with a bday , but in book service we need this value 
    }

    public class Payment
    {
        public string iban { get; set; }
        public string owner { get; set; }
    }
}
