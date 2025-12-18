using System.Runtime.Serialization;

namespace ventasSOAP.Models
{
    [DataContract]
    public class Detalle
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Producto { get; set; } = string.Empty;

        [DataMember]
        public int Cantidad { get; set; }

        [DataMember]
        public decimal PrecioUnitario { get; set; }

        [DataMember]
        public decimal Subtotal { get; set; }
    }
}
