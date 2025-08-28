using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Models.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("DefaultCORS")]
    public class AssetAllocationController : ControllerBase
    {
        private readonly IAssetAllocationService _service;
        private readonly IMapper _mapper;

        public AssetAllocationController(IAssetAllocationService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetAllocationDTO>> AddAllocation(AssetAllocationDTO dto)
        {
            var alloc = _mapper.Map<AssetAllocation>(dto);
            var result = await _service.AllocateAsset(alloc);
            return CreatedAtAction(nameof(GetAllocationById), new { id = result.AssetAllocationId }, _mapper.Map<AssetAllocationDTO>(result));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetAllocationDTO>> UpdateAllocation(int id, AssetAllocationDTO dto)
        {
            if (id != dto.AssetAllocationId)
                return BadRequest("ID mismatch");

            var updatedAlloc = await _service.UpdateAllocation(id, _mapper.Map<AssetAllocation>(dto));
            return Ok(_mapper.Map<AssetAllocationDTO>(updatedAlloc));
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAllocation(int id)
        {
            var deleted = await _service.DeleteAllocation(id);
            if (deleted == null)
                return NotFound();
            return NoContent();
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AssetAllocationDTO>>> GetAllocations()
        {
            var allocations = await _service.GetAllAllocations();
            return Ok(_mapper.Map<IEnumerable<AssetAllocationDTO>>(allocations));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<AssetAllocationDTO>> GetAllocationById(int id)
        {
            var alloc = await _service.GetAllocationById(id);
            if (alloc == null)
                return NotFound();

            return Ok(_mapper.Map<AssetAllocationDTO>(alloc));
        }
    }
}
