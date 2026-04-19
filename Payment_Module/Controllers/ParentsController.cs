using Payment_Module.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Payment_Module.Controllers
{
    /// <summary>
    /// API controller for parent operations
    /// Provides endpoints to discover and manage parent data
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ParentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ParentsController> _logger;

        public ParentsController(ApplicationDbContext context, ILogger<ParentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all parents or search by email
        /// </summary>
        /// <param name="email">Optional email filter</param>
        /// <returns>List of parents</returns>
        /// <response code="200">Parents retrieved successfully</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetParents([FromQuery] string? email)
        {
            try
            {
                _logger.LogInformation("Retrieving parents. Email filter: {Email}", email ?? "None");

                var query = _context.Parents.AsQueryable();

                if (!string.IsNullOrEmpty(email))
                {
                    query = query.Where(p => p.Email.ToLower() == email.ToLower());
                }

                var parents = await query
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Email,
                        p.WalletBalance,
                        StudentCount = p.Students.Count()
                    })
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} parents", parents.Count);
                return Ok(parents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving parents");
                return StatusCode(500, new { error = "An error occurred while retrieving parents" });
            }
        }

        /// <summary>
        /// Get parent by ID
        /// </summary>
        /// <param name="id">Parent ID</param>
        /// <returns>Parent details</returns>
        /// <response code="200">Parent found</response>
        /// <response code="404">Parent not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetParent(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving parent with ID: {ParentId}", id);

                var parent = await _context.Parents
                    .Where(p => p.Id == id)
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Email,
                        p.WalletBalance,
                        Students = p.Students.Select(s => new
                        {
                            s.Id,
                            s.Name,
                            Allergens = s.Allergens != null
                                ? s.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                    .Select(a => a.Trim())
                                    .ToList()
                                : new List<string>()
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (parent == null)
                {
                    _logger.LogWarning("Parent {ParentId} not found", id);
                    return NotFound(new { error = $"Parent with ID {id} not found" });
                }

                _logger.LogInformation("Parent {ParentId} retrieved successfully", id);
                return Ok(parent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving parent {ParentId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving parent" });
            }
        }

        /// <summary>
        /// Get students for a specific parent
        /// </summary>
        /// <param name="id">Parent ID</param>
        /// <returns>List of students</returns>
        /// <response code="200">Students retrieved successfully</response>
        /// <response code="404">Parent not found</response>
        [HttpGet("{id}/students")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudents(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving students for parent {ParentId}", id);

                // Check if parent exists
                var parentExists = await _context.Parents.AnyAsync(p => p.Id == id);
                if (!parentExists)
                {
                    _logger.LogWarning("Parent {ParentId} not found", id);
                    return NotFound(new { error = $"Parent with ID {id} not found" });
                }

                var students = await _context.Students
                    .Where(s => s.ParentId == id)
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        s.ParentId,
                        Allergens = s.Allergens != null
                            ? s.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(a => a.Trim())
                                .ToList()
                            : new List<string>(),
                        HasAllergens = !string.IsNullOrEmpty(s.Allergens),
                        OrderCount = s.Orders.Count()
                    })
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} students for parent {ParentId}", students.Count, id);
                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving students for parent {ParentId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving students" });
            }
        }
    }
}
