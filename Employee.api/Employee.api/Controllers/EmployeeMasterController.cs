//using Employee.api.Data;
using Employee.api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMasterController : ControllerBase
    {
        private readonly EmployeDbContext _Context;

        public EmployeeMasterController(EmployeDbContext context)
        {
            _Context = context;
        }
        // ===================== LOGIN API =====================

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest model)
        {
            try
            {
                // Model Validation
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check Employee Exists
                var employee = await _Context.Employees
                    .FirstOrDefaultAsync(x =>
                        x.email == model.email &&
                        x.contactNo == model.password);

                if (employee == null)
                {
                    return Unauthorized(new
                    {
                        message = "Invalid Credentials: email or password"
                    });
                }

                return Ok(new
                {
                    message = "Login successful",
                    data = new
                    {
                        employee.employeeId,
                        employee.name,
                        employee.email,
                        employee.contactNo,
                        employee.city,
                        employee.state,
                        employee.role
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while login",
                    error = ex.Message
                });
            }
        }

        // ===================== CREATE EMPLOYEE =====================

        [HttpPost("CreateEmployee")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeModel model)
        {
            try
            {
                // Model Validation
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Email Unique Check
                bool emailExists = await _Context.Employees
                    .AnyAsync(x => x.email == model.email);

                if (emailExists)
                {
                    return BadRequest(new
                    {
                        message = "Email already exists"
                    });
                }

                // Contact Number Unique Check
                bool contactExists = await _Context.Employees
                    .AnyAsync(x => x.contactNo == model.contactNo);

                if (contactExists)
                {
                    return BadRequest(new
                    {
                        message = "Contact number already exists"
                    });
                }

                model.createdDate = DateTime.Now;
                model.modifiedDate = DateTime.Now;

                await _Context.Employees.AddAsync(model);
                await _Context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Employee created successfully",
                    data = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while creating employee",
                    error = ex.Message,
                    inner = ex.InnerException?.Message,
                    inner2 = ex.InnerException?.InnerException?.Message
                });
            }
        }

        // ===================== GET ALL EMPLOYEES =====================

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var data = await _Context.Employees.ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while fetching employees",
                    error = ex.Message
                });
            }
        }

        // ===================== GET EMPLOYEE BY ID =====================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            try
            {
                var employee = await _Context.Employees
                    .FirstOrDefaultAsync(x => x.employeeId == id);

                if (employee == null)
                {
                    return NotFound(new
                    {
                        message = "Employee not found"
                    });
                }

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while fetching employee",
                    error = ex.Message
                });
            }
        }

        // ===================== UPDATE EMPLOYEE =====================

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var employee = await _Context.Employees
                    .FirstOrDefaultAsync(x => x.employeeId == id);

                if (employee == null)
                {
                    return NotFound(new
                    {
                        message = "Employee not found"
                    });
                }

                // Email Unique Check
                bool emailExists = await _Context.Employees
                    .AnyAsync(x =>
                        x.email == model.email &&
                        x.employeeId != id);

                if (emailExists)
                {
                    return BadRequest(new
                    {
                        message = "Email already exists"
                    });
                }

                // Contact Unique Check
                bool contactExists = await _Context.Employees
                    .AnyAsync(x =>
                        x.contactNo == model.contactNo &&
                        x.employeeId != id);

                if (contactExists)
                {
                    return BadRequest(new
                    {
                        message = "Contact number already exists"
                    });
                }

                employee.name = model.name;
                employee.contactNo = model.contactNo;
                employee.email = model.email;
                employee.city = model.city;
                employee.state = model.state;
                employee.pincode = model.pincode;
                employee.altContactNo = model.altContactNo;
                employee.address = model.address;
                employee.designationId = model.designationId;
                employee.modifiedDate = DateTime.Now;

                _Context.Employees.Update(employee);
                await _Context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Employee updated successfully",
                    data = employee
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while updating employee",
                    error = ex.Message
                });
            }
        }

        // ===================== DELETE EMPLOYEE =====================

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var employee = await _Context.Employees
                    .FirstOrDefaultAsync(x => x.employeeId == id);

                if (employee == null)
                {
                    return NotFound(new
                    {
                        message = "Employee not found"
                    });
                }

                _Context.Employees.Remove(employee);
                await _Context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Employee deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while deleting employee",
                    error = ex.Message
                });
            }
        }

        // ===================== FILTER + SORT + PAGINATION =====================

        [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees(
            [FromQuery] string? name,
            [FromQuery] string? city,
            [FromQuery] string? state,
            [FromQuery] string? designationId,
            [FromQuery] string? sortBy = "employeeId",
            [FromQuery] string? sortOrder = "asc",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5)
        {
            try
            {
                var query = _Context.Employees.AsQueryable();

                // ================= FILTER =================

                if (!string.IsNullOrEmpty(name))
                {
                    query = query.Where(x =>
                        x.name.Contains(name));
                }

                if (!string.IsNullOrEmpty(city))
                {
                    query = query.Where(x =>
                        x.city.Contains(city));
                }

                if (!string.IsNullOrEmpty(state))
                {
                    query = query.Where(x =>
                        x.state.Contains(state));
                }

                if (!string.IsNullOrEmpty(designationId))
                {
                    if (int.TryParse(designationId, out int desigId))
                    {
                        query = query.Where(x => x.designationId == desigId);
                    }
                }

                // ================= SORTING =================

                switch (sortBy?.ToLower())
                {
                    case "name":
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(x => x.name)
                            : query.OrderBy(x => x.name);
                        break;

                    case "city":
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(x => x.city)
                            : query.OrderBy(x => x.city);
                        break;

                    case "createddate":
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(x => x.createdDate)
                            : query.OrderBy(x => x.createdDate);
                        break;

                    default:
                        query = sortOrder == "desc"
                            ? query.OrderByDescending(x => x.employeeId)
                            : query.OrderBy(x => x.employeeId);
                        break;
                }

                // ================= PAGINATION =================

                int totalRecords = await query.CountAsync();

                var data = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    totalRecords,
                    pageNumber,
                    pageSize,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while searching employees",
                    error = ex.Message
                });
            }
        }
    }
}