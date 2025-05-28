using ConsoleApp1;

namespace PlanetCheckerTests;

using Xunit;

public class Easy
{   
    [Theory]
    [InlineData(" Earth ")]
    public void GivenKnownPlanet_WhenIsKnownPlanetCalled_ShouldReturnTrue(
        string planet)
    {
        var checker = new PlanetChecker();
        bool isKnownPlanetResult = checker.IsKnownPlanet(planet);
        
        Assert.True(isKnownPlanetResult);
    } 
    
    [Theory]
    [InlineData(" Pluto ")]
    public void GivenUnKnownPlanet_WhenIsKnownPlanetCalled_ShouldReturnFalse(
        string planet)
    {
        var checker = new PlanetChecker();
        bool isKnownPlanetResult = checker.IsKnownPlanet(planet);
        
        Assert.False(isKnownPlanetResult);
    } 
    
    [Theory]
    [InlineData(" Earth ", true)]
    [InlineData(" Pluto ", false)]
    public void GivenDifferentPlanets_WhenIsKnownPlanetCalled_ShouldReturnIfKnown(
        string planet, bool expectedResult)
    {
        var checker = new PlanetChecker();
        bool isKnownPlanetResult = checker.IsKnownPlanet(planet);
        
        Assert.Equal(expectedResult, isKnownPlanetResult);
    }  
}

public class Medium
{
    [Theory]
    [InlineData(2000, "Small")]
    [InlineData(6000, "Medium")]
    [InlineData(11000, "Large")]
    public void GivenPlanetSize_WhenGetPlanetTypeCalled_ShouldReturnType(int size, string expectedType)
    {
        var checker = new PlanetChecker();
        string type = checker.GetPlanetType(size);
        
        Assert.Equal(expectedType, type);
    }
}

public class Hard
{
    public static IEnumerable<object[]> PlanetSizes
    {
        get
        {
            yield return new object[] {new int[] {3000, 7000, 10000, 15000}, 8000, true};
            yield return new object[] {new int[] {3000, 7000, 10000, 15000}, 16000, false};
        }
    }
    
    [Theory]
    [MemberData(nameof(PlanetSizes))]
    public void GivenPlanetSizesAndThreshold_WhenAreTherePlanetsLargerThanCalled_ShouldReturnIfThereAre(
        int[] sizes, int threshold, bool expectedResult)
    {
        var checker = new PlanetChecker();
        bool result = checker.AreTherePlanetsLargerThan(sizes, threshold);
        
        Assert.Equal(expectedResult, result);
    }
}