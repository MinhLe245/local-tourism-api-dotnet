#nullable enable
using LocalTourism.Application.DTOs;
using LocalTourism.Domain.DTOs;
using LocalTourism.Domain.DTOs.Post;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _context;

        public PostRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Post>> GetAllForCommunityAsync()
        {
            return await _context.Posts
                .Include(p => p.User).ThenInclude(u => u.CustomerProfile)
                .Include(p => p.User).ThenInclude(u => u.BusinessProfile)
                .Include(p => p.PostLikes)
                .Include(p => p.PostComments)
                .Where(p => !p.IsDeleted && p.Status == 1)
                .OrderByDescending(p => p.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Post>> GetAllPostsAsync()
        {
            return await _context.Posts
                .Include(p => p.User).ThenInclude(u => u.CustomerProfile)
                .Include(p => p.User).ThenInclude(u => u.BusinessProfile)
                .Include(p => p.PostLikes)
                .Include(p => p.PostComments)
                .Where(p => !p.IsDeleted && p.Status == 1)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Post?> GetByIdAsync(int id)
        {
            return await _context.Posts
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }
        public async Task<Post?> GetByIdForAdminAsync(int id)
        {
            return await _context.Posts
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Post post)
        {
            if (post.CreatedAt == default)
                post.CreatedAt = DateTime.Now;

            post.Status = 1;
            post.IsActive = true;
            post.IsDeleted = false;

            await _context.Posts.AddAsync(post);
        }

        public void Update(Post post)
        {
            _context.Posts.Update(post);
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var post = await _context.Posts.FindAsync(id);

            if (post == null || post.IsDeleted)
                return false;

            post.IsDeleted = true;
            post.UpdatedAt = DateTime.Now;

            _context.Posts.Update(post);
            return true;
        }

        public async Task<bool> ToggleLikeAsync(int postId, int userId)
        {
            var post = await _context.Posts
                .FirstOrDefaultAsync(p => p.Id == postId && !p.IsDeleted && p.Status == 1);

            if (post == null)
                return false;

            var existingLike = await _context.PostLikes
                .FirstOrDefaultAsync(x => x.PostId == postId && x.UserId == userId);

            if (existingLike != null)
            {
                _context.PostLikes.Remove(existingLike);
                post.LikeCount = Math.Max(0, post.LikeCount - 1);
            }
            else
            {
                await _context.PostLikes.AddAsync(new PostLike
                {
                    PostId = postId,
                    UserId = userId,
                    CreateAt = DateTime.Now
                });

                post.LikeCount += 1;
            }

            return true;
        }

        public async Task AddCommentAsync(PostComment comment)
        {
            comment.CreatedAt = DateTime.Now;
            await _context.PostComments.AddAsync(comment);
        }

        public async Task<bool> DeleteCommentAsync(int commentId, int userId)
        {
            var comment = await _context.PostComments.FindAsync(commentId);

            if (comment == null || comment.UserId != userId)
                return false;

            _context.PostComments.Remove(comment);
            return true;
        }

        public async Task<IEnumerable<PostComment>> GetCommentsByPostIdAsync(int postId)
        {
            return await _context.PostComments
                .Include(c => c.Users).ThenInclude(u => u.CustomerProfile)
                .Include(c => c.Users).ThenInclude(u => u.BusinessProfile)
                .Where(c => c.PostId == postId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<PostSummaryDTO> GetPostStatsAsync()
        {
            var query = _context.Posts.AsNoTracking();

            return new PostSummaryDTO
            {
                TotalPosts = await query.CountAsync(),
                SystemPosts = await query.CountAsync(p => p.User.Role == 1),
                UserPosts = await query.CountAsync(p => p.User.Role != 1 && !p.IsDeleted),
                DeletedPosts = await query.CountAsync(p => p.IsDeleted),
                PostsToday = await query.CountAsync(p => p.CreatedAt > DateTime.Today)
            };
        }

        public async Task<(IEnumerable<Post> Items, int TotalCount)> GetPostsForAdminAsync(
            int pageNumber,
            int pageSize,
            int? roleId = null,
            int? status = null)
        {
            var query = _context.Posts.AsNoTracking().AsQueryable();

            if (roleId.HasValue)
                query = query.Where(p => p.User.Role == roleId);

            if (status.HasValue)
                query = query.Where(p => p.Status == status);

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        // lấy ds post cho admin 
        public async Task<List<PostDTO>> GetAllPostsForAdminAsync(string? search = null)
        {
            var query = _context.Posts
                .Include(p => p.User).ThenInclude(u => u.BusinessProfile)
                .Include(p => p.User).ThenInclude(u => u.CustomerProfile)
                .Include(p => p.PostLikes)
                .Include(p => p.PostComments)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Title.Contains(search) ||
                    p.Content.Contains(search) ||
                    p.Id.ToString().Contains(search));
            }

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Select(p => new PostDTO
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    Title = p.Title,
                    Content = p.Content,
                    PostImage = p.PostImage,
                    PostVideo = p.PostVideo,
                    FullAddress = p.FullAddress,
                    ProvinceId = p.ProvinceId,
                    DistrictId = p.DistrictId,

                    UserName = p.User.CustomerProfile != null
                        ? p.User.CustomerProfile.FullName
                        : p.User.BusinessProfile != null
                            ? p.User.BusinessProfile.BusinessName
                            : p.User.Email,

                    UserAvatar = p.User.CustomerProfile != null
                        ? p.User.CustomerProfile.Avatar
                        : p.User.BusinessProfile != null
                            ? p.User.BusinessProfile.BusinessAvatar
                            : "",

                    UserRole = p.User.Role,

                    LikeCount = p.PostLikes.Count(),
                    CommentCount = p.PostComments.Count(),

                    IsLikedByMe = false,

                    CreatedAt = p.CreatedAt,
                    IsDeleted = p.IsDeleted
                })
                .ToListAsync();
        }
        // ham lay ds cho user
        public async Task<PagedResult<PostDTO>> GetActivePostAsync(
            DateTime? cursor,
            int pageSize,
            int userId)
        {
            var query = _context.Posts
                .Include(p => p.User).ThenInclude(u => u.BusinessProfile)
                .Include(p => p.User).ThenInclude(u => u.CustomerProfile)
                .Include(p => p.PostLikes)
                .Include(p => p.PostComments)
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.Status == 1);

            var totalCount = await query.CountAsync();

            if (cursor.HasValue)
            {
                query = query.Where(p => p.CreatedAt < cursor.Value);
            }

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Take(pageSize + 1)
                .Select(p => new PostDTO
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    Title = p.Title,
                    Content = p.Content,
                    PostImage = p.PostImage,
                    PostVideo = p.PostVideo,
                    FullAddress = p.FullAddress,
                    ProvinceId = p.ProvinceId,
                    DistrictId = p.DistrictId,

                    UserName = p.User.CustomerProfile != null
                        ? p.User.CustomerProfile.FullName
                        : p.User.BusinessProfile != null
                            ? p.User.BusinessProfile.BusinessName
                            : p.User.Email,

                    UserAvatar = p.User.CustomerProfile != null
                        ? p.User.CustomerProfile.Avatar
                        : p.User.BusinessProfile != null
                            ? p.User.BusinessProfile.BusinessAvatar
                            : "",

                    UserRole = p.User.Role,

                    LikeCount = p.PostLikes.Count(),
                    CommentCount = p.PostComments.Count(),

                    IsLikedByMe = userId > 0 &&
                                  p.PostLikes.Any(l => l.UserId == userId),

                    CreatedAt = p.CreatedAt,
                    IsDeleted = p.IsDeleted
                })
                .ToListAsync();

            var hasNextPage = items.Count > pageSize;

            if (hasNextPage)
                items.RemoveAt(pageSize);

            return new PagedResult<PostDTO>
            {
                Items = items,
                NextCursor = items.LastOrDefault()?.CreatedAt,
                HasNextPage = hasNextPage,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<PostDTO>> SearchActivePostsAsync(
            string keyword,
            DateTime? cursor,
            int pageSize,
            int userId)
        {
            var k = keyword.Trim().ToLower();

            var query = _context.Posts
                .Include(p => p.User).ThenInclude(u => u.CustomerProfile)
                .Include(p => p.User).ThenInclude(u => u.BusinessProfile)
                .Include(p => p.PostLikes)
                .Include(p => p.PostComments)
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.Status == 1);

            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(p =>
                    p.Title.ToLower().Contains(k) ||
                    (p.FullAddress != null && p.FullAddress.ToLower().Contains(k)) ||
                    (p.User.CustomerProfile != null &&
                     p.User.CustomerProfile.FullName.ToLower().Contains(k)) ||
                    (p.User.BusinessProfile != null &&
                     p.User.BusinessProfile.BusinessName.ToLower().Contains(k))
                );
            }

            var totalCount = await query.CountAsync();

            if (cursor.HasValue)
            {
                query = query.Where(p => p.CreatedAt < cursor.Value);
            }

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Take(pageSize + 1)
                .Select(p => new PostDTO
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    Title = p.Title,
                    Content = p.Content,
                    PostImage = p.PostImage,
                    PostVideo = p.PostVideo,
                    FullAddress = p.FullAddress,
                    ProvinceId = p.ProvinceId,
                    DistrictId = p.DistrictId,

                    UserName = p.User.CustomerProfile != null
                        ? p.User.CustomerProfile.FullName
                        : p.User.BusinessProfile != null
                            ? p.User.BusinessProfile.BusinessName
                            : p.User.Email,

                    UserAvatar = p.User.CustomerProfile != null
                        ? p.User.CustomerProfile.Avatar
                        : p.User.BusinessProfile != null
                            ? p.User.BusinessProfile.BusinessAvatar
                            : "",

                    UserRole = p.User.Role,

                    LikeCount = p.PostLikes.Count(),
                    CommentCount = p.PostComments.Count(),

                    IsLikedByMe = userId > 0 &&
                                  p.PostLikes.Any(l => l.UserId == userId),

                    CreatedAt = p.CreatedAt,
                    IsDeleted = p.IsDeleted
                })
                .ToListAsync();

            var hasNextPage = items.Count > pageSize;

            if (hasNextPage)
                items.RemoveAt(pageSize);

            return new PagedResult<PostDTO>
            {
                Items = items,
                NextCursor = items.LastOrDefault()?.CreatedAt,
                HasNextPage = hasNextPage,
                TotalCount = totalCount
            };
        }
    }
}