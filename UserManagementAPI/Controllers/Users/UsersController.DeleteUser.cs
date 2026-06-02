using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace UserManagementAPI.Controllers;

public sealed partial class UsersController
{
	[HttpDelete("{id:int}")]
	public async Task<IActionResult> DeleteUser(int id)
	{
		var user = await dbContext.Users.FirstOrDefaultAsync(existingUser => existingUser.Id == id);
		if (user is null)
		{
			return NotFound(new { message = $"User with ID {id} was not found." });
		}

		dbContext.Users.Remove(user);
		await dbContext.SaveChangesAsync();

		return NoContent();
	}
}
