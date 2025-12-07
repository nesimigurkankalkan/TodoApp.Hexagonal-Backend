using Core.Abstracts.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class ServiceFactory
    {
        public static ITodoService CreateTodoService()
        {
            return new TodoService();
        }
    }
}
