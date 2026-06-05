#nullable enable
using LocalTourism.Application.DTOs;
using LocalTourism.Domain.DTOs;
using LocalTourism.Domain.DTOs.Post;
using LocalTourism.Domain.Entities;

namespace LocalTourism.Domain.Interfaces
{
    public interface IPostRepository
    {
        Task<IEnumerable<Post>> GetAllForCommunityAsync();
        Task<List<Post>> GetAllPostsAsync();
        Task<Post?> GetByIdAsync(int id);

        Task AddAsync(Post post);
        void Update(Post post);
        Task<bool> SoftDeleteAsync(int id);

        Task<bool> ToggleLikeAsync(int postId, int userId);

        Task AddCommentAsync(PostComment comment);
        Task<bool> DeleteCommentAsync(int commentId, int userId);
        Task<IEnumerable<PostComment>> GetCommentsByPostIdAsync(int postId);

        Task<PostSummaryDTO> GetPostStatsAsync();

        Task<(IEnumerable<Post> Items, int TotalCount)> GetPostsForAdminAsync(
            int pageNumber,
            int pageSize,
            int? roleId = null,
            int? status = null
        );

        Task<PagedResult<PostDTO>> GetActivePostAsync(
            DateTime? cursor,
            int pageSize,
            int userId
        );

        Task<PagedResult<PostDTO>> SearchActivePostsAsync(
            string keyword,
            DateTime? cursor,
            int pageSize,
            int userId
        );
        Task<Post?> GetByIdForAdminAsync(int id);
        Task<List<PostDTO>> GetAllPostsForAdminAsync(string? search = null);
    }
}