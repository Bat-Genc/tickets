using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class CinemasService : ICinemasService
    {
        private readonly ApplicationDbContext _db;

        public CinemasService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Cinema>> GetAll()
        {
            return await _db.Cinemas.ToListAsync();
        }

        public async Task Add(Cinema cinema)
        {
            _db.Cinemas.Add(cinema);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var entity = await _db.Cinemas.FirstOrDefaultAsync(n => n.Id == id);
            if (entity == null)
            {
                return false;
            }

            _db.Cinemas.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Cinema?> GetById(int id)
        {
            return await _db.Cinemas.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Cinema> Update(int id, Cinema newCinema)
        {
            newCinema.Id = id;
            _db.Cinemas.Update(newCinema);
            await _db.SaveChangesAsync();
            return newCinema;
        }
    }
}
