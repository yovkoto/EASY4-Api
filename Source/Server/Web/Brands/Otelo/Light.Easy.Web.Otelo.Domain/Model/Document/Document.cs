namespace Light.Easy.Web.Otelo.Domain.Model.Document
{
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Otelo.Domain.Model.Booking;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Common.Constants;

    public class Document : DocumentDownload
    {
        [JsonProperty("document_identifier")]
        public string Id { get; set; }

        [JsonProperty("document_type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public new EDocumentType Type { get; set; }

        [JsonProperty("content_type")]
        public new string ContentType { get; set; }

        public EOrderType orderType { get; set; }

        public string processId { get; set; }

        public Document()
        {
        }

        public Document(OrderDTO order)
        {
            switch (order.ActivationType)
            {
                case EActivationType.belatedPorting:
                    this.orderType = EOrderType.belatedMnp;
                    break;
                case EActivationType.actDefault:
                    this.orderType = EOrderType.preactive;
                    break;
                case EActivationType.portDefault:
                    this.orderType = EOrderType.mnp;
                    break;
                case EActivationType.removeService:
                    this.orderType = EOrderType.serviceCancel;
                    break;
                case EActivationType.bookService:
                    this.orderType = EOrderType.service;
                    break;
                case EActivationType.updateContract:
                    this.orderType = EOrderType.updateContract;
                    break;
                default:
                    throw new EasyException(ErrorCodes.Booking.InvalidOrderType);
            }
        }
    }

    public class DocumentList : BaseModelContext<string>, IContainsError
    {
        public List<Document> documents { get; set; }
    }
}
