namespace Light.Easy.Web.Support.Domain.Models
{
    using System.Collections.Generic;

    public class TransactionsFilterResponseModel
    {
        public List<TransactionModel> Content { get; set; }

        public PageableModel Pageable { get; set; }

        public int TotalPages { get; set; }

        public int TotalElements { get; set; }

        public bool Last { get; set; }

        public int NumberOfElements { get; set; }

        public int Size { get; set; }

        public int Number { get; set; }

        public SortModel Sort { get; set; }

        public bool First { get; set; }

        public bool Empty { get; set; }
    }

    public class PageableModel
    {
        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public SortModel Sort { get; set; }

        public int Offset { get; set; }

        public bool Paged { get; set; }

        public bool Unpaged { get; set; }
    }

    public class SortModel
    {
        public bool Unsorted { get; set; }

        public bool Sorted { get; set; }

        public bool Empty { get; set; }
    }
}
