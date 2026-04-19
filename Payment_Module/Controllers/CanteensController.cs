using Payment_Module.Data;
using Payment_Module.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Payment_Module.Controllers
{
    /// <summary>
    /// API controller for canteen operations
    /// Provides endpoints to discover canteens and their menus
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CanteensController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CanteensController> _logger;

        public CanteensController(ApplicationDbContext context, ILogger<CanteensController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all canteens
        /// </summary>
        /// <returns>List of canteens with their status</returns>
        /// <response code="200">Canteens retrieved successfully</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCanteens()
        {
            try
            {
                _logger.LogInformation("Retrieving all canteens");

                var currentTime = DateTime.Now.TimeOfDay;

                var canteens = await _context.Canteens
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        CutOffTime = c.CutOffTime.ToString(@"hh\:mm"),
                        IsOpen = currentTime < c.CutOffTime,
                        TimeUntilCutOff = currentTime < c.CutOffTime
                            ? (c.CutOffTime - currentTime).ToString(@"hh\:mm")
                            : "Closed",
                        MenuItemCount = c.MenuItems.Count()
                    })
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} canteens", canteens.Count);
                return Ok(canteens);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving canteens");
                return StatusCode(500, new { error = "An error occurred while retrieving canteens" });
            }
        }

        /// <summary>
        /// Get canteen by ID
        /// </summary>
        /// <param name="id">Canteen ID</param>
        /// <returns>Canteen details</returns>
        /// <response code="200">Canteen found</response>
        /// <response code="404">Canteen not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCanteen(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving canteen with ID: {CanteenId}", id);

                var currentTime = DateTime.Now.TimeOfDay;

                var canteen = await _context.Canteens
                    .Where(c => c.Id == id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        CutOffTime = c.CutOffTime.ToString(@"hh\:mm"),
                        IsOpen = currentTime < c.CutOffTime,
                        MenuItemCount = c.MenuItems.Count()
                    })
                    .FirstOrDefaultAsync();

                if (canteen == null)
                {
                    _logger.LogWarning("Canteen {CanteenId} not found", id);
                    return NotFound(new { error = $"Canteen with ID {id} not found" });
                }

                _logger.LogInformation("Canteen {CanteenId} retrieved successfully", id);
                return Ok(canteen);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving canteen {CanteenId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving canteen" });
            }
        }

        /// <summary>
        /// Get menu items for a specific canteen
        /// </summary>
        /// <param name="id">Canteen ID</param>
        /// <param name="studentId">Optional student ID to check allergen compatibility</param>
        /// <returns>List of menu items with allergen information</returns>
        /// <response code="200">Menu retrieved successfully</response>
        /// <response code="404">Canteen not found</response>
        [HttpGet("{id}/menu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMenu(int id, [FromQuery] int? studentId)
        {
            try
            {
                _logger.LogInformation("Retrieving menu for canteen {CanteenId}, StudentId: {StudentId}",
                    id, studentId?.ToString() ?? "None");

                // Check if canteen exists
                var canteenExists = await _context.Canteens.AnyAsync(c => c.Id == id);
                if (!canteenExists)
                {
                    _logger.LogWarning("Canteen {CanteenId} not found", id);
                    return NotFound(new { error = $"Canteen with ID {id} not found" });
                }

                // Get student allergens if studentId provided
                Student? student = null;
                if (studentId.HasValue)
                {
                    student = await _context.Students.FindAsync(studentId.Value);
                    if (student == null)
                    {
                        _logger.LogWarning("Student {StudentId} not found", studentId.Value);
                        return NotFound(new { error = $"Student with ID {studentId.Value} not found" });
                    }
                }

                var menuItems = await _context.MenuItems
                    .Where(m => m.CanteenId == id)
                    .ToListAsync();

                var result = menuItems.Select(m => new
                {
                    m.Id,
                    m.Name,
                    m.Price,
                    AvailableStock = m.DailyStock,
                    IsUnlimitedStock = m.DailyStock == null,
                    InStock = m.DailyStock == null || m.DailyStock > 0,
                    Allergens = m.Allergens != null
                        ? m.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(a => a.Trim())
                            .ToList()
                        : new List<string>(),
                    HasAllergens = !string.IsNullOrEmpty(m.Allergens),
                    SafeForStudent = student == null || !HasAllergenConflict(m, student),
                    AllergenWarning = student != null && HasAllergenConflict(m, student)
                        ? GetAllergenWarning(m, student)
                        : null
                }).ToList();

                _logger.LogInformation("Retrieved {Count} menu items for canteen {CanteenId}", result.Count, id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving menu for canteen {CanteenId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving menu" });
            }
        }

        /// <summary>
        /// Check if menu item has allergen conflict with student
        /// </summary>
        private bool HasAllergenConflict(MenuItem item, Student student)
        {
            if (string.IsNullOrEmpty(item.Allergens) || string.IsNullOrEmpty(student.Allergens))
                return false;

            var itemAllergens = item.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim().ToLowerInvariant());

            var studentAllergens = student.Allergens.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim().ToLowerInvariant());

            return itemAllergens.Intersect(studentAllergens).Any();
        }

        /// <summary>
        /// Get allergen warning message
        /// </summary>
        private string GetAllergenWarning(MenuItem item, Student student)
        {
            var itemAllergens = item.Allergens!.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim().ToLowerInvariant());

            var studentAllergens = student.Allergens!.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim().ToLowerInvariant());

            var conflicts = itemAllergens.Intersect(studentAllergens).ToList();

            return $"⚠️ Contains {string.Join(", ", conflicts)} - Student is allergic!";
        }
    }
}
