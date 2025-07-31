namespace Light.Easy.Web.Support.Domain.Models
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class TransactionModel
    {
        [JsonProperty("id")]
        public Guid OrderId { get; set; }

        [JsonProperty("processId")]
        public string? ProcessId { get; set; }

        [JsonProperty("brand")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmBrand? Brand { get; set; }

        [JsonProperty("imei")]
        public string? Imei { get; set; }

        [JsonProperty("msisdn")]
        public string? MSISDN { get; set; }

        [JsonProperty("transactionTypeName")]
        public string? TransactionTypeName { get; set; }

        [JsonIgnore]
        public DateTime? InternalTransDateTime { get; set; }

        [JsonProperty("transDateTime")]
        public string TransDateTime { get; set; } //=> this.InternalTransDateTime.ToDateTimeKotlinString();

        [JsonIgnore]
        public DateTime? InternalLastUpdateDateTime { get; set; }

        [JsonProperty("lastUpdateDateTime")]
        public string LastUpdateDateTime { get; set; } //=> this.InternalLastUpdateDateTime.ToDateTimeKotlinString();

        [JsonProperty("contractId")]
        public string? ContractId { get; set; }

        [JsonProperty("convergedCounter")]
        public int? ConvergedCounter { get; set; }

        [JsonProperty("activity")]
        public string? Activity { get; set; }

        [JsonProperty("status")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmStatus? Status { get; set; }

        [JsonProperty("market")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmMarket? Market { get; set; }

        [JsonProperty("productMarket")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmProductMarket? ProductMarket { get; set; }

        [JsonProperty("transactionType")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmTransactionType? TransactionType { get; set; }

        [JsonProperty("simType")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmSimType? SimType { get; set; }

        [JsonProperty("stack")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmTransactionStack? Stack { get; set; }

        [JsonProperty("dealer")]
        public DealerModel? Dealer { get; set; }

        [JsonProperty("customer")]
        public CustomerModel? Customer { get; set; }

        [JsonProperty("basket")]
        public List<ProductModel>? Basket { get; set; }

        [JsonProperty("transactionHistory")]
        public List<TransactionHistoryModel>? TransactionHistory { get; set; }

        [JsonProperty("transactionConfig")]
        public List<TransactionConfig>? TransactionConfig { get; set; }

        [JsonProperty("files")]
        public List<FileModel>? Files { get; set; }
    }

    public class DealerModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }

        [JsonProperty("vpkn")]
        public string? Vpkn { get; set; }

        [JsonProperty("fnvoid")]
        public string? Fnvoid { get; set; }

        [JsonProperty("unitySalesId")]
        public string? UnitySalesId { get; set; }

        [JsonProperty("rmsid")]
        public string? Rmsid { get; set; }

        [JsonProperty("void")]
        public string? Void { get; set; }
    }

    public class CustomerModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("salutation")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmSalutation? Salutation { get; set; }

        [JsonProperty("firstName")]
        public string? FirstName { get; set; }

        [JsonProperty("surname")]
        public string? Surname { get; set; }

        [JsonProperty("address")]
        public AddressModel? Address { get; set; }

        [JsonProperty("deliveryAddress")]
        public AddressModel? DeliveryAddress { get; set; }

        [JsonProperty("installationAddress")]
        public AddressModel? InstallationAddress { get; set; }

        [JsonProperty("paymentAddress")]
        public AddressModel? PaymentAddress { get; set; }
    }

    public class AddressModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("district")]
        public string? District { get; set; }

        [JsonProperty("zip")]
        public string? Zip { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("street")]
        public string? Street { get; set; }

        [JsonProperty("houseNumber")]
        public string? HouseNumber { get; set; }

        [JsonProperty("houseNumberExtra")]
        public string? HouseNumberExtra { get; set; }
    }

    public class ProductModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("parentId")]
        public string? ParentId { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("value")]
        public string? Value { get; set; }

        [JsonProperty("conditionValue")]
        public string? ConditionValue { get; set; }

        [JsonProperty("type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmProductType? Type { get; set; }
    }

    public class TransactionHistoryModel
    {
        [JsonIgnore]
        public int? InternalId { get; set; }

        [JsonProperty("id")]
        public Guid? Id { get; set; } //=> this.InternalId.ToGuid();

        [JsonIgnore]
        public DateTime? InternalChanged { get; set; }

        [JsonProperty("changed")]
        public string Changed { get; set; }  //=> this.InternalChanged.ToDateTimeKotlinString();

        [JsonProperty("msisdn")]
        public string? Msisdn { get; set; }

        [JsonProperty("text")]
        public string? Text { get; set; }

        [JsonProperty("status")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmStatus? Status { get; set; }
    }

    public class TransactionConfig
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("msisdn")]
        public string? Msisdn { get; set; }

        [JsonProperty("imei")]
        public string? Imei { get; set; }

        [JsonProperty("sim")]
        public string? Sim { get; set; }

        [JsonProperty("network")]
        public string? Network { get; set; }

        [JsonProperty("provider")]
        public string? Provider { get; set; }
    }

    public class FileModel
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("path")]
        public string? Path { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonIgnore]
        public DateTime? InternalDateTime { get; set; }

        [JsonProperty("dateTime")]
        public string DateTime { get; set; }  //=> this.InternalDateTime.ToDateTimeKotlinString();

        [JsonProperty("initiateId")]
        public string? InitiateId { get; set; }

        [JsonProperty("confirmId")]
        public string? ConfirmId { get; set; }

        [JsonProperty("type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmFileType? Type { get; set; }

        [JsonProperty("status")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ETmStatus? Status { get; set; }

        [JsonProperty("fileSize")]
        public string FileSize { get; set; }
    }

    public enum ETmFileType
    {
        undefined = 0,
        bill = 1,
        evn = 2,
        dunning = 3,
        contract = 4,
        contractsummary = 5,
        boniCheck = 6,
        IdSignedContract = 10,
        IdCardFront = 11,
        IdCardBack = 12,
        IdCardResidence = 13,
        IdQrCode = 14,
        sepa = 15,
        bew = 16,
        IdAdditional = 17,
        ContractTv = 18,

        //Image,
        //ImageId,
        //Xml,
        //QrCode
    }

    public enum ETmStatus
    {
        undefined = 0,
        running = 1,
        failed = 2,
        done = 4,
        timeout = 8,
        finalize = 16,
        deleted = 32,

        //InProcess,
        //statusChanged,
        //invalid,
        //created,
        //corrected,
        //withoutstatusdetails,
        //notAvailable,
        //tempResult,
        //failedProcess
    }

    public enum ETmTransactionType
    {
        undefined = 0,
        actDefault = 1,
        portDefault = 2,
        portPredate = 4,
        contractExtension = 8,
        partnerCard = 16,
        cancellation = 32,
        bookService = 64,
        creditDebitChange = 128,
        partnerCardPortation = 256,
        belatedPorting = 512,
        prolongationRed = 1024,
        multiSimBooking = 2048,
        contractExtensionWithVfHardware = 4096,
        creditDebitChangePartnerCard = 8192,
        removeService = 16384,

        //contractChange,
        //contractExtensionWithTariffChange,
        //partnerCardContractExtension,
    }

    public enum ETmTransactionStack
    {
        mobile,
        @fixed,
        tv,
        fiber,
        cable
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ETmProductMarket
    {
        [EnumMember(Value = "undefined")]
        Undefined = 0,

        [EnumMember(Value = "postpaid")]
        Postpaid = 1,

        [EnumMember(Value = "prepaid")]
        Prepaid = 2
    }

    public enum ETmSimType
    {
        Electric,
        Physical
    }

    public enum ETmSalutation
    {
        Undefined = 0,
        Herr = 1,
        Frau = 2,
        Firma = 3
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ETmProductType
    {
        [EnumMember(Value = "product")]
        Product,

        [EnumMember(Value = "hardware")]
        Hardware,

        [EnumMember(Value = "service")]
        Service,

        [EnumMember(Value = "device")]
        Device
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ETmBrand
    {
        [EnumMember(Value = "vf")]
        vf,

        [EnumMember(Value = "otelo")]
        otelo,

        [EnumMember(Value = "dsl")]
        DSL,

        [EnumMember(Value = "tivano")]
        Tivano,

        [EnumMember(Value = "cable")]
        cable,

        [EnumMember(Value = "unityMedia")]
        UnityMedia,

        [EnumMember(Value = "vfb")]
        vfb
    }

    public enum ETmMarket
    {
        undefined = 0,
        personal = 1,
        soho = 2,
        business = 3
    }
}
