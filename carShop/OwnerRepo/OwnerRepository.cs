namespace DefaultNamespace;

public class OwnerRepository : IRepository<Owner>, IOwnerRepository
{
    public OwnerRepository(AutoGenDbContext context) : base(context)
    {
    }

    public IQueryable<Owner> GetOwnersHavingMoreThanNCars(int carAmount)
    {
        return context.Set<Owner>
            .Where(o => o.Cars.Count() > carAmount);
    }

    public Owner GetCarOwner(Car car)
    {
        return context.Set<Owner>()
            .FirstOrDefault(o => o.Cars.Any(c => c.Id == car.Id));
    }

    public int GetCarAmountPerOwner(Owner owner, Car car)
    {
        return context.Set<Car>()
            .Count(c => c.OwnerId == owner.Id);
    }

    public Owner GetOwnerByName(string name)
    {
        return context.Set<Owner>()
            .FirstOrDefault(o => o.name == name);
    }
}