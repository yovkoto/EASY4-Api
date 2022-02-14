using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Brand
{
    public class VodafoneProductHardware
    {
        public readonly static string NoHardware = "OS";

        public string Id { get; set; }

        public string Hardware { get; set; }

        public bool IsH { get; set; }

        public string Both
        {
            get
            {
                return string.Format("{0}{1}", this.Id, this.Hardware);
            }
        }

        public static VodafoneProductHardware Parse(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length < 3)
                throw new ArgumentNullException();

            var p = new VodafoneProductHardware();

            if (input.EndsWith(VodafoneProductHardware.NoHardware))
            {
                p.Id = input.Substring(0, input.Length - 2);
                p.Hardware = input.Substring(input.Length - 2);
            }
            //special case for RED VVL
            else if (input.Length > 3 && input.Substring(input.Length - 3, 1).ToLower() != "h")
            {
                p.Id = input.Substring(0, input.Length - 2);
                p.Hardware = input.Substring(input.Length - 2);
            }
            else
            {
                p.Id = input.Substring(0, input.Length - 3);
                p.Hardware = input.Substring(input.Length - 3);
                p.IsH = true;
            }

            return p;
        }
    }
}
