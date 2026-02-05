using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions.Security;

public interface IJwtTokenGenerator
{
    string Generate(User user);
}
