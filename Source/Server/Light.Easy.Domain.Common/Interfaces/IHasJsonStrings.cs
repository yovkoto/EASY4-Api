namespace Light.Easy.Domain.Common.Interfaces
{
    using System;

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
