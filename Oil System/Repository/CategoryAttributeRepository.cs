using Oil_System.BaseInterface;
using Oil_System.BaseInterface.Implementation;
using Oil_System.Models;
using Oil_System.Repository.Data;

namespace Oil_System.Repository
{
    #region Interfaces
    public interface ICategoryAttributeRepository : IGenericRepository<CategoryAttribute>
    {
    }
    #endregion

    #region Implementations
    public class CategoryAttributeRepository : GenericRepository<CategoryAttribute>, ICategoryAttributeRepository
    {
        public CategoryAttributeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
    #endregion
}
