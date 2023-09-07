namespace Light.Easy.Dsl.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot("responses")]
    public class ResponseDslPrintC
    {
        [XmlElement("print")]
        public ActivationDslPrintC pprint { get; set; }
    }

    [Serializable]
    [XmlRoot("print")]
    public class ActivationDslPrintC : ActivationDoAnswerInner { }

    [Serializable]
    [XmlRoot("responses")]
    public class ActivationDoAnswer // : ResponseItem, IAutoParsed
    {
        [XmlElement("print")]
        public List<ActivationDoAnswerInner> Data { get; set; }

        /*
         public List<object> GetListData(string input)
        {
            var a = input.Deserialize<ActivationDoAnswer>();
            this.Data = a.Data;
            return this.Data.Select(x => (object)x).ToList();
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
            ActivationDoAnswerInner data = what as ActivationDoAnswerInner;

            item.InResponseTo = data.orderId.Text + ".xml";

            if (data.responseStatus != null && data.responseStatus.confirmation == null)
            {
                item.Type = EArchiveItemType.validationError;

                item.Message = JsonConvert.SerializeObject(new AnswerInfo()
                {
                    ResponseId = data.orderId.Text,
                    Id = data.orderId.Text,
                    ErrorCode = Errors.Api.EndpointError,
                    Info = "Aktivierung Fehlgeschalgen ", // Todo determine the error
                    Binary = item.BinaryName
                });
            }
            else
            {
                item.Message = JsonConvert.SerializeObject(data.GetInfo());
            }
        }

        void ParseError(ArchiveItem item, object what)
        {
            throw new NotImplementedException();
        }
        */
    }

    [Serializable]
    public class ActivationDoAnswerInner
    {
        public orderId orderId { get; set; }

        public responseStatus responseStatus { get; set; }

        public string voId { get; set; }

        // public AnswerInfo GetInfo()
        // {
        //     return new AnswerInfo()
        //     {
        //         ResponseId = this.orderId.responseId,
        //         Id = this.orderId.Text,
        //         Binary = this.orderId.Text + ".pdf"
        //     };
        // }
    }

    [Serializable]
    public class orderId
    {
        [XmlAttribute]
        public string responseId { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [Serializable]
    public class responseStatus
    {
        public confirmation confirmation { get; set; }
    }

    [Serializable]
    public class confirmation { }

    [Serializable]
    public class Print
    {
        public POSAddress posAddress { get; set; }
    }

    [Serializable]
    public class POSAddress
    {
        [XmlElement(Order = 1)]
        public string name1 { get; set; }

        [XmlElement(Order = 2)]
        public string street { get; set; }

        [XmlElement(Order = 3)]
        public string streetNumber { get; set; }

        [XmlElement(Order = 4)]
        public string postalCode { get; set; }

        [XmlElement(Order = 5)]
        public string city { get; set; }
    }
}
