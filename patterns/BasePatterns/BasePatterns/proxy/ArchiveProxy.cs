namespace BasePatterns.proxy;

public enum UserRole{ ASTORONAUT, CAPTAIN }

public interface ISecretArchive
{
    void Access(UserRole role);
}

public class SecretArchive : ISecretArchive
{
    public void Access(UserRole userRole)
    {
        Console.WriteLine("Access to the secret archive granted.");
    }
}

public class ArchiveProxy : ISecretArchive
{
    private ISecretArchive _realArchive;

    public ArchiveProxy(ISecretArchive secretArchive)
    {
        _realArchive = secretArchive;
    }
    
    public void Access(UserRole role)
    {
        if (role == UserRole.ASTORONAUT)
        {
            Console.WriteLine("Access denied");
        } 
        else
        {
            _realArchive.Access(role);
            Console.WriteLine("Access allowed");
        }
    }
}