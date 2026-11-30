using Cookbook.API.Data;
using Cookbook.API.DTOs;
using Cookbook.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.API.Services;

public class RecipeService : IRecipeService
{
	private readonly RecipeDbContext _dbContext;

	private readonly ILogger<RecipeService> _logger;

	public RecipeService(RecipeDbContext dbContext, ILogger<RecipeService> logger)
	{
		this._dbContext = dbContext;
		this._logger = logger;
	}

	// Para POST
	public async Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto command)
	{
		var recipe = Recipe.Create(command.Title, command.Description, command.Category);

		await this._dbContext.Recipes.AddAsync(recipe);
		await this._dbContext.SaveChangesAsync();

		return new RecipeDto(recipe.Id,
							 recipe.Title,
							 recipe.Description,
							 recipe.Category);
	}

	// Para GET /
	public async Task<IEnumerable<RecipeDto>> GetAllRecipesAsync()
	{
		return await this._dbContext.Recipes
							.AsNoTracking()
							.Select(recipe => new RecipeDto(
								recipe.Id,
								recipe.Title,
								recipe.Description,
								recipe.Category
							))
							.ToListAsync();
	}

	// Para GET /{id}
	public async Task<RecipeDto?> GetRecipeByIdAsync(Guid Id)
	{
		var recipe = await this._dbContext.Recipes
								.AsNoTracking()
								.FirstOrDefaultAsync(r => r.Id == Id);

		if (recipe is null)
		{
			return null;
		}

		return new RecipeDto(
			recipe.Id,
			recipe.Title,
			recipe.Description,
			recipe.Category
		);
	}

	// Para PUT /{id}
	public async Task UpdateRecipeAsync(Guid Id, UpdateRecipeDto command)
	{
		var recipe = await this._dbContext.Recipes.FindAsync(Id) 
								?? throw new ArgumentNullException($"Invalid Recipe Id");
		recipe.Update(command.Title, command.Description, command.Category);
		await this._dbContext.SaveChangesAsync();
	}

	// Para DELETE /{id}
	public async Task DeleteRecipeAsync(Guid Id)
	{
		var recipe = await this._dbContext.Recipes.FindAsync(Id);

		if (recipe is not null)
		{
			_dbContext.Recipes.Remove(recipe);
			await _dbContext.SaveChangesAsync();
		}
	}
}