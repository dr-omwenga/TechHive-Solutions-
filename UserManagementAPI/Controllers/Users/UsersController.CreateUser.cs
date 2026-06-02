using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Models;
using UserManagementAPI.Models.Requests;

namespace UserManagementAPI.Controllers;

public sealed partial class UsersController
{
	[HttpPost]
	public async Task<ActionResult<User>> CreateUser([FromBody] CreateUserRequest request)
	{
		var validation = requestValidator.Validate(request.Name, request.Email, request.Department, request.JobTitle);
		if (validation is not null)
		{
			return BadRequest(new ValidationProblemDetails(validation));
		}

		var email = request.Email.Trim();
		var duplicateEmailConflict = await requestValidator.GetDuplicateEmailConflictAsync(email);
		if (duplicateEmailConflict is not null)
		{
			return Conflict(duplicateEmailConflict);
		}

		var user = new User
		{
			Name = request.Name.Trim(),
			Email = email,
			Department = request.Department.Trim(),
			JobTitle = request.JobTitle.Trim()
		};

		try
		{
			dbContext.Users.Add(user);
			await dbContext.SaveChangesAsync();
		}
		catch (DbUpdateException exception) when (requestValidator.IsDuplicateEmailConstraintViolation(exception))
		{
			return Conflict(requestValidator.CreateDuplicateEmailConflict(email));
		}

		return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
	}
}
