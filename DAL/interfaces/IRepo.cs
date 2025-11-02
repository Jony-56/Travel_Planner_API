using System.Collections.Generic;

namespace DAL.Interfaces
{
    public interface IRepo<T, K, R>
    {
        R Create(T obj);
        R Update(T obj);
        R Delete(K id);
        T Get(K id);
        List<T> GetAll();
    }
}
