namespace Light.Easy.Dsl.Domain.Xml
{
    using System;

    [Serializable]
    public class ProductRecipient
    {
        private object item;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("individual", typeof(Individual))]
        // [System.Xml.Serialization.XmlElementAttribute("organization", typeof(Organization))]
        public object Item
        {
            get
            {
                return this.item;
            }

            set
            {
                this.item = value;
            }
        }

        /// <remarks/>
        public ContactMedium contactMedium { get; set; }

        /// <remarks/>
        public Address address { get; set; }
    }

    public enum SalutationIndividualTyp
    {
        /// <remarks/>
        Herr,

        /// <remarks/>
        Frau,
    }

    [Serializable]
    public class Individual
    {
        /// <remarks/>
        public SalutationIndividualTyp salutation { get; set; }

        /// <remarks/>
        public string title { get; set; }

        /// <remarks/>
        public string nobilityPrefix { get; set; }

        /// <remarks/>
        public string forename { get; set; }

        /// <remarks/>
        public string surnamePrefix { get; set; }

        /// <remarks/>
        public string name { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
        public System.DateTime birthDate { get; set; }
    }
}
