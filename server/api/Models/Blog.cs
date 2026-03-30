using System;
using System.ComponentModel.DataAnnotations;

namespace api.Models;

public class Blog
{
    public int Id {get; set;}
    public int UserId {get; set;}
    [Required]
    [MaxLength(255)]
    public required string Ttile {get; set;}
    public string? Description {get; set;}
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    public DateTime UpdatedAt {get; set;} = DateTime.UtcNow;
    public User User {get; set; } = null!;
    public ICollection<Post> Posts {get; set;} = [];
}
