using Application.Interfaces;
using LocalTourism.Application.DTOs;
using LocalTourism.Application.DTOs.Post;
using LocalTourism.Domain.DTOs;
using LocalTourism.Domain.DTOs.Post;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPostRepository _postRepository;
        private readonly ICloudinaryService _cloudinaryService;

        public PostController(
            IUnitOfWork unitOfWork,
            IPostRepository postRepository,
            ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _postRepository = postRepository;
            _cloudinaryService = cloudinaryService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("UserId")?.Value;

            return string.IsNullOrEmpty(userIdClaim) ? 0 : int.Parse(userIdClaim);
        }

        [HttpGet("community")]
        [Authorize]
        public async Task<IActionResult> GetCommunityPosts()
        {
            int currentUserId = GetCurrentUserId();

            var posts = await _postRepository.GetAllForCommunityAsync();

            var postDtos = posts.Select(p => new PostDTO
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

                UserName = p.User.CustomerProfile?.FullName
                           ?? p.User.BusinessProfile?.BusinessName
                           ?? p.User.Email,

                UserAvatar = p.User.CustomerProfile?.Avatar
                             ?? p.User.BusinessProfile?.BusinessAvatar
                             ?? "",

                UserRole = p.User.Role,

                LikeCount = p.PostLikes?.Count ?? 0,
                CommentCount = p.PostComments?.Count() ?? 0,

                IsLikedByMe = currentUserId > 0 &&
                              p.PostLikes != null &&
                              p.PostLikes.Any(l => l.UserId == currentUserId),

                CreatedAt = p.CreatedAt,
                IsDeleted = p.IsDeleted
            }).ToList();

            return Ok(postDtos);
        }

        [HttpPost]
        [DisableRequestSizeLimit]
        [Authorize]
        public async Task<IActionResult> Create([FromForm] PostCreateDTO dto)
        {
            try
            {
                int userId = GetCurrentUserId();

                if (userId <= 0)
                    return Unauthorized("Không tìm thấy thông tin người dùng. Vui lòng đăng nhập lại.");

                var finalImageUrls = new List<string>();
                var finalVideoUrls = new List<string>();

                if (dto.Files != null && dto.Files.Count > 0)
                {
                    var uploadTasks = dto.Files.Select(async file =>
                    {
                        bool isVideo = file.ContentType.Contains("video");

                        string url = isVideo
                            ? await _cloudinaryService.UploadVideoAsync(file)
                            : await _cloudinaryService.UploadImageAsync(file);

                        return new { IsVideo = isVideo, Url = url };
                    }).ToList();

                    var results = await Task.WhenAll(uploadTasks);

                    finalImageUrls = results
                        .Where(r => !r.IsVideo && !string.IsNullOrEmpty(r.Url))
                        .Select(r => r.Url)
                        .ToList();

                    finalVideoUrls = results
                        .Where(r => r.IsVideo && !string.IsNullOrEmpty(r.Url))
                        .Select(r => r.Url)
                        .ToList();
                }

                var post = new Post
                {
                    UserId = userId,
                    Title = dto.Title,
                    Content = dto.Content,
                    FullAddress = dto.FullAddress,
                    ProvinceId = dto.ProvinceId ?? 0,
                    DistrictId = dto.DistrictId ?? 0,
                    PostImage = string.Join(",", finalImageUrls),
                    PostVideo = string.Join(",", finalVideoUrls),
                    CreatedAt = DateTime.Now,
                    Status = 1,
                    IsDeleted = false
                };

                await _postRepository.AddAsync(post);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Đăng bài thành công",
                    data = post
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdatePost(int id, [FromBody] PostUpdateDTO dto)
        {
            int userId = GetCurrentUserId();

            if (userId <= 0)
                return Unauthorized("Vui lòng đăng nhập");

            var post = await _postRepository.GetByIdAsync(id);

            if (post == null || post.IsDeleted)
                return NotFound("Không tìm thấy bài viết");

            if (post.UserId != userId)
                return Forbid("Bạn không có quyền sửa bài viết này");

            post.Title = dto.Title;
            post.Content = dto.Content;
            post.FullAddress = dto.FullAddress;
            post.ProvinceId = dto.ProvinceId ?? post.ProvinceId;
            post.DistrictId = dto.DistrictId ?? post.DistrictId;
            post.UpdatedAt = DateTime.Now;

            _postRepository.Update(post);
            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                success = true,
                message = "Cập nhật bài viết thành công"
            });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetCurrentUserId();

            if (userId <= 0)
                return Unauthorized("Vui lòng đăng nhập");

            var post = await _postRepository.GetByIdAsync(id);

            if (post == null || post.IsDeleted)
                return NotFound("Không tìm thấy bài viết");

            if (post.UserId != userId)
                return Forbid("Bạn không có quyền xóa bài viết này");

            await _postRepository.SoftDeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                success = true,
                message = "Đã xóa bài viết"
            });
        }

        [HttpPost("toggle-like/{postId}")]
        [Authorize]
        public async Task<IActionResult> ToggleLike(int postId)
        {
            int userId = GetCurrentUserId();

            if (userId <= 0)
                return Unauthorized("Không tìm thấy UserId");

            var result = await _unitOfWork.Posts.ToggleLikeAsync(postId, userId);

            if (!result)
                return NotFound("Không tìm thấy bài viết");

            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                success = true,
                message = "Cập nhật like thành công"
            });
        }

        [HttpPost("{id}/comment")]
        [Authorize]
        public async Task<IActionResult> Comment(int id, [FromBody] CommentCreateDTO dto)
        {
            int userId = GetCurrentUserId();

            if (userId <= 0)
                return Unauthorized();

            var comment = new PostComment
            {
                PostId = id,
                UserId = userId,
                Content = dto.Content,
                ParentId = dto.ParentId,
                CreatedAt = DateTime.Now
            };

            await _postRepository.AddCommentAsync(comment);
            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                success = true,
                message = "Bình luận thành công",
                data = comment.Id
            });
        }

        [HttpDelete("comment/{commentId}")]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            int userId = GetCurrentUserId();

            if (userId <= 0)
                return Unauthorized();

            var result = await _postRepository.DeleteCommentAsync(commentId, userId);

            if (!result)
                return BadRequest("Không thể xóa bình luận");

            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                success = true,
                message = "Đã xóa bình luận"
            });
        }

        [HttpGet("{id}/comments")]
        [AllowAnonymous]
        public async Task<IActionResult> GetComments(int id)
        {
            var comments = await _postRepository.GetCommentsByPostIdAsync(id);

            var allCommentDtos = comments.Select(c => new CommentPostDTO
            {
                Id = c.Id,
                PostId = c.PostId,
                UserId = c.UserId,
                UserRole = c.Users.Role,
                ParentId = c.ParentId,
                Content = c.Content,
                CreatedAt = c.CreatedAt,

                UserName = c.Users.CustomerProfile?.FullName
                           ?? c.Users.BusinessProfile?.BusinessName
                           ?? c.Users.Email,

                UserAvatar = c.Users.CustomerProfile?.Avatar
                             ?? c.Users.BusinessProfile?.BusinessAvatar
                             ?? ""
            }).ToList();

            var commentLookup = allCommentDtos.ToDictionary(c => c.Id);
            var rootComments = new List<CommentPostDTO>();

            foreach (var comment in allCommentDtos)
            {
                if (comment.ParentId == null || comment.ParentId == 0)
                {
                    rootComments.Add(comment);
                }
                else if (commentLookup.ContainsKey(comment.ParentId.Value))
                {
                    commentLookup[comment.ParentId.Value].Replies.Add(comment);
                }
            }

            return Ok(rootComments);
        }
        [HttpPut("admin/{id}/block")]
        public async Task<IActionResult> BlockPost(int id)
        {
            var post = await _postRepository.GetByIdForAdminAsync(id);

            if (post == null)
                return NotFound();

            post.IsDeleted = true;

            await _unitOfWork.CompleteAsync();

            return Ok();
        }

        [HttpPut("admin/{id}/unblock")]
        public async Task<IActionResult> UnblockPost(int id)
        {
            var post = await _postRepository.GetByIdForAdminAsync(id);

            if (post == null)
                return NotFound();

            post.IsDeleted = false;

            await _unitOfWork.CompleteAsync();

            return Ok();
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<PagedResult<PostDTO>>> GetPosts(
            [FromQuery] DateTime? cursor,
            [FromQuery] int pageSize = 10)
        {
            int userId = GetCurrentUserId();

            if (userId <= 0)
                return Unauthorized("Không tìm thấy UserId");


            var result = await _postRepository.GetActivePostAsync(cursor, pageSize, userId);

            return Ok(result);
        }
        [HttpGet("admin-community")]
        //[Authorize]
        public async Task<IActionResult> GetPostsForAdmin(string? search = null)
        {
            var posts = await _postRepository.GetAllPostsForAdminAsync(search);

            return Ok(posts);
        }

        [HttpGet("search")]
        [Authorize]
        public async Task<IActionResult> SearchPosts(
            [FromQuery] string? keyword,
            [FromQuery] DateTime? cursor,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                int userId = GetCurrentUserId();

                if (userId <= 0)
                    return Unauthorized("Không tìm thấy UserId");

                var result = await _postRepository.SearchActivePostsAsync(
                    keyword ?? "",
                    cursor,
                    pageSize,
                    userId
                );

                if (result == null || !result.Items.Any())
                {
                    return Ok(new
                    {
                        message = "Không tìm thấy bài viết nào phù hợp",
                        items = new List<PostDTO>(),
                        hasNextPage = false,
                        totalCount = 0
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }
    }
}