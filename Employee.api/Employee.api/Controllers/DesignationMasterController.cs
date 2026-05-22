//using Employee.api.Data;
using Employee.api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationMasterController : ControllerBase
    {
        private readonly EmployeDbContext _Context;

        public DesignationMasterController(EmployeDbContext context)
        {
            _Context = context;
        }

        // ===================== CREATE =====================

        [HttpPost("CreateDesignation")]
        public async Task<IActionResult> CreateDesignation([FromBody] Designation model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                bool isExist = await _Context.Designation
                    .AnyAsync(x => x.designationName == model.designationName);

                if (isExist)
                {
                    return BadRequest(new { message = "Designation already exists" });
                }

                await _Context.Designation.AddAsync(model);
                await _Context.SaveChangesAsync();

                return Ok(new { message = "Designation created successfully", data = model });
            }
            catch (Exception ex)
            {
                // ↓ Replace your existing catch with this
                return StatusCode(500, new
                {
                    message = "Error while creating designation",
                    error = ex.Message,
                    inner = ex.InnerException?.Message,             // ← add
                    inner2 = ex.InnerException?.InnerException?.Message  // ← add
                });
            }
        }
        // ===================== GET ALL =====================

        [HttpGet]
        public async Task<IActionResult> GetAllDesignations()
        {
            try
            {
                var data = await _Context.Designation
                    .Join(_Context.Department,
                        d => d.departmentId,
                        dep => dep.departmentId,           // ← dep.Id (not departmentId)
                        (d, dep) => new
                        {
                            d.designationId,
                            d.departmentId,
                            d.designationName,
                            departmentName = dep.departmentName    // ← dep.Name (not dep.departmentName)
                        })
                    .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while fetching designations",
                    error = ex.Message
                });
            }
        }

        // ===================== GET BY ID =====================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDesignationById(int id)
        {
            try
            {
                var data = await _Context.Designation
                    .FirstOrDefaultAsync(x => x.designationId == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        message = "Designation not found"
                    });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while fetching designation",
                    error = ex.Message
                });
            }
        }

        // ===================== UPDATE =====================

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDesignation(int id, [FromBody] Designation model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingDesignation = await _Context.Designation
                    .FirstOrDefaultAsync(x => x.designationId == id);

                if (existingDesignation == null)
                {
                    return NotFound(new
                    {
                        message = "Designation not found"
                    });
                }

                existingDesignation.departmentId = model.departmentId;
                existingDesignation.designationName = model.designationName;

                _Context.Designation.Update(existingDesignation);
                await _Context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Designation updated successfully",
                    data = existingDesignation
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while updating designation",
                    error = ex.Message
                });
            }
        }

        // ===================== DELETE =====================

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            try
            {
                var data = await _Context.Designation
                    .FirstOrDefaultAsync(x => x.designationId == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        message = "Designation not found"
                    });
                }

                _Context.Designation.Remove(data);
                await _Context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Designation deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while deleting designation",
                    error = ex.Message
                });
            }
        }

        // ===================== FILTER API =====================

        [HttpGet("filter")]
        public async Task<IActionResult> FilterDesignation(
            [FromQuery] string? designationName,
            [FromQuery] int? departmentId)
        {
            try
            {
                var query = _Context.Designation.AsQueryable();

                // Filter by Designation Name
                if (!string.IsNullOrEmpty(designationName))
                {
                    query = query.Where(x =>
                        x.designationName.Contains(designationName));
                }

                // Filter by Department Id
                if (departmentId.HasValue)
                {
                    query = query.Where(x =>
                        x.departmentId == departmentId.Value);
                }

                var result = await query.ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while filtering designations",
                    error = ex.Message
                });
            }
        }
    }
}