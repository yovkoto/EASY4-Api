using Light.Easy.Domain.Shared.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Context
{
    public class ContainerContext
    {
        public EasyConfiguration Configuration { get; private set; }

        public static ContainerContext Current { get; set; }

        public ContainerContext(EasyConfiguration config) {
            this.Configuration = config;
        }
    }
}
