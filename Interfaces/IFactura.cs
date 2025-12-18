using System.Collections.Generic;
using System.ServiceModel;
using ventasSOAP.Models;

namespace ventasSOAP.Interfaces
{
    [ServiceContract]
    public interface IFactura
    {
        [OperationContract]
        bool AgregarFactura(Factura factura, List<Detalle> detalles);

        [OperationContract]
        List<Factura> ObtenerFacturas();

        [OperationContract]
        Factura? ObtenerFacturaPorId(int id);
    }
}
