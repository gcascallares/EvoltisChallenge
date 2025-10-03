using Application.Services.Interfaces.Generics;
using Domain.Models;

namespace Application.Services.Interfaces
{
    public interface IUserService : IAdd<User>, IGet<User>, IUpdate<User>, IDelete<User>
    {
    }
}
