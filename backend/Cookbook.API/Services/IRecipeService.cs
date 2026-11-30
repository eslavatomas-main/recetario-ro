using Cookbook.API.DTOs;

namespace Cookbook.API.Services;

public interface IRecipeService
{
	Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto command);

	Task<RecipeDto?> GetRecipeByIdAsync(Guid Id);

	Task<IEnumerable<RecipeDto>> GetAllRecipesAsync();

	Task UpdateRecipeAsync(Guid Id, UpdateRecipeDto command);

	Task DeleteRecipeAsync(Guid Id);
}