using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Models;
using UserManagementAPI.Models.Requests;

namespace UserManagementAPI.Controllers;

public sealed partial class UsersController
{
	[HttpPut("{id:int}")]
	public async Task<ActionResult<User>> UpdateUser(int id, [FromBody] UpdateUserRequest request)
	{
		var user = await dbContext.Users.FirstOrDefaultAsync(existingUser => existingUser.Id == id);
		if (user is null)
		{
			return NotFound(new { message = $"User with ID {id} was not found." });
		}

		var validation = requestValidator.Validate(request.Name, request.Email, request.Department, request.JobTitle);
		if (validation is not null)
		{
			return BadRequest(new ValidationProblemDetails(validation));
		}

		var email = request.Email.Trim();
		var duplicateEmailConflict = await requestValidator.GetDuplicateEmailConflictAsync(email, id);
		if (duplicateEmailConflict is not null)
		{
			return Conflict(duplicateEmailConflict);
		}

		user.Name = request.Name.Trim();
		user.Email = email;
		user.Department = request.Department.Trim();
		user.JobTitle = request.JobTitle.Trim();

		try
		{
			await dbContext.SaveChangesAsync();
		}
		catch (DbUpdateException exception) when (requestValidator.IsDuplicateEmailConstraintViolation(exception))
		{
			return Conflict(requestValidator.CreateDuplicateEmailConflict(email));
		}

		return Ok(user);
	}
}
