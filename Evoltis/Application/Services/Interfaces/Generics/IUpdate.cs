using System.Threading;
using System.Threading.Tasks;

namespace Application.Services.Interfaces.Generics
{
    public interface IUpdate<T> where T : class
    {
        Task<T> Update(T entity, CancellationToken cancellationToken);
    }
}
