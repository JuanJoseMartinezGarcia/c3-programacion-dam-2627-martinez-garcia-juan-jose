namespace actividad_4_3;
public class CuentaBancaria3
{
    public string Titular { get; set; } // nombre del titular de la cuenta

    public double Saldo { get; private set; } // saldo (importe económico) de la cuenta

    public void MostrarSaldo()
    {
        //AYUDA, cuando lo tengas todo tendrás que poner esto: $"{titular}, tienes {saldo} €"
        Console.WriteLine($"{Titular}, tienes {Saldo} €"); 
    }   
    //Ingresar una cantidad
    public void Ingresar(double cantidad)
    {
        Saldo += cantidad;
    }
    //Retirar una cantidad
    public double Retirar(double cantidad)
    {
        Saldo -= cantidad;
        return Saldo;
    }

}