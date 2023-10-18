namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Extensions;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    public abstract class EposModel : IEposModel
    {
        public abstract Stream GetXml();

        protected Stream ToStream(object model)
        { 
            
        }
    }
}
