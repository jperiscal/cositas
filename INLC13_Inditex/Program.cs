//https://learn.microsoft.com/es-es/dotnet/framework/ui-automation/ui-automation-overview
//https://github.com/microsoft/WPF-Samples/blob/main/Accessibility/WindowMove/WindowMove.cs
//https://learn.microsoft.com/en-us/answers/questions/553509/how-to-fix-system-badimageformatexception
using System.Windows.Automation;
using Microsoft.Extensions.Configuration;
using INLC13_Inditex.HCConsultas;

string usuario = args[0];
string dominio = args[1];
string pwd = args[2];
string launcher = args[3];

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("C:\\Users\\jperiscal\\source\\repos\\INLC13_Inditex_Testing-Tools\\INLC13_Inditex\\HCConsultas\\configuracion.json", optional: false, reloadOnChange: true)
    .Build();

var ijlp = configuration["app:ijlp"];
var regexTitulo = configuration["app:regexTitulo"];

HCConsultasUno consultasApp = new(usuario: usuario,
    dominio: dominio, 
    pwd: pwd, 
    ijlp:ijlp,
    launcher: launcher,
    expresionRegular: regexTitulo, null);

Console.WriteLine("Inicio Programa!");

await consultasApp.StartAsync();

consultasApp.abreApp(HCConsultasUno.App.MT);

Console.ReadKey();
Automation.RemoveAllEventHandlers();
