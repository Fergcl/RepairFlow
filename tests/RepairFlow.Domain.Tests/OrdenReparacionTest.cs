namespace RepairFlow.Domain.Tests;

public class OrdenReparacionTests
{
    [Fact]
    public void Nueva_Orden_EstaEnBorrador()
    {
        var orden = new OrdenReparacion();

        Assert.Equal(EstadoOrden.Borrador, orden.Estado);
    }

    [Fact]
    public void Enviar_DesdeBorrador_PasaAEnviada()
    {
        var orden = new OrdenReparacion();

        orden.Enviar();

        Assert.Equal(EstadoOrden.Enviada, orden.Estado);
    }

    [Fact]
    public void Enviar_YaEnviada_LanzaExcepcion()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();

        Assert.Throws<InvalidOperationException>(() => orden.Enviar());
    }
}