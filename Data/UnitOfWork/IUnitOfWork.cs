namespace CommerceAPI.Api.Data.UnitOfWork;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}