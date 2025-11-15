using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.DTOs;
using OrderManagement.API.Services;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class UsersController : ControllerBase
{
    private readonly IKeycloakUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IKeycloakUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    // GET: api/users/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(string id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserDto createUserDto)
    {
        var user = await _userService.CreateUserAsync(createUserDto);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // PUT: api/users/{id}/enabled
    [HttpPut("{id}/enabled")]
    public async Task<ActionResult> UpdateUserEnabledStatus(string id, [FromBody] bool enabled)
    {
        var result = await _userService.UpdateUserEnabledStatusAsync(id, enabled);
        if (!result)
            return NotFound();

        return NoContent();
    }

    // PUT: api/users/{id}/role
    [HttpPut("{id}/role")]
    public async Task<ActionResult> AssignRoleToUser(string id, [FromBody] UpdateUserRoleDto roleDto)
    {
        var result = await _userService.AssignRoleToUserAsync(id, roleDto.Role);
        if (!result)
            return NotFound();

        return NoContent();
    }

    // GET: api/users/{id}/roles
    [HttpGet("{id}/roles")]
    public async Task<ActionResult<IEnumerable<string>>> GetUserRoles(string id)
    {
        var roles = await _userService.GetUserRolesAsync(id);
        return Ok(roles);
    }
}
