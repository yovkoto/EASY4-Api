namespace Light.Easy.Dsl.Domain.Xml
{
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_SYNC_FIXEDNET_CUSTDATA_REQ_2011_002.xsd\"")]
    public class CustomerLogin : EposModel
    {
        public CustomerLogin()
        {
            this.NoNamespaceSchemaLocation = Constants.XmlNamespaces.CustomerLoginRequestType;
        }

        [XmlAttribute(AttributeName = "noNamespaceSchemaLocation", Namespace = Constants.XmlNamespaces.DefaultXmlSchema)]
        public string NoNamespaceSchemaLocation { get; set; }

        public FixedNetGetCustomerData syncFixedNetGetCustomerData { get; set; }

        public string GetContractRequestId()
        {
            return this.syncFixedNetGetCustomerData.orderId;
        }
            
        // public static CustomerLogin FromModel(
        //     Data.Models.ActivationOrder order,
        //     DoCustomerModel model,
        //     ClientSessionData clientData)
        // {
        //     var msisdn = model.ecusername.Split('-');
        //     var login = new CustomerLogin()
        //     {
        //         syncFixedNetGetCustomerData = new FixedNetGetCustomerData()
        //         {
        //             orderId = order.contractId.Replace(".xml", ""),
        //             voId = clientData.Principal.voId,
        //             requestType = "CustomerAndProductData",
        //             customerNumber = model.mode == EExistingCustomerLoginMode.Password ? model.additional : null,
        //             userPassword = model.mode == EExistingCustomerLoginMode.Password ? model.ecpassword : null,
        //             fixedNetPhoneNumber = new FixedNetPhoneNumber()
        //             {
        //                 areaCode = int.Parse(msisdn[0]).ToString(),
        //                 localNumber = msisdn[1]
        //             },
        //             privateCustomerData = model.mode == EExistingCustomerLoginMode.Password ? null : new PrivateCustomerData() { birthdate = model.birthdayDate.ToString(Defaults.DefaultDateFormatIso) }
        //         }
        //     };
        //     return login;
        // }
    }

    [Serializable]
    [XmlRoot(ElementName = "Antworten")]
    public class CustomerLoginResponseDe : CustomerLoginResponse { }

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class CustomerLoginResponseEn : CustomerLoginResponse { }

    [Serializable]
    public class CustomerLoginResponse // : ResponseItem, IAutoParsed
    {
        public CustomerLoginErrorInner Fehler { get; set; }

        public CustomerLoginErrorInnerEn error { get; set; }

        public List<FixedNetGetCustomerData> fixedNetGetCustomerData { get; set; }

        [XmlElement("syncFixedNetGetCustomerData")]
        public List<SyncFixedNetGetCustomerData> syncFixedNetGetCustomerData { get; set; }

        // public List<object> GetListData(string input)
        // {
        //     if (input.IndexOf("<Antworten") >= 0)
        //     {
        //         var f = input.Deserialize<CustomerLoginResponseDe>();
        //         return new List<object> { f.Fehler };
        //     }
        //     var a = input.Deserialize<CustomerLoginResponseEn>();
        //     if (a.error != null)
        //     {
        //         // var t = a.error.requests.syncFixedNetGetCustomerData;
        //         return new List<object>() { a.error };
        //     }
        //     this.syncFixedNetGetCustomerData = a.syncFixedNetGetCustomerData;
        //     return this.syncFixedNetGetCustomerData.Select(x => (object)x).ToList();
        // }

        // public void ParseSingle(ArchiveItem item, object what)
        // {
        //     ArchiveItem i = item.Clone<ArchiveItem>();
        //     if (i.Type == EArchiveItemType.error || what.GetType() == typeof(CustomerLoginErrorInner) || what.GetType() == typeof(CustomerLoginErrorInnerEn))
        //         ParseError(i, what);
        //     else
        //         ParseSuccess(i, what);
        //     item.children.Add(i);
        // }

        // void ParseSuccess(ArchiveItem item, object what)
        // {
        //     SyncFixedNetGetCustomerData data = (SyncFixedNetGetCustomerData)what;
        //     item.InResponseTo = data.orderId + ".xml";
        //     if (data.responseStatus.customerDataFound == null)
        //     {
        //         item.Type = EArchiveItemType.validationError;
        //         var answer = new AnswerInfo()
        //         {
        //             ErrorCode = Errors.Api.EndpointError,
        //             Info = "Abruf Kundendaten Fehlgeschlagen: "
        //         };
        //         if (data.responseStatus.backendHint != null)
        //         {
        //             answer.Info = data.responseStatus.backendHint.hintText;
        //         }
        //         item.Message = JsonConvert.SerializeObject(answer);
        //     }
        //     else
        //     {
        //         item.Type = EArchiveItemType.success;
        //         try
        //         {
        //             item.Message = JsonConvert.SerializeObject(data.GetInfo());
        //         }
        //         catch (Exception e)
        //         {
        //             item.Type = EArchiveItemType.validationError;
        //             var answer = new AnswerInfo()
        //             {
        //                 ErrorCode = Errors.App.CustomerProductMissing,
        //                 Info = e.Message
        //             };
        //             if (e.Message == Errors.App.CustomerProductMissing)
        //                 answer.Info = "Der Bestandskunden-Login für diesen Kunden ist nicht möglich. Es fehlen relevante Informationen.";
        //             item.Message = JsonConvert.SerializeObject(answer);
        //         }
        //     }
        // }

        // void ParseError(ArchiveItem item, object what)
        // {
        //     try
        //     {
        //         var xmlTry = item.Data.Deserialize<CustomerLoginErrorEnglishDSL>();
        //         if (xmlTry != null)
        //         {
        //             item.InResponseTo = xmlTry.error.requests.syncFixedNetGetCustomerData.orderId + ".xml";
        //             item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //             {
        //                 ErrorCode = Errors.Api.EndpointError,
        //                 Info = "Abruf Kundendaten Fehlgeschlagen: " + xmlTry.error.errorText
        //             });
        //         }
        //     }
        //     catch (Exception e)
        //     {
        //         if (what != null && what.GetType() == typeof(CustomerLoginErrorInnerEn))
        //         {
        //             var xmlEn = (CustomerLoginErrorInnerEn)what; // item.Data.Deserialize<CustomerLoginErrorInnerEn>();
        //             if (xmlEn != null)
        //             {
        //                 item.InResponseTo = xmlEn.requests.syncFixedNetGetCustomerData.orderId + ".xml";
        //                 item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //                 {
        //                     ErrorCode = Errors.Api.EndpointError,
        //                     Info = "Abruf Kundendaten Fehlgeschlagen: " + xmlEn.errorText
        //                 });
        //             }
        //             return;
        //         }
        //         var xml = item.Data.Deserialize<CustomerLoginError>();
        //         if (xml != null)
        //         {
        //             if (xml.error != null)
        //             {
        //                 item.InResponseTo = xml.error.requests.syncFixedNetGetCustomerData.orderId + ".xml";
        //                 item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //                 {
        //                     ErrorCode = Errors.Api.EndpointError,
        //                     Info = "Abruf Kundendaten Fehlgeschlagen: " + xml.error.Fehlertext
        //                 });
        //             }
        //         }
        //     }
        // }
    }

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class CustomerLoginC : CustomerLogin
    {
        public SyncFixedNetGetCustomerData syncFixedNetGetCustomerData { get; set; }
    }

    [Serializable]
    [XmlRoot("Antworten")]
    public class CustomerLoginError
    {
        [XmlElement("Fehler")]
        public CustomerLoginErrorInner error { get; set; }

        // public AnswerInfo GetInfo()
        // {
        //     return new AnswerInfo()
        //     {
        //         status = EActivationRequestStatus.failed,
        //         Text = this.error.Fehlertext
        //     };
        // }
    }

    [Serializable]
    public class CustomerLoginErrorInnerEn : CustomerLoginErrorInner
    {
        public string errorText { get; set; }
    }

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class CustomerLoginErrorEnglishDSL
    {
        public CustomerLoginErrorDSLCore error { get; set; }
    }

    [Serializable]
    public class CustomerLoginErrorDSLCore
    {
        public string errorText { get; set; }

        public CustomerLogin requests { get; set; }
    }

    [Serializable]
    public class CustomerLoginErrorInner
    {
        public string Fehlertext { get; set; }

        public CustomerLogin requests { get; set; }

        // public AnswerInfo GetInfo()
        // {
        //     return new AnswerInfo()
        //     {
        //         status = EActivationRequestStatus.failed,
        //         Text = this.Fehlertext
        //     };
        // }
    }

    [Serializable]
    public class FixedNetGetCustomerData
    {
        public string orderId { get; set; }

        public string voId { get; set; }

        public object customerInformation { get; set; }

        public string requestType { get; set; }

        public string customerNumber { get; set; }

        public FixedNetPhoneNumber fixedNetPhoneNumber { get; set; }

        public PrivateCustomerData privateCustomerData { get; set; }

        public string userPassword { get; set; }
    }

    [Serializable]
    public class PrivateCustomerData
    {
        public string birthdate { get; set; }
    }

    [Serializable]
    public class SyncFixedNetGetCustomerData
    {
        public string orderId { get; set; }

        public CustomerGetResponseStatus responseStatus { get; set; }

        public DslAvailabilityCheckResult dslAvailabilityCheckResult { get; set; }

        public GetPossiblePromotionsResult getPossiblePromotionsResult { get; set; }

        public RadioAvailabilityCheckResult radioAvailabilityCheckResult { get; set; }

        public string voId { get; set; }

        public CustomerInformation customerInformation { get; set; }

        public string lineType { get; set; }

        // [XmlElement("dslAvailability")]
        // public AvailabilityResponseC availability { get; set; } //v.g. keep might come in handy
        [XmlElement]
        public List<PossiblePromotion> possiblePromotion { get; set; }

        // public AnswerInfo GetInfo()
        // {
        //     return new AnswerInfo()
        //     {
        //         status = EActivationRequestStatus.done,
        //         Info = JsonConvert.SerializeObject(CustomerUi.FromDsl(this, null))
        //     };
        // }

        // public List<CustomerProduct> GetBookableProductsDSL()
        // {
        //    List<CustomerProduct> res = new List<CustomerProduct>();
        //    using (var db = new DbRawEntities())
        //    {
        //        res = db.ActivationProductSubs
        //    .Include("Product")
        //    .Include("Sub")
        //    .Where(x => x.Product.BrandId == 4)
        //    .GroupBy(x => x.Product.Key)
        //    .Select(group => new CustomerProduct()
        //    {
        //        id = group.Key,
        //        subs = group.Select(x => new ActivationProductSubJson>(){ id = xml.Sub.Key }).ToList()
        //    })
        //    .ToList();

        // }

        // return res;
        // }
    }

    [Serializable]
    public class CustomerGetResponseStatus
    {
        public CustomerDataFound customerDataFound { get; set; }

        public CustomerDataNotFound customerDataNotFound { get; set; }

        public BackendHint backendHint { get; set; }

        public Error error { get; set; }
    }

    [Serializable]
    public class BackendHint
    {
        public string hintText { get; set; }
    }

    [Serializable]
    public class CustomerDataFound { }

    [Serializable]
    public class CustomerDataNotFound { }

    [Serializable]
    public class CustomerInformation
    {
        public CustomerInformationData customerInformationData { get; set; }

        public CustomerInformationStatus customerInformationStatus { get; set; }

        public string customerNumber { get; set; }

        public string customerBan { get; set; }

        public Product productOfferingSubscription { get; set; }
    }

    [Serializable]
    public class PossiblePromotion
    {
        public string conditionId { get; set; }

        public string serviceCode { get; set; }

        public string serviceCharacteristic { get; set; }

        public string title { get; set; }
    }

    [Serializable]
    public class CustomerInformationData
    {
        public string userPassword { get; set; }

        public DataProtection dataProtection { get; set; }

        public BillingAccount billingAccount { get; set; }

        public CustomerAsIs customerAsIs { get; set; }

        public CustomerInformationStatus customerInformationStatus { get; set; }
    }

    [Serializable]
    public class CustomerAsIs
    {
        public PrivateCustomer mainPrivateCustomer { get; set; }
    }

    [Serializable]
    public class CustomerInformationStatus
    {
        public BillingAccountStatus billingAccountStatus { get; set; }

        public CustomerType customerType { get; set; }
    }

    [Serializable]
    public class CustomerType
    {
        public string category { get; set; }

        public string serviceProvider { get; set; }
    }
}
