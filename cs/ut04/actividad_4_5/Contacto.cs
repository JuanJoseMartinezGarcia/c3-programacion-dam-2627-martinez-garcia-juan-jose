namespace actividad_4_5;

public class Contacto
{
    public string Nombre { get; set; }
    public string Dni { get; set; }
    public string Telefono { get; set; }

    public virtual string ObtenerInfo()
    {
        return $"Nombre: {Nombre}, Teléfono: {Telefono}";
    }
}