public class Publicacion
{
    public string Titular{ get; private set;}
    public string Subtitulo
    {
        get
        { return subtitulo;
            
        }
        set
        {
            if(valor.Length > 200)
            {
                throw new ArgumentException[ subtitulo = valor];
            }
        }
    }

    public string Contenido;
    public double Coste {get; protected set;}

    public string Exportar(string formato)
    {
        if (formato == "txt") // texto sin formato
        {
            return Titular + "\r\n" + Subtitulo + "\r\n" + Contenido;
        }
        else if (formato == "xml") // formato XML
        {
            return $"<publicacion titular=\"{Titular}\" subtitulo=\"{Subtitulo}\">{Contenido}</publicacion>";
        }
        else if (formato == "html")
        {
            return Titular + Subtitulo + Contenido;       
        }
        else
        {
            throw new FormatException("Formato no soportado");
        }
    }

    private Agencia agencia;

public Publicacion (string titular, Agencia agencia)
    {
        Titular = titular;
        agencia = agencia;
        Subtitulo = subtitulo;
        Contenido = "";
        Coste = 0;
    }
}
