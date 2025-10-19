namespace WebApplication1.Repos.interfaces
{
    public interface IGenaricRepo<T> where T : class
    {


        Task<List<T>> GetAll();
        Task<T> GetById(int id);

        Task DeleteById(int id);
        Task Add(T item);
        void Update(T item);

        void savechanges();
    }
}
