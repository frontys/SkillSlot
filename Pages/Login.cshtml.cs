using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SkillSlot.Models;
namespace SkillSlot.Pages.Account;
public class LoginModel(SignInManager<ApplicationUser> signInManager) : PageModel
{
    [BindProperty] public LoginInput Input { get; set; } = new();
    public class LoginInput
    {
        [Required,EmailAddress] public string Email { get; set; } = "";
        [Required,DataType(DataType.Password)] public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }
    public async Task<IActionResult> OnPostAsync(string? returnUrl=null)
    {
        if(!ModelState.IsValid) return Page();
        var result = await signInManager.PasswordSignInAsync(Input.Email,Input.Password,Input.RememberMe,false);
        if(result.Succeeded) return LocalRedirect(returnUrl ?? Url.Page("/Index")!);
        ModelState.AddModelError(string.Empty,"Неверный email или пароль.");
        return Page();
    }
}
