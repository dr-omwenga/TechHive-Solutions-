using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

public sealed partial class UsersController
{
	[HttpGet]
	public async Task<ActionResult<IEnumerable<User>>> GetUsers()
	{
		var users = await dbContext.Users
			.AsNoTracking()
			.OrderBy(user => user.Id)
			.ToListAsync();

		return Ok(users);
	}
}
