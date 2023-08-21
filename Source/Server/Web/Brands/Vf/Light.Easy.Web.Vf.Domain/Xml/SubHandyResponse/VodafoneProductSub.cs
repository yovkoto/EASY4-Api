namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Shared.Brand;
    using System;

    [Serializable()]
    public class VodafoneProductSub
    {
        public string id { get; set; }

        public string sub { get; set; }

        public bool IsH { get; set; }

        public string both => string.Format("{0}{1}", this.id, this.sub);

        public bool? shouldCombineKeys { get; set; }

        public static VodafoneProductSub Parse(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length < 3)
                throw new ArgumentNullException();

            var p = new VodafoneProductSub();

            if (input.EndsWith(VodafoneProductHardware.NoHardware))
            {
                p.id = input.Substring(0, input.Length - 2);
                p.sub = input.Substring(input.Length - 2);
            }
            //special case for RED VVL
            else if (input.Length > 3 && input.Substring(input.Length - 3, 1).ToLower() != "h")
            {
                p.id = input.Substring(0, input.Length - 2);
                p.sub = input.Substring(input.Length - 2);
            }
            else
            {
                p.id = input.Substring(0, input.Length - 3);
                p.sub = input.Substring(input.Length - 3);
                p.IsH = true;
            }

            return p;
        }
    }
}
