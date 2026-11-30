using System.Runtime.CompilerServices;

namespace Cookbook.API.Models;

public sealed class Recipe: EntityBase
{
	public string? Title {get; private set;}
	public string? Description {get; private set;}
	public string?  Category {get; private set;}

	private Recipe() // parameter-less constructor for ORM reasons
	{
		this.Title = string.Empty;
		this.Description = string.Empty;
		this.Category = string.Empty;
	}


	private Recipe(string title, string description, string category)
	{
		this.Title = title;
		this.Description = description;
		this.Category = category;
	}


	public static Recipe Create(string title, string description, string category)
	{
		ValidateInputs(title, description, category);

		return new Recipe(title, description, category);
	}


	public void Update(string title, string description, string category)
	{
		ValidateInputs(title, description, category);

		this.Title = title;
		this.Description = description;
		this.Category = category;
	}
	

	private static void ValidateInputs(string title, string description, string category)
	{
		if (string.IsNullOrWhiteSpace(title))
		{
			throw new ArgumentException("Recipe title cannot be null or empty", nameof(title));
		}

		if (string.IsNullOrWhiteSpace(description))
		{
			throw new ArgumentException("Recipe description cannot be null or empty", nameof(description));
		}

		if (string.IsNullOrWhiteSpace(category))
		{
			throw new ArgumentException("Recipe category cannot be null or empty", nameof(category));
		}
	}
}