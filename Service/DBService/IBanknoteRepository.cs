using BanknotopiaFirebase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.Service.DBService
{
    public interface IBanknoteRepository
    {
        Task<string> AddAsync(Banknote banknote, Stream image1, Stream image2);
        Task UpdateAsync(Banknote banknote, Stream? frontStream = null, Stream? backStream = null);
        Task DeleteAsync(Banknote banknote);
        Task<List<Banknote>> GetByUserIdAsync(string userId);
        Task<List<Banknote>> GetAllAsync();
    }
}
