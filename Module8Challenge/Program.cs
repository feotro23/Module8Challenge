using System;
using System.Collections.Generic; // Required for List<>
using System.Linq;  // Requried for the LINQ query syntax

namespace VideoGames
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Adding Collection of Games
            List<VideoGame> games = new List<VideoGame>();
            games.Add(new VideoGame { Name = "Sly Cooper", Genre = "Stealth-Action Platformer", Rating = 4});
            games.Add(new VideoGame { Name = "Ratchet: Deadlocked", Genre = "Action-Platformer", Rating = 5});
            games.Add(new VideoGame { Name = "Elden Ring", Genre = "RPG", Rating = 5});
            games.Add(new VideoGame { Name = "Control", Genre = "Action-Adventure", Rating = 5});
            games.Add(new VideoGame { Name = "Legends of IdleOn", Genre = "RPG", Rating = 4});
            games.Add(new VideoGame { Name = "Hogwarts Legacy", Genre = "RPG", Rating = 5});
            games.Add(new VideoGame { Name = "Final Fantasy VII Rebirth", Genre = "JRPG", Rating = 5});
            games.Add(new VideoGame { Name = "Dirge of Cerberus: Final Fantasy VII", Genre = "JRPG", Rating = 5});
            games.Add(new VideoGame { Name = "Jak & Daxter: The Precursor Legacy", Genre = "3D Platformer", Rating = 5});
            games.Add(new VideoGame { Name = "Jak II", Genre = "Action-Shooter", Rating = 5});
            games.Add(new VideoGame { Name = "Cyberpunk 2077", Genre = "RPG", Rating = 5});
            games.Add(new VideoGame { Name = "Hades II", Genre = "Action", Rating = 5});
            games.Add(new VideoGame { Name = "Death Stranding", Genre = "Open-World", Rating = 5});
            games.Add(new VideoGame { Name = "Fallout New Vegas", Genre = "RPG", Rating = 5});
            games.Add(new VideoGame { Name = "Fallout 76", Genre = "RPG", Rating = 3.5});
            games.Add(new VideoGame { Name = "Dark Souls", Genre = "RPG", Rating = 5});
            games.Add(new VideoGame { Name = "Fable", Genre = "RPG", Rating = 5});
            games.Add(new VideoGame { Name = "Mass Effect", Genre = "RPG", Rating = 4.5});
            games.Add(new VideoGame { Name = "Castle Crashers", Genre = "RPG", Rating = 5});
            games.Add(new VideoGame { Name = "Psychonauts", Genre = "Action-Platformer", Rating = 5});
            games.Add(new VideoGame { Name = "Whiplash", Genre = "Action-Platformer", Rating = 5});
            games.Add(new VideoGame { Name = "Magic Archery", Genre = "Casual", Rating = 2});

            // Filtering: Rating of 4 or higher
            var topRatedGames = (from game in games
                                 where game.Rating >= 4
                                 select game).ToList();

            // Sorting: Alphabetical by Name
            var sortedGames = (from game in topRatedGames
                               orderby game.Name
                               select game).ToList();
            // Displaying Results
            Console.WriteLine("Top Rated Games (Alphabetical Order):");
            Console.WriteLine("-----------------------------------");
            foreach (var game in sortedGames)
            {
                // Using sting interpolation to print all three properties
                Console.WriteLine($"Game: {game.Name} - Genre: {game.Genre} (Rating: {game.Rating})");
            }
        }
    }
}