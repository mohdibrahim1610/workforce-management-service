using Employee.api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentMasterController : ControllerBase
    {
        private readonly EmployeDbContext _Context;

        public DepartmentMasterController(EmployeDbContext context)
        {
            _Context = context;
        }


        // Get API called to get the department details
        [HttpGet("GetAllDepartments")]
        public IActionResult GetDepartments()
        {
            var departments = _Context.Department.ToList();
            return Ok(departments);
        }

        //Add API called to add the department details
        [HttpPost("AddDepartment")]
        public IActionResult AddDepartment([FromBody] Department department)
        {
            if (department == null)
            {
                return BadRequest();
            }

            _Context.Department.Add(department);
            _Context.SaveChanges();

            return CreatedAtAction(nameof(GetDepartments), new { id = department.departmentId }, department); // ← .departmentId not .Id
        }


        // Update API called to update the department details
        [HttpPut("UpdateDepartment/{id}")]
        public IActionResult UpdateDepartment(int id, [FromBody] Department department)
        {
            if (department == null || department.departmentId != id)  // ← .departmentId not .Id
            {
                return BadRequest();
            }

            var existingDepartment = _Context.Department.Find(id);
            if (existingDepartment == null)
            {
                return NotFound();
            }

            existingDepartment.departmentName = department.departmentName;

            _Context.Department.Update(existingDepartment);
            _Context.SaveChanges();

            return NoContent();
        }


        /// <summary>
        /// Delete API called to delete the dep
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("DeleteDepartment/{id}")]
        public IActionResult DeleteDepartment(int id)
        {
            var department = _Context.Department.Find(id);
            if (department == null)
            {
                return NotFound();
            }

            _Context.Department.Remove(department);
            _Context.SaveChanges();

            return NoContent();
        }
    }
}