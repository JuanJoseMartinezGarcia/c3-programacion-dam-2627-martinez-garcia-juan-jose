namespace actividad_4_5;

public class Cliente : Contacto
{
    public string FormaPago { get; set; }
    public bool AplicaIVA { get; set; }

    public override string ObtenerInfo()
    {
        return $"{base.ObtenerInfo()}, Forma de pago: {FormaPago}";
    }
}