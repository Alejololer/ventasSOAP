# VentasSOAP - Servicio SOAP de Facturación

Proyecto SOAP desarrollado en .NET 10 para gestión de facturas y detalles.

## Estructura del Proyecto

```
ventasSOAP/
├── Models/
│   ├── Factura.cs      # Modelo de factura con lista de detalles
│   └── Detalle.cs      # Modelo de detalle de factura
├── Interfaces/
│   └── IFactura.cs     # Interfaz del servicio SOAP (ServiceContract)
├── Services/
│   └── FacturaService.cs  # Implementación del servicio
└── Program.cs          # Configuración y endpoints SOAP
```

## Modelos

### Factura
- `Id`: Identificador único
- `NumeroFactura`: Número de factura
- `Fecha`: Fecha de emisión
- `Cliente`: Nombre del cliente
- `Detalles`: Lista de detalles
- `Total`: Total calculado automáticamente

### Detalle
- `Id`: Identificador único
- `Producto`: Nombre del producto
- `Cantidad`: Cantidad de productos
- `PrecioUnitario`: Precio unitario
- `Subtotal`: Calculado automáticamente (Cantidad × PrecioUnitario)

## Operaciones SOAP Disponibles

1. **AgregarFactura(Factura factura, List<Detalle> detalles)**
   - Agrega una nueva factura con sus detalles a la lista
   - Retorna: `bool` (true si fue exitoso)

2. **ObtenerFacturas()**
   - Obtiene todas las facturas registradas
   - Retorna: `List<Factura>`

3. **ObtenerFacturaPorId(int id)**
   - Obtiene una factura específica por su ID
   - Retorna: `Factura` o `null`

## Ejecutar el Proyecto

```powershell
cd ventasSOAP
dotnet run
```

El servicio estará disponible en: http://localhost:5000

## Endpoints

- **Página Principal**: http://localhost:5000
- **Servicio SOAP**: http://localhost:5000/FacturaService.asmx
- **WSDL**: http://localhost:5000/FacturaService.asmx?wsdl

## Ejemplo de Uso con Cliente SOAP

Puedes consumir este servicio desde cualquier cliente SOAP usando la URL del WSDL.

### Ejemplo con SoapUI o cliente .NET:
1. Agregar referencia al servicio usando: `http://localhost:5000/FacturaService.asmx?wsdl`
2. Llamar a las operaciones disponibles

## Tecnologías Utilizadas

- .NET 10
- SoapCore (para servicios SOAP en ASP.NET Core)
- DataContractSerializer

## Notas

- Las facturas se almacenan en memoria (lista estática)
- El total de la factura se calcula automáticamente sumando los subtotales de los detalles
- Los IDs se generan automáticamente de forma incremental

## Capturas
![alt text](image-1.png)
![alt text](image.png)

## Autor
Carlos Alejandro Aleman Osorio