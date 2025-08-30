using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstRelationPratik.Models;

[Table("Posts")]
public class Post
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    // Foreign Key
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    // Navigation (Many Posts -> One User)
    public User? User { get; set; }
}
