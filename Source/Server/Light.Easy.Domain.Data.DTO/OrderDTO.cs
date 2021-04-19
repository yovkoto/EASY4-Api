namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Common.Constants;

    public class OrderDTO : BaseModelContext<Guid>, IContainsError
    {
        public Guid availabilityId { get; set; }

        public EActivationType activationType { get; set; }

        /// <summary>
        /// The brand of the booked product <see cref="BrandKeys"/>
        /// </summary>
        public string brandId { get; set; }

        /// <summary>
        /// The category of the booked product <see cref="CatKeys"/>
        /// </summary>
        public string catId { get; set; }

        public PriceInfoType totalPrices { get; set; }

        /// <summary>
        /// Represents the basket in the UI
        /// - first element is allways root, and the children property contains the products
        /// - - every product has a hardware 
        /// - - - followed by the services
        /// One exception is Cable, hardware and services are both in level2
        /// </summary>
        public Tree selection { get; set; }

        //[JsonProperty("selection")]
        [JsonConverter(typeof(SelectionsConverter))]
        public TreeK<Selection> selections { get; set; }

        public OrderConfigDTO config { get; set; }

        public ECreditDebitType creditDebitType { get; set; }

        public DateTime activationDate { get; set; }

        public DateTime portationDate { get; set; }

        public EPortationType portationType { get; set; }

        public EActionAddressType deliveryType { get; set; }

        public EActionAddressType instType { get; set; }

        public CustomerDTO customer { get; set; }

        public ContractDTO contract { get; set; }

        /// <summary>
        /// Mnp moved from customer to Order since one customer cann book more the one MNP at the same time
        /// </summary>
        public MnpDTO mnp { get; set; }

        public List<DocumentDTO> documents { get; set; }

        /// <summary>
        /// Object will be used to deliver data models which come from E3
        /// </summary>
        public object supportData { get; set; }

        /// <summary>
        /// dummy object for automapper
        /// </summary>
        public object products { get; set; }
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
                id = (string)value["id"],
                name = (string)value["name"],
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
                        id = (string)child["id"],
                        name = (string)child["name"],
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
                writer.WritePropertyName(nameof(tree.value.id));
                writer.WriteValue(tree.value.id);
                if (tree.value.id != "root")
                {
                    writer.WritePropertyName(nameof(tree.value.name));
                    writer.WriteValue(tree.value.name);

                    writer.WritePropertyName(nameof(tree.value.description));
                    writer.WriteValue(tree.value.description);

                    writer.WritePropertyName(nameof(tree.value.type));
                    writer.WriteValue(tree.value.type);

                    writer.WritePropertyName(nameof(tree.value.prices));
                    writer.WriteStartObject();
                    {
                        writer.WritePropertyName(nameof(tree.value.prices.SlidingPrice));
                        writer.WriteStartObject();
                        {
                            writer.WritePropertyName(nameof(tree.value.prices.OneTimeTotalNoTax));
                            writer.WriteValue(tree.value.prices.OneTimeTotalNoTax);

                            writer.WritePropertyName(nameof(tree.value.prices.OneTimeTotalNoTaxSpecified));
                            writer.WriteValue(tree.value.prices.OneTimeTotalNoTaxSpecified);

                            writer.WritePropertyName(nameof(tree.value.prices.OneTimeTotalIncTax));
                            writer.WriteValue(tree.value.prices.OneTimeTotalIncTax);

                            writer.WritePropertyName(nameof(tree.value.prices.SlidingPrice));
                            writer.WriteStartArray();
                            {
                                foreach (var item in tree.value.prices.SlidingPrice)
                                {
                                    writer.WriteStartObject();
                                    {
                                        writer.WritePropertyName(nameof(item.StartingMonth));
                                        writer.WriteValue(item.StartingMonth);

                                        writer.WritePropertyName(nameof(item.EndMonth));
                                        writer.WriteValue(item.EndMonth);

                                        writer.WritePropertyName(nameof(item.MonthlyPriceNoTax));
                                        writer.WriteValue(item.MonthlyPriceNoTax);

                                        writer.WritePropertyName(nameof(item.MonthlyPriceNoTaxSpecified));
                                        writer.WriteValue(item.MonthlyPriceNoTaxSpecified);

                                        writer.WritePropertyName(nameof(item.MonthlyPriceIncTax));
                                        writer.WriteValue(item.MonthlyPriceIncTax);
                                    }
                                    writer.WriteEndObject();
                                }
                            }
                            writer.WriteEndArray();
                        }
                        writer.WriteEndObject();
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
}
