using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SkillSlot.Pages;

public class ErrorModel : PageModel
{
    public int StatusCode { get; private set; }

    public void OnGet(int? statusCode)
    {
        StatusCode = statusCode ?? 500;
        Response.StatusCode = StatusCode;
    }
}
