using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace api.Models;

public enum UserRole
{
    User,
    Admin
}
public class User
{
    public int Id { get; set;}
    [MaxLength(50)]
    public string? FirstName {get; set;}
    [MaxLength(50)]
    public string? LastName {get; set;}
    [Required]
    public required string PasswordHash {get; set;}
    public string? ImageUrl {get; set;}

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public required string Email {get; set;}
    public UserRole Role {get; set;} = UserRole.User;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public DateTime UpdatedAt {get; set;} = DateTime.UtcNow;
    public ICollection<Blog> Blogs { get; set; } = [];
    public ICollection<Post> Posts { get; set;} = [];
    public ICollection<Comment> Comments {get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens {get; set; } = [];
}
