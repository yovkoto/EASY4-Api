using System;

namespace Light.Easy.Shared.Models
{
    public class IdName
    {
        public string id { get; set; }

        public string name { get; set; }

        public IdName() { }

        public IdName(string id, string name) {
            this.id = id;
            this.name = name;
        }
    }
}
