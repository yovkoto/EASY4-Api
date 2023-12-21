namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot("responses")]
    public class ResponseDslC : Activation
    {
        [XmlElement("fixedNetOrder")]
        public ActivationDslC Activation { get; set; }
    }

    [Serializable]
    [XmlRoot("responses")]
    public class ResponseDslCombinedExisting : ExistingActivation
    {
        [XmlElement("fixedNetOrderChange")]
        public ActivationDslCombinedExisting ExistingActivation { get; set; }
    }

    [Serializable]
    [XmlRoot("responses")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FN_ORDER_STATUS_HISTORY_REQ_2011_001.xsd\"")]
    public class ResponseOrderStatusHistoryDslC
    {
        [XmlElement("fixedNetOrderStatusHistory")]
        public OrderStatusHistory OrderStatusHistory { get; set; }
    }

    [Serializable]
    [XmlRoot("fixedNetOrderStatusHistory")]
    public class ResponseOrderStatusHistoryC : OrderStatusHistory
    {
    }

    [Serializable]
    [XmlRoot(ElementName = "responses")]
    public class ResponseOrderStatusHistory // : ResponseItem, IAutoParsed
    {
        [XmlElement("fixedNetOrderStatusHistory")]
        public OrderStatusHistory fixedNetOrderStatusHistory { get; set; }

        /*
         public List<object> GetListData(string input)
        {
            var a = input.Deserialize<ResponseOrderStatusHistory>();
            this.fixedNetOrderStatusHistory = a.fixedNetOrderStatusHistory;
            return new List<object>() { this.fixedNetOrderStatusHistory };
        }

        public new void Parse(ArchiveItem item)
        {
            item.Data = item.Data
                .Replace("<responses>", "")
                .Replace("</responses>", "");

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(item.Data);
            string jsonText = JsonConvert.SerializeXmlNode(doc);
            var result = JsonConvert.DeserializeObject<ResponseOrderStatusHistory>(jsonText);

            // System.IO.File.WriteAllText(string.Format("{0}.{1}.{2}", item.Path, "combined", i++), data);
        }

        public void ParseSingle(ArchiveItem item, object what)
        {
            ArchiveItem i = item.Clone<ArchiveItem>();

            if (i.Type == EArchiveItemType.error)
                ParseError(i, what);
            else
                ParseSuccess(i, what);

            item.children.Add(i);
        }

        void ParseSuccess(ArchiveItem item, object what)
        {
            OrderStatusHistory data = what as OrderStatusHistory;

            item.InResponseTo = data.orderId + ".xml";

            if ((data.responseStatus != null && data.responseStatus.validationError != null) || data.fixedNetOrderStatusHistoryData.orderList[0].customer == null)
            {
                item.Type = EArchiveItemType.validationError;

                item.Message = JsonConvert.SerializeObject(new AnswerInfo()
                {
                    ResponseId = data.orderId,
                    Id = data.orderId,
                    ErrorCode = Errors.Api.ValidationXml,
                    StatusCode = "code",
                    Text = data.responseStatus.backendHint.hintText,
                    Info = data.responseStatus.backendHint.hintText
                });
            }
            else
            {
                item.Message = JsonConvert.SerializeObject(data.GetInfo());
            }
        }

        void ParseError(ArchiveItem item, object what)
        {
            var xml = item.Data.Deserialize<ActivationResponseError>();

            if (xml != null)
            {
                if (xml.error.Activation != null)
                    item.Message = JsonConvert.SerializeObject(new AnswerInfo()
                    {
                        ResponseId = xml.error.Activation.orderId,
                        Id = xml.error.Activation.orderId,
                        Info = xml.error.errorText
                    });
                else if (xml.error.Requests != null)
                    item.Message = JsonConvert.SerializeObject(new AnswerInfo()
                    {
                        ResponseId = xml.error.Requests.orderId,
                        Id = xml.error.Requests.orderId,
                        Info = xml.error.errorText
                    });
                else
                    throw new Exception("unknown document");
            }
        }
         */
    }

    [Serializable]
    public class OrderStatusHistory
    {
        public string orderId { get; set; }

        public ActivationResponseStatus responseStatus { get; set; }

        [XmlElement("fixedNetOrderStatusHistoryData")]
        public OrderSatatusHistoryData fixedNetOrderStatusHistoryData { get; set; }

        // public AnswerInfo GetInfo()
        // {
        //     return new AnswerInfo()
        //     {
        //         CustomerId = this.fixedNetOrderStatusHistoryData.orderList.First().customer.customerID
        //     };
        // }
    }

    [Serializable]
    public class OrderSatatusHistoryData
    {
        [XmlArrayItem("order")]
        public List<OrderHistory> orderList { get; set; }
    }

    [Serializable]
    public class Position
    {
        [XmlArrayItem("milestone")]
        public List<ResponseStatusMilestone> milestoneList { get; set; }

        public string positionId { get; set; }

        public string positionType { get; set; }

        public DateTime plannedInstallationDate { get; set; }

        public DateTime committedInstallationDate { get; set; }

        public string tariffName { get; set; }

        public string bandwidth { get; set; }
    }

    [Serializable]
    public class OrderHistory
    {
        public CustomerHistory customer { get; set; }

        [XmlArrayItem("milestone")]
        public List<ResponseStatusMilestone> milestoneList { get; set; }

        public string barcode { get; set; }

        public string voidBlue { get; set; }

        public string ordertype { get; set; }

        public string paperFlag { get; set; }

        public string productbundle { get; set; }

        public DateTime dateSignature { get; set; }

        [XmlElement(ElementName = "position")]
        public List<Position> positions { get; set; }

        public string hint { get; set; }
    }

    [Serializable]
    public class CustomerHistory
    {
        public string customerID { get; set; }
    }

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FIXEDNET_CHANGE_REQ_2022_002.xsd\"")]
    public class ExistingActivation
    {
        public Print print { get; set; }

        public string orderId { get; set; }

        public string voId { get; set; }

        /// <summary>
        /// used in response only.
        /// </summary>
        public ActivationResponseStatus responseStatus { get; set; }

        /// <summary>
        /// used in response only.
        /// </summary>
        public string barcode { get; set; }

        public ExistingActivationOrder backendOrder { get; set; }

        // public AnswerInfo GetInfo()
        // {
        //     AnswerInfo m = new AnswerInfo();
        //     m.ContractId = this.barcode;
        //     if (this.responseStatus != null && this.responseStatus.milestone != null)
        //     {
        //         m.TimeStamp = this.responseStatus.milestone.timestamp;
        //         m.Info = this.responseStatus.milestone.shortDescription;
        //         m.IsFinal = this.responseStatus.milestone.isFinal;
        //     }
        //     var p = this.backendOrder.orderItem.productOfferingOccurrenceToBe;
        //     if (p.internetFlat_ProductOfferingOccurrence != null
        //         && p.internetFlat_ProductOfferingOccurrence.internet_Product != null)
        //     {
        //         if (p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.HasValue)
        //             m.Info += " (geplantes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";
        //         if (p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.HasValue)
        //             m.Info += " (bestätigtes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";
        //     }
        //     return m;
        // }
    }

    [Serializable]
    [XmlRoot("fixedNetOrder")]
    public class ActivationDslC : Activation
    {
    }

    [Serializable]
    [XmlRoot("fixedNetOrderChange")]
    public class ActivationDslCombinedExisting : ExistingActivation
    {
    }

    [Serializable]
    [XmlRoot(ElementName = "requests")]
    // [ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"ENG_ASYNC_FIXEDNET_REQ_2022_002\"")]
    public class Activation
    {
        public Print print { get; set; }

        public string orderId { get; set; }

        public string voId { get; set; }

        /// <summary>
        /// used in response only.
        /// </summary>
        public ActivationResponseStatus responseStatus { get; set; }

        /// <summary>
        /// used in response only.
        /// </summary>
        public string barcode { get; set; }

        public ActivationOrder backendOrder { get; set; }

        // public AnswerInfo GetInfo()
        // {
        //     AnswerInfo m = new AnswerInfo();
        //     m.ContractId = this.barcode;
        //     if (this.responseStatus != null && this.responseStatus.milestone != null)
        //     {
        //         m.TimeStamp = this.responseStatus.milestone.timestamp;
        //         m.Info = this.responseStatus.milestone.shortDescription;
        //         m.IsFinal = this.responseStatus.milestone.isFinal;
        //     }
        //     var p = this.backendOrder.orderItem.productOfferingOccurrenceToBe;
        //     if (p.internetFlat_ProductOfferingOccurrence != null
        //         && p.internetFlat_ProductOfferingOccurrence.internet_Product != null)
        //     {
        //         if (p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.HasValue)
        //             m.Info += " (geplantes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";
        //         if (p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.HasValue)
        //             m.Info += " (bestätigtes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";
        //     }
        //     return m;
        // }
    }

    [Serializable]
    [XmlRoot("responses")]
    public class ActivationResponseError
    {
        public ActivationResponseErrorInner error { get; set; }
    }

    [Serializable]
    public class ActivationResponseErrorInner
    {
        public string errorText { get; set; }

        [XmlElement("Auftraege")]
        public Activation Activation { get; set; }

        [XmlElement("requests")]
        public Activation Requests { get; set; }
    }

    [Serializable]
    public class ActivationResponseStatus
    {
        public bool paperFlag { get; set; }

        public ResponseStatusMilestone milestone { get; set; }

        public ValidationError validationError { get; set; }

        public BackendHint backendHint { get; set; }

        public Error error { get; set; }
    }

    [Serializable]
    public class Error
    {
        public string errorNumber { get; set; }

        public string errorText { get; set; }
    }

    [Serializable]
    public class ValidationError
    {
        public atLeastOneOfTheFollowingErrorsMustBeCorrected atLeastOneOfTheFollowingErrorsMustBeCorrected { get; set; }
    }

    [Serializable]
    public class atLeastOneOfTheFollowingErrorsMustBeCorrected
    {
        public Validation validation { get; set; }
    }

    [Serializable]
    public class Validation
    {
        public string number { get; set; }

        public string text { get; set; }
    }

    [Serializable]
    public class ResponseStatusMilestone
    {
        public string identifier { get; set; }

        public string description { get; set; }

        public string shortDescription { get; set; }

        public string status { get; set; }

        public DateTime timestamp { get; set; }

        public bool isFinal { get; set; }

        public string milestoneIdentifier { get; set; }

        public string milestoneDescription { get; set; }

        public string milestoneStatus { get; set; }
    }

    [Serializable]
    public class ActivationOrder
    {
        [XmlArray("commissioning")]
        [XmlArrayItem("salesOrganization")]
        public List<SalesOrganization> SalesOrganizations { get; set; }

        [XmlElement(ElementName = "customerInformationData")]
        public CustomerData Customer { get; set; }

        [XmlElement(ElementName = "orderItem")]
        public ActivationItem orderItem { get; set; }
    }

    [Serializable]
    public class ExistingActivationOrder
    {
        [XmlArray("commissioning")]
        [XmlArrayItem("salesOrganization")]
        public List<SalesOrganization> SalesOrganizations { get; set; }

        [XmlElement(ElementName = "customerInformationData")]
        public CustomerExistingData Customer { get; set; }

        public CustomerInformationStatus customerInformationStatus { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "orderItem")]
        public ExistingActivationItem orderItem { get; set; }
    }
}
