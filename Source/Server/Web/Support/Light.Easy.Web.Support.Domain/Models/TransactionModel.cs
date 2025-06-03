namespace Light.Easy.Web.Support.Domain.Models
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Web.Support.Domain.Extensions;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class TransactionModel
    {
        public Guid Id { get; set; }

        public string? ProcessId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmBrand? Brand { get; set; }

        public string? Imei { get; set; }

        public string? MSISDN { get; set; }

        public string? TransactionTypeName { get; set; }

        [JsonIgnore]
        public DateTime? InternalTransDateTime { get; set; }

        public string TransDateTime => this.InternalTransDateTime.ToDateTimeKotlinString();

        [JsonIgnore]
        public DateTime? InternalLastUpdateDateTime { get; set; }

        public string LastUpdateDateTime => this.InternalLastUpdateDateTime.ToDateTimeKotlinString();

        public string? ContractId { get; set; }

        public int? ConvergedCounter { get; set; }

        public string? Activity { get; set; }

        public string FrameworkAgreement { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmStatus? Status { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmMarket? Market { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmProductMarket? ProductMarket { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmTransactionType? TransactionType { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmSimType? SimType { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmTransactionStack? Stack { get; set; }

        public DealerModel? Dealer { get; set; }

        public CustomerModel? Customer { get; set; }

        public List<ProductModel>? Basket { get; set; }

        public List<TransactionHistoryModel>? TransactionHistory { get; set; }

        public List<TransactionConfig>? TransactionConfig { get; set; }

        public List<FileModel>? Files { get; set; }
    }

    public class DealerModel
    {
        public string? Id { get; set; }

        public string? Username { get; set; }

        public string? Vpkn { get; set; }

        public string? Fnvoid { get; set; }

        public string? UnitySalesId { get; set; }

        public string? Rmsid { get; set; }

        public string? Void { get; set; }
    }

    public class CustomerModel
    {
        public string? Id { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmSalutation? Salutation { get; set; }

        public string? FirstName { get; set; }

        public string? Surname { get; set; }

        public AddressModel? Address { get; set; }

        public AddressModel? DeliveryAddress { get; set; }

        public AddressModel? InstallationAddress { get; set; }

        public AddressModel? PaymentAddress { get; set; }
    }

    public class AddressModel
    {
        public string? Id { get; set; }

        public string? District { get; set; }

        public string? Zip { get; set; }

        public string? City { get; set; }

        public string? Street { get; set; }

        public string? HouseNumber { get; set; }

        public string? HouseNumberExtra { get; set; }
    }

    public class ProductModel
    {
        public string? Id { get; set; }

        public string? ParentId { get; set; }

        public string? CategoryId { get; set; }

        public string? Name { get; set; }

        public string? Value { get; set; }

        public string? ConditionValue { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmProductType? Type { get; set; }
    }

    public class TransactionHistoryModel
    {
        [JsonIgnore]
        public int? InternalId { get; set; }

        public Guid? Id => this.InternalId.ToGuid();

        [JsonIgnore]
        public DateTime? InternalChanged { get; set; }

        public string Changed => this.InternalChanged.ToDateTimeKotlinString();

        public string? Msisdn { get; set; }

        public string? Text { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmStatus? Status { get; set; }
    }

    public class TransactionConfig
    {
        public int? Id { get; set; }

        public string? Msisdn { get; set; }

        public string? Imei { get; set; }

        public string? Sim { get; set; }

        public string? Network { get; set; }

        public string? Provider { get; set; }
    }

    public class FileModel
    {
        public Guid Id { get; set; }

        public string? Path { get; set; }

        public string? Name { get; set; }

        [JsonIgnore]
        public DateTime? InternalDateTime { get; set; }

        public string DateTime => this.InternalDateTime.ToDateTimeKotlinString();

        public string? InitiateId { get; set; }

        public string? ConfirmId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmFileType? Type { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public ETmStatus? Status { get; set; }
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

    public enum ETmProductMarket
    {
        Undefined = 0,
        Postpaid = 1,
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

    public enum ETmProductType
    {
        Product,
        Hardware,
        Service,
        Device
    }

    public enum ETmBrand
    {
        vf,
        otelo,
        DSL,
        Tivano,
        cable,
        UnityMedia,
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
