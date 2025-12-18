using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ventasSOAP.Models
{
    [DataContract]
    public class Factura
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string NumeroFactura { get; set; } = string.Empty;

        [DataMember]
        public DateTime Fecha { get; set; }

        [DataMember]
        public string ClienteRUC { get; set; } = string.Empty;

        [DataMember]
        public string ClienteNombre { get; set; } = string.Empty;

        [DataMember]
        public string ClienteDireccion { get; set; } = string.Empty;

        [DataMember]
        public int ClienteID { get; set; }

        [DataMember]
        public string ClienteTelefono { get; set; } = string.Empty;

        [DataMember]
        public List<Detalle> Detalles { get; set; } = new List<Detalle>();

        [DataMember]
        public decimal Total { get; set; }
    }
}
