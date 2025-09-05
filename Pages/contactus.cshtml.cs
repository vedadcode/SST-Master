using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace iSoftScienceTech.Pages
{
    public class contactusModel : PageModel
    {
        private readonly EmailService _emailService;
        public contactusModel(EmailService emailService)
        {
            _emailService = emailService;
        }
        [BindProperty]
        [Required]
        [Display(Name = "Your Name")]
        public string Name { get; set; }

        [BindProperty]
        [Required]
        [EmailAddress]
        [Display(Name = "Your Email")]
        public string Email { get; set; }

        [BindProperty]
        [Required]
        [Display(Name = "Your Contact")]
        public string ContactNumber { get; set; }

        [BindProperty]
        [Required]
        [Display(Name = "Your Message")]
        public string Message { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var subject = "New Contact Form Submission";
            var body = $"<p><strong>Name:</strong> {Name}</p><p><strong>Email:</strong> {Email}</p><p><strong>Contact Number:</strong> {ContactNumber}</p><p><strong>Message:</strong> {Message}</p>";
            try
            {
                await _emailService.SendEmailAsync("connect@isoftscience.com", subject, body);
            }
            catch (Exception ex)
            {

            }
            return RedirectToPage("Thankyou");
        }
    }
}
