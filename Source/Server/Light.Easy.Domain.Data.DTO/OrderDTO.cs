namespace Light.Easy.Models.DTO.Booking
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class OrderDocumentsDTO : BaseModelContext<Guid>, IContainsError
    {
        public List<DocumentDTO> Documents { get; set; }

        /// <summary>
        /// Will deliver the newst document by type.
        /// </summary>
        /// <param name="filter">Additional filter for the set of data.</param>
        /// <returns>List<see cref="DocumentDTO"/>.</returns>
        public List<DocumentDTO> GetActual(string filter = null)
        {
            if (this.Documents == null)
            {
                return null;
            }

            //bool isopt = false;
            //if (this.Documents != null)
            //{
            //    var d = this.Documents.Where(x => x.Type == EDocumentType.IdSignedContract).First();

            //    if (d.Name.Split("-").Count() > 6)
            //    {
            //        isopt = true;
            //    }
            //}

            // if the idnowid is given the take only this files in consideration.
            //var t = filter.IsNullOrEmpty() || !isopt ? this.Documents : this.Documents.Where(x => x.Name.ToLower().Contains(filter.ToLower())).ToList();
            var t = this.Documents.Where(x => x.Name.ToLower().Contains(filter.ToLower())).ToList();

            return t.GroupBy(x => x.Type)
                .ToDictionary(x => x.Key, x => x.OrderByDescending(y => y.Created).First())
                .Select(x => x.Value)
                .ToList();
        }
    }

    public class OrderDTO : OrderDocumentsDTO
    {
        public string ProcessId { get; set; }

        public List<ArticleDTO> Articles { get; set; }

        public Guid AvailabilityId { get; set; }

        public string ActivityId { get; set; }

        public int? CommissionPoints { get; set; }

        /// <summary>
        /// Will contain the unique epos - contractid.
        /// </summary>
        public string EposId { get; set; }

        public EActivationType ActivationType { get; set; }

        public EExcludeXmlProps? ExcludeXmlProps { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        /// <summary>
        /// The brand of the booked product <see cref="BrandKeys"/>.
        /// </summary>
        public string BrandId { get; set; }

        //[Required]
        public string Key { get; set; }

        public string RvnId { get; set; }

        ////2025-02-25 sm public string ProcessContext { get; set; }

        /// <summary>
        /// 2023-12-12 sm: Represents the CS id from LIG. It will be filled in booking/order/get.
        /// </summary>
        public string ContractSummaryId { get; set; }

        /// <summary>
        /// The category of the booked product <see cref="CatKeys"/>.
        /// </summary>
        ////2025-02-25 sm public string CatId { get; set; }

        ////2025-02-25 sm public List<PricePerMonth> TotalPrices { get; set; }

        public string PromoCode { get; set; } = null;

        /// <summary>
        /// Represents the basket in the UI
        /// - first element is allways root, and the children property contains the products
        /// - - every product has a hardware
        /// - - - followed by the services
        /// One exception is Cable, hardware and services are both in level2.
        /// </summary>
        public Tree Selection { get; set; }

        // [JsonProperty("selection")]
        [JsonConverter(typeof(SelectionsConverter))]
        public TreeK<Selection> Selections { get; set; }

        public List<string> ServicesRemoveList { get; set; }

        public ECreditDebitType CreditDebitType { get; set; }

        public DateTime ActivationDate { get; set; }

        public EPortingType? PortingType { get; set; }

        /// <summary>
        /// for cable - how much number are being ported.
        /// </summary>
        public EPortingNumberType? PortingNumberType { get; set; }

        public EActionAddressType? DeliveryType { get; set; }

        public EActionAddressType? InstType { get; set; }

        public OrderDelivery DeliverySite { get; set; }

        public OrderInstallation InstallationSite { get; set; }

        public CustomerDTO Customer { get; set; }

        public ContractDTO Contract { get; set; }

        public List<SimCardDTO> Sim { get; set; }

        public List<OrderHistoryDTO> History { get; set; }

        /// <summary>
        /// Mnp moved from customer to Order since one customer cann book more the one MNP at the same time.
        /// </summary>
        public List<OrderConfigDTO> Config { get; set; }

        /// <summary>
        /// Object will be used to deliver data models which come from E3.
        /// </summary>
        public object SupportData { get; set; }

        /// <summary>
        /// dummy object for automapper.
        /// </summary>
        public object Products { get; set; }

        /// <summary>
        /// dynamic prop, for now used in multisimbooking where based on a rule a service should or should not be added from osfpropertymap.
        /// </summary>
        ////2025-02-25 sm public dynamic DynamicObject { get; set; }

        /// <summary>
        /// Just for the purpose of logging - will be set in Ds.Archive.
        /// </summary>
        [NotMapped]
        public string ArchiveSessionId { get; set; }

        public IEnumerable<string> ProductList
        {
            get
            {
                if (this.Selection != null)
                {
                    foreach (var c in this.Selection.Children)
                    {
                        yield return c.Id;
                    }
                }
            }
        }

        public bool? DifferentCustomer { get; set; }

        [NotMapped]
        public PersonAddressTel MnpCustomer { get; set; }

        [NotMapped]
        public PersonAddressTel AccessOwner { get; set; }

        public List<string> Tags
        {
            get
            {
                var res = new List<string>();

                if (this.Sim != null)
                {
                    res.Add(string.Format("SIM{0}", this.Sim.Count));
                }

                return res;
            }
        }

        public bool IsUpdateContract()
        {
            return this.BusinessCase == EBusinessCase.tw
                || this.BusinessCase == EBusinessCase.vvl
                || this.BusinessCase == EBusinessCase.vvltw;
        }

        /// <summary>
        /// Will load the msisadns frm order-config as enumarable.
        /// </summary>
        /// <returns><see cref="IEnumerable"/>.</returns>
        public IEnumerable<string> GetMsisdns()
        {
            if (this.Config != null && this.Config.Count > 0)
            {
                return this.Config.Where(x => !string.IsNullOrEmpty(x.Msisdn)).Select(x => x.Msisdn).ToList();
            }

            return null;
        }
    }

    public class SimCardDTO
    {
        public string Serial { get; set; }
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
            };

            var tree = new TreeK<Selection>(v1);

            ReadChilds(tree, value);

            return tree;

            static void ReadChilds(TreeK<Selection> node, JObject jObject)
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
}
