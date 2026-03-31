using System;

namespace api.Dtos;

public class UserDto
{
    public int Id {get; set;}
    public string? FirstName {get; set;}
    public string? LastName {get;set;}
    public string? PasswordHash {get; set;}
    public string? ImageUrl {get; set;}
    public string Email {get; set;} = null!;
    public  string Role {get; set;} = null!;
    public DateTime CreatedAt {get; set;} 
}
