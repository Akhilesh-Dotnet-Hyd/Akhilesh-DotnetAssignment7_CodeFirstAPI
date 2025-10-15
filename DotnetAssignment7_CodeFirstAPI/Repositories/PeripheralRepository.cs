using DotnetAssignment7_CodeFirstAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetAssignment7_CodeFirstAPI.Repositories
{
    public class PeripheralRepository: IPeripheralRepository
    {
        private readonly AppDbContext _context;
        public PeripheralRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync()
        {
            return await _context.Peripherals.ToListAsync();
        }
        public async Task<Peripheral> GetPeripheralByIdAsync(int id)
        {
            return await _context.Peripherals.FindAsync(id);
        }
        public async Task<Peripheral> AddPeripheralAsync(Peripheral peripheral)
        {
            _context.Peripherals.Add(peripheral);
            await _context.SaveChangesAsync();
            return peripheral;
        }
        public async Task<Peripheral> UpdatePeripheralAsync(int id, Peripheral peripheral)
        {
            var existingPeripheral = await _context.Peripherals.FindAsync(id);
            if (existingPeripheral == null)
            {
                return null;
            }
            existingPeripheral.Name = peripheral.Name;
            existingPeripheral.Category = peripheral.Category;
            existingPeripheral.QuantityInStock = peripheral.QuantityInStock;
            existingPeripheral.Price = peripheral.Price;
            existingPeripheral.AddedDate = peripheral.AddedDate;
            await _context.SaveChangesAsync();
            return existingPeripheral;
        }
        public async Task<bool> DeletePeripheralAsync(int id)
        {
            var peripheral = await _context.Peripherals.FindAsync(id);
            if (peripheral == null)
            {
                return false;
            }
            _context.Peripherals.Remove(peripheral);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
