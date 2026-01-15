using System.Data.SqlClient;
using System.Reflection;

namespace Backend.Security
{
    public static class SqlDataReaderMapper
    {
        public static TModel MapToModel<TModel>(SqlDataReader reader) where TModel : new()
        {
            var model = new TModel();
            var properties = typeof(TModel).GetProperties();

            foreach (var property in properties)
            {
                try
                {
                    if (reader.HasRows && !reader.IsDBNull(reader.GetOrdinal(property.Name)))
                    {
                        var value = reader[property.Name];
                        if (value != null)
                        {
                            property.SetValue(model, Convert.ChangeType(value, property.PropertyType));
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error mapping property {property.Name}: {ex.Message}", ex);
                }
            }

            return model;
        }

        public static List<TModel> MapToList<TModel>(SqlDataReader reader) where TModel : new()
        {
            var list = new List<TModel>();

            while (reader.Read())
            {
                list.Add(MapToModel<TModel>(reader));
            }

            return list;
        }

        public static TModel MapToDto<TModel>(TModel model) where TModel : new()
        {
            var dto = new TModel();
            var properties = typeof(TModel).GetProperties();

            foreach (var property in properties)
            {
                // Check if the property has the Expose attribute
                if (property.GetCustomAttribute<ExposeAttribute>() != null)
                {
                    var value = property.GetValue(model);
                    if (value != null)
                    {
                        var dtoProperty = dto.GetType().GetProperty(property.Name);
                        if (dtoProperty != null && dtoProperty.CanWrite)
                        {
                            dtoProperty.SetValue(dto, Convert.ChangeType(value, dtoProperty.PropertyType));
                        }
                    }
                }
            }

            return dto;
        }
    }
}
