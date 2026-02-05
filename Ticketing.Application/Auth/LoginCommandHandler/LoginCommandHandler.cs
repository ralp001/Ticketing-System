using MediatR;
using Microsoft.AspNetCore.Identity;
using Ticketing.Application.Abstractions.Repositories;
using Ticketing.Application.Abstractions.Security;
using Ticketing.Application.Auth;

namespace Ticketing.Application.Auth;

public sealed class LoginCommandHandler
    : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtGenerator;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<AuthResultDto> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository
            .GetByEmailAsync(request.Email, cancellationToken);

        if (user is null ||
            !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new InvalidOperationException("Invalid credentials");
        }

        var token = _jwtGenerator.Generate(user);

        return new AuthResultDto
        {
            AccessToken = token,
            Role = user.Role.ToString()
        };
    }
}
