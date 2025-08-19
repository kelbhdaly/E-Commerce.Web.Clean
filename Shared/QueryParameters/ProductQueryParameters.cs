using Shared.Enums;
namespace Shared.QueryParameters
{
    public class ProductQueryParameters
    {
        private const int DefaultPageSize = 5;
        private const int MaxSize = 5;
        public int? typeId { get; set; }
        public int? brandId { get; set; }
        public ProductSortingOptions Sort { get; set; }
        public string? Search { get; set; }
        public int pageNumber { get; set; } = 1;
        private int pageSize = DefaultPageSize;
        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = value > MaxSize ? MaxSize : value; }
        }

    }
}
