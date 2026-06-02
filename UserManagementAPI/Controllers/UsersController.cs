using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("users")]
public sealed partial class UsersController : ControllerBase {
	private readonly UserDbContext dbContext;
	private readonly IUserRequestValidator requestValidator;

	public UsersController(UserDbContext dbContext, IUserRequestValidator requestValidator)	{
		this.dbContext = dbContext;
		this.requestValidator = requestValidator;
	}
}
