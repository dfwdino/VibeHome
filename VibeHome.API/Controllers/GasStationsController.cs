using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using VibeHome.Application.Interfaces;
using VibeHome.Domain.Entities.GasTracker;

namespace VibeHome.API.Controllers
{
    public class GasStationsController : ODataController
    {
        private readonly IGasStationService _service;

        public GasStationsController(IGasStationService service)
        {
            _service = service;
        }

        [EnableQuery]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAllAsync());
        }

        [EnableQuery]
        public async Task<IActionResult> Get(int key)
        {
            var item = await _service.GetByIdAsync(key);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        public async Task<IActionResult> Post([FromBody] GasStation item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _service.AddAsync(item);
            return Created(item);
        }

        public async Task<IActionResult> Put(int key, [FromBody] GasStation item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (key != item.GasStationId)
            {
                return BadRequest();
            }

            var existing = await _service.GetByIdAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            item.CreatedAt = existing.CreatedAt;
            await _service.UpdateAsync(item);
            return Updated(item);
        }

        public async Task<IActionResult> Delete(int key)
        {
            var item = await _service.GetByIdAsync(key);
            if (item == null)
            {
                return NotFound();
            }

            await _service.DeleteAsync(key); // Soft delete
            return NoContent();
        }
    }
}
