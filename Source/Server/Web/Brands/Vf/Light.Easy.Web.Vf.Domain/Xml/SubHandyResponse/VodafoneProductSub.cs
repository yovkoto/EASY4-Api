namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Shared.Brand;
    using System;

    [Serializable()]
    public class VodafoneProductSub
    {
        public string Id { get; set; }

        public string Sub { get; set; }

        public bool IsHardware { get; set; }

        public string Both => string.Format("{0}{1}", this.Id, this.Sub);

        public bool? ShouldCombineKeys { get; set; }

        public static VodafoneProductSub Parse(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length < 3)
                throw new ArgumentNullException();

            VodafoneProductSub vfProduct = new VodafoneProductSub();

            if (input.EndsWith(VodafoneProductHardware.NoHardware))
            {
                vfProduct.Id = input.Substring(0, input.Length - 2);
                vfProduct.Sub = input.Substring(input.Length - 2);
            }
            //special case for RED VVL
            else if (input.Length > 3 && input.Substring(input.Length - 3, 1).ToLower() != "h")
            {
                vfProduct.Id = input.Substring(0, input.Length - 2);
                vfProduct.Sub = input.Substring(input.Length - 2);
            }
            else
            {
                vfProduct.Id = input.Substring(0, input.Length - 3);
                vfProduct.Sub = input.Substring(input.Length - 3);
                vfProduct.IsHardware = true;
            }

            return vfProduct;
        }
    }
}
