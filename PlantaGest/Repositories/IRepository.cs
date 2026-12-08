namespace PlantaGest.Repositories;

public interface IRepository<T> where T : class
{
    T Add(T entity);
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    bool Update(T entity);
    bool Delete(int id);
}
