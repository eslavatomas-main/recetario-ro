using Cookbook.API.DTOs;
using Cookbook.API.Services;

namespace Cookbook.API.Endpoints;

public static class RecipeEndpoints
{
	public static void MapRecipeEndpoints(this IEndpointRouteBuilder routeBuilder)
	{
		var group = routeBuilder.MapGroup("/api/recipes").WithTags("Recipes");

		group.MapPost("/", async (IRecipeService service, CreateRecipeDto command) =>
		{
			var recipe = await service.CreateRecipeAsync(command);
			return TypedResults.Created($"/api/recipes/{recipe.Id}", recipe);
		});

		group.MapGet("/", async (IRecipeService service) =>
		{
			var recipes = await service.GetAllRecipesAsync();

			return TypedResults.Ok(recipes);
		});

		group.MapGet("/{Id}", async (IRecipeService service, Guid Id) =>
		{
			var recipe = await service.GetRecipeByIdAsync(Id);

			return recipe is null
				   ? (IResult)TypedResults.NotFound(new {Message = $"Recipe with ID {Id} was not found"})
				   : TypedResults.Ok(recipe);
		});

		group.MapPut("/{id}", async (IRecipeService service, Guid Id, UpdateRecipeDto command) =>
		{
			await service.UpdateRecipeAsync(Id, command);
			return TypedResults.NoContent();
		});

		group.MapDelete("/{id}", async (IRecipeService service, Guid Id) =>
		{
			await service.DeleteRecipeAsync(Id);
			return TypedResults.NoContent();
		});
	}
}