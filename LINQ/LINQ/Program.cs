namespace LINQ;

class Program
{
    static void Main(string[] args)
    {
        var gamesData = GetSampleData();
        
        // 1
        Console.WriteLine("1 ==========================");
        List<Game> games = new List<Game>( gamesData.Where(g =>
        {
            Console.WriteLine($"Game with rating 8 or higher: {g.Title}");
            return g.Rating >= 8;
        }));
        Console.WriteLine("==========================\n");
        
        // 2
        Console.WriteLine("2 ==========================");
        IEnumerable<Game> lowPriceGames =
            from game in gamesData
            orderby game.Price ascending
            select game;
        //var lowPriceGames2 = gamesData.OrderBy(g => g.Price);
 
        foreach (var game in lowPriceGames)
        {
           Console.WriteLine($"Game: {game.Title}, Price: {game.Price}"); 
        }
        Console.WriteLine("==========================\n");
        
        // 3
        Console.WriteLine("3 ==========================");
        IEnumerable<Game> highRatingGames =
            from game in gamesData
            orderby game.Genre ascending,  game.Price descending
            select game;
        //var highestRating2 = gamesData.OrderBy(g => g.Genre).ThenByDescending(g => g.Rating);
        
        foreach (var game in highRatingGames)
        {
            Console.WriteLine($"Game: {game.Title}, Genre: {game.Genre}, Price: {game.Price}"); 
        }
        Console.WriteLine("==========================\n");  
        
        // 4
        Console.WriteLine("4 ==========================");
        var cheapCoolMultiplayerGames = gamesData
            .Where(g => g.IsMultiplayer && g is { Price: < 40, Rating: > 7 });
        
        foreach (var game in cheapCoolMultiplayerGames)
        {
            Console.WriteLine($"Game: {game.Title}, Price: {game.Price}, Rating: {game.Rating}");
        }
        Console.WriteLine("==========================\n");  
        
        // 5
        Console.WriteLine("5 ==========================");
        var oldestGame = gamesData
            .OrderBy(g => g.ReleaseDate)
            .First();
        
        Console.WriteLine($"Game: {oldestGame.Title}, Release Date: {oldestGame.ReleaseDate}");
        Console.WriteLine("==========================\n");  
        
        // 6
        Console.WriteLine("6 ==========================");
        var newestGame = gamesData
            .OrderByDescending(g => g.ReleaseDate)
            .First();
        
        Console.WriteLine($"Game: {newestGame.Title}, Release Date: {newestGame.ReleaseDate}"); 
        Console.WriteLine("==========================\n");
        
        // 7
        Console.WriteLine("7 ==========================");
        var minecraftGame = gamesData.FirstOrDefault(g => g.Title == "Minecraft");
        Console.WriteLine(minecraftGame?.Title);
        Console.WriteLine("==========================\n");
        
        // 8
        Console.WriteLine("8 ==========================");
        int amountOfGames = gamesData.Count(g => g.Genre == "RPG");
        Console.WriteLine($"Count of games are in the RPG genre: {amountOfGames}");
        Console.WriteLine("==========================\n");
        
        // 9
        
    }

    private static List<Game> GetSampleData()
    {
        return new List<Game>
        {
            new Game
            {
                Id = 1,
                Title = "The Witcher 3",
                Genre = "RPG",
                Price = 39.99m,
                ReleaseDate = new DateTime(2015, 5, 19),
                Rating = 9,
                Developer = "CD Projekt Red",
                IsMultiplayer = false,
                SalesCount = 50000000,
                Tags = new List<string> { "Fantasy", "Open World", "Action RPG" },
                Reviews = new List<Review>
                {
                    new Review { Id = 1, Score = 10, PostDate = new DateTime(2015, 5, 20), UserName = "GameLover", Text = "Masterpiece!", IsVerifiedPurchase = true },
                    new Review { Id = 2, Score = 9, PostDate = new DateTime(2015, 5, 21), UserName = "RPGFan", Text = "Amazing game", IsVerifiedPurchase = true }
                }
            },
            new Game
            {
                Id = 2,
                Title = "Cyberpunk 2077",
                Genre = "RPG",
                Price = 59.99m,
                ReleaseDate = new DateTime(2020, 12, 10),
                Rating = 7,
                Developer = "CD Projekt Red",
                IsMultiplayer = false,
                SalesCount = 20000000,
                Tags = new List<string> { "Sci-Fi", "Open World", "FPS" },
                Reviews = new List<Review>
                {
                    new Review { Id = 3, Score = 6, PostDate = new DateTime(2020, 12, 11), UserName = "CyberFan", Text = "Buggy launch", IsVerifiedPurchase = true },
                    new Review { Id = 4, Score = 8, PostDate = new DateTime(2021, 1, 15), UserName = "NightCity", Text = "Much better after patches", IsVerifiedPurchase = true }
                }
            },
            new Game
            {
                Id = 3,
                Title = "Counter-Strike 2",
                Genre = "FPS",
                Price = 0m,
                ReleaseDate = new DateTime(2023, 9, 27),
                Rating = 8,
                Developer = "Valve",
                IsMultiplayer = true,
                SalesCount = 75000000,
                Tags = new List<string> { "Shooter", "Competitive", "Multiplayer" },
                Reviews = new List<Review>
                {
                    new Review { Id = 5, Score = 9, PostDate = new DateTime(2023, 9, 28), UserName = "ProGamer", Text = "Great upgrade", IsVerifiedPurchase = true },
                    new Review { Id = 6, Score = 7, PostDate = new DateTime(2023, 9, 29), UserName = "CSVeteran", Text = "Needs optimization", IsVerifiedPurchase = true }
                }
            },
            new Game
            {
                Id = 4,
                Title = "Minecraft",
                Genre = "Sandbox",
                Price = 29.99m,
                ReleaseDate = new DateTime(2011, 11, 18),
                Rating = 10,
                Developer = "Mojang",
                IsMultiplayer = true,
                SalesCount = 300000000,
                Tags = new List<string> { "Crafting", "Survival", "Building" },
                Reviews = new List<Review>
                {
                    new Review { Id = 7, Score = 10, PostDate = new DateTime(2011, 11, 19), UserName = "BlockMaster", Text = "Revolutionary!", IsVerifiedPurchase = true },
                    new Review { Id = 8, Score = 10, PostDate = new DateTime(2011, 11, 20), UserName = "CreativeMind", Text = "Endless possibilities", IsVerifiedPurchase = true }
                }
            },
            new Game
            {
                Id = 5,
                Title = "Red Dead Redemption 2",
                Genre = "Action-Adventure",
                Price = 59.99m,
                ReleaseDate = new DateTime(2018, 10, 26),
                Rating = 10,
                Developer = "Rockstar Games",
                IsMultiplayer = true,
                SalesCount = 55000000,
                Tags = new List<string> { "Western", "Open World", "Story Rich" },
                Reviews = new List<Review>
                {
                    new Review { Id = 9, Score = 10, PostDate = new DateTime(2018, 10, 27), UserName = "Cowboy", Text = "Best game ever!", IsVerifiedPurchase = true },
                    new Review { Id = 10, Score = 9, PostDate = new DateTime(2018, 10, 28), UserName = "OutlawLife", Text = "Incredible detail", IsVerifiedPurchase = false }
                }
            }
        };
    }
}