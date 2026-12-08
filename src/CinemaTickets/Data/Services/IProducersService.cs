using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IProducersService
    {
        Task<IEnumerable<Producer>> GetAll();
        Task<Producer?> GetById(int id);
        Task Add(Producer producer);
        Task<Producer> Update(int id, Producer newProducer);
        Task<bool> Delete(int id);
    }
}
