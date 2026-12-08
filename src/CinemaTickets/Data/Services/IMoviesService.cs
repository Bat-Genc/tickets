using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IMoviesService
    {
        Task<IEnumerable<Movie>> GetAll();
        Task<IEnumerable<Movie>> Filter(string? searchString);
        Task<Movie?> GetById(int id);
        Task Add(Movie movie);
        Task<Movie> Update(int id, Movie newMovie);
        Task<bool> Delete(int id);
    }
}
