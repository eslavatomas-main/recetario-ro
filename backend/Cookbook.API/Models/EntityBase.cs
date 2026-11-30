namespace Cookbook.API.Models;

// Clase base para cada entidad de la aplicación
public abstract class EntityBase
{
	public Guid Id {get; private init;} = Guid.NewGuid();
	public DateTimeOffset Created {get; private set;} = DateTimeOffset.UtcNow;
	public DateTimeOffset LastModified {get; private set;} = DateTimeOffset.UtcNow;
	
	public void UpdateLastModified()
	{
		this.LastModified = DateTimeOffset.UtcNow;
	}
}