using System;
using System.ComponentModel.DataAnnotations;

namespace api.Models;

public class Post
{
    public int Id {get; set;}
    public int BlodId {get;set;}
    public int UserId {get; set;}
    [Required]
    [MaxLength(255)]
    public required string Title {get; set;}
    [Required]
    public required string Content {get; set;}
    public string? ImageUrl {get;set;}
    public bool IsPublished {get; set;} = false;
    public DateTime? PublishedAt  {get;set;}
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    public DateTime UpdatedAt {get;set; } = DateTime.UtcNow; 
    public Blog Blog {get; set;} = null!;
    public User User {get; set;} = null!;
    public ICollection<Comment> Comments {get; set;} = [];
}
