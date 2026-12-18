using System;
using System.Collections.Generic;
using System.Text;
using DataAccess.Models.Repairs;

namespace DataAccess.Repositories.Interfaces
{
    public interface IRepairRepository
    {
        Task<IEnumerable<Repair>> GetAllAsync();
        Task<Repair?> GetByIdAsync(int id);
        Task AddAsync(Repair repair);
        void Update(Repair repair);
        void Delete(Repair repair);
    }
}