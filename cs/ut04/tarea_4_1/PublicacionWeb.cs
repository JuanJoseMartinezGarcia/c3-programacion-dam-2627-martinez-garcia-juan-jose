public class PublicacionWeb : Publicacion
{
    public int Visitas {get; private set;}
    public PublicacionWeb(string titular, Agencia agencia)
    {
        Visitas = 0;
    }

}