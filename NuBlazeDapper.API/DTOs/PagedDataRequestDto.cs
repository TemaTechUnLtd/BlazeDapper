using BlazeDapper.MODELS.DAL;

namespace NuBlazeDapper.API.DTOs
{
    public class PagedDataRequestDto
    {
        public PagingRequestDto Paging { get; set; } = new PagingRequestDto();
        public List<QueryFilterDto> FilterSet { get; set; } = new List<QueryFilterDto>();
    }

    public class PagingRequestDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string OrderColumn { get; set; } = string.Empty;
        public bool OrderDescending { get; set; }
    }

    public class QueryFilterDto
    {
        public string DisplayName { get; set; } = string.Empty;
        public string ColumnName { get; set; } = string.Empty;
        public string ColumnType { get; set; } = string.Empty;
        public List<string> SearchTerms { get; set; } = new List<string>();
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public FilterType FilterType { get; set; }
        public bool HasLinkAction { get; set; }
        public BoolValue BoolValue { get; set; }
    }
}
