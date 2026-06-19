using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Automation;

/**
 * diferencias clave entre AutomationElement.StructureChangedEvent y WindowPattern.WindowOpenedEvent:

AutomationElement.StructureChangedEvent:
Propósito: Este evento se dispara cuando la estructura del árbol de automatización de la interfaz de usuario cambia. 
Esto puede incluir la adición, eliminación o reordenamiento de elementos en la interfaz de usuario 1.
Uso: Es útil para aplicaciones que necesitan monitorear cambios en la estructura de la interfaz de usuario, 
como cuando se agregan o eliminan controles en una ventana 2.

WindowPattern.WindowOpenedEvent:
Propósito: Este evento se dispara cuando se abre una nueva ventana en la aplicación.
Es parte del patrón de control de ventanas (WindowPattern) en la automatización de la interfaz de usuario 3.
Uso: Es útil para aplicaciones que necesitan realizar acciones específicas cuando se abre una nueva ventana,
como inicializar ciertos datos o ajustar la interfaz de usuario en consecuencia 3.
En resumen, StructureChangedEvent se enfoca en cambios en la estructura de la interfaz de usuario, 
mientras que WindowOpenedEvent se enfoca en la apertura de nuevas ventanas.
 */


namespace INLC13_Inditex.core
{
    public abstract class Aplicacion
    {
        static readonly Dictionary<int, Aplicacion> APLICACIONES_SUBSCRITAS_POR_PROCESO = new();
        static readonly List<Aplicacion> APLICACIONES_SUBSCRITAS_SIN_PROCESO = new();

        protected readonly Dictionary<string, TaskCompletionSource<AutomationElement>> VentanasPendintes = new();
        protected TaskCompletionSource<bool> eventoEsperado = new TaskCompletionSource<bool>();

        protected static StructureChangedEventHandler cambioEstructuraHandler = new StructureChangedEventHandler(
                   /*async*/ (sender, e) =>
                             {
                                 AutomationElement? element = sender as AutomationElement;

                                 if (element is null) return;

                                 try
                                 {
                                     // SI el AutomationElement afectado pertenece a una a un objeto de la clase Aplicacion
                                     // con un proceso asignado a este
                                     int id_proceso = element.Current.ProcessId;
                                     string tituloVentana = (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty);
                                     TaskCompletionSource<AutomationElement> esperaVentana = null;

                                     if (APLICACIONES_SUBSCRITAS_POR_PROCESO.TryGetValue(id_proceso, out var app))
                                     {
                                         foreach (var kv in app.VentanasPendintes)
                                         {
                                             if (Regex.Match(tituloVentana, kv.Key).Success)
                                             {
                                                 esperaVentana = kv.Value;
                                                 esperaVentana.TrySetResult(element);
                                             }
                                         }

                                         //Si es una nueva ventana, se añade a la lista de ventanas de la aplicacion
                                         //app.ManageElement(element);

                                         //app.eventoEsperado.TrySetResult(true);
                                     }
                                     else //En caso contrario, se revisa la lista de aplicaciones sin proceso asignado
                                     {
                                         //Se asociada la aplicacion subscrita a su correspondiente proceso
                                         app = APLICACIONES_SUBSCRITAS_SIN_PROCESO.Find(
                                                 appExplorada =>
                                                 {
                                                     foreach (var kv in appExplorada.VentanasPendintes)
                                                     {
                                                         if (Regex.Match(tituloVentana, kv.Key).Success)
                                                         {
                                                             esperaVentana = kv.Value;
                                                             esperaVentana.TrySetResult(element);
                                                             return true;
                                                         }
                                                     }
                                                     return false;
                                                 }
                                             /*ap => ap.VentanaPrincipal_patron.IsMatch(
                                                 (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)
                                             )*/
                                             //ap => ap.ManageElement(element)
                                             );

                                         // SI se encuentra una aplicacion sin proceso asignado
                                         // Y se logra asociar a un proceso (porque hasta ahora no estaba asocieada)
                                         if (app != null && APLICACIONES_SUBSCRITAS_POR_PROCESO.TryAdd(id_proceso, app))
                                         {
                                             app.AppProcess = Process.GetProcessById(id_proceso);

                                             //app.AplicationAutomationElements.Add("principal" /** TODO **/, element);

                                             APLICACIONES_SUBSCRITAS_SIN_PROCESO.Remove(app);

                                             Console.WriteLine($"Aplicacion asociada a proceso: {id_proceso}");

                                             //Automation.AddAutomationPropertyChangedEventHandler(
                                             //    element: element,
                                             //    scope: TreeScope.Descendants,
                                             //    eventHandler: new AutomationPropertyChangedEventHandler(async (object sender, System.Windows.Automation.AutomationPropertyChangedEventArgs e) =>
                                             //    {
                                             //        Console.WriteLine("Propiedad cambiada: " + e.ToString() + " \n");
                                             //    }
                                             //    ),
                                             //    properties: AutomationElement.NameProperty
                                             //);

                                             ////app.eventoEsperado.TrySetResult(true);
                                         }
                                     }

                                     Console.WriteLine($"Estructura cambiada: Proceso: {id_proceso} - Nombre: \"{tituloVentana}\"");
                                     Console.WriteLine();
                                 }
                                 catch (Exception ex)
                                 {
                                     throw new Exception(ex.Message);
                                 }

                             }
                );

        /// <summary>
        /// En este fragmento de codigo se realiza la suscripcion a los eventos de cambio de estructur del elemento raiz (actual escritorio)
        /// A cada cambio en el escritorio "eventHandler" del metodo "Automation.AddStructureChangedEventHandler"
        /// https://learn.microsoft.com/es-es/dotnet/csharp/programming-guide/classes-and-structs/static-constructors
        /// </summary>
        /// <see cref="https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-events-overview"/>
        static Aplicacion()
        {
            Automation.AddStructureChangedEventHandler(
                AutomationElement.RootElement,
                TreeScope.Children,
                cambioEstructuraHandler
            );

            //Automation.AddAutomationFocusChangedEventHandler(new AutomationFocusChangedEventHandler(
            //    async (sender, e) =>
            //    {
            //        AutomationElement? element = sender as AutomationElement;
            //        if (element is null) return;
            //        //Console.WriteLine("Foco cambiado: " + element.Current.Name);
            //        try
            //        {
            //            Console.WriteLine($"Foco cambiado: Proceso: {element.Current.ProcessId} - Nombre: \"{(string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)}\"");
            //        }
            //        catch (Exception ex)
            //        {
            //            throw new Exception(ex.Message);
            //        }
            //    })
            //);
            //Automation.AddAutomationEventHandler(
            //    AutomationElement.WindowOpenedEvent,
            //    AutomationElement.RootElement,
            //    TreeScope.Descendants,
            //    new AutomationEventHandler(async (sender, automationEventArgs) =>
            //    {
            //        AutomationElement? element = sender as AutomationElement;
            //        if (element is null) return;
            //        //Console.WriteLine("Ventana abierta: " + element.Current.Name);
            //        try
            //        {
            //            Console.WriteLine($"Evento ventana: Proceso: {element.Current.ProcessId} - Nombre: \"{(string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)}\"");
            //        }
            //        catch (Exception ex)
            //        {
            //            throw new Exception(ex.Message);
            //        }
            //    })
            //);

        }

        protected string VentanaPrincipal_patron;
        protected string NombreProceso;
        protected Process? AppProcess;
        protected Dictionary<string, AutomationElement> AplicationAutomationElements = new();
        protected List<Ventana> VentanasList = new();
        protected Ventana? VentanaPrincipalApp;

        public Dictionary<string, Ventana> Ventanas { get; set; } = new();

        protected ILogger? _logger;

        public Aplicacion(string regexpVentanaPrincipal, string nombreProceso, ILogger? _logger)
        {
            VentanaPrincipal_patron = new(regexpVentanaPrincipal);
            NombreProceso = nombreProceso;
            _logger = _logger;

        }


        protected void subscribe()
        {
            if (!APLICACIONES_SUBSCRITAS_POR_PROCESO.ContainsValue(this) && !APLICACIONES_SUBSCRITAS_SIN_PROCESO.Contains(this))
            {

                // Disponer del proceso al que pertenece la ventana principal de la aplicacion
                if (AppProcess is null)
                {
                    Process[] procs = [];

                    if (NombreProceso is not null) procs = Process.GetProcessesByName(NombreProceso);

                    if (procs.Length == 0) procs = Process.GetProcesses();

                    AppProcess = procs.FirstOrDefault(proc => Regex.IsMatch(proc.MainWindowTitle, VentanaPrincipal_patron), null);
                    Console.WriteLine($"La aplicación con titulo de patron \"{this.VentanaPrincipal_patron}\" ya está disponible");
                }
                else APLICACIONES_SUBSCRITAS_POR_PROCESO.Add(AppProcess.Id, this);

                if (AppProcess is null)
                {
                    APLICACIONES_SUBSCRITAS_SIN_PROCESO.Add(this);
                    return;
                }
                ;


                // Encontrar en AutomationElement correspondiente a la ventana principal (MainWindow)

                Condition condition = new AndCondition([
                            new PropertyCondition(AutomationElement.ProcessIdProperty, AppProcess.Id),
                            new PropertyCondition(AutomationElement.NativeWindowHandleProperty, (int)AppProcess.MainWindowHandle),
                        ]);
                var elements = AutomationElement.RootElement.FindAll(TreeScope.Children, condition).Cast<AutomationElement>();

                if (elements.Count() > 1)
                {
                    elements = elements.Where(element =>
                                            Regex.IsMatch((string)element.GetCurrentPropertyValue(AutomationElement.NameProperty), VentanaPrincipal_patron)
                                        ).Where(element =>
                                            APLICACIONES_SUBSCRITAS_POR_PROCESO.ContainsKey((int)element.GetCurrentPropertyValue(AutomationElement.ProcessIdProperty))
                                        );
                }

                if (elements.Any())
                {
                    AutomationElement element = elements.First();

                    if (AppProcess is null) AppProcess = Process.GetProcessById((int)element.GetCurrentPropertyValue(AutomationElement.ProcessIdProperty));

                    AplicationAutomationElements.Add("principal" /** TODO **/, element);
                }
            }
        }

        protected void unsubscribe()
        {
            APLICACIONES_SUBSCRITAS_POR_PROCESO.Remove(AppProcess.Id);
            APLICACIONES_SUBSCRITAS_SIN_PROCESO.Remove(this);
        }

        protected abstract bool ManageElement(AutomationElement element);

        public abstract Task StartAsync(int timeout = 60000);

        public abstract void Stop();

        /// <summary>
        /// Anota la tarea de espera por el elemento ventana que coincida con el patron regexpVentana 
        /// en el diccionario de ventanas pendientes 'Dictionary<string, TaskCompletionSource<AutomationElement>> VentanasPendintes'
        /// Una vez que se recibe el evento de cambio de estructura del escritorio correspondiente a la ventana esperada, la elimina del diccionario
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="regexpVentana"></param>
        /// <returns></returns>
        internal async Task<T> EsperaPorVentanaPorNombre<T>(string regexpVentana) where T : Ventana, new()
        {
            var esperaVentana = new TaskCompletionSource<AutomationElement>(TaskCreationOptions.RunContinuationsAsynchronously);

            this.VentanasPendintes.Add(regexpVentana, esperaVentana);

            // Esperar a que se reciba el evento de cambio de estructura del escritorio correspondiente a la ventana esperada
            Console.WriteLine($"Esperando por ventana: \"{regexpVentana}\"");
            var element = await esperaVentana.Task;

            T ventana = new T()
            {
                app = this,
                RegexTitulo = new Regex(regexpVentana),
                WindowHandler = (nint)element.Current.NativeWindowHandle,
                titulo = (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty),
                ElementoVentana = element
            };
            this.VentanasPendintes.Remove(regexpVentana);
            Console.WriteLine($"Ventana \"{regexpVentana}\" disponible");


            // Obtenemos el patrón de interacción de la ventana
            if (ventana.ElementoVentana.TryGetCurrentPattern(WindowPattern.Pattern, out object pattern))
            {
                int reintentos = 0;
                // Verificamos si el estado es 'ReadyForUserInteraction'
                while (((WindowPattern)pattern).Current.WindowInteractionState != WindowInteractionState.ReadyForUserInteraction && reintentos < 10)
                {
                    Thread.Sleep(500);
                    reintentos++;
                }
            }
            else
            {
                bool idle = ventana.app.AppProcess.WaitForInputIdle();
                Thread.Sleep(100);
                Win32APITools.SendMessage(ventana.WindowHandler, Win32APITools.WM_NULL, IntPtr.Zero, IntPtr.Zero);

                idle = ventana.app.AppProcess.WaitForInputIdle();
                // Opcional: Un pequeño retraso de seguridad de 100ms tras la sincronización 
                // para dar tiempo a que los últimos píxeles se dibujen en pantalla.
                Thread.Sleep(1000);
            }

            return ventana;
        }

        #region Utilities
        public static void click(AutomationElement element)
        {
            if (element is null) throw new ArgumentNullException();

            // Obtener el patrón InvokePattern del elemento
            if (element.TryGetCurrentPattern(InvokePattern.Pattern, out object invokePattern))
            {
                // Invocar el patrón para hacer clic en el elemento
                ((InvokePattern)invokePattern).Invoke();
            }
            else
            {
                var point = element.GetClickablePoint();
                Win32APITools.click_raton_izquierdo((int)point.X, (int)point.Y);
            }
        }
        #endregion
    }


}
