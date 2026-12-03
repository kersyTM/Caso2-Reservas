namespace Reservas.Web.Seguridad;

public class AppInstance
{
    public string Id { get; } = Guid.NewGuid().ToString("N");
}