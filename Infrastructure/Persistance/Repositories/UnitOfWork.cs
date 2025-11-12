using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Contracts;
using DomainLayer.Models;
using Persistance.Data;

namespace Persistance.Repositories
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _Repositories = [];
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            //1- Get Type Name
            var TypeName = typeof(TEntity).Name; //=> Ex: Product


            //2- Dic<string,object> string [Key]=> [Name Of Type] __ object [Value]=> Object From Generic Repository
            //if(_Repositories.ContainsKey(TypeName))
            //{
            //    return (IGenericRepository<TEntity, Tkey>)_Repositories[TypeName];
            //}
             if(_Repositories.TryGetValue(TypeName,out object?value))
                
                return (IGenericRepository<TEntity, Tkey>) value;

                 
            else
            {
                //Create Object
                var Repo = new GenericRepository<TEntity, Tkey>(_dbContext);
                // Store Object In Dic
                // _Repositories.Add(TypeName, Repo);
                _Repositories["TypeName"] = Repo;
                // Return Object
                return Repo;
            }




        }

        public async  Task<int> SaveChangesAsync()
        {

             return await _dbContext.SaveChangesAsync();
        
        }
        
    }
}
