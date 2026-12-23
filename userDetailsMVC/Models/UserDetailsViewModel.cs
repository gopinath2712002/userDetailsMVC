using System.ComponentModel.DataAnnotations;

namespace UserDetailsMvc.Models;

public class UserDetailViewModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Gender is required.")]
    public string Gender { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid country.")]
    public int CountryId { get; set; }

    [Required(ErrorMessage = "State is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid state.")]
    public int StateId { get; set; }

    [Required(ErrorMessage = "City is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid city.")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Enter a valid phone number (10-15 digits).")]
    public string PhoneNumber { get; set; } = string.Empty;
}