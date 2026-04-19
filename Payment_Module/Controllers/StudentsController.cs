using Payment_Module.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Payment_Module.Controllers
{
    /// <summary>
    /// API controller for student operations
    /// Provides endpoints to discover and manage student data
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ApplicationDbContext context, ILogger<StudentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all students
        /// </summary>
        /// <returns>List of students</returns>
        /// <response code="200">Students retrieved successfully</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudents()
        {
            try
            {
                _logger.LogInformation("Retrieving all students");

                var students = await _context.Students
                    .Include(s => s.Parent)
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        s.ParentId,
                        ParentName = s.Parent.Name,
                        ParentEmail = s.Parent.Email,
                        Allergens = s.Allergens != null
                            ? s.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(a => a.Trim())
                                .ToList()
                            : new List<string>(),
                        HasAllergens = !string.IsNullOrEmpty(s.Allergens),
                        OrderCount = s.Orders.Count()
                    })
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} students", students.Count);
                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving students");
                return StatusCode(500, new { error = "An error occurred while retrieving students" });
            }
        }

        /// <summary>
        /// Get student by ID
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student details</returns>
        /// <response code="200">Student found</response>
        /// <response code="404">Student not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudent(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving student with ID: {StudentId}", id);

                var student = await _context.Students
                    .Include(s => s.Parent)
                    .Where(s => s.Id == id)
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        s.ParentId,
                        ParentName = s.Parent.Name,
                        ParentEmail = s.Parent.Email,
                        Allergens = s.Allergens != null
                            ? s.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(a => a.Trim())
                                .ToList()
                            : new List<string>(),
                        HasAllergens = !string.IsNullOrEmpty(s.Allergens),
                        OrderCount = s.Orders.Count(),
                        RecentOrders = s.Orders
                            .OrderByDescending(o => o.CreatedAt)
                            .Take(5)
                            .Select(o => new
                            {
                                o.Id,
                                o.TotalAmount,
                                o.Status,
                                o.CreatedAt
                            })
                            .ToList()
                    })
                    .FirstOrDefaultAsync();

                if (student == null)
                {
                    _logger.LogWarning("Student {StudentId} not found", id);
                    return NotFound(new { error = $"Student with ID {id} not found" });
                }

                _logger.LogInformation("Student {StudentId} retrieved successfully", id);
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {StudentId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving student" });
            }
        }

        /// <summary>
        /// Get allergen information for a specific student
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student allergen details</returns>
        /// <response code="200">Allergen information retrieved successfully</response>
        /// <response code="404">Student not found</response>
        [HttpGet("{id}/allergens")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllergens(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving allergen information for student {StudentId}", id);

                var student = await _context.Students
                    .Where(s => s.Id == id)
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        Allergens = s.Allergens != null
                            ? s.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(a => a.Trim())
                                .ToList()
                            : new List<string>(),
                        HasAllergens = !string.IsNullOrEmpty(s.Allergens),
                        AllergenCount = s.Allergens != null
                            ? s.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries).Length
                            : 0
                    })
                    .FirstOrDefaultAsync();

                if (student == null)
                {
                    _logger.LogWarning("Student {StudentId} not found", id);
                    return NotFound(new { error = $"Student with ID {id} not found" });
                }

                _logger.LogInformation("Allergen information for student {StudentId} retrieved successfully", id);
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving allergen information for student {StudentId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving allergen information" });
            }
        }

        /// <summary>
        /// Get safe menu items for a student (items without allergen conflicts)
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <param name="canteenId">Optional canteen ID to filter menu items</param>
        /// <returns>List of safe menu items</returns>
        /// <response code="200">Safe menu items retrieved successfully</response>
        /// <response code="404">Student not found</response>
        [HttpGet("{id}/safe-menu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSafeMenuItems(int id, [FromQuery] int? canteenId)
        {
            try
            {
                _logger.LogInformation("Retrieving safe menu items for student {StudentId}, CanteenId: {CanteenId}",
                    id, canteenId?.ToString() ?? "All");

                var student = await _context.Students.FindAsync(id);
                if (student == null)
                {
                    _logger.LogWarning("Student {StudentId} not found", id);
                    return NotFound(new { error = $"Student with ID {id} not found" });
                }

                var menuQuery = _context.MenuItems.AsQueryable();

                if (canteenId.HasValue)
                {
                    menuQuery = menuQuery.Where(m => m.CanteenId == canteenId.Value);
                }

                var menuItems = await menuQuery
                    .Include(m => m.Canteen)
                    .ToListAsync();

                var safeItems = menuItems
                    .Where(m => !HasAllergenConflict(m.Allergens, student.Allergens))
                    .Select(m => new
                    {
                        m.Id,
                        m.Name,
                        m.Price,
                        m.CanteenId,
                        CanteenName = m.Canteen.Name,
                        AvailableStock = m.DailyStock,
                        IsUnlimitedStock = m.DailyStock == null,
                        Allergens = m.Allergens != null
                            ? m.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(a => a.Trim())
                                .ToList()
                            : new List<string>()
                    })
                    .ToList();

                var result = new
                {
                    StudentId = student.Id,
                    StudentName = student.Name,
                    StudentAllergens = student.Allergens != null
                        ? student.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(a => a.Trim())
                            .ToList()
                        : new List<string>(),
                    SafeMenuItems = safeItems,
                    SafeItemCount = safeItems.Count
                };

                _logger.LogInformation("Retrieved {Count} safe menu items for student {StudentId}",
                    safeItems.Count, id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving safe menu items for student {StudentId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving safe menu items" });
            }
        }

        /// <summary>
        /// Check if menu item allergens conflict with student allergens
        /// </summary>
        private bool HasAllergenConflict(string? itemAllergens, string? studentAllergens)
        {
            if (string.IsNullOrEmpty(itemAllergens) || string.IsNullOrEmpty(studentAllergens))
                return false;

            var itemAllergenList = itemAllergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim().ToLowerInvariant());

            var studentAllergenList = studentAllergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim().ToLowerInvariant());

            return itemAllergenList.Intersect(studentAllergenList).Any();
        }
    }
}
