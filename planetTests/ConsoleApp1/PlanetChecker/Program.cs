namespace ConsoleApp1;

public class PlanetChecker
{
    /// <summary>
    /// Checks if the planet is in the list of known ones.
    /// </summary>
    /// <param name ="planetName">Name of the planet.</param >
    /// <returns> True if the planet is known, otherwise - false.</returns>
    public bool IsKnownPlanet(string planetName)
    {
        string[] knownPlanets = { " Earth ", " Mars ", " Jupiter ", " Venus " };
        return Array.Exists(knownPlanets, planet => planet == planetName);
    }

    /// <summary>
    /// Determines the type of planet based on its size.
    /// </summary>
    /// <param name ="size">The size of the planet in units of conventional diameter.</param>
    /// <returns>Planet type: "Small", "Medium", or "Large".</returns>
    public string GetPlanetType(int size)
    {
        if (size < 5000)
        {
            return "Small";
        }
        else if (size >= 5000 && size <= 10000)
        {
            return "Medium";
        }
        else
        {
            return "Large";
        }
    }

    /// <summary>
    /// Checks if the array of numbers contains a value greater than the specified parameter.
    /// </summary>
    /// <param name ="numbers">Array of numbers (e.g. diameters of planets).</param>
    /// <param name ="threshold">Threshold value.</param>
    /// <returns> True if there are numbers greater than the threshold, otherwise - false.</returns>
    public bool AreTherePlanetsLargerThan(int[] numbers, int threshold)
    {
        foreach (var number in numbers)
        {
            if (number > threshold)
            {
                return true;
            }
        }

        return false;
    }

    static void Main(string[] args)
    {
        
    }
}
