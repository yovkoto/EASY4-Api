namespace Light.Easy.Essentials.Epos.Domain.Shared
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using static Light.Easy.Domain.Common.Constants;

    public class EposContent
    {
        private object model;

        public EposContent()
        {
        }

        public EposContent(IEposModel model)
        {
            this.Model = model;

            this.Type = model.GetType().GetShortTypeName();
        }

        /// <summary>
        /// If set to true the saga will wait till both are present.
        /// </summary>
        public bool HasPdf { get; set; }

        /// <summary>
        /// Represents the status of an epos response.
        /// </summary>
        public bool HasError { get; set; }

        public bool IsPdf { get; set; }

        /// <summary>
        /// Assembly qualified name of model.
        /// </summary>
        public string Type { get; set; }

        public string Filename { get; set; }

        /// <summary>
        /// For epos responses it will contain a byte array for the pdf or the xml file itself.
        /// </summary>
        public object Model
        {
            get
            {
                return this.model;
            }

            set
            {
                this.model = value;

                // prevent masstransit overwriting the value.
                if (this.Type == null)
                {
                    this.Type = this.model.GetType().GetShortTypeName();
                }
            }
        }

        public object Unwrap()
        {
            if (string.IsNullOrEmpty(this.Type))
            {
                throw new EasyException(ErrorCodes.Container.Epos.EposModelTypeNotConfigured);
            }

            return this.Model.ToInstance(this.Type);
        }

        public Stream GetStream() => this.Unwrap().XmlToStream();

        public string GetString() => this.Unwrap().ToString();
    }
}
