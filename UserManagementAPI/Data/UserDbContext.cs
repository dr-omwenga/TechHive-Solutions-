using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Models;

namespace UserManagementAPI.Data;

public sealed class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
{
	public DbSet<User> Users => Set<User>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<User>(entity =>
		{
			entity.HasKey(user => user.Id);
			entity.Property(user => user.Name).HasMaxLength(100).IsRequired();
			entity.Property(user => user.Email).HasMaxLength(150).IsRequired();
			entity.Property(user => user.Department).HasMaxLength(100).IsRequired();
			entity.Property(user => user.JobTitle).HasMaxLength(100).IsRequired();
			entity.HasIndex(user => user.Email).IsUnique();
		});
	}
}