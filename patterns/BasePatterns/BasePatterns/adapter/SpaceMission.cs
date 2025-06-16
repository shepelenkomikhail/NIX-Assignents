namespace BasePatterns.adapter;

public class SpaceMission
{
    static void Main(string[] args)
    {
        AlphaSystem alphaSystem = new AlphaSystem();
        alphaSystem.SendMessage("Message to AlphaSystem");
        
        BetaSystem betaSystem = new BetaSystem();
        BetaToAlphaAdapter adaptedBeta = new BetaToAlphaAdapter(betaSystem);
        
        adaptedBeta.SendMessage("Message to BetaSystem");
    }
}