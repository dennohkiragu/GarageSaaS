namespace GarageSaaS.Domain.Common
{
    public interface IMultiTenant
    {
        Guid GarageId { get; set; }
    }
}