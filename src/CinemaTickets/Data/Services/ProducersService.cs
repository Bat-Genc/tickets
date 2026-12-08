using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ProducersService : IProducersService
    {
        private readonly ApplicationDbContext _db;

        public ProducersService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Producer>> GetAll()
        {
            return await _db.Producers.ToListAsync();
        }

        public async Task Add(Producer producer)
        {
            _db.Producers.Add(producer);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var entity = await _db.Producers.FirstOrDefaultAsync(n => n.Id == id);
            if (entity == null)
            {
                return false;
            }

            _db.Producers.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Producer?> GetById(int id)
        {
            return await _db.Producers.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Producer> Update(int id, Producer newProducer)
        {
            newProducer.Id = id;
            _db.Producers.Update(newProducer);
            await _db.SaveChangesAsync();
            return newProducer;
        }
    }
}
