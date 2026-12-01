using BlogApi.Data;
using BlogApi.Dtos;
using BlogApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Services;

public class PostService : IPostService
{
    private readonly BlogDbContext _context;
    public PostService(BlogDbContext context)
    {
        _context = context;
    }

    private IQueryable<Post> VisiblePosts(bool isAdmin)
    {
        var query = _context.Posts.AsQueryable();

        if(!isAdmin)
            query = query.Where(p => p.IsPublished);

        return query;
    }

    public Task<List<Post>> GetAllAsync(bool isAdmin)
    {
        return VisiblePosts(isAdmin).OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public Task<Post?> GetByIdAsync(int id, bool isAdmin)
    {
        return VisiblePosts(isAdmin).FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task<Post?> GetBySlugAsync(string slug, bool isAdmin)
    {
        return VisiblePosts(isAdmin).FirstOrDefaultAsync(p => p.Slug == slug);
    }

    public async Task<Post> CreateAsync(PostRequest request)
    {
        var counter = 1;
        var post = new Post
        {
            Title = request.Title,
            Content = request.Content,
            IsPublished = request.IsPublished,
            CreatedAt = DateTime.UtcNow,
            Slug = SlugGenerator.Generate(request.Title)
        };

        var baseSlug = post.Slug;
        var candidate = baseSlug;

        while (await _context.Posts.AnyAsync(p => p.Slug == candidate))
        {
            candidate = $"{baseSlug}-{counter}";
            counter++;  
        }

        post.Slug = candidate;
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
        return post;
    }

    public async Task<bool> UpdateAsync(int id, PostRequest request)
    {
        var post = await _context.Posts.FindAsync(id);

        if (post is null)
        {
            return false;
        }

        post.Title = request.Title;
        post.Content = request.Content;
        post.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var post = await _context.Posts.FindAsync(id);

        if (post is null)
        {
            return false;
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        return true;
    }
}