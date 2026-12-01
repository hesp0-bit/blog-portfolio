using BlogApi.Data;
using BlogApi.Dtos;
using BlogApi.Models;
using BlogApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PostsController : ControllerBase
{
    private readonly BlogDbContext _context;

    public PostsController(BlogDbContext context)
    {
        _context = context;
    }

    private IQueryable<Post> VisiblePosts()
    {
        var query = _context.Posts.AsQueryable();

        if(!User.IsInRole("Admin"))
            query = query.Where(p => p.IsPublished);

        return query;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<Post>>> GetAll()
    {
        return await VisiblePosts().OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<Post>> GetById(int id)
    {
        var post = await VisiblePosts().FirstOrDefaultAsync(p => p.Id == id);

        if (post is null)
            return NotFound();

        return post;
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<Post>> GetBySlug(string slug)
    {   
        var post = await VisiblePosts().FirstOrDefaultAsync(p => p.Slug == slug);

        if (post is null)
            return NotFound();

        return post;
    }   

    [HttpPost]
    public async Task<ActionResult<Post>> CreatePost(PostRequest request)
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

        return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> EditPost(int id, PostRequest request)
    {
        var post = await _context.Posts.FindAsync(id);

        if (post is null)
        {
            return NotFound();
        }

        post.Title = request.Title;
        post.Content = request.Content;
        post.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeletePost(int id)
    {
        var post = await _context.Posts.FindAsync(id);

        if (post is null)
        {
            return NotFound();
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}