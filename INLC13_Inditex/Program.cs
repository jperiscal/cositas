//https://learn.microsoft.com/es-es/dotnet/framework/ui-automation/ui-automation-overview
//https://github.com/microsoft/WPF-Samples/blob/main/Accessibility/WindowMove/WindowMove.cs
//https://learn.microsoft.com/en-us/answers/questions/553509/how-to-fix-system-badimageformatexception
using INLC13_Inditex;
using System.Windows.Automation;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

HCConsultasUno consultasApp = new(expresionRegular: "AppHCConsultasUno v*", null);
consultasApp.Start();

Console.ReadKey();
Automation.RemoveAllEventHandlers();
