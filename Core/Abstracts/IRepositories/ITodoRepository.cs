using Core.Concretes.Entities;
using Utilities.Generics;

namespace Core.Abstracts.IRepositories
{
    // Assuming IRepositories<T> is an interface, not a namespace.
    // If IRepositories is a namespace, this should be fixed to use the correct interface name.
    public interface ITodoRepository : IRepository<Todo> 
    {
        void ToogleComplete(int todo_id);
    }
}
