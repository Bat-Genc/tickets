using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ActorsService : IActorsService
    {
        private readonly ApplicationDbContext _db;

        public ActorsService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Actor>> GetAll()
        {
            return await _db.Actors.ToListAsync();
        }

        public async Task Add(Actor actor)
        {
            _db.Actors.Add(actor);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var entity = await _db.Actors.FirstOrDefaultAsync(n => n.Id == id);
            if (entity == null)
            {
                return false;
            }

            _db.Actors.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Actor?> GetById(int id)
        {
            return await _db.Actors.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Actor> Update(int id, Actor newActor)
        {
            newActor.Id = id;
            _db.Actors.Update(newActor);
            await _db.SaveChangesAsync();
            return newActor;
        }
    }
}
