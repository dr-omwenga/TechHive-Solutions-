using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Models.Responses;

namespace UserManagementAPI.Services;

public interface IUserRequestValidator
{
	Dictionary<string, string[]>? Validate(string? name, string? email, string? department, string? jobTitle);

	Task<ApiConflictResponse?> GetDuplicateEmailConflictAsync(string email, int? excludedUserId = null, CancellationToken cancellationToken = default);

	ApiConflictResponse CreateDuplicateEmailConflict(string email);

	bool IsDuplicateEmailConstraintViolation(DbUpdateException exception);
}
