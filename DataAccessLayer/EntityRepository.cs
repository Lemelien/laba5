using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        public EntityRepository()
        {
            Database.InitializeEf();
        }

        public void Add(T item)
        {
            using (DBContext context = new DBContext())
            {
                context.Set<T>().Add(item);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (DBContext context = new DBContext())
            {
                T? item = context.Set<T>().Find(id);
                if (item != null)
                {
                    context.Set<T>().Remove(item);
                    context.SaveChanges();
                }
            }
        }

        public List<T> ReadAll()
        {
            using (DBContext context = new DBContext())
            {
                return new List<T>(context.Set<T>());
            }
        }

        public T? ReadById(int id)
        {
            using (DBContext context = new DBContext())
            {
                return context.Set<T>().Find(id);
            }
        }

        public void Update(T item)
        {
            using (DBContext context = new DBContext())
            {
                context.Entry(item).State = EntityState.Modified;
                context.SaveChanges();
            }
        }
    }
}
