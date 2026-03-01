using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Ticketing.Application.Abstractions;
using Ticketing.Events;

namespace Ticketing.Infrastructure.Services;

public class SchemaDiscoveryService : ISchemaDiscoveryService
{
    private readonly Dictionary<Type, string> _typeMapping = new()
    {
        { typeof(string), "string" },
        { typeof(int), "integer" },
        { typeof(long), "integer" },
        { typeof(bool), "boolean" },
        { typeof(DateTime), "datetime" },
        { typeof(Guid), "uuid" },
        { typeof(decimal), "float" },
        { typeof(byte[]), "binary" }
    };

    public (List<TableSchema> Tables, string Hash) DiscoverSchema(List<Type> entities)
    {
        var schemas = new List<TableSchema>();

        foreach (var model in entities)
        {
            var schema = new TableSchema
            {
                // Sync with Product API: use plural name
                table_name = model.Name.ToLower() + "s",
                data_types = new List<DataTypeInfo>() // Must match Product API key name
            };

            var properties = model.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var prop in properties)
            {
                var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                schema.data_types.Add(new DataTypeInfo
                {
                    field_name = prop.Name.ToLower(),
                    field_type = propType.IsEnum ? "enum" : _typeMapping.GetValueOrDefault(propType, "string")
                });
            }
            schemas.Add(schema);
        }

        // Use JSON serialization for hash (matches Product API logic)
        var hash = GenerateHash(schemas);
        return (schemas, hash);
    }

    private string GenerateHash(List<TableSchema> schemas)
    {
        var json = JsonSerializer.Serialize(schemas);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }
}