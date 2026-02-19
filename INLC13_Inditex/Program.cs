//https://learn.microsoft.com/es-es/dotnet/framework/ui-automation/ui-automation-overview
//https://github.com/microsoft/WPF-Samples/blob/main/Accessibility/WindowMove/WindowMove.cs
//https://learn.microsoft.com/en-us/answers/questions/553509/how-to-fix-system-badimageformatexception
using INLC13_Inditex.HCConsultas;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using System.Windows.Automation;

string usuario = args[0];
string dominio = args[1];
string pwd = args[2];
string launcher = args[3];

// 1. Crear el HostBuilder
var builder = Host.CreateDefaultBuilder(args);

// 2. Configurar los servicios y el logging.
// Aquí se inyectan las dependencias.
builder.ConfigureServices(services =>
{

});

// 3. Construir el Host.
var host = builder.Build();

var loggerFactory = LoggerFactory.Create(configure =>
{
    configure.AddConsole();
});

// Obtener un logger sin una categoría específica
var loggerGenerico = loggerFactory.CreateLogger("LoggerGeneral");


var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("HCConsultas\\configuracion.json", optional: false, reloadOnChange: true)
    .Build();

// Creamos un CancellationTokenSource para controlar la cancelación.
var cts = new CancellationTokenSource();

// Creamos una tarea que espera una entrada del teclado.
//var keyboardTask = Task.Run(() =>
//{
//    loggerGenerico.LogInformation("Presiona una tecla para detener la aplicación...");
//    Console.ReadKey(true); // Espera a que se pulse una tecla
//    Automation.RemoveAllEventHandlers();
//    cts.Cancel(); // Cancela la tarea del host
//});

// ===========================================================================//
var ijlp = configuration["app:ijlp"];
var regexTitulo = configuration["app:regexTitulo"];

HCConsultasUno consultasApp = new(usuario: usuario,
    dominio: dominio,
    pwd: pwd,
    ijlp: ijlp,
    launcher: launcher,
    regexpVentanaPrincipal: regexTitulo, null, loggerGenerico);

Console.WriteLine("Inicio Programa!");

await consultasApp.StartAsync();

var principial = consultasApp.VentanaPrincipal;
principial.abreApp<Multitransferencia>(out Multitransferencia ventanaMT);

ventanaMT.setConfiguracion("MiConfiguracion");

Console.WriteLine($"{ventanaMT.titulo}");

// ===========================================================================//


// 4. Iniciar la aplicación de forma asincrónica.
await host.RunAsync(cts.Token).ContinueWith(t =>
{
    loggerGenerico.LogInformation("Aplicación finalizada.");
    Automation.RemoveAllEventHandlers();
    Environment.Exit(0);
});