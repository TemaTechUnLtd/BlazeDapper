namespace NuBlazeDapper.API.DTOs
{
    public class PagedResultSetDto<T> where T : class
    {
        public int StartRecord { get; set; }
        public int EndRecord { get; set; }
        public int TotalRecords { get; set; }
        public int CurrentPageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
        public T Data { get; set; } = default!;
    }
}
