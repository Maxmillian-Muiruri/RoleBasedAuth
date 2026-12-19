using System.ComponentModel.DataAnnotations;


namespace JWTDemo.Shared.Models

{
    public class ResetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        public string? Token { get; set; }

        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }
    }
}