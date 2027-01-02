namespace RepairFlow.Domain;

public class LineaPresupuesto
{
    public int Id { get; private set; }

    public TipoLinea Tipo { get; }

    public string Descripcion { get; }

    public int Cantidad { get; }

    public decimal PrecioUnitario { get; }

    public decimal Importe => Cantidad * PrecioUnitario;

    public LineaPresupuesto(TipoLinea tipo, string descripcion, int cantidad, decimal precioUnitario)
    {
        Tipo = tipo;

        if (String.IsNullOrWhiteSpace(descripcion))
        {
            throw new ArgumentException("La descripción no puede estar vacía o contener solo espacios");
        }
        Descripcion = descripcion;

        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad no puede ser menor o igual a 0");
        }
        Cantidad = cantidad;

        if (precioUnitario < 0)
        {
            throw new ArgumentException("El precio por unidad no puede ser menor a 0");
        }
        PrecioUnitario = precioUnitario;
    }
}