namespace Light.Easy.Domain.Common.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IHasJsonStrings
    {
        void Prepare();
    }

    public class JsonObjectAttribute : Attribute
    {
        public string Target { get; set; }

        public Type TargetType { get; set; }
    }
}
