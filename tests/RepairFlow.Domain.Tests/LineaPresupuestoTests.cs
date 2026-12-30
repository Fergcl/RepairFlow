namespace RepairFlow.Domain.Tests;

public class LineaPresupuestoTests
{
    [Fact]
    public void Importe_ConCantidadYPrecio_LosMultiplica()
    {
        var linea = new LineaPresupuesto(TipoLinea.Neumatico, "Neumático 195/65 R16 91H Marca A", 2, 45m);

        decimal total = linea.Importe;

        Assert.Equal(90m, total);
    }

    [Fact]
    public void Crear_ConCantidadCero_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            new LineaPresupuesto(TipoLinea.Neumatico, "Neumático Marca A", 0, 45m));
    }

    [Fact]
    public void Crear_ConPrecioMenorACero_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            new LineaPresupuesto(TipoLinea.Neumatico, "Neumático Marca A", 2, -10m));
    }

    [Fact]
    public void Crear_ConDescripcionVacia_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            new LineaPresupuesto(TipoLinea.Neumatico, "", 2, 15m));
    }

    [Fact]
    public void Crear_ConPrecioCero_EsValido()
    {
        var linea = new LineaPresupuesto(TipoLinea.Neumatico, "Neumático Marca A", 2, 0m);

        Assert.Equal(0m, linea.Importe);
    }
}