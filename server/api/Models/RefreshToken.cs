using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace api.Models;

public class RefreshToken
{
    public int Id {get;set;}
    public int UserId {get; set;}
    [Required]
    public required string Token {get; set;}
    public DateTime ExpiresAt {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public DateTime? RevokedAt {get; set;} = null;
    public string? ReplacedByToken {get; set;}
    public User User {get; set;} = null!;
}
