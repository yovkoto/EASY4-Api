namespace Light.Easy.Web.Support.Domain.Models
{
    using System;
    using System.Collections.Generic;

    public class TransactionModel
    {
        public Guid Id { get; set; }

        public string? ProcessId { get; set; }

        //public Guid? OrderId { get; set; }

        public string? Brand { get; set; }

        public string? Imei { get; set; }

        public string? MSISDN { get; set; }

        public string? TransactionTypeName { get; set; }

        public string? TransDateTime { get; set; }

        public string? LastUpdateDateTime { get; set; }

        public string? ContractId { get; set; }

        public int? ConvergedCounter { get; set; }

        public string? Activity { get; set; }

        public string? Status { get; set; }

        public string? Market { get; set; }

        public string? ProductMarket { get; set; }

        public string? TransactionType { get; set; }

        public string? SimType { get; set; }

        public string? Stack { get; set; }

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

        public string? Salutation { get; set; }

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

        public string? Name { get; set; }

        public string? Value { get; set; }

        public string? ConditionValue { get; set; }

        public string? Type { get; set; }
    }

    public class TransactionHistoryModel
    {
        public string? Id { get; set; }

        public string? Changed { get; set; }

        public string? Msisdn { get; set; }

        public string? Text { get; set; }

        public string? Status { get; set; }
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
        public string? Id { get; set; }

        public string? Path { get; set; }

        public string? Name { get; set; }

        public string? DateTime { get; set; }

        public string? InitiateId { get; set; }

        public string? ConfirmId { get; set; }

        public string? Type { get; set; }

        public string? Status { get; set; }
    }
}
