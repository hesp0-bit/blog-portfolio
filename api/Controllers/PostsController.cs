using BlogApi.Dtos;
using BlogApi.Models;
using BlogApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;

    public PostsController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<Post>>> GetAll()
    {
        return await _postService.GetAllAsync(User.IsInRole("Admin"));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<Post>> GetById(int id)
    {
        var post = await _postService.GetByIdAsync(id, User.IsInRole("Admin"));

        if (post is null)
            return NotFound();

        return post;
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<Post>> GetBySlug(string slug)
    {   
        var post = await _postService.GetBySlugAsync(slug, User.IsInRole("Admin"));

        if (post is null)
            return NotFound();

        return post;
    }   

    [HttpPost]
    public async Task<ActionResult<Post>> CreatePost(PostRequest request)
    {
        var post = await _postService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> EditPost(int id, PostRequest request)
    {
        return await _postService.UpdateAsync(id, request) 
            ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeletePost(int id)
    {
        return await _postService.DeleteAsync(id)
            ? NoContent() : NotFound();
    }
}