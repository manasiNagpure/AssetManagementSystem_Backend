using AssetManagementSystem.Exceptions;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Models.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("DefaultCORS")]
    public class AssetController : ControllerBase
    {
        private readonly IAssetService _service;
        private readonly IMapper _mapper;

        public AssetController(IAssetService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetDTO>> AddAsset(AssetDTO assetDto)
        {
            var asset = _mapper.Map<Asset>(assetDto);
            var result = await _service.AddAsset(asset);
            return CreatedAtAction(nameof(GetAssetById), new { id = result.AssetId }, _mapper.Map<AssetDTO>(result));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetDTO>> UpdateAsset(int id, AssetDTO assetDto)
        {
            var updated = await _service.UpdateAsset(id, _mapper.Map<Asset>(assetDto));
            return Ok(_mapper.Map<AssetDTO>(updated));
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            var deleted = await _service.DeleteAsset(id);
            if (deleted == null)
                return NotFound();
            return NoContent();
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AssetDTO>>> GetAssets(int pageNumber = 1, int pageSize = 10)
        {
            var assets = await _service.GetAssets(pageNumber, pageSize);
            return Ok(_mapper.Map<IEnumerable<AssetDTO>>(assets));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<AssetDTO>> GetAssetById(int id)
        {
            var asset = await _service.GetAssetById(id);
            if (asset == null)
                return NotFound();

            return Ok(_mapper.Map<AssetDTO>(asset));
        }

        [HttpGet("name/{name}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetDTO>> GetAssetByName(string name)
        {
            try
            {
                var asset = await _service.GetAssetByName(name);
                return Ok(_mapper.Map<AssetDTO>(asset));
            }
            catch (NotFoundException)
            {
                return NotFound(new { error = "Asset not found." });
            }
        }

    }
}
