namespace RepairFlow.Domain
{
    public class OrdenReparacion
    {
        public EstadoOrden Estado { get; private set; } = EstadoOrden.Borrador;

        public void Enviar()
        {
            if (Estado is not (EstadoOrden.Borrador or EstadoOrden.InfoSolicitada))
            {
                throw new InvalidOperationException($"No se puede enviar una orden en estado {Estado}.");
            }
            Estado = EstadoOrden.Enviada;
        }
    }
}
