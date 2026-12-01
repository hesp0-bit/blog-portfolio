using BlogApi.Dtos;
using BlogApi.Models;

namespace BlogApi.Services;

public interface IPostService
{
    Task<List<Post>> GetAllAsync(bool isAdmin);
    Task<Post?> GetByIdAsync(int id, bool isAdmin);
    Task<Post?> GetBySlugAsync(string slug, bool isAdmin);
    Task<Post> CreateAsync(PostRequest request);
    Task<bool> UpdateAsync(int id, PostRequest request);
    Task<bool> DeleteAsync(int id);
}