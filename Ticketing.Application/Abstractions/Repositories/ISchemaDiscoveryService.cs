using Ticketing.Events;

namespace Ticketing.Application.Abstractions;

public interface ISchemaDiscoveryService
{
    (List<TableSchema> Tables, string Hash) DiscoverSchema(List<Type> entities);
}