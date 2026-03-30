using System;
using System.ComponentModel.DataAnnotations;

namespace api.Models;

public class Comment
{
    public int Id { get; set;}
    public int PostId {get;set;}
    public int UserId {get; set;}
    public int? ParentCommentId {get; set;}
    [Required]
    public required string Content {get;set;}
    public DateTime CreatedAt {get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set;} = DateTime.UtcNow;
    public User User {get;set; } = null!;
    public Post Post {get; set;} = null!;
    public Comment? ParentComment {get; set;}
    public ICollection<Comment> Replies {get; set;} = [];
}
