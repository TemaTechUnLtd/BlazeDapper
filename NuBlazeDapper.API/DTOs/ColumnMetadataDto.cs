namespace NuBlazeDapper.API.DTOs
{
    public class ColumnMetadataDto
    {
        public string ColumnName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string ColumnType { get; set; } = string.Empty;
        public bool HasLinkAction { get; set; }
        public string? DefaultOrderColumn { get; set; }
        public bool DefaultOrderDescending { get; set; }
    }
}
