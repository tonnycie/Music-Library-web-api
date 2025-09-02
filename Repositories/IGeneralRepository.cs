namespace MusicLibrary.Core.Repositories;

public interface IGeneralRepository<M> where M : class
{
    IEnumerable<M> GetAll();
    M GetById(int id);
    M Add(M entity);
    M Update(M entity);
    void Delete(int id);
}