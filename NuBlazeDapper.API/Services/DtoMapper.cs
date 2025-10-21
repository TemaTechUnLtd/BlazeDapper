using BlazeDapper.MODELS.DAL;
using NuBlazeDapper.API.DTOs;

namespace NuBlazeDapper.API.Services
{
    public static class DtoMapper
    {
        public static PagedDataRequest ToPagedDataRequest(PagedDataRequestDto dto)
        {
            return new PagedDataRequest
            {
                Paging = new PagingRequest
                {
                    PageNumber = dto.Paging.PageNumber,
                    PageSize = dto.Paging.PageSize,
                    OrderColumn = dto.Paging.OrderColumn,
                    OrderDescending = dto.Paging.OrderDescending
                },
                FilterSet = dto.FilterSet.Select(f => new QueryFilter
                {
                    DisplayName = f.DisplayName,
                    ColumnName = f.ColumnName,
                    ColumnType = ParseTypeCode(f.ColumnType),
                    SearchTerms = f.SearchTerms,
                    FromDate = f.FromDate,
                    ToDate = f.ToDate,
                    FilterType = f.FilterType,
                    HasLinkAction = f.HasLinkAction,
                    BoolValue = f.BoolValue
                }).ToList()
            };
        }

        public static PagedResultSetDto<T> ToPagedResultSetDto<T>(PagedResultSet<List<T>> source) where T : class
        {
            return new PagedResultSetDto<T>
            {
                StartRecord = source.StartRecord,
                EndRecord = source.EndRecord,
                TotalRecords = source.TotalRecords,
                CurrentPageNumber = source.CurrentPageNumber,
                PageSize = source.PageSize,
                TotalPages = source.TotalPages,
                HasNextPage = source.HasNextPage,
                HasPreviousPage = source.HasPreviousPage,
                Data = source.Data as T ?? default!
            };
        }

        private static TypeCode ParseTypeCode(string typeCodeString)
        {
            return Enum.TryParse<TypeCode>(typeCodeString, out var result)
                ? result
                : TypeCode.String;
        }
    }
}
