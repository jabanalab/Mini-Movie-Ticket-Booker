using System;
using System.Collections.Generic;

namespace MiniMovieTicketBooker
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Rating { get; set; }
        public decimal Price { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Initial data setup
            List<Movie> movies = new List<Movie>
            {
                new Movie { Id = 1, Title = "Toy Story 5", Rating = "G", Price = 10.00m },
                new Movie { Id = 2, Title = "The Matrix: Reboot", Rating = "R", Price = 15.00m },
                new Movie { Id = 3, Title = "Ocean Explorers", Rating = "PG", Price = 12.50m }
            };

            Console.WriteLine("=== Welcome to Mini Movie Ticket Booker ===");
            Console.WriteLine("Available Movies:");
            
            // Fulfills REQ-1 (Partially)
            foreach (var movie in movies)
            {
                Console.WriteLine($"[{movie.Id}] {movie.Title} ({movie.Rating}) - ${movie.Price}");
            }

            // Fulfills REQ-2
            Console.Write("\nEnter the ID of the movie you want to see: ");
            if (int.TryParse(Console.ReadLine(), out int movieId))
            {
                Movie selectedMovie = movies.Find(m => m.Id == movieId);

                if (selectedMovie != null)
                {
                    Console.Write("How many tickets would you like to buy?: ");
                    if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                    {
                        // Calculate total
                        decimal totalCost = selectedMovie.Price * quantity;

                        Console.WriteLine($"\nSuccess! You bought {quantity} tickets for {selectedMovie.Title}.");
                        Console.WriteLine($"Total Cost: ${totalCost}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid quantity entered.");
                    }
                }
                else
                {
                    Console.WriteLine("Movie not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}