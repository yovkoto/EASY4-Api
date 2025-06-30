namespace Light.Easy.Domain.Shared.Models.Selections
{
    using Light.Easy.Domain.Shared.Models.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;

    public class Selection : BaseModel<string>
    {
        public string Type { get; set; }

        public string Description { get; set; }

        public string OsfKey { get; set; }

        public SelectionPrice Price { get; set; } = new SelectionPrice();
    }

    public class SelectionsTree
    {
        [JsonConverter(typeof(SelectionsConverter))]

        public TreeK<Selection> Selections { get; set; }
    }

    internal class SelectionsConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(object);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize(reader) as JObject;
            var v1 = new Selection
            {
                Id = (string)value["id"],
                Name = (string)value["name"],
                OsfKey = (string)value["osfKey"],
            };

            var tree = new TreeK<Selection>(v1);

            ReadChilds(tree, value);

            return tree;

            void ReadChilds(TreeK<Selection> node, JObject jObject)
            {
                JToken foreachableObj = jObject["children"];
                if (foreachableObj is null)
                {
                    return;
                }

                foreach (JToken child in foreachableObj)
                {
                    var selection = new Selection
                    {
                        Id = (string)child["id"],
                        Name = (string)child["name"],
                    };

                    ReadChilds(node.AddChild(selection), child as JObject);
                }
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                serializer.Serialize(writer, null);
                return;
            }

            var t = value as TreeK<Selection>;

            WriteChilds(writer, t);

            void WriteChilds(JsonWriter node, TreeK<Selection> tree)
            {
                writer.WriteStartObject();
                writer.WritePropertyName(nameof(tree.value.Id));
                writer.WriteValue(tree.value.Id);
                if (tree.value.Id != "root")
                {
                    writer.WritePropertyName(nameof(tree.value.Name));
                    writer.WriteValue(tree.value.Name);

                    writer.WritePropertyName(nameof(tree.value.Description));
                    writer.WriteValue(tree.value.Description);

                    writer.WritePropertyName(nameof(tree.value.Type));
                    writer.WriteValue(tree.value.Type);

                    writer.WritePropertyName(nameof(tree.value.Price));
                    writer.WriteStartObject();
                    {
                        writer.WritePropertyName(nameof(tree.value.Price.SinglePrice));
                        writer.WriteValue(tree.value.Price.SinglePrice);

                        writer.WritePropertyName(nameof(tree.value.Price.PricePerMonth));
                        if (tree.value.Price.PricePerMonth != null)
                        {
                            writer.WriteStartObject();
                            {
                                writer.WritePropertyName(nameof(tree.value.Price.PricePerMonth.Price));
                                writer.WriteValue(tree.value.Price.PricePerMonth.Price);

                                writer.WritePropertyName(nameof(tree.value.Price.PricePerMonth.Start));
                                writer.WriteValue(tree.value.Price.PricePerMonth.Start);

                                writer.WritePropertyName(nameof(tree.value.Price.PricePerMonth.End));
                                writer.WriteValue(tree.value.Price.PricePerMonth.End);
                            }

                            writer.WriteEndObject();
                        }
                    }

                    writer.WriteEndObject();
                }

                if (tree.children.Count != 0)
                {
                    writer.WritePropertyName(nameof(tree.children));
                    writer.WriteStartArray();
                    foreach (var item in tree.children)
                    {
                        WriteChilds(writer, item);
                    }

                    writer.WriteEndArray();
                }

                writer.WriteEndObject();
            }
        }
    }

    public class SelectionPrice
    {
        public decimal SinglePrice { get; set; }

        public PricePerMonth PricePerMonth { get; set; }

        public List<PricePerMonth> TotalPrices { get; set; }
    }

    public class PricePerMonth
    {
        public decimal Price { get; set; }

        public int Start { get; set; }

        public int End { get; set; }
    }

    [Serializable]
    public class PhoneInfo
    {
        public string SubKey { get; set; }

        public List<string> Services { get; set; }

        public string PhoneName { get; set; }

        public string id { get; set; }

        public PhonePrice PriceUI { get; set; }
    }

    [Serializable]
    public class PhonePrice
    {
        public string MwSt { get; set; } = "1900";

        public string Nettopreis { get; set; }

        public string NetoPrice { get; set; }

        public string VATpercent { get; set; }
    }
}