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

        /// <summary>
        /// https://learn.microsoft.com/es-es/dotnet/csharp/programming-guide/classes-and-structs/static-constructors
        /// </summary>
        static Aplicacion()
        {
            Automation.AddStructureChangedEventHandler(
                AutomationElement.RootElement,
                TreeScope.Children,
                new StructureChangedEventHandler(
                    (object sender, System.Windows.Automation.StructureChangedEventArgs e) =>
                    {
                        System.Windows.Automation.AutomationElement? element = sender as AutomationElement;

                        if (element is null) return;

                        Console.WriteLine("Estructura cambiada:" + element.Current.ProcessId);

                        try
                        {
                            int id_proceso = element!.Current.ProcessId;
                            if (APLICACIONES_SUBSCRITAS_POR_PROCESO.TryGetValue(id_proceso, out var app))
                            {
                                app.ManageElement(element);
                            }
                            else
                            {
                                //Se asociada la aplicacion subscrita a su correspondiente proceso
                                app = APLICACIONES_SUBSCRITAS_SIN_PROCESO.Find(
                                        ap => ap.VentanaPrincipal_patron.IsMatch(
                                            (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)
                                        )
                                    );

                                if (app != null && APLICACIONES_SUBSCRITAS_POR_PROCESO.TryAdd(id_proceso, app))
                                {
                                    APLICACIONES_SUBSCRITAS_SIN_PROCESO.Remove(app);

                                    Automation.AddAutomationEventHandler(
                                        AutomationElement.AutomationPropertyChangedEvent,
                                        element, TreeScope.Descendants,
                                        new AutomationEventHandler((object sender, System.Windows.Automation.AutomationEventArgs e) =>
                                        {
                                            Console.WriteLine("Propiedad cambiada: " + e.ToString());
                                        }
                                        )
                                    );
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        Console.WriteLine("ProcessId: " + (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty) + "  " + element.Current.ProcessId);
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
                };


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

        public abstract void Start();
        public abstract void Stop();


    }
}
