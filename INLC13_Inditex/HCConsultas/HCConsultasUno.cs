using INLC13_Inditex.core;
using INLC13_Inditex.utils;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;

namespace INLC13_Inditex.HCConsultas
{
    internal class HCConsultasUno : Aplicacion
    {
        protected string usuario;
        protected string dominio;
        protected string password;
        protected string ijpl;
        protected string fileName;
        public HCConsultasUno(string usuario, string dominio, string pwd, string ijlp, string launcher, string expresionRegular, string nombreProceso, ILogger? _logger) : base(expresionRegular, nombreProceso, _logger: _logger)
        {
            this.usuario = usuario;
            this.dominio = dominio;
            password = pwd;
            ijpl = ijlp;
            fileName = launcher;
        }

        /// <summary>
        /// Arranque de aplicación HCConsultas Uno. 
        /// Este espera a que aparezca la ventana que se considera principal para continuar.
        /// </summary>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public override async Task StartAsync(int timeout = 60000)
        {
            if (!AplicationAutomationElements.ContainsKey("principal"))
            {
                subscribe();

                Process proc = new();
                proc.StartInfo.FileName = fileName;
                proc.StartInfo.ArgumentList.Add($"-J-Djnlp.user.name={usuario}");
                proc.StartInfo.ArgumentList.Add($"-J-Djnlp.user.password={password}");
                proc.StartInfo.ArgumentList.Add($"-J-Djnlp.remoteAccessDomain={dominio}");
                proc.StartInfo.ArgumentList.Add($"-J-Djnlp.remoteAccessUser={usuario}");
                proc.StartInfo.ArgumentList.Add($"-J-Djnlp.remoteAccessPassword={password}");
                proc.StartInfo.ArgumentList.Add($"-J-Dauthentication.user={usuario}");
                proc.StartInfo.ArgumentList.Add($"-J-Dauthentication.pass={password}");
                proc.StartInfo.ArgumentList.Add($"-J-Dservice.user={usuario}");
                proc.StartInfo.ArgumentList.Add($"-J-Dservice.password={password}");
                proc.StartInfo.ArgumentList.Add("-J-Djnlp.url.authentication.mode=BASIC");
                proc.StartInfo.ArgumentList.Add(ijpl);

                proc.Start();

                // Espera el evento con un timeout de 3 segundos
                try
                {
                    // Crear una instancia de Stopwatch
                    Stopwatch stopwatch = new Stopwatch();

                    // Iniciar el cronómetro
                    stopwatch.Start();

                    // Llamar al método que deseas medir
                    await eventoEsperado.Task.WaitAsync(TimeSpan.FromMilliseconds(timeout));

                    // Detener el cronómetro
                    stopwatch.Stop();

                    // Mostrar el tiempo transcurrido
                    Console.WriteLine("Fin espera - Tiempo transcurrido: " + stopwatch.Elapsed.TotalMilliseconds + " ms");

                }
                catch (TimeoutException)
                {
                    Console.WriteLine("Timeout: El evento no se generó a tiempo.");
                }
                //Task.Delay(30000).GetAwaiter().GetResult();
            }
        }

        public override void Stop()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// https://learn.microsoft.com/es-es/dotnet/standard/base-types/the-regular-expression-object-model
        /// </summary>
        /// <param name="element"></param>
        protected override void ManageElement(AutomationElement element)
        {
            string nombreVentana = (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty);
            var match = Regex.Match(nombreVentana, @"(.*Ranking.*) | (.*Multitransferencia.*) | (.*Enviado / Vendido.*) | (.*Análisis.*)");
            Console.WriteLine(match.Value);
            //this.VentanasList.Add();
            Console.WriteLine($"Elemento gestionado: Proceso: {element.Current.ProcessId} - Nombre: \"{(string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)}\"");
            _logger?.LogInformation($"Elemento gestionado: Proceso: {element.Current.ProcessId} - Nombre: \"{(string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)}\"");
        }

        public enum App
        {
            RK, EV, MT, AH
        }

        //TODO: completar el metodo
        public void abreApp<T>(/*App app, */out T ventana) where T : Ventana, new()
        {
            Rect rect=Rect.Empty;

            switch (typeof(T))
            {
                case Type type when type == typeof(Multitransferencia):
                    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\MT.jpg");
                    break;
                //case Type type when type == typeof(Ranking):
                //    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\RK.jpg");
                //    break;
                //case Type type when type == typeof(EnviadoVendido):
                //    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\EV.jpg");
                //    break;
                //case Type type when type == typeof(AnalisisHistorico):
                //    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\AH.jpg");
                //    break;
                case Type type when type == typeof(Ventana):
                    break;
                default:
                    throw new NotImplementedException();
            }
            //this.AplicationAutomationElements["principal"].SetFocus();

            var element = AutomationElement.FromPoint(new System.Windows.Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2));

            if (element is null) throw new Exception("No se ha encontrado elemento por imagen en el metodo 'abreApp'");

            click(element);

            ventana = new T();

        }

        //public void setFecha()
        //{
        //    throw new NotImplementedException();
        //}

        //public void setSeccion(string seccion)
        //{
        //    throw new NotImplementedException();
        //}
        //public void setCampaña(int temporada, int anno)
        //{
        //    throw new NotImplementedException();
        //}
        //public void setCriterioVenta(string criterio)
        //{
        //    throw new NotImplementedException();
        //}
        //public void setConfiguracion(string configuracion)
        //{
        //    throw new NotImplementedException();
        //}
        //public void setDoblesReferencias(bool check)
        //{
        //    throw new NotImplementedException();
        //}
        //public void setNivelPresentacion(string[] niveles)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
