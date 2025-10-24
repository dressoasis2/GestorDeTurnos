namespace GestorDeTurnos.Web.Data.Entities;

public class TiposDeTurno
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    
    public TiposDeTurno(string nombre)
    {
        Id = Guid.NewGuid();
        Nombre = nombre.ToLower().Trim();
    }
}