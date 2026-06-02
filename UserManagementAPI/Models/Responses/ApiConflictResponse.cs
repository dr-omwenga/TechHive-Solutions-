namespace UserManagementAPI.Models.Responses;

public sealed record ApiConflictResponse(string Code, string Message, Dictionary<string, string[]> Errors);
