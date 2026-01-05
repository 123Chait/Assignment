public static class MovieEndpoints
{
    public static void MapMovieEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/movies").WithTags("Movies");

        group.MapPost("/", async (IMovieService svc, CreateMovieDto dto) =>
        {
            var movie = await svc.CreateAsync(dto);
            return Results.Created($"/api/movies/{movie.Id}", movie);
        });

        group.MapGet("/", async (IMovieService svc, int page = 1, int pageSize = 10, string? genre = null) =>
        {
            return Results.Ok(await svc.GetAllAsync(page, pageSize, genre));
        });

        group.MapGet("/{id}", async (IMovieService svc, Guid id) =>
        {
            var movie = await svc.GetByIdAsync(id);
            return movie == null ? Results.NotFound() : Results.Ok(movie);
        });

        group.MapPut("/{id}", async (IMovieService svc, Guid id, UpdateMovieDto dto) =>
        {
            await svc.UpdateAsync(id, dto);
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (IMovieService svc, Guid id) =>
        {
            await svc.DeleteAsync(id);
            return Results.NoContent();
        });
    }
}
