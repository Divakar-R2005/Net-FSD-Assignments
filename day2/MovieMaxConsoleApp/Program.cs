
using MongoDB.Driver;

namespace MovieMaxConsoleApp;

class Program
{
    private static readonly string connectionString =
        "mongodb://localhost:27017";

    private static readonly MongoClient client =
        new MongoClient(connectionString);

    private static readonly IMongoDatabase database =
        client.GetDatabase("moviemax_db");

    private static readonly IMongoCollection<MovieShow> collection =
        database.GetCollection<MovieShow>("showtimes");

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n===========================================");
            Console.WriteLine(" MOVIEMAX - CINEMA MANAGEMENT SYSTEM");
            Console.WriteLine("===========================================");
            Console.WriteLine("1. Add a new movie show");
            Console.WriteLine("2. Display all movie shows");
            Console.WriteLine("3. Search show by Show ID");
            Console.WriteLine("4. Search movies by genre");
            Console.WriteLine("5. Search movies by language");
            Console.WriteLine("6. Search movies by ticket price range");
            Console.WriteLine("7. Display available movie shows");
            Console.WriteLine("8. Update ticket price");
            Console.WriteLine("9. Book movie tickets");
            Console.WriteLine("10. Cancel booked tickets");
            Console.WriteLine("0. Exit");
            Console.WriteLine("===========================================");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    AddMovieShow();
                    break;

                case "2":
                    DisplayAllShows();
                    break;

                case "3":
                    SearchShowById();
                    break;

                case "4":
                    SearchByGenre();
                    break;

                case "5":
                    SearchByLanguage();
                    break;

                case "6":
                    SearchByPriceRange();
                    break;

                case "7":
                    DisplayAvailableShows();
                    break;

                case "8":
                    UpdateTicketPrice();
                    break;

                case "9":
                    BookTickets();
                    break;

                case "10":
                    CancelTickets();
                    break;

                case "0":
                    Console.WriteLine("Thank you for using MovieMax!");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    // TASK 1 - ADD A NEW MOVIE SHOW
    static void AddMovieShow()
    {
        Console.WriteLine("\n--- ADD NEW MOVIE SHOW ---");

        string showId = ReadNonEmpty("Enter Show ID: ");

        // Check whether Show ID already exists
        bool exists = collection
            .Find(x => x.ShowId == showId)
            .Any();

        if (exists)
        {
            Console.WriteLine("Show ID already exists!");
            return;
        }

        string movieName = ReadNonEmpty("Enter Movie Name: ");

        string genre = ReadNonEmpty("Enter Genre: ");

        string language = ReadNonEmpty("Enter Language: ");

        double ticketPrice = ReadPositiveDouble("Enter Ticket Price: ");

        int totalSeats = ReadPositiveInt("Enter Total Seats: ");

        int availableSeats = ReadIntInRange(
            "Enter Available Seats: ", 0, totalSeats);

        string showTime = ReadNonEmpty("Enter Show Time: ");

        string theatreName = ReadNonEmpty("Enter Theatre Name: ");

        int screenNumber = ReadPositiveInt("Enter Screen Number: ");

        Console.Write("Enter Facilities (comma separated): ");
        string facilityInput = Console.ReadLine() ?? "";

        List<string> facilities = facilityInput
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        Console.Write("Is the show active? (true/false): ");
        bool active;

        while (!bool.TryParse(Console.ReadLine(), out active))
        {
            Console.Write("Enter true or false: ");
        }

        MovieShow show = new MovieShow
        {
            ShowId = showId,
            MovieName = movieName,
            Genre = genre,
            Language = language,
            TicketPrice = ticketPrice,
            TotalSeats = totalSeats,
            AvailableSeats = availableSeats,
            ShowTime = showTime,
            Active = active,

            Theatre = new Theatre
            {
                Name = theatreName,
                ScreenNumber = screenNumber
            },

            Facilities = facilities
        };

        try
        {
            collection.InsertOne(show);

            Console.WriteLine("\nMovie show added successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inserting show: {ex.Message}");
        }
    }

    // TASK 2 - DISPLAY ALL MOVIE SHOWS
    static void DisplayAllShows()
    {
        Console.WriteLine("\n--- ALL MOVIE SHOWS ---");

        List<MovieShow> shows = collection
            .Find(FilterDefinition<MovieShow>.Empty)
            .ToList();

        DisplayShows(shows);
    }



    static void SearchShowById()
    {
        Console.WriteLine("\n--- SEARCH SHOW BY ID ---");

        string showId = ReadNonEmpty("Enter Show ID: ");

        var filter = Builders<MovieShow>.Filter
            .Eq(x => x.ShowId, showId);

        MovieShow? show = collection
            .Find(filter)
            .FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        DisplaySingleShow(show);
    }



    static void SearchByGenre()
    {
        Console.WriteLine("\n--- SEARCH MOVIES BY GENRE ---");

        string genre = ReadNonEmpty("Enter Genre: ");

        var filter = Builders<MovieShow>.Filter
            .Regex(
                x => x.Genre,
                new MongoDB.Bson.BsonRegularExpression(
                    $"^{System.Text.RegularExpressions.Regex.Escape(genre)}$",
                    "i"
                )
            );

        List<MovieShow> shows = collection
            .Find(filter)
            .ToList();

        DisplayShows(shows);
    }



    static void SearchByLanguage()
    {
        Console.WriteLine("\n--- SEARCH MOVIES BY LANGUAGE ---");

        string language = ReadNonEmpty("Enter Language: ");

        var filter = Builders<MovieShow>.Filter
            .Regex(
                x => x.Language,
                new MongoDB.Bson.BsonRegularExpression(
                    $"^{System.Text.RegularExpressions.Regex.Escape(language)}$",
                    "i"
                )
            );

        List<MovieShow> shows = collection
            .Find(filter)
            .ToList();

        DisplayShows(shows);
    }


    static void SearchByPriceRange()
    {
        Console.WriteLine("\n--- SEARCH BY TICKET PRICE RANGE ---");

        double minPrice = ReadPositiveDouble("Enter Minimum Price: ");
        double maxPrice;

        while (true)
        {
            maxPrice = ReadPositiveDouble("Enter Maximum Price: ");

            if (maxPrice >= minPrice)
                break;

            Console.WriteLine(
                "Maximum price must be greater than or equal to minimum price.");
        }

        var filter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Gte(x => x.TicketPrice, minPrice),
            Builders<MovieShow>.Filter.Lte(x => x.TicketPrice, maxPrice)
        );

        List<MovieShow> shows = collection
            .Find(filter)
            .ToList();

        DisplayShows(shows);
    }


    static void DisplayShows(List<MovieShow> shows)
    {
        if (shows.Count == 0)
        {
            Console.WriteLine("No matching movie shows found.");
            return;
        }

        Console.WriteLine(
            "\n{0,-7} {1,-22} {2,-16} {3,-10} {4,10} {5,10} {6,10}",
            "Show ID", "Movie", "Genre", "Language",
            "Price", "Total", "Available");

        Console.WriteLine(new string('-', 100));

        foreach (MovieShow show in shows)
        {
            Console.WriteLine(
                "{0,-7} {1,-22} {2,-16} {3,-10} {4,10:N2} {5,10} {6,10}",
                show.ShowId,
                show.MovieName,
                show.Genre,
                show.Language,
                show.TicketPrice,
                show.TotalSeats,
                show.AvailableSeats);

            Console.WriteLine(
                $"         Theatre: {show.Theatre.Name} | " +
                $"Screen: {show.Theatre.ScreenNumber} | " +
                $"Time: {show.ShowTime} | Active: {show.Active}");

            Console.WriteLine(
                $"         Facilities: {string.Join(", ", show.Facilities)}");

            Console.WriteLine();
        }

        Console.WriteLine($"Total Shows: {shows.Count}");
    }


    static void DisplayAvailableShows()
    {
        Console.WriteLine("\n--- AVAILABLE MOVIE SHOWS ---");

        var filter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Eq(x => x.Active, true),
            Builders<MovieShow>.Filter.Gt(x => x.AvailableSeats, 0)
        );

        List<MovieShow> shows = collection
            .Find(filter)
            .ToList();

        DisplayShows(shows);
    }


    static void DisplaySingleShow(MovieShow show)
    {
        DisplayShows(new List<MovieShow> { show });
    }


    static void UpdateTicketPrice()
    {
        Console.WriteLine("\n--- UPDATE TICKET PRICE ---");

        string showId = ReadNonEmpty("Enter Show ID: ");

        // Find the show
        var filter = Builders<MovieShow>.Filter
            .Eq(x => x.ShowId, showId);

        MovieShow? show = collection
            .Find(filter)
            .FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        Console.WriteLine($"Movie: {show.MovieName}");
        Console.WriteLine($"Current Ticket Price: Rs. {show.TicketPrice:N2}");

        double newPrice = ReadPositiveDouble("Enter New Ticket Price: ");

        // Update only the ticket price
        var update = Builders<MovieShow>.Update
            .Set(x => x.TicketPrice, newPrice);

        UpdateResult result = collection.UpdateOne(filter, update);

        if (result.MatchedCount > 0)
        {
            if (result.ModifiedCount > 0)
            {
                Console.WriteLine("Ticket price updated successfully!");
                Console.WriteLine($"New Ticket Price: Rs. {newPrice:N2}");
            }
            else
            {
                Console.WriteLine("The new price is the same as the existing price.");
            }
        }
    }


    
    static void BookTickets()
    {
        Console.WriteLine("\n--- BOOK MOVIE TICKETS ---");

        string showId = ReadNonEmpty("Enter Show ID: ");
        int quantity = ReadPositiveInt("Enter Number of Tickets: ");

        var searchFilter = Builders<MovieShow>.Filter
            .Eq(x => x.ShowId, showId);

        // Check whether the show exists
        MovieShow? show = collection
            .Find(searchFilter)
            .FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        if (!show.Active)
        {
            Console.WriteLine("Booking rejected. This show is inactive.");
            return;
        }

        // Ensure sufficient seats and active status
        var bookingFilter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Eq(x => x.ShowId, showId),
            Builders<MovieShow>.Filter.Eq(x => x.Active, true),
            Builders<MovieShow>.Filter.Gte(x => x.AvailableSeats, quantity)
        );

        // Decrease available seats atomically
        var update = Builders<MovieShow>.Update
            .Inc(x => x.AvailableSeats, -quantity);

        // Return the document before the update
        MovieShow? beforeBooking = collection.FindOneAndUpdate(
            bookingFilter,
            update,
            new FindOneAndUpdateOptions<MovieShow>
            {
                ReturnDocument = ReturnDocument.Before
            }
        );

        if (beforeBooking == null)
        {
            Console.WriteLine("Booking failed. Insufficient seats available.");
            return;
        }

        double totalAmount = beforeBooking.TicketPrice * quantity;

        Console.WriteLine("\n========== BOOKING CONFIRMATION ==========");
        Console.WriteLine($"Movie: {beforeBooking.MovieName}");
        Console.WriteLine($"Ticket Price: Rs. {beforeBooking.TicketPrice:N2}");
        Console.WriteLine($"Available Seats Before Booking: {beforeBooking.AvailableSeats}");
        Console.WriteLine($"Number of Tickets Booked: {quantity}");
        Console.WriteLine($"Total Booking Amount: Rs. {totalAmount:N2}");
        Console.WriteLine($"Remaining Seats: {beforeBooking.AvailableSeats - quantity}");
        Console.WriteLine("\nBooking successful!");
    }


    static void CancelTickets()
    {
        Console.WriteLine("\n--- CANCEL BOOKED TICKETS ---");

        string showId = ReadNonEmpty("Enter Show ID: ");
        int quantity = ReadPositiveInt("Enter Number of Tickets to Cancel: ");

        var searchFilter = Builders<MovieShow>.Filter
            .Eq(x => x.ShowId, showId);

        MovieShow? show = collection
            .Find(searchFilter)
            .FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        // Ensure cancellation does not exceed total capacity
        var cancelFilter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Eq(x => x.ShowId, showId),
            Builders<MovieShow>.Filter.Lte(
                x => x.AvailableSeats,
                show.TotalSeats - quantity)
        );

        // Increase available seats atomically
        var update = Builders<MovieShow>.Update
            .Inc(x => x.AvailableSeats, quantity);

        MovieShow? beforeCancellation = collection.FindOneAndUpdate(
            cancelFilter,
            update,
            new FindOneAndUpdateOptions<MovieShow>
            {
                ReturnDocument = ReturnDocument.Before
            }
        );

        if (beforeCancellation == null)
        {
            Console.WriteLine(
                "Cancellation rejected. Available seats cannot exceed total capacity.");
            return;
        }

        Console.WriteLine("\n========== CANCELLATION CONFIRMATION ==========");
        Console.WriteLine($"Movie: {beforeCancellation.MovieName}");
        Console.WriteLine($"Available Seats Before Cancellation: {beforeCancellation.AvailableSeats}");
        Console.WriteLine($"Number of Tickets Cancelled: {quantity}");
        Console.WriteLine($"Remaining Available Seats: {beforeCancellation.AvailableSeats + quantity}");

        Console.WriteLine("\nCancellation successful!");
    }


    // INPUT VALIDATION METHODS

    static string ReadNonEmpty(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("This field cannot be empty.");
            }

        } while (string.IsNullOrWhiteSpace(value));

        return value;
    }

    static double ReadPositiveDouble(string message)
    {
        double value;

        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out value)
                && double.IsFinite(value)
                && value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a valid price greater than zero.");
        }
    }

    static int ReadPositiveInt(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value)
                && value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a positive whole number.");
        }
    }

    static int ReadIntInRange(string message, int min, int max)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine(
                $"Enter a number between {min} and {max}.");
        }
    }
}
