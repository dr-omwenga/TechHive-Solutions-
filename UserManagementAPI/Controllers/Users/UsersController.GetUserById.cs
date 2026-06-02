using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

public sealed partial class UsersController
{
	[HttpGet("{id:int}")]
	public async Task<ActionResult<User>> GetUserById(int id)
	{
		var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(existingUser => existingUser.Id == id);
		if (user is null)
		{
			return NotFound(new { message = $"User with ID {id} was not found." });
		}

		return Ok(user);
	}
}
