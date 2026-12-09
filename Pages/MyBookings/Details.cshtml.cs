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
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IBookingService _bookingService;

    public DetailsModel(ApplicationDbContext dbContext, IBookingService bookingService)
    {
        _dbContext = dbContext;
        _bookingService = bookingService;
    }

    public Booking Booking { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var booking = await _dbContext.Bookings
            .AsNoTracking()
            .Include(b => b.WorkshopSession)
                .ThenInclude(s => s.Workshop)
                    .ThenInclude(w => w.Category)
            .Include(b => b.WorkshopSession)
                .ThenInclude(s => s.Trainer)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking is null)
        {
            return NotFound();
        }

        if (booking.UserId != userId)
        {
            return Forbid();
        }

        Booking = booking;
        return Page();
    }

    public async Task<IActionResult> OnPostCancelAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var existing = await _dbContext.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (existing is null)
        {
            return NotFound();
        }

        if (existing.UserId != userId)
        {
            return Forbid();
        }

        var result = await _bookingService.CancelAsync(userId, id);
        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Запись отменена, место освобождено.";
            return RedirectToPage("/MyBookings/Index");
        }

        TempData["ErrorMessage"] = result.ErrorMessage;
        return RedirectToPage(new { id });
    }
}
