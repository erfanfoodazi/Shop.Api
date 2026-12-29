using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;


namespace Application.Features.Auth.Login
{
    public record LoginCommand(
    string Email,
    string Password
    ) : IRequest<LoginResponse>;
}
