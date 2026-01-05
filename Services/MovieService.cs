using Microsoft.EntityFrameworkCore;

public class MovieService : IMovieService
{
    private readonly MovieDbContext _db;

    public MovieService(MovieDbContext db)
    {
        _db = db;
    }

    public async Task<MovieDto> CreateAsync(CreateMovieDto dto)
    {
        var movie = Movie.Create(dto.Title, dto.Genre, dto.ReleaseDate, dto.Rating);
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();

        return ToDto(movie);
    }

    public async Task<MovieDto?> GetByIdAsync(Guid id)
    {
        var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return movie == null ? null : ToDto(movie);
    }

    public async Task<IEnumerable<MovieDto>> GetAllAsync(int page, int pageSize, string? genre)
    {
        var query = _db.Movies.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(x => x.Genre == genre);

        return await query
            .OrderBy(x => x.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ToDto(x))
            .ToListAsync();
    }

    public async Task UpdateAsync(Guid id, UpdateMovieDto dto)
    {
        var movie = await _db.Movies.FindAsync(id)
            ?? throw new KeyNotFoundException("Movie not found");

        movie.Update(dto.Title, dto.Genre, dto.ReleaseDate, dto.Rating);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return;

        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();
    }

    private static MovieDto ToDto(Movie m) =>
        new(m.Id, m.Title, m.Genre, m.ReleaseDate, m.Rating);
}
