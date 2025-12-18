using SoapCore;
using ventasSOAP.Interfaces;
using ventasSOAP.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar el servicio de facturación
builder.Services.AddSingleton<IFactura, FacturaService>();
builder.Services.AddSoapCore();

var app = builder.Build();

// Configurar el endpoint SOAP
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.UseSoapEndpoint<IFactura>("/FacturaService.asmx", new SoapEncoderOptions(), SoapSerializer.DataContractSerializer);
});

// Página de inicio con información del servicio
app.MapGet("/", () => Results.Text(@"
<!DOCTYPE html>
<html>
<head>
    <title>Ventas SOAP Service</title>
</head>
<body>
    <h1>Servicio SOAP de Facturación</h1>
    <p>El servicio SOAP esta activo en: <a href='/FacturaService.asmx'>/FacturaService.asmx</a></p>
    <p>WSDL disponible en: <a href='/FacturaService.asmx?wsdl'>/FacturaService.asmx?wsdl</a></p>
    
    <h2>Operaciones disponibles:</h2>
    <ul>
        <li><strong>AgregarFactura</strong>: Agrega una factura con sus detalles</li>
        <li><strong>ObtenerFacturas</strong>: Obtiene todas las facturas ingresadas</li>
        <li><strong>ObtenerFacturaPorId</strong>: Obtiene una factura especifica por ID</li>
    </ul>
</body>
</html>
", "text/html"));

app.Run();
