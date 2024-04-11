namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Xml.Serialization;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Common.Extensions;

    public abstract class DslEposModel : EposModel
    {
        public abstract IBaseInner GetInner();

        /// <summary>
        /// Will take care of global Dsl related epos errors
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public override EposResult Parse(EposCacheItem item)
        {
            EposResult res = new EposResult();

            if (item.Responses.First().Model == null)
            {
                throw new EasyException(ErrorCodes.Container.Epos.EposResponseEmpty);
            }

            var temp = item.Responses.First().Model.GetType() == typeof(string) ? Convert.FromBase64String((string)item.Responses.First().Model) : (byte[])item.Responses.First().Model;

            var data = Defaults.DefaultEncoding.GetString(temp);

            // todo: check xml for format errors
            res.Data = data.SafeUtf8BOM().DeserializeFromXmlString(this.TargetType);

            // todo: check for epos errors

            
            return res;
        }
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
