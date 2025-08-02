using BL.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Repository
{
    public interface IRepository< T>
        where T : class
    {
        List<T> GetAll();
        T GetById(int id);

        T Add(T model);

        T Update(T model);
        bool Delete(int id);
    }
}
