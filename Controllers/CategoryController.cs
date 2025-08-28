using AssetManagementSystem.Exceptions;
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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetCategoryDTO>> AddCategory(AssetCategoryDTO dto)
        {
            var cat = _mapper.Map<AssetCategory>(dto);
            var result = await _service.AddCategory(cat);
            return CreatedAtAction(nameof(GetCategories), new { pageNumber = 1, pageSize = 10 }, _mapper.Map<AssetCategoryDTO>(result));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetCategoryDTO>> UpdateCategory(int id, AssetCategoryDTO dto)
        {
            if (id != dto.AssetCategoryId)
                return BadRequest("ID mismatch");

            var updatedCategory = await _service.UpdateCategory(id, _mapper.Map<AssetCategory>(dto));
            return Ok(_mapper.Map<AssetCategoryDTO>(updatedCategory));
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var deleted = await _service.DeleteCategory(id);
            if (deleted == null)
                return NotFound();
            return NoContent();
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AssetCategoryDTO>>> GetCategories(int pageNumber = 1, int pageSize = 10)
        {
            var categories = await _service.GetCategories(pageNumber, pageSize);
            return Ok(_mapper.Map<IEnumerable<AssetCategoryDTO>>(categories));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetCategoryDTO>> GetCategoryById(int id)
        {
            try
            {
                var cat = await _service.GetCategoryById(id);
                return Ok(_mapper.Map<AssetCategoryDTO>(cat));
            }
            catch (NotFoundException)
            {
                return NotFound(new { error = "Category not found." });
            }
        }

        [HttpGet("name/{name}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AssetCategoryDTO>> GetCategoryByName(string name)
        {
            try
            {
                var cat = await _service.GetCategoryByName(name);
                return Ok(_mapper.Map<AssetCategoryDTO>(cat));
            }
            catch (NotFoundException)
            {
                return NotFound(new { error = "Category not found." });
            }
        }

    }
}
