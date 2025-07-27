namespace LINQ;

class Program
{
    static void Main(string[] args)
    {
        var gamesData = GetSampleData();

        // 1
        Console.WriteLine("==========================\n" +
                        "Task 1. Find all games with a rating of 8 or higher" +
                        "\n==========================");
        List<Game> games = new List<Game>(gamesData.Where(g =>
        {
            Console.WriteLine($"Game with rating 8 or higher: {g.Title}");
            return g.Rating >= 8;
        }));
        Console.WriteLine("==========================\n");

        // 2
        Console.WriteLine("==========================\n" +
                        "Task 2. Get all games ordered by price (lowest first)" +
                        "\n==========================");
        IEnumerable<Game> lowPriceGames =
            from game in gamesData
            orderby game.Price ascending
            select game;

        foreach (var game in lowPriceGames)
        {
            Console.WriteLine($"Game: {game.Title}, Price: {game.Price}");
        }
        Console.WriteLine("==========================\n");

        // 3
        Console.WriteLine("==========================\n" +
                        "Task 3. Get all games ordered by genre, then by price (highest first)" +
                        "\n==========================");
        IEnumerable<Game> highRatingGames =
            from game in gamesData
            orderby game.Genre ascending, game.Price descending
            select game;

        foreach (var game in highRatingGames)
        {
            Console.WriteLine($"Game: {game.Title}, Genre: {game.Genre}, Price: {game.Price}");
        }
        Console.WriteLine("==========================\n");

        // 4
        Console.WriteLine("==========================\n" +
                        "Task 4. Find all multiplayer games under $40 with rating above 7" +
                        "\n==========================");
        var cheapCoolMultiplayerGames = gamesData
            .Where(g => g.IsMultiplayer && g is { Price: < 40, Rating: > 7 });

        foreach (var game in cheapCoolMultiplayerGames)
        {
            Console.WriteLine($"Game: {game.Title}, Price: {game.Price}, Rating: {game.Rating}");
        }
        Console.WriteLine("==========================\n");

        // 5
        Console.WriteLine("==========================\n" +
                        "Task 5. Get the oldest game in the collection" +
                        "\n==========================");
        var oldestGame = gamesData
            .OrderBy(g => g.ReleaseDate)
            .First();

        Console.WriteLine($"Game: {oldestGame.Title}, Release Date: {oldestGame.ReleaseDate}");
        Console.WriteLine("==========================\n");

        // 6
        Console.WriteLine("==========================\n" +
                        "Task 6. Get the most recently released game" +
                        "\n==========================");
        var newestGame = gamesData
            .OrderByDescending(g => g.ReleaseDate)
            .First();

        Console.WriteLine($"Game: {newestGame.Title}, Release Date: {newestGame.ReleaseDate}");
        Console.WriteLine("==========================\n");

        // 7
        Console.WriteLine("==========================\n" +
                        "Task 7. Find the game titled \"Minecraft\"" +
                        "\n==========================");
        var minecraftGame = gamesData.FirstOrDefault(g => g.Title == "Minecraft");
        Console.WriteLine(minecraftGame?.Title ?? "Game doesn't exist");
        Console.WriteLine("==========================\n");

        // 8
        Console.WriteLine("==========================\n" +
                        "Task 8. Count how many games are in the RPG genre" +
                        "\n==========================");
        int amountOfGames = gamesData.Count(g => g.Genre == "RPG");
        Console.WriteLine($"Count of games in the RPG genre: {amountOfGames}");
        Console.WriteLine("==========================\n");

        // 9
        Console.WriteLine("==========================\n" +
                        "Task 9. Find the first game with a perfect rating (10) and year 2018" +
                        "\n==========================");
        var perfectNewGame = gamesData.FirstOrDefault(g => g.ReleaseDate.Year == 2018 && g.Rating == 10);
        Console.WriteLine($"The game with perfect rate (10) and release year 2018: {perfectNewGame?.Title ?? "Game doesn't exist"}");
        Console.WriteLine("==========================\n");

        // 10
        Console.WriteLine("==========================\n" +
                        "Task 10. Find the first game with a FPS Genre and Multiplayer" +
                        "\n==========================");
        var FPSGenre = gamesData.FirstOrDefault(g => g is { Genre: "FPS", IsMultiplayer: true });
        Console.WriteLine($"The game with FPS Genre and Multiplayer: {FPSGenre?.Title ?? "Game doesn't exist"}");
        Console.WriteLine("==========================\n");

        // 11
        Console.WriteLine("==========================\n" +
                        "Task 11. Find the last game with a RPG Genre and is not Multiplayer" +
                        "\n==========================");
        var lastRPGNotMultiplayer = gamesData.LastOrDefault(g => g is { Genre: "RPG", IsMultiplayer: false });
        Console.WriteLine($"The game with RPG Genre and not Multiplayer: {lastRPGNotMultiplayer?.Title ?? "Game doesn't exist"}");
        Console.WriteLine("==========================\n");

        // 12
        Console.WriteLine("==========================\n" +
                        "Task 12. Find the lowest price among all games and print Titles" +
                        "\n==========================");
        var minPrice = gamesData.Min(g => g.Price);
        var lowestPriceGames = gamesData
            .Where(g => g.Price == minPrice)
            .Select(g => new { g.Title, g.Price });

        foreach (var game in lowestPriceGames)
        {
            Console.WriteLine($"Game: {game.Title} with the lowest price: {game.Price}");
        }
        Console.WriteLine("==========================\n");

        // 13
        Console.WriteLine("==========================\n" +
                        "Task 13. Calculate the average rating of all games" +
                        "\n==========================");
        double avgRating = gamesData.Average(g => g.Rating);
        Console.WriteLine($"The average rating of all games: {avgRating}");
        Console.WriteLine("==========================\n");

        // 14
        Console.WriteLine("==========================\n" +
                        "Task 14. Check if there are any games developed by \"Valve\"" +
                        "\n==========================");
        bool isValveGame = gamesData.Any(g => g.Developer == "Valve");
        Console.WriteLine($"Are there any games developed by 'Valve'? {isValveGame}");
        Console.WriteLine("==========================\n");

        // 15
        Console.WriteLine("==========================\n" +
                        "Task 15. Check if all games have at least one review" +
                        "\n==========================");
        bool isAllHaveReview = gamesData.All(g => g.Reviews.Count > 0);
        Console.WriteLine($"Do all games have at least one review? {isAllHaveReview}");
        Console.WriteLine("==========================\n");

        // 16
        Console.WriteLine("==========================\n" +
                        "Task 16. Get a list ONLY of all game titles and their release years beginning with the newest" +
                        "\n==========================");
        var newestGames = gamesData
            .OrderByDescending(g => g.ReleaseDate.Year)
            .Select(g => new { g.Title, g.ReleaseDate.Year });

        foreach (var game in newestGames)
        {
            Console.WriteLine($"Year: {game.Year}, Title: {game.Title}");
        }
        Console.WriteLine("==========================\n");

        // 17
        Console.WriteLine("==========================\n" +
                        "Task 17. Get games with their price-to-rating ratio" +
                        "\n==========================");
        var priceToRatingGames = gamesData
            .Select(g => new { PriceToRating = g.Price / g.Rating, g.Title });

        foreach (var game in priceToRatingGames)
        {
            Console.WriteLine($"Ratio: {game.PriceToRating}, Title: {game.Title}");
        }
        Console.WriteLine("==========================\n");

        // 18
        Console.WriteLine("==========================\n" +
                        "Task 18. Get all review scores across all games of CD Projekt Red" +
                        "\n==========================");
        var cdProjektReviews = gamesData
            .Where(g => g.Developer == "CD Projekt Red")
            .SelectMany(g => g.Reviews, (game, review) => new { game.Developer, review.Score });

        foreach (var entry in cdProjektReviews)
        {
            Console.WriteLine($"Developer: {entry.Developer}, Score: {entry.Score}");
        }
        Console.WriteLine("==========================\n");

        // 19
        Console.WriteLine("==========================\n" +
                        "Task 19. Find the average review score for games released after 2020" +
                        "\n==========================");
        var avgReviewAfter2020 = gamesData
            .Where(g => g.ReleaseDate.Year > 2020)
            .SelectMany(g => g.Reviews)
            .Average(r => r.Score);

        Console.WriteLine($"Average review score for games released after 2020: {avgReviewAfter2020}");
        Console.WriteLine("==========================\n");

        // 20
        Console.WriteLine("20 ==========================");
        var genreCounts = gamesData
            .GroupBy(g => g.Genre)
            .Select(group => new { Genre = group.Key, Count = group.Count() });

        foreach (var genre in genreCounts)
        {
            Console.WriteLine($"Genre: {genre.Genre}, Count: {genre.Count}");
        }

        Console.WriteLine("==========================\n");

        // 21
        Console.WriteLine("==========================\n" +
                        "Task 21. Find games that have all verified purchase reviews" +
                        "\n==========================");
        var verifiedPurchasedGames = gamesData
            .SelectMany(g => g.Reviews, (game, review) => new { game.Title, review })
            .GroupBy(gr => gr.Title)
            .Where(group => group.All(x => x.review.IsVerifiedPurchase));

        foreach (var verified in verifiedPurchasedGames)
        {
            Console.WriteLine($"Game: {verified.Key}");
        }
        Console.WriteLine("==========================\n");

        // 22
        Console.WriteLine("==========================\n" +
                        "Task 22. Find all unique tags across all games" +
                        "\n==========================");
        var distinctOrderedTags = gamesData
            .SelectMany(g => g.Tags)
            .Distinct()
            .OrderBy(tag => tag);

        foreach (var tag in distinctOrderedTags)
        {
            Console.WriteLine($"Tag: {tag}");
        }
        Console.WriteLine("==========================\n");

        // 23
        Console.WriteLine("==========================\n" +
                        "Task 23. Find the top 3 games by sales count with their developer" +
                        "\n==========================");
        var topThreeSales = gamesData
            .Select(g => new { g.Developer, g.SalesCount, g.Title })
            .OrderByDescending(g => g.SalesCount)
            .Take(3);

        foreach (var game in topThreeSales)
        {
            Console.WriteLine($"Game: {game.Title}, Developer: {game.Developer}, Sales count: {game.SalesCount}");
        }
        Console.WriteLine("==========================\n");

        // 24
        Console.WriteLine("==========================\n" +
                        "Task 24. Get all games sorted by title" +
                        "\n==========================");
        IEnumerable<string> sortedGames =
            from game in gamesData
            orderby game.Title ascending
            select game.Title;

        foreach (var game in sortedGames)
        {
            Console.WriteLine($"Game: {game}");
        }
        Console.WriteLine("==========================\n");

        // 25
        Console.WriteLine("==========================\n" +
                        "Task 25. Find free games" +
                        "\n==========================");
        var freeGames = 
            from game in gamesData
            where game.Price == 0
            select new { game.Title, game.Price };

        foreach (var game in freeGames)
        {
            Console.WriteLine($"Game: {game.Title}, Price: {game.Price}");
        }
        Console.WriteLine("==========================\n");
        
        // 26
        Console.WriteLine("==========================\n" +
                        "Task 26. Get titles of multiplayer games" +
                        "\n==========================");
        IEnumerable<string> multiplayerGames = 
            from game in gamesData
            where game.IsMultiplayer
            select game.Title;

        foreach (var game in multiplayerGames)
        {
            Console.WriteLine($"Game: {game}");
        }
        Console.WriteLine("==========================\n");
        
        // 27
        Console.WriteLine("==========================\n" +
                        "Task 27. Find games released in 2023" +
                        "\n==========================");
        IEnumerable<string> newGames = 
            from game in gamesData
            where game.ReleaseDate.Year == 2023
            select game.Title;

        foreach (var game in newGames)
        {
            Console.WriteLine($"Game: {game}");
        }
        Console.WriteLine("==========================\n");
        
        // 28
        Console.WriteLine("==========================\n" +
                          "Task 28. Find games with verified reviews and calculate average scores." +
                          "\n==========================");

        var verifiedStats =
            from game in gamesData
            let verifiedReviews = game.Reviews.Where(r => r.IsVerifiedPurchase)
            where verifiedReviews.Any()
            select new
            {
                game.Title,
                VerifiedCount = verifiedReviews.Count(),
                AverageScore = verifiedReviews.Average(r => r.Score)
            };

        foreach (var stat in verifiedStats)
        {
            Console.WriteLine($"Game: {stat.Title}, Verified Reviews: {stat.VerifiedCount}, Average Score: {stat.AverageScore}");
        }

        Console.WriteLine("==========================\n");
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