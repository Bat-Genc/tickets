using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class MoviesService : IMoviesService
    {
        private readonly ApplicationDbContext _db;

        public MoviesService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Movie>> GetAll()
        {
            return await _db.Movies.Include(x => x.Cinema).ToListAsync();
        }

        // Филтрирането се превежда в SQL (LIKE), а не се прави в паметта.
        public async Task<IEnumerable<Movie>> Filter(string? searchString)
        {
            var query = _db.Movies.Include(x => x.Cinema).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim();
                query = query.Where(n =>
                    (n.Name != null && n.Name.Contains(term)) ||
                    (n.Description != null && n.Description.Contains(term)));
            }

            return await query.ToListAsync();
        }

        public async Task Add(Movie movie)
        {
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var movie = await _db.Movies.FirstOrDefaultAsync(n => n.Id == id);
            if (movie == null)
            {
                return false;
            }

            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Movie?> GetById(int id)
        {
            return await _db.Movies
                .Include(x => x.Cinema)
                .Include(x => x.Producer)
                .Include(x => x.Actors_Movies!).ThenInclude(am => am.Actor)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Movie> Update(int id, Movie newMovie)
        {
            newMovie.Id = id;
            _db.Movies.Update(newMovie);
            await _db.SaveChangesAsync();
            return newMovie;
        }
    }
}
