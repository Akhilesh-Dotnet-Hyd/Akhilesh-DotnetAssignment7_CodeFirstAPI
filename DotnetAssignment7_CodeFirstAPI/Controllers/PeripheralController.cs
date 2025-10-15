using DotnetAssignment7_CodeFirstAPI.Models;
using DotnetAssignment7_CodeFirstAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAssignment7_CodeFirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeripheralController : ControllerBase
    {
        private readonly IPeripheralRepository _repository;
        public PeripheralController(IPeripheralRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var peripherals = await _repository.GetAllPeripheralsAsync();
            return Ok(peripherals);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var peripheral = await _repository.GetPeripheralByIdAsync(id);
            if (peripheral == null)
            {
                return NotFound();
            }
            return Ok(peripheral);
        }
        
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateUpdateDTO peripheralDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var peripheral = new Peripheral
            {
                Name = peripheralDto.Name,
                Category = peripheralDto.Category,
                QuantityInStock = peripheralDto.QuantityInStock,
                Price = peripheralDto.Price,
                AddedDate = DateTime.Now
            };

            var createdPeripheral = await _repository.AddPeripheralAsync(peripheral);
            return CreatedAtAction(nameof(Get), new { id = createdPeripheral.Id }, createdPeripheral);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CreateUpdateDTO peripheralDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var peripheral = new Peripheral
            {
                Name = peripheralDto.Name,
                Category = peripheralDto.Category,
                QuantityInStock = peripheralDto.QuantityInStock,
                Price = peripheralDto.Price,
                AddedDate = DateTime.Now 
            };
            var updatedPeripheral = await _repository.UpdatePeripheralAsync(id, peripheral);
            if (updatedPeripheral == null)
            {
                return NotFound();
            }
            return Ok(updatedPeripheral);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repository.DeletePeripheralAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
