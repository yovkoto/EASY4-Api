namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using System;

    [Serializable]
    public class Error
    {
        public string errorNumber { get; set; }

        public string errorText { get; set; }
    }
}
