namespace lab3.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? GetByID(int id);
        void Add(T entity);
        void Edit(T entity);
        void Update(T entity);
        void Remove(T entity);
    }
}
