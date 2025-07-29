namespace DefaultNamespace;

public interface IOwnerRepository :  EFBaseRepository<Owner>
{
    IQueryable<Owner> GetMoreOwnersThan(int carAmount);
	Owner GetCarOwner(Car car);
	int GetCarAmountPerOwner(Owner owner);
	Owner GetOwnerByName(string name);
}