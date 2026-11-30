namespace Cookbook.API.DTOs;

public record RecipeDto(Guid Id, string Title, string Description, string Category);