using BlazeDapper.MODELS.Utilities;
using NuBlazeDapper.API.DTOs;

namespace NuBlazeDapper.API.Services
{
    public class EntityMetadataService
    {
        public ColumnMetadataDto[] GetMetadata<T>() where T : class
        {
            var properties = typeof(T).GetProperties()
                .Select(pi => new
                {
                    PropertyInfo = pi,
                    DisplayAttribute = pi.GetCustomAttributes(typeof(Display), true).FirstOrDefault() as Display,
                    LinkActionAttribute = pi.GetCustomAttributes(typeof(LinkAction), true).FirstOrDefault() as LinkAction,
                    OrderColumnAttribute = pi.GetCustomAttributes(typeof(OrderColumn), true).FirstOrDefault() as OrderColumn
                })
                .Where(x => x.DisplayAttribute != null)
                .ToList();

            var metadata = new List<ColumnMetadataDto>();
            string? defaultOrderColumn = null;
            bool defaultOrderDescending = false;

            foreach (var prop in properties)
            {
                var columnMetadata = new ColumnMetadataDto
                {
                    ColumnName = prop.PropertyInfo.Name,
                    DisplayName = prop.DisplayAttribute?.GetName() ?? prop.PropertyInfo.Name,
                    ColumnType = Type.GetTypeCode(GetNullableUnderlyingType(prop.PropertyInfo.PropertyType)).ToString(),
                    HasLinkAction = prop.LinkActionAttribute != null
                };

                // Set default order column info
                if (prop.OrderColumnAttribute != null)
                {
                    defaultOrderColumn = prop.PropertyInfo.Name;
                    defaultOrderDescending = prop.OrderColumnAttribute.GetOrder();
                }

                metadata.Add(columnMetadata);
            }

            // Set default order column on all metadata items
            if (defaultOrderColumn != null)
            {
                foreach (var meta in metadata)
                {
                    meta.DefaultOrderColumn = defaultOrderColumn;
                    meta.DefaultOrderDescending = defaultOrderDescending;
                }
            }

            return metadata.ToArray();
        }

        private Type GetNullableUnderlyingType(Type propertyType)
        {
            var underlyingType = Nullable.GetUnderlyingType(propertyType);
            return underlyingType ?? propertyType;
        }
    }
}
