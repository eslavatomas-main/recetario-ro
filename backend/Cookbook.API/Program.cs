using Cookbook.API.Data;
using Cookbook.API.Endpoints;
using Cookbook.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IRecipeService, RecipeService>();

builder.Services.AddDbContext<RecipeDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();

app.MapRecipeEndpoints();

app.Run();
