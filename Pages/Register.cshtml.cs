using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Models;
namespace SkillSlot.Pages.Account;
public class RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) : PageModel
{
    [BindProperty] public RegisterInput Input { get; set; } = new();
    public class RegisterInput
    {
        [Required, StringLength(80, MinimumLength=2)] public string FullName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, StringLength(100, MinimumLength=6), DataType(DataType.Password)] public string Password { get; set; } = "";
        [Required, Compare(nameof(Password)), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = "";
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if(!ModelState.IsValid) return Page();
        var user = new ApplicationUser { UserName=Input.Email, Email=Input.Email, FullName=Input.FullName, CreatedAtUtc=DateTime.UtcNow };
        var result = await userManager.CreateAsync(user, Input.Password);
        if(result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Student");
            await signInManager.SignInAsync(user, isPersistent:false);
            return RedirectToPage("/Index");
        }
        foreach(var error in result.Errors) ModelState.AddModelError(string.Empty,error.Description);
        return Page();
    }
}
