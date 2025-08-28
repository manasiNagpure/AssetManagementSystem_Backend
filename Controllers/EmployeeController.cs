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
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly IMapper _mapper;

        public EmployeeController(IEmployeeService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmployeeDTO>> AddEmployee(EmployeeDTO dto)
        {
            var emp = _mapper.Map<Employee>(dto);
            var result = await _service.AddEmployee(emp);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = result.EmployeeId }, _mapper.Map<EmployeeDTO>(result));
        }

        //[HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        //public async Task<ActionResult<EmployeeDTO>> UpdateEmployee(int id, EmployeeDTO dto)
        //{
        //    if (id != dto.EmployeeId)
        //        return BadRequest("ID mismatch");

        //    var updatedEmp = await _service.UpdateEmployee(id, _mapper.Map<Employee>(dto));
        //    return Ok(_mapper.Map<EmployeeDTO>(updatedEmp));
        //}


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted = await _service.DeleteEmployee(id);
            if (deleted == null)
                return NotFound();
            return NoContent();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EmployeeDTO>>> GetEmployees(int pageNumber = 1, int pageSize = 10)
        {
            var employees = await _service.GetEmployees(pageNumber, pageSize);
            return Ok(_mapper.Map<IEnumerable<EmployeeDTO>>(employees));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<EmployeeDTO>> GetEmployeeById(int id)
        {
            var emp = await _service.GetEmployeeById(id);
            if (emp == null)
                return NotFound();

            return Ok(_mapper.Map<EmployeeDTO>(emp));
        }
    }
}
