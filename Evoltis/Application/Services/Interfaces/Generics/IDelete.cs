using System.Threading;
using System.Threading.Tasks;

namespace Application.Services.Interfaces.Generics
{
    public interface IDelete<T> where T : class
    {
        Task<T> Delete(int entityId, CancellationToken cancellationToken);
    }
}
