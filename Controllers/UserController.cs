using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _svc;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService svc, ILogger<UsersController> logger)
        {
            _svc = svc ?? throw new ArgumentNullException(nameof(svc));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // GET api/users?page=1&pageSize=20
        [HttpGet]
        public async Task<ActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var (users, total) = await _svc.GetPagedAsync(page, pageSize);
                // expose total count to clients for pagination
                Response.Headers["X-Total-Count"] = total.ToString();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users (page={Page}, pageSize={PageSize})", page, pageSize);
                return StatusCode(500, new { message = "Unexpected error while retrieving users." });
            }
        }

        // GET api/users/{id}
        [HttpGet("{id:int}", Name = nameof(GetById))]
        public async Task<ActionResult<User>> GetById(int id)
        {
            try
            {
                var user = await _svc.GetByIdAsync(id);
                if (user is null)
                {
                    _logger.LogInformation("User {Id} not found", id);
                    return NotFound(new { message = $"User {id} not found" });
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user {Id}", id);
                return StatusCode(500, new { message = "Unexpected error while retrieving the user." });
            }
        }

        // POST api/users
        [HttpPost]
        public async Task<ActionResult<User>> Create([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtRoute(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                // business rule violation (e.g., duplicate email)
                _logger.LogWarning(ex, "Create user failed: {Message}", ex.Message);
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating user");
                return StatusCode(500, new { message = "Unexpected error while creating the user." });
            }
        }

        // PUT api/users/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<User>> Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var updated = await _svc.UpdateAsync(id, dto);
                if (updated is null) return NotFound(new { message = $"User {id} not found" });
                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Update user failed for {Id}: {Message}", id, ex.Message);
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating user {Id}", id);
                return StatusCode(500, new { message = "Unexpected error while updating the user." });
            }
        }

        // DELETE api/users/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var removed = await _svc.DeleteAsync(id);
                if (!removed) return NotFound(new { message = $"User {id} not found" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting user {Id}", id);
                return StatusCode(500, new { message = "Unexpected error while deleting the user." });
            }
        }
    }
}
