namespace Light.Easy.Connectivity.Domain.ContractManager
{
    using System;
    using System.Collections.Generic;

    public class PostTransactionHistoryModel
    {
        public string Brand { get; set; }

        public int TransactionTypeId { get; set; }

        public string ContractId { get; set; }

        public string MSISDN { get; set; }

        public Guid OrderID { get; set; }

        public CreateTransactionHistory History { get; set; }
    }

    public class CreateTransactionHistory
    {
        public string Status { get; set; }

        public DateTime Date { get; set; }

        public int HistoryTypeId { get; set; }
    }

    public class CreateTransaction
    {
        /// <summary>
        /// VOID
        /// </summary>
        public string AccountId { get; set; }

        public DateTime TransDateTime { get; set; }

        public DateTime LastUpdateDateTime { get; set; }

        public Guid UserId { get; set; }

        public string Fnvoid { get; set; }

        public string Vpkn { get; set; }

        public string UnitySalesId { get; set; }

        public string Imei { get; set; }

        public string Street { get; set; }

        public string City { get; set; }

        public string Zip { get; set; }

        public string FreeText { get; set; }

        public string Hausnr { get; set; }

        public string Brand { get; set; }

        public string Stack { get; set; }

        public string Market { get; set; }

        public string CustomerName { get; set; }

        public string TransDisplayName { get; set; }

        public string ContractId { get; set; }

        public int Converged { get; set; }

        public string MSISDN { get; set; }

        public string Status { get; set; }

        public Guid ProcessId { get; set; }

        public Guid OrderId { get; set; }

        public int? TransactionTypeId { get; set; }

        public string Username { get; set; }

        public virtual List<CreateTransactionDetailsWithoutTrId> TransactionDetails { get; set; }

        public virtual List<TransactionHistoryPostTransaction> TransactionHistory { get; set; }
    }

    public class CreateTransactionDetailsWithoutTrId
    {
        public string Value { get; set; }

        public string Type { get; set; }

        public string Name { get; set; }

        public Guid? ParentId { get; set; }

        public List<CreateTransactionDetailsSubDetails> SubDetails { get; set; }
    }

    public class TransactionHistoryPostTransaction
    {
        public string Text { get; set; }

        public DateTime Date { get; set; }

        public int? HistoryTypeId { get; set; }
    }

    public class CreateTransactionDetailsSubDetails
    {
        public string Value { get; set; }

        public string Type { get; set; }

        public string Name { get; set; }

        public Guid? ParentId { get; set; }
    }
}
