using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Models.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("DefaultCORS")]
    public class AuditRequestController : ControllerBase
    {
        private readonly IAuditRequestService _service;
        private readonly IMapper _mapper;

        public AuditRequestController(IAuditRequestService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AuditRequestDTO>> CreateAudit(AuditRequestDTO dto)
        {
            var entity = _mapper.Map<AuditRequest>(dto);
            var result = await _service.CreateAuditRequest(entity);
            return CreatedAtAction(nameof(GetAuditRequestById), new { id = result.AuditRequestId },
                _mapper.Map<AuditRequestDTO>(result));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AuditRequestDTO>>> GetAudits(int pageNumber = 1, int pageSize = 10)
        {
            var data = await _service.GetAuditRequests(pageNumber, pageSize);
            return Ok(_mapper.Map<IEnumerable<AuditRequestDTO>>(data));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<AuditRequestDTO>> GetAuditRequestById(int id)
        {
            var audit = await _service.GetAuditRequestById(id);
            return Ok(_mapper.Map<AuditRequestDTO>(audit));
        }
    }
}
