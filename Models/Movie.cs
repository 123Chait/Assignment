public sealed class Movie : EntityBase
{
    public string Title { get; private set; }
    public string Genre { get; private set; }
    public DateTimeOffset ReleaseDate { get; private set; }
    public double Rating { get; private set; }

    private Movie() { }

    private Movie(string title, string genre, DateTimeOffset releaseDate, double rating)
    {
        Title = title;
        Genre = genre;
        ReleaseDate = releaseDate;
        Rating = rating;
    }

    public static Movie Create(string title, string genre, DateTimeOffset releaseDate, double rating)
    {
        Validate(title, genre, releaseDate, rating);
        return new Movie(title, genre, releaseDate, rating);
    }

    public void Update(string title, string genre, DateTimeOffset releaseDate, double rating)
    {
        Validate(title, genre, releaseDate, rating);
        Title = title;
        Genre = genre;
        ReleaseDate = releaseDate;
        Rating = rating;
        UpdateLastModified();
    }

    private static void Validate(string title, string genre, DateTimeOffset releaseDate, double rating)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required");

        if (string.IsNullOrWhiteSpace(genre))
            throw new ArgumentException("Genre is required");

        if (releaseDate > DateTimeOffset.UtcNow)
            throw new ArgumentException("Release date cannot be future");

        if (rating < 0 || rating > 10)
            throw new ArgumentException("Rating must be 0–10");
    }
}
