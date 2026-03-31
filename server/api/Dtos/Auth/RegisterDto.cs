using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Auth;

public class RegisterDto
{
    [Required]
    public required string Email {get; set;}
    [Required]
    public required string Password {get; set;}
    public string? FirstName {get; set;}
    public string? LastName {get; set;}
}
