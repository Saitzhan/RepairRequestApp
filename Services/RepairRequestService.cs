using RepairRequestApp.Models;
using Microsoft.EntityFrameworkCore;
using RepairRequestApp.Repositories; //Подключаем репозитроий

namespace RepairRequestApp.Services
{
    public class RepairRequestService

    {   //теперь сервис зависит не от базы, а от репозитория
        private readonly RepairRequestRepository _repository; 

        public RepairRequestService(RepairRequestRepository repository)
        {
            _repository=repository;
        }
        //Получить все заявки
        public  async Task<List<RepairRequest>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        //Получить заявки по ID
        public async Task<RepairRequest?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        //Добавить новую заявку
        public async Task AddAsync(RepairRequest request)
        {
            await _repository.AddAsync(request);
        }
        //Обновить заявку
        public async Task Update(RepairRequest updated)
        {
            _repository.UpdateAsync(updated);
        }
        //Удалить заявку
        public async Task DeleteAsync(int id)
        {
            await _repository.DeletAsync(id);
        }
    }
}
