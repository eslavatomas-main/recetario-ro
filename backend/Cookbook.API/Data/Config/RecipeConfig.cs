using Cookbook.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cookbook.API.Data.Config;

// Configuración de la tabla 'Recipes' en la DB
public class RecipeConfig: IEntityTypeConfiguration<Recipe>
{
	public void Configure(EntityTypeBuilder<Recipe> builder)
	{
		// Table name
		builder.ToTable("Recipes");

		// PK
		builder.HasKey(r => r.Id);

		// Properties
		builder.Property(r => r.Title)
			   .IsRequired()
			   .HasMaxLength(25);
		
		builder.Property(r => r.Description)
			   .IsRequired()
			   .HasMaxLength(200);

		builder.Property(r => r.Category)
			   .IsRequired()
			   .HasMaxLength(25);
		
		builder.Property(r => r.Created)
			   .IsRequired()
			   .ValueGeneratedOnAdd();

		builder.Property(r => r.LastModified)
			   .IsRequired()
			   .ValueGeneratedOnUpdate();
		
		// index?
		builder.HasIndex(r => r.Title);

		// Query filters: creo que no van a hacer falta por ahora
	}
}