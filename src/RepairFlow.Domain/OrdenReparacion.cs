namespace RepairFlow.Domain;

public class OrdenReparacion
{
    public int Id { get; private set; }

    public EstadoOrden Estado { get; private set; } = EstadoOrden.Borrador;

    private readonly List<LineaPresupuesto> _lineasPresupuesto = [];

    public IReadOnlyList<LineaPresupuesto> Lineas => _lineasPresupuesto.AsReadOnly();

    public decimal ImporteTotal => _lineasPresupuesto.Sum(l => l.Importe);

    public void Enviar()
    {
        if (Estado is not (EstadoOrden.Borrador or EstadoOrden.InfoSolicitada))
        {
            throw new InvalidOperationException($"No se puede enviar una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.Enviada;
    }

    public void AutoAprobar()
    {
        if (Estado is not (EstadoOrden.Enviada))
        {
            throw new InvalidOperationException($"No se puede auto aprobar una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.AutoAprobada;
    }

    public void PasarARevision()
    {
        if (Estado is not (EstadoOrden.Enviada))
        {
            throw new InvalidOperationException($"No se puede revisar una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.EnRevision;
    }

    public void Aprobar()
    {
        if (Estado is not (EstadoOrden.EnRevision))
        {
            throw new InvalidOperationException($"No se puede aprobar una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.Aprobada;
    }

    public void AprobarParcialmente()
    {
        if (Estado is not (EstadoOrden.EnRevision))
        {
            throw new InvalidOperationException($"No se puede aprobar parcialmente una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.AprobadaParcial;
    }

    public void Rechazar()
    {
        if (Estado is not (EstadoOrden.EnRevision))
        {
            throw new InvalidOperationException($"No se puede rechazar una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.Rechazada;
    }

    public void PedirInformacion()
    {
        if (Estado is not (EstadoOrden.EnRevision))
        {
            throw new InvalidOperationException($"No se puede pedir información de una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.InfoSolicitada;
    }

    public void IniciarReparacion()
    {
        if (Estado is not (EstadoOrden.Aprobada or EstadoOrden.AutoAprobada or EstadoOrden.AprobadaParcial))
        {
            throw new InvalidOperationException($"No se puede iniciar la reparación de una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.EnReparacion;
    }

    public void Finalizar()
    {
        if (Estado is not (EstadoOrden.EnReparacion))
        {
            throw new InvalidOperationException($"No se puede finalizar una orden en estado {Estado}.");
        }
        Estado = EstadoOrden.Finalizada;
    }

    public void Facturar()
    {
        if (Estado is not (EstadoOrden.Finalizada))
        {
            throw new InvalidOperationException($"No se puede facturar orden en estado {Estado}.");
        }
        Estado = EstadoOrden.Facturada;
    }

    public void AgregarLinea(LineaPresupuesto linea)
    {
        if (Estado is not (EstadoOrden.Borrador or EstadoOrden.InfoSolicitada))
        {
            throw new InvalidOperationException($"No se pueden añadir lineas a una orden en estado {Estado}.");
        }
        _lineasPresupuesto.Add(linea);
    }

}
