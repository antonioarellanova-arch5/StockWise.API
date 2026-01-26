using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockWise.API.Extensions;
using StockWise.API.Filters;
using StockWise.Application.DTOs.User;
using StockWise.Application.Interfaces;

namespace StockWise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Retrieves all users. 
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<UserDto>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// Retrieves the user with the specified unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user to retrieve. Must be a positive integer.</param>
    /// <returns>An <see cref="ActionResult{UserDto}"/> containing the user data if found; otherwise, a result indicating the
    /// error condition. Returns 200 OK with the user data if successful, 400 Bad Request if the identifier is invalid,
    /// 404 Not Found if no user exists with the specified identifier, or 500 Internal Server Error for unexpected
    /// failures.</returns>
    [HttpGet("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<UserDto>> GetUserById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        return Ok(user);
    }

    /// <summary>
    /// Updates the details of an existing user with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user to update. Must be a positive integer.</param>
    /// <param name="updateDto">An object containing the updated user information. Cannot be null.</param>
    /// <returns>An <see cref="ActionResult{T}"/> containing the updated user details if the update is successful; otherwise, an
    /// error response indicating the reason for failure.</returns>
    [HttpPut("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<UserDto>> Update(int id, UserUpdateDto update)
    {
        var updateUser = await _userService.UpdateUserAsync(id, update);

        return Ok(updateUser);
    }

    /// <summary>
    /// Deletes the user with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user to delete. Must be a positive integer.</param>
    /// <returns>A response indicating the result of the delete operation. Returns 204 No Content if the user was successfully
    /// deleted; returns 400 Bad Request if the identifier is invalid; returns 404 Not Found if the user does not exist.</returns>
    [HttpDelete("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult> Delete(int id)
    {
        await _userService.DeleteUserAsync(id);

        return NoContent();
    }

}