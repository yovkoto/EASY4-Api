namespace Light.Easy.Web.Support.Domain.Filter
{
    using System;
    using System.Collections.Generic;

    public class TransactionsFilterModel
    {
        public string? Needle { get; set; }

        public string DateFrom { get; set; }

        public string DateTo { get; set; }

        public string? Brand { get; set; }

        public string? CustomerType { get; set; }

        public string? TransactionType { get; set; }

        public string? MarketProduct { get; set; }

        public string? Status { get; set; }

        public PaginationModel Pagination { get; set; } = new PaginationModel();

        public List<SortModel> Sort { get; set; } = new List<SortModel>();
    }

    public class PaginationModel
    {
        public int Page { get; set; }

        public int PageSize { get; set; }
    }

    public class SortModel
    {
        public string Field { get; set; }

        public string Direction { get; set; } = "asc";
    }
}
