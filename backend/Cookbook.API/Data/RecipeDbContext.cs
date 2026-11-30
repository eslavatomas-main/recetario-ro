using Cookbook.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.API.Data;

public class RecipeDbContext(DbContextOptions<RecipeDbContext> options): DbContext(options)
{
	public DbSet<Recipe> Recipes => Set<Recipe>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.HasDefaultSchema("app");
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecipeDbContext).Assembly);
		base.OnModelCreating(modelBuilder);
	}
}