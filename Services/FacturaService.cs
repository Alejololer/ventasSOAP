using System.Collections.Generic;
using System.Linq;
using ventasSOAP.Interfaces;
using ventasSOAP.Models;

namespace ventasSOAP.Services
{
    public class FacturaService : IFactura
    {
        private static List<Factura> _facturas = new List<Factura>();
        private static int _contadorId = 1;

        public bool AgregarFactura(Factura factura, List<Detalle> detalles)
        {
            try
            {
                factura.Id = _contadorId++;
                factura.Detalles = detalles ?? new List<Detalle>();
                
                // Calcular el subtotal de cada detalle
                foreach (var detalle in factura.Detalles)
                {
                    detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                }
                
                // Calcular el total de la factura
                factura.Total = factura.Detalles.Sum(d => d.Subtotal);
                
                _facturas.Add(factura);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Factura> ObtenerFacturas()
        {
            return _facturas;
        }

        public Factura? ObtenerFacturaPorId(int id)
        {
            return _facturas.FirstOrDefault(f => f.Id == id);
        }
    }
}
