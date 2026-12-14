namespace actividad_4_3;

public class Producto3
{
    public string Nombre { get; set; } // Descripción del producto

    private string _codigoBarras; //Código de barras del producto.
    public string CodigoBarras
    {
        get
        {
            return _codigoBarras;
        }
        set
        {
            if (value != null && value.Length > 20)
            {
                throw new Exception("El código de barras no puede contener más de 20 caracteres");
            }
            _codigoBarras = value;
        }
    }

    private int _existencias; // Número de unidades disponibles.
    public int Existencias
    {
        get
        {
            return _existencias;
        }
        set
        {
            if (value < 0)
            {
                throw new Exception("Las existencias no pueden tomar valores negativos");
            }
            _existencias = value;
        }
    }

    public double PrecioCoste { get; private set; } // Precio de coste por unidad.

    public double PrecioVenta { get; private set; } //Precio de venta por unidad.


    public void Comprar(int cantidad, double precio) // Incrementa Existencias en la cantidad indicada y establece PrecioCoste con el valor recibido en precio.
    {
        PrecioCoste = precio;
        Existencias += cantidad;
    }
    public double Vender(int cantidad) // Descuenta la cantidad indicada de Existencias y devuelve el importe total de la venta, calculado como cantidad * PrecioVenta.
    {
        Existencias -= cantidad;        
        return cantidad*PrecioVenta;
    }
    public void EstablecerMargen(double porcentaje) // Calcula y actualiza PrecioVenta aplicando el incremento porcentual indicado sobre el valor actual de PrecioCoste.
    {
        PrecioVenta = PrecioCoste * (1 + (porcentaje / 100));
    }
    
}