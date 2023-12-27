namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

    public abstract class DslEposModel : EposModel
    {
        public abstract IBaseInner GetInner();
    }

    [Serializable]
    public class BaseInner : IBaseInner
    {
        [XmlElement("orderId")]
        public string OrderId { get; set; }


        [XmlElement("voId")]
        public string Void { get; set; }
    }

    public interface IBaseInner : IHasVoid
    {
        string OrderId { get; set; }
    }
}
