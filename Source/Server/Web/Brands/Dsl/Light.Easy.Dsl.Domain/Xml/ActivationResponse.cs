namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot("responses")]
    public class ActivationResponse // : ResponseItem, IAutoParsed
    {
        [XmlElement("fixedNetOrder")]
        public List<Activation> Activation { get; set; }

        // public List<object> GetListData(string input)
        // {
        //    var a = input.Deserialize<ActivationResponse>();
        //    this.Activation = a.Activation;
        //    return this.Activation.Select(x => (object)x).ToList();
        // }

        // public void ParseSingle(ArchiveItem item, object what)
        // {
        //    ArchiveItem i = item.Clone<ArchiveItem>();

        // if (i.Type == EArchiveItemType.error)
        //        ParseError(i, what);
        //    else
        //        ParseSuccess(i, what);

        // item.children.Add(i);
        // }

        // void ParseSuccess(ArchiveItem item, object what)
        // {
        //    Activation data = what as Activation;

        // // ArchiveItem i = item.Clone<ArchiveItem>();

        // item.InResponseTo = data.orderId + ".xml";

        // var ah = OrderHistoryBase.Extract(data.responseStatus);

        // if (data.responseStatus != null && data.responseStatus.validationError != null)
        //    {
        //        item.Type = EArchiveItemType.validationError;

        // item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId,
        //            Id = data.orderId,
        //            ErrorCode = Errors.Api.ValidationXml,
        //            StatusCode = data.responseStatus.validationError.atLeastOneOfTheFollowingErrorsMustBeCorrected.validation.number,
        //            Info = data.responseStatus.validationError.atLeastOneOfTheFollowingErrorsMustBeCorrected.validation.text,
        //            Binary = item.BinaryName
        //        });
        //    }
        //    else if (data.responseStatus != null && data.responseStatus.error != null)
        //    {
        //        item.Type = EArchiveItemType.validationError;

        // item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId,
        //            Id = data.orderId,
        //            ErrorCode = Errors.Api.EndpointError,
        //            StatusCode = data.responseStatus.error.errorNumber,
        //            Info = data.responseStatus.error.errorText,
        //            Binary = item.BinaryName
        //        });
        //    }
        //    else if (data.responseStatus == null)
        //    {
        //        ah.IsFinal = false;

        // item.Type = EArchiveItemType.success;

        // item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId,
        //            Id = data.orderId,
        //            ContractId = data.barcode,
        //            Info = "400-0000000042"
        //        });
        //    }
        //    else if (data.responseStatus.milestone != null)
        //    {
        //        ah.ResponseObject = data.responseStatus.milestone.identifier;

        // ah.IsFinal = data.responseStatus.milestone.isFinal;
        //        ah.Answer = data.responseStatus.milestone.shortDescription;
        //        ah.Details = data.responseStatus.milestone.description;

        // var p = data.backendOrder.orderItem.productOfferingOccurrenceToBe;

        // if (p.internetFlat_ProductOfferingOccurrence != null
        //            && p.internetFlat_ProductOfferingOccurrence.internet_Product != null)
        //        {
        //            if (p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.HasValue)
        //                ah.Details += " (geplantes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";

        // if (p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.HasValue)
        //                ah.Details += " (bestätigtes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";
        //        }

        // item.TargetStatus = EActivationRequestStatus.inProcess;

        // if (data.responseStatus.milestone.status == "green_reached")
        //        {
        //            if (data.responseStatus.milestone.isFinal)
        //                item.TargetStatus = EActivationRequestStatus.done;
        //        }
        //        else if (data.responseStatus.milestone.status == "red_failed")
        //        {
        //            item.TargetStatus = EActivationRequestStatus.failedProcess;
        //        }
        //        /*
        //        else 
        //        {
        //            item.TargetStatus = EActivationRequestStatus.inProcess;
        //        }
        //        */

        // item.Type = EArchiveItemType.success;

        // item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId,
        //            Id = data.orderId,
        //            ContractId = data.barcode,
        //            Info = data.responseStatus.milestone.identifier + ": " + data.responseStatus.milestone.description,
        //        });
        //    }
        //    else
        //    {
        //        item.Message = JsonConvert.SerializeObject(data.GetInfo());
        //    }

        // item.AdditionalInfo = ah;
        // }

        // void ParseError(ArchiveItem item, object what)
        // {
        //    var xml = item.Data.Deserialize<ActivationResponseError>();

        // if (xml != null && xml.error != null)
        //    {
        //        if (xml.error.Activation != null)
        //            item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //            {
        //                ResponseId = xml.error.Activation.orderId,
        //                Id = xml.error.Activation.orderId,
        //                Info = xml.error.errorText
        //            });
        //        else if (xml.error.Requests != null)
        //            item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //            {
        //                ResponseId = xml.error.Requests.orderId,
        //                Id = xml.error.Requests.orderId,
        //                Info = xml.error.errorText
        //            });
        //        else
        //            throw new Exception("unknown document");
        //    }
        //    // 2022-08-25 sm fallback 
        //    else
        //    {
        //        this.ParseSuccess(item, this.GetListData(item.Data).First());
        //    }
        // }
    }

    [Serializable]
    [XmlRoot("responses")]
    public class ExistingActivationResponse // : ResponseItem, IAutoParsed
    {
        [XmlElement("fixedNetOrderChange")]
        public List<ExistingActivation> ExistingActivation { get; set; }

        //public List<object> GetListData(string input)
        //{
        //    var a = input.Deserialize<ExistingActivationResponse>();
        //    this.ExistingActivation = a.ExistingActivation;
        //    return this.ExistingActivation.Select(x => (object)x).ToList();
        //}

        //public void ParseSingle(ArchiveItem item, object what)
        //{
        //    ArchiveItem i = item.Clone<ArchiveItem>();

        //    if (i.Type == EArchiveItemType.error)
        //        ParseError(i, what);
        //    else
        //        ParseSuccess(i, what);

        //    item.children.Add(i);
        //}

        //void ParseSuccess(ArchiveItem item, object what)
        //{
        //    ExistingActivation data = what as ExistingActivation;

        //    // ArchiveItem i = item.Clone<ArchiveItem>();

        //    item.InResponseTo = data.orderId + ".xml";

        //    var ah = OrderHistoryBase.Extract(data.responseStatus);

        //    if (data.responseStatus != null && data.responseStatus.validationError != null)
        //    {
        //        item.Type = EArchiveItemType.validationError;

        //        item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId,
        //            Id = data.orderId,
        //            ErrorCode = Errors.Api.ValidationXml,
        //            StatusCode = data.responseStatus.validationError.atLeastOneOfTheFollowingErrorsMustBeCorrected.validation.number,
        //            Info = "Aktivierung Fehlgeschalgen " + data.responseStatus.validationError.atLeastOneOfTheFollowingErrorsMustBeCorrected.validation.text,
        //            Binary = item.BinaryName
        //        });
        //    }
        //    else if (data.responseStatus != null && data.responseStatus.error != null)
        //    {
        //        item.Type = EArchiveItemType.validationError;

        //        item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId,
        //            Id = data.orderId,
        //            ErrorCode = Errors.Api.EndpointError,
        //            StatusCode = data.responseStatus.error.errorNumber,
        //            Info = "Aktivierung Fehlgeschalgen " + data.responseStatus.error.errorText,
        //            Binary = item.BinaryName
        //        });
        //    }
        //    else if (data.responseStatus.milestone != null)
        //    {
        //        ah.ResponseObject = data.responseStatus.milestone.identifier;

        //        ah.IsFinal = data.responseStatus.milestone.isFinal;
        //        ah.Answer = data.responseStatus.milestone.shortDescription;
        //        ah.Details = data.responseStatus.milestone.description;

        //        var p = data.backendOrder.orderItem.productOfferingOccurrenceToBe;

        //        if (p.internetFlat_ProductOfferingOccurrence != null
        //            && p.internetFlat_ProductOfferingOccurrence.internet_Product != null)
        //        {
        //            if (p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.HasValue)
        //                ah.Details += " (geplantes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.plannedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";

        //            if (p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.HasValue)
        //                ah.Details += " (bestätigtes Installationsdatum " + p.internetFlat_ProductOfferingOccurrence.internet_Product.confirmedInstallationDate.Value.ToString(Defaults.DefaultDateFormatUI) + ")";
        //        }

        //        item.TargetStatus = EActivationRequestStatus.inProcess;

        //        if (data.responseStatus.milestone.status == "green_reached")
        //        {
        //            if (data.responseStatus.milestone.isFinal)
        //                item.TargetStatus = EActivationRequestStatus.done;
        //        }
        //        else if (data.responseStatus.milestone.status == "red_failed")
        //        {
        //            item.TargetStatus = EActivationRequestStatus.failedProcess;
        //        }
        //        /*
        //        else 
        //        {
        //            item.TargetStatus = EActivationRequestStatus.inProcess;
        //        }
        //        */

        //        item.Type = EArchiveItemType.success;

        //        item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //        {
        //            ResponseId = data.orderId,
        //            Id = data.orderId,
        //            ContractId = data.barcode,
        //            Info = data.responseStatus.milestone.identifier + ": " + data.responseStatus.milestone.description,
        //        });
        //    }
        //    else
        //    {
        //        item.Message = JsonConvert.SerializeObject(data.GetInfo());
        //    }

        //    item.AdditionalInfo = ah;
        //}

        //void ParseError(ArchiveItem item, object what)
        //{
        //    var xml = item.Data.Deserialize<ResponseDslCombinedExisting>();

        //    if (xml != null)
        //    {
        //        if (xml.ExistingActivation.responseStatus != null
        //            && xml.ExistingActivation.responseStatus.validationError != null
        //            && xml.ExistingActivation.responseStatus.validationError.atLeastOneOfTheFollowingErrorsMustBeCorrected != null)
        //        {
        //            item.Message = JsonConvert.SerializeObject(new AnswerInfo()
        //            {
        //                ResponseId = xml.ExistingActivation.orderId,
        //                Id = xml.ExistingActivation.orderId,
        //                Info = xml.ExistingActivation.responseStatus.validationError.atLeastOneOfTheFollowingErrorsMustBeCorrected.validation.text
        //            });
        //            item.InResponseTo = xml.ExistingActivation.orderId + ".xml";
        //        }

        //        else
        //            throw new Exception("unknown document");
        //    }
        //}
    }
}
