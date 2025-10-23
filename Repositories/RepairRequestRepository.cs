using Microsoft.EntityFrameworkCore;
using RepairRequestApp.Models;
namespace RepairRequestApp.Repositories
{
    public class RepairRequestRepository
    {
        private readonly ApplicationContext _context;

        public RepairRequestRepository(ApplicationContext context)
        {
            _context = context;
        }

        //Получить все заявки
        public async Task<List<RepairRequest>> GetAllAsync()
        {
            return await _context.RepairRequests.ToListAsync();
        }

        //Получить одну по Id
        public async Task<RepairRequest?> GetByIdAsync(int id)
        {
            return  await _context.RepairRequests.FindAsync(id);
        }

        //Добавить новую заявку
        public async Task AddAsync(RepairRequest request)
        {
            await _context.RepairRequests.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        //Обновить заявку
        public async Task UpdateAsync(RepairRequest request)
        {
            _context.RepairRequests.Update(request);
            await _context.SaveChangesAsync();
        }

        //Удалить заявку
        public async Task DeletAsync(int id)
        {
            var req = await _context.RepairRequests.FindAsync(id);
            if (req != null)
            {
                _context.RepairRequests.Remove(req);
                await _context.SaveChangesAsync();
            }
        }
    }
}
