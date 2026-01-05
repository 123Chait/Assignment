public interface IMovieService
{
    Task<MovieDto> CreateAsync(CreateMovieDto dto);
    Task<MovieDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<MovieDto>> GetAllAsync(int page, int pageSize, string? genre);
    Task UpdateAsync(Guid id, UpdateMovieDto dto);
    Task DeleteAsync(Guid id);
}
