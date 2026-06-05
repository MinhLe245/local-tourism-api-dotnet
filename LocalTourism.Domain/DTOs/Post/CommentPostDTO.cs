public class CommentPostDTO
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
    public byte UserRole { get; set; }

    public int? ParentId { get; set; } 
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserAvatar { get; set; }

    public List<CommentPostDTO> Replies { get; set; } = new List<CommentPostDTO>();
}