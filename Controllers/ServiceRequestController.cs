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
    public class ServiceRequestController : ControllerBase
    {
        private readonly IServiceRequestService _service;
        private readonly IMapper _mapper;

        public ServiceRequestController(IServiceRequestService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ServiceRequestDTO>> AddRequest(ServiceRequestDTO dto)
        {
            var entity = _mapper.Map<ServiceRequest>(dto);
            var result = await _service.AddRequest(entity);
            return CreatedAtAction(nameof(GetRequestById), new { id = result.ServiceRequestId }, _mapper.Map<ServiceRequestDTO>(result));
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ServiceRequestDTO>> UpdateRequest(int id, ServiceRequestDTO dto)
        {
            if (id != dto.ServiceRequestId)
                return BadRequest("ID mismatch");

            var updatedRequest = await _service.UpdateRequest(id, _mapper.Map<ServiceRequest>(dto));
            return Ok(_mapper.Map<ServiceRequestDTO>(updatedRequest));
        }


        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var deleted = await _service.DeleteRequest(id);
            if (deleted == null)
                return NotFound();
            return NoContent();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ServiceRequestDTO>>> GetRequests(int pageNumber = 1, int pageSize = 10)
        {
            var requests = await _service.GetRequests(pageNumber, pageSize);
            return Ok(_mapper.Map<IEnumerable<ServiceRequestDTO>>(requests));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ServiceRequestDTO>> GetRequestById(int id)
        {
            var request = await _service.GetRequestById(id);
            if (request == null)
                return NotFound();

            return Ok(_mapper.Map<ServiceRequestDTO>(request));
        }
    }
}
