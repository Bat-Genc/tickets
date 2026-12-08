using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface ICinemasService
    {
        Task<IEnumerable<Cinema>> GetAll();
        Task<Cinema?> GetById(int id);
        Task Add(Cinema cinema);
        Task<Cinema> Update(int id, Cinema newCinema);
        Task<bool> Delete(int id);
    }
}
