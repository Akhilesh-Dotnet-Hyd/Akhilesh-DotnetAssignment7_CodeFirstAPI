using DotnetAssignment7_CodeFirstAPI.Models;

namespace DotnetAssignment7_CodeFirstAPI.Repositories
{
    public interface IPeripheralRepository
    {
        Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync();
        Task<Peripheral> GetPeripheralByIdAsync(int id);
        Task<Peripheral> AddPeripheralAsync(Peripheral peripheral);
        Task<Peripheral> UpdatePeripheralAsync(int id,Peripheral peripheral);
        Task<bool> DeletePeripheralAsync(int id);
    }
}
