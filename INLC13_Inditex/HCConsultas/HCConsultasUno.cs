using INLC13_Inditex.core;
using INLC13_Inditex.utils;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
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

        public HerramientaComprador VentanaPrincipal => (HerramientaComprador)this.VentanaPrincipalApp;

        public HCConsultasUno(string usuario, string dominio, string pwd, string ijlp, string launcher, string regexpVentanaPrincipal, string nombreProceso, ILogger? _logger)
            : base(regexpVentanaPrincipal, nombreProceso, _logger: _logger)
        {
            this.usuario = usuario;
            this.dominio = dominio;
            password = pwd;
            ijpl = ijlp;
            fileName = launcher;


            VentanaPrincipalApp = new HerramientaComprador()
            {
                app = this,
                RegexTitulo = new Regex(regexpVentanaPrincipal),
            };
        }

        /// <summary>
        /// Arranque de aplicación HCConsultas Uno. 
        /// Este espera a que aparezca la ventana que se considera principal para continuar.
        /// </summary>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public override async Task StartAsync(int timeout = 60000)
        {
            subscribe();

            if (this.AppProcess is null/*!AplicationAutomationElements.ContainsKey("principal")*/)
            {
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
                    this.VentanaPrincipalApp = await EsperaPorVentanaPorNombre<HerramientaComprador>(this.VentanaPrincipal_patron);
                    //await eventoEsperado.Task.WaitAsync(TimeSpan.FromMilliseconds(timeout));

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
        protected override bool ManageElement(AutomationElement element)
        {
            string nombreVentana = (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty);
            var match = Regex.Match(nombreVentana, @"(.*Ranking.*) | (.*Multitransferencia.*) | (.*Enviado / Vendido.*) | (.*Análisis.*)");


            Console.WriteLine(match.Value);
            //this.VentanasList.Add();
            Console.WriteLine($"Elemento gestionado: Proceso: {element.Current.ProcessId} - Nombre: \"{(string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)}\"");
            _logger?.LogInformation($"Elemento gestionado: Proceso: {element.Current.ProcessId} - Nombre: \"{(string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)}\"");
            return false;
        }


    }
}
