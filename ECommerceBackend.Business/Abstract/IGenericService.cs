using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Abstract
{
    public interface IGenericService<T> where T : class
    {
        Task<List<T>> SGetAll();
        Task<T> SGetById(int id);
        Task<T> SUpdate(T entity);
        Task<T> SCreate(T entity);
        Task SDeleteById(int id);
    }
}
