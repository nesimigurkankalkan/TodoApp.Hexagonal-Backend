using Core.Abstracts.IRepositories;
using Core.Concretes.Entities;
using Utilities.Generics;

namespace Data.Context.Repositories
{
    public class CategoryRepository : Repository<Category>,ICategoryRepository
    {
        public CategoryRepository(TodoDb context) : base(context)
        {

        }
    }
}
