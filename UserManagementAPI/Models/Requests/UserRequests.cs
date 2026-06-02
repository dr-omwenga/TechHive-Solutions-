namespace UserManagementAPI.Models.Requests;

public sealed record CreateUserRequest(string Name, string Email, string Department, string JobTitle);

public sealed record UpdateUserRequest(string Name, string Email, string Department, string JobTitle);
