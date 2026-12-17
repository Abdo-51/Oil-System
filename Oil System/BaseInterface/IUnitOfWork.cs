using Oil_System.Repository;

namespace Oil_System.BaseInterface
{
    public interface IUnitOfWork
    {
        public IOilPacketsRepository oilPacketsRepository { get; }
        public IBrandRepository brandRepository { get; }
        public ICategoryRepository categoryRepository { get; }
        public ICategoryAttributeRepository categoryAttributeRepository { get; }
        Task<bool> CommitChanges();
    }
}
