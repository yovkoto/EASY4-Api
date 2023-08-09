namespace Light.Easy.Web.Vf.Domain.Xml
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

    /// <summary>
    /// Response has to be mapped to the "SubHandyAnswer" from e3.
    /// </summary>
    [Serializable()]
    [XmlRoot(ElementName = "Auftraege")]
    //[ApiXmlNamespace(namespaces = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\";xsi:noNamespaceSchemaLocation=\"DEU_ASYNC_SUBHANDY_KUNDENDATEN_REQ_2022_002.xsd\"")]
    public class SubHandy
    {
        public string GetContractRequestId()
        {
            return this.SubHandyUndOderKundendaten.AuftragsId;
        }

        public SubHandyUndOderKundendaten SubHandyUndOderKundendaten { get; set; }

        public static SubHandy FromModel(EasyPrincipal principal,
            CustomerLogin model)
        {
            return new SubHandy()
            {
                SubHandyUndOderKundendaten = new SubHandyUndOderKundendaten()
                {
                    // Todo: sm -> make global
                    //AuftragsId = order.UniqueContractId,
                    VOId = principal.VoId,
                    VerkaeuferName = principal.GetEmployeeNameForEpos(),
                    Kennwort = model.Password,
                    mobileNumber = MobileNumber.Parse(model.Username, true, true),
                    AbfrageWunsch = new AbfrageWunsch()
                    {
                        Kundendaten = new Kundendaten(),
                        PartnerkarteUndZusatzdaten = new PartnerkarteUndZusatzdaten(),
                        Subhandydaten = new Subhandydaten(),
                        Tarifliste = new Tarifliste()
                    }
                },
            };
        }
    }
}
