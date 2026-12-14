namespace actividad_4_2;

public class Vector2D2
{
  private double _x;
  private double _y;

  public double X
  {
    get { return _x; }
    set { _x = value; }
  }

  public double Y
  {
    get { return _y; }
    set { _y = value; }
  }

  public double ObtenerModulo()
  {
    return Math.Sqrt(X * X + Y * Y);
  }

  public void Invertir()
  {
    X = -X;
    Y = -Y;
  }
}