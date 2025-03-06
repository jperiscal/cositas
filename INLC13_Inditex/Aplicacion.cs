using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;

namespace INLC13_Inditex
{
    internal abstract class Aplicacion
    {
        static readonly Dictionary<int, Aplicacion> APLICACIONES_SUBSCRITAS_POR_PROCESO = new();
        static readonly List<Aplicacion> APLICACIONES_SUBSCRITAS_SIN_PROCESO = new();

        protected TaskCompletionSource<bool> eventoEsperado = new TaskCompletionSource<bool>();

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
                new StructureChangedEventHandler(
                   async (object sender, System.Windows.Automation.StructureChangedEventArgs e) =>
                    {
                        System.Windows.Automation.AutomationElement? element = sender as AutomationElement;

                        if (element is null) return;

                        //Console.Write("Estructura cambiada: Proceso: " + element.Current.ProcessId);

                        try
                        {
                            // SI el AutomationElement afectado pertenece a una a un objeto de la clase Aplicacion
                            // con un proceso asignado a este
                            int id_proceso = element!.Current.ProcessId;
                            if (APLICACIONES_SUBSCRITAS_POR_PROCESO.TryGetValue(id_proceso, out var app))
                            {

                                app.eventoEsperado.SetResult(true);
                                app.ManageElement(element);
                            }
                            else //En caso contrario, se revisa la lista de aplicaciones sin proceso asignado
                            {
                                //Se asociada la aplicacion subscrita a su correspondiente proceso
                                app = APLICACIONES_SUBSCRITAS_SIN_PROCESO.Find(
                                        ap => ap.VentanaPrincipal_patron.IsMatch(
                                            (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)
                                        )
                                    );

                                // SI se encuentra una aplicacion sin proceso asignado
                                // Y se logra asociar a un proceso (porque hasta ahora no estaba asocieada)
                                if (app != null && APLICACIONES_SUBSCRITAS_POR_PROCESO.TryAdd(id_proceso, app))
                                {
                                    app.AppProcess = Process.GetProcessById(id_proceso);

                                    app.AplicationAutomationElements.Add("principal" /** TODO **/, element);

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

                                    app.eventoEsperado.SetResult(true);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new Exception(ex.Message);
                        }

                        Console.WriteLine($"Estructura cambiada: Proceso: {element.Current.ProcessId} - Nombre: \"{(string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)}\"");
                        Console.WriteLine();
                    }
                )
            );

        }

        protected System.Text.RegularExpressions.Regex VentanaPrincipal_patron;
        protected string NombreProceso;
        protected System.Diagnostics.Process? AppProcess;
        protected Dictionary<string, AutomationElement> AplicationAutomationElements = new();

        public Aplicacion(string expresionRegular, string nombreProceso)
        {
            this.VentanaPrincipal_patron = new(expresionRegular);
            this.NombreProceso = nombreProceso;
        }


        protected void subscribe()
        {
            if (!APLICACIONES_SUBSCRITAS_POR_PROCESO.ContainsValue(this) && !APLICACIONES_SUBSCRITAS_SIN_PROCESO.Contains(this))
            {

                // Disponer del proceso al que pertenece la ventana principal de la aplicacion
                if (AppProcess is null)
                {
                    System.Diagnostics.Process[] procs = [];

                    if (this.NombreProceso is not null) procs = System.Diagnostics.Process.GetProcessesByName(this.NombreProceso);

                    if (procs.Length == 0) procs = System.Diagnostics.Process.GetProcesses();

                    this.AppProcess = procs.FirstOrDefault(proc => this.VentanaPrincipal_patron.IsMatch(proc.MainWindowTitle), null);
                }
                else APLICACIONES_SUBSCRITAS_POR_PROCESO.Add(AppProcess.Id, this);

                if (this.AppProcess is null)
                {
                    APLICACIONES_SUBSCRITAS_SIN_PROCESO.Add(this);
                    return;
                }
                ;


                // Encontrar en AutomationElement correspondiente a la ventana principal (MainWindow)

                Condition condition = new AndCondition([
                            new PropertyCondition(AutomationElement.ProcessIdProperty, this.AppProcess.Id),
                            new PropertyCondition(AutomationElement.NativeWindowHandleProperty, (int)this.AppProcess.MainWindowHandle),
                        ]);
                var elements = AutomationElement.RootElement.FindAll(TreeScope.Children, condition).Cast<AutomationElement>();

                if (elements.Count() > 1)
                {
                    elements = elements.Where(element =>
                                            this.VentanaPrincipal_patron.IsMatch((string)element.GetCurrentPropertyValue(AutomationElement.NameProperty))
                                        ).Where(element =>
                                            APLICACIONES_SUBSCRITAS_POR_PROCESO.ContainsKey((int)element.GetCurrentPropertyValue(AutomationElement.ProcessIdProperty))
                                        );
                }

                if (elements.Any())
                {
                    AutomationElement element = elements.First();

                    if (AppProcess is null) this.AppProcess = System.Diagnostics.Process.GetProcessById((int)element.GetCurrentPropertyValue(AutomationElement.ProcessIdProperty));

                    AplicationAutomationElements.Add("principal" /** TODO **/, element);
                }
            }
        }

        protected void unsubscribe()
        {
            APLICACIONES_SUBSCRITAS_POR_PROCESO.Remove(this.AppProcess.Id);
            APLICACIONES_SUBSCRITAS_SIN_PROCESO.Remove(this);
        }

        protected void ManageElement(System.Windows.Automation.AutomationElement elment)
        {

        }

        public abstract Task StartAsync(int timeout = 60000);
        public abstract void Stop();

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
