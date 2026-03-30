using System;

namespace api.Dtos;

public class UserDto
{
    public string? Name {get; set;}
    public string? PasswordHash {get; set;}
    public string? ImageUrl {get; set;}
    public required string Email {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public DateTime UpdatedAt {get; set;} = DateTime.UtcNow;
}
