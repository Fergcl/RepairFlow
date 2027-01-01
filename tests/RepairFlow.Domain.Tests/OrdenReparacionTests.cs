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

    [Fact]
    public void PasarARevision_DesdeEnviada_PasaAEnRevision()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();

        orden.PasarARevision();

        Assert.Equal(EstadoOrden.EnRevision, orden.Estado);
    }

    [Fact]
    public void Aprobar_DesdeEnRevision_PasaAAprobada()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();

        orden.Aprobar();

        Assert.Equal(EstadoOrden.Aprobada, orden.Estado);
    }

    [Fact]
    public void Rechazar_DesdeEnRevision_PasaARechazada()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();

        orden.Rechazar();

        Assert.Equal(EstadoOrden.Rechazada, orden.Estado);
    }

    [Fact]
    public void Aprobar_DesdeBorrador_LanzaExcepcion()
    {
        var orden = new OrdenReparacion();

        Assert.Throws<InvalidOperationException>(() => orden.Aprobar());
    }

    [Fact]
    public void AprobarParcialmente_DesdeEnRevision_PasaAAprobadaParcialmente()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();

        orden.AprobarParcialmente();

        Assert.Equal(EstadoOrden.AprobadaParcial, orden.Estado);
    }

    [Fact]
    public void PedirInformacion_DesdeEnRevision_PasaAInfoSolicitada()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();

        orden.PedirInformacion();

        Assert.Equal(EstadoOrden.InfoSolicitada, orden.Estado);
    }

    [Fact]
    public void Enviar_DesdeInfoSolicitada_PasaAEnviada()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();
        orden.PedirInformacion();

        orden.Enviar();

        Assert.Equal(EstadoOrden.Enviada, orden.Estado);
    }

    [Fact]
    public void AutoAprobar_DesdeEnviada_PasaAAutoAprobada()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();

        orden.AutoAprobar();

        Assert.Equal(EstadoOrden.AutoAprobada, orden.Estado);
    }

    [Fact]
    public void IniciarReparacion_DesdeAprobada_PasaAEnReparacion()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();
        orden.Aprobar();

        orden.IniciarReparacion();

        Assert.Equal(EstadoOrden.EnReparacion, orden.Estado);
    }

    [Fact]
    public void IniciarReparacion_DesdeAprobadaParcial_PasaAEnReparacion()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();
        orden.AprobarParcialmente();

        orden.IniciarReparacion();

        Assert.Equal(EstadoOrden.EnReparacion, orden.Estado);
    }

    [Fact]
    public void IniciarReparacion_DesdeAutoAprobada_PasaAEnReparacion()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.AutoAprobar();

        orden.IniciarReparacion();

        Assert.Equal(EstadoOrden.EnReparacion, orden.Estado);
    }

    [Fact]
    public void IniciarReparacion_DesdeRechazada_LanzaExcepcion()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.PasarARevision();
        orden.Rechazar();

        Assert.Throws<InvalidOperationException>(() => orden.IniciarReparacion());
    }

    [Fact]
    public void Finalizar_DesdeEnReparacion_PasaAFinalizada()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.AutoAprobar();
        orden.IniciarReparacion();

        orden.Finalizar();

        Assert.Equal(EstadoOrden.Finalizada, orden.Estado);
    }

    [Fact]
    public void Facturar_DesdeFinalizada_PasaAFacturada()
    {
        var orden = new OrdenReparacion();
        orden.Enviar();
        orden.AutoAprobar();
        orden.IniciarReparacion();
        orden.Finalizar();

        orden.Facturar();

        Assert.Equal(EstadoOrden.Facturada, orden.Estado);
    }

    [Fact]
    public void AgregarLinea_EnBorrador_SumaAlImporteTotal()
    {
        var orden = new OrdenReparacion();
        var linea = new LineaPresupuesto(TipoLinea.Neumatico, "Neumático Marca A", 2, 45m);
        var linea2 = new LineaPresupuesto(TipoLinea.Neumatico, "Neumático Marca B", 2, 5m);
        orden.AgregarLinea(linea);
        orden.AgregarLinea(linea2);

        decimal total = orden.ImporteTotal;

        Assert.Equal(100m, total);
    }


    [Fact]
    public void AgregarLinea_OrdenEnviada_LanzaExcepcion()
    {
        var orden = new OrdenReparacion();
        var linea = new LineaPresupuesto(TipoLinea.Neumatico, "Neumático Marca A", 2, 45m);
        orden.Enviar();

        Assert.Throws<InvalidOperationException>(() => orden.AgregarLinea(linea));
    }

}