using DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    { 
        private readonly ApplicationDbContext _context;

        private readonly DbSet<T> table= null;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            table = context.Set<T>();
        }

       
        public T Add(T model)
        {
           table.Add(model);
            _context.SaveChanges();
            return model;
        }

        public bool Delete(int id)
        {
            var model = table.Find(id);
            if(model != null)
            {
                table.Remove(model);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public List<T> GetAll()
        {
            return table.ToList();
          
        }

        public T GetById(int id)
        {
            return table.Find(id);
        }

        public T Update(T model)
        {
           table.Update(model);
            _context.SaveChanges();
            return model;
        }
    }
}
