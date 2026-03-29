using ECommerceBackend.Business.Abstract;
using ECommerceBackend.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBackend.Business.Concrete
{
    public class GenericService<T>(IGenericRepository<T> _data) : IGenericService<T> where T : class
    {
        public async Task<T> SCreate(T entity)
        {
            return await _data.Create(entity);
        }

        public async Task SDeleteById(int id)
        {
            await _data.DeleteById(id);
        }

        public async Task<List<T>> SGetAll()
        {
            return await _data.GetAll();
        }

        public async Task<T> SGetById(int id)
        {
            return await _data.GetById(id);
        }

        public async Task<T> SUpdate(T entity)
        {
            return await _data.UpdateById(entity);
        }
    }
}
