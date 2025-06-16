namespace BasePatterns.proxy;

public class SpaceMission
{
    static void Main(string[] args)
    {
        SecretArchive realArchive = new SecretArchive();
        ArchiveProxy proxy = new ArchiveProxy(realArchive);
        
        proxy.Access(UserRole.ASTORONAUT);
        proxy.Access(UserRole.CAPTAIN);
    } 
}