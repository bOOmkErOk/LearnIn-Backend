using LearnIn.Application.Features.Users.BecomeTeacher;
using LearnIn.Application.Features.Users.UpdateAvatar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Path = System.IO.Path;

namespace LearnIn.Api.Projection.Controllers.Users;

[Authorize]
public class UsersController : BaseController
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("become-teacher")]
    public async Task<IActionResult> BecomeTeacher()
    {
        var userId = GetCurrentUserId();

        var command = new BecomeTeacherCommand(userId);

        var result = await _mediator.Send(command);

        return result.IsSuccess ? Ok(result.Value) : StatusCode(result.Error!.Status, result.Error);
    }
    
    [HttpPost("upload-avatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile? avatar)
    {
        if (avatar == null || avatar.Length == 0)
            return BadRequest("No file uploaded");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var extension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return BadRequest("Only PNG, JPG, and WebP images are allowed.");

        var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");
        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var fullFilePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(fullFilePath, FileMode.Create);
        await avatar.CopyToAsync(stream);

        var url = $"{Request.Scheme}://{Request.Host}/uploads/avatars/{fileName}";

        var userId = GetCurrentUserId();
        var result = await _mediator.Send(new UpdateUserAvatarCommand(userId, url));

        return result.IsSuccess
            ? Ok(new { url = result.Value })
            : StatusCode(result.Error!.Status, result.Error);
    }
    
}