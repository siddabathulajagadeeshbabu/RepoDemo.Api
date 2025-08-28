//the objective of creating a repository is to provide a centralized location for
//data access logic,promoting separation of concerns and making the application easier to maintain and test 


using System.Linq.Expressions; // for specifying qquery filters 

namespace RepoDemo.Api.Repository.Interfaces
{

    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        //thie method will help us in getting all the entities of type T from the database
        Task<T> GetByIdAsync(int id);
        //this method will help us in getting a single entity of type T from the database based on its id
        Task AddAsync(T entity);//task type helps us in performing async operations 
        //this method will help us in adding a new entity of type T to the database
        Task UpdateAsync(T entity);
        //this method will help us in updating an existing entity of type T in the database
        Task DeleteAsync(int id);
        //this method will help us in deleting an existing entity of type T from the database based on its id
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        //this method will help us in finding entities of type T from the database based on a specified condition


    }

}

//All the methods that are defined in this interface will help us in performing CRUD operations on the entities.//
//Here entities refer to the objects that are being managed by the application, such as products, orders, customers, etc.
//so 