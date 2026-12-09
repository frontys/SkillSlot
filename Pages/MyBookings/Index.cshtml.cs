using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Data;
using SkillSlot.Interfaces;
using SkillSlot.Models;

namespace SkillSlot.Pages.MyBookings;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IBookingService _bookingService;
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(IBookingService bookingService, ApplicationDbContext dbContext)
    {
        _bookingService = bookingService;
        _dbContext = dbContext;
    }

    public IReadOnlyList<Booking> Bookings { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        Bookings = await _bookingService.GetMyBookingsAsync(userId);
    }

    public async Task<IActionResult> OnPostCancelAsync(int bookingId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var existing = await _dbContext.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (existing is null)
        {
            return NotFound();
        }

        if (existing.UserId != userId)
        {
            return Forbid();
        }

        var result = await _bookingService.CancelAsync(userId, bookingId);
        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Запись отменена, место освобождено.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }

        return RedirectToPage();
    }
}
