using Core.Abstracts;
using Data.Context;

namespace Data
{

        public class UnitOfWorkFactory
        {
            public static IUnitOfWork Create()
            {
                var context = new TodoDb();
                return new UnitOfWork(context);
            }
        }
}
