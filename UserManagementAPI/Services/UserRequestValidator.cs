using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Models.Responses;

namespace UserManagementAPI.Services;

public sealed class UserRequestValidator(UserDbContext dbContext) : IUserRequestValidator
{
	private const int UniqueIndexViolationErrorNumber = 2601;
	private const int UniqueConstraintViolationErrorNumber = 2627;

	public Dictionary<string, string[]>? Validate(string? name, string? email, string? department, string? jobTitle)
	{
		var errors = new Dictionary<string, string[]>();

		if (string.IsNullOrWhiteSpace(name))
		{
			errors[nameof(name)] = ["Name is required."];
		}

		if (string.IsNullOrWhiteSpace(email))
		{
			errors[nameof(email)] = ["Email is required."];
		}

		if (string.IsNullOrWhiteSpace(department))
		{
			errors[nameof(department)] = ["Department is required."];
		}

		if (string.IsNullOrWhiteSpace(jobTitle))
		{
			errors[nameof(jobTitle)] = ["Job title is required."];
		}

		return errors.Count > 0 ? errors : null;
	}

	public async Task<ApiConflictResponse?> GetDuplicateEmailConflictAsync(string email, int? excludedUserId = null, CancellationToken cancellationToken = default)
	{
		var duplicateExists = await dbContext.Users
			.AnyAsync(user => user.Email == email && (!excludedUserId.HasValue || user.Id != excludedUserId.Value), cancellationToken);

		return duplicateExists ? CreateDuplicateEmailConflict(email) : null;
	}

	public ApiConflictResponse CreateDuplicateEmailConflict(string email)
	{
		return new ApiConflictResponse(
			"duplicate_email",
			$"A user with email '{email}' already exists.",
			new Dictionary<string, string[]>
			{
				["email"] = ["Email must be unique."]
			});
	}

	public bool IsDuplicateEmailConstraintViolation(DbUpdateException exception)
	{
		return exception.InnerException is SqlException sqlException
			&& (sqlException.Number == UniqueIndexViolationErrorNumber || sqlException.Number == UniqueConstraintViolationErrorNumber);
	}
}
