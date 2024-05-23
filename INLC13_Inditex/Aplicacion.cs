using System;
using System.Collections.Generic;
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

                        if (element is not null) return;

                        if (APLICACIONES_SUBSCRITAS_POR_PROCESO.TryGetValue(element!.Current.ProcessId, out var app))
                        {
                            app.ManageElement(element);
                        }
                        else
                        {
                            app = APLICACIONES_SUBSCRITAS_SIN_PROCESO.Find(
                                app => app.VentanaPrincipal_patron.IsMatch(
                                    (string)element.GetCurrentPropertyValue(AutomationElement.NameProperty)));
                        }

                        Console.WriteLine((string)element.GetCurrentPropertyValue(AutomationElement.NameProperty) + "  " + element.Current.ProcessId);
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
                AndCondition? condition = null;

                if (this.NombreProceso is not null)
                {
                    AppProcess = System.Diagnostics.Process.GetProcessesByName(this.NombreProceso).First(proc => this.VentanaPrincipal_patron.IsMatch(proc.MainWindowTitle));

                    if (AppProcess is not null)
                    {
                        APLICACIONES_SUBSCRITAS_POR_PROCESO.Add(AppProcess.Id, this);

                        condition = new([
                            new PropertyCondition(AutomationElement.ProcessIdProperty, this.AppProcess.Id),
                            new PropertyCondition(AutomationElement.ProcessIdProperty, this.AppProcess.MainWindowHandle),
                        ]);
                    }
                }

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

                    AplicationAutomationElements.Add("" /** TODO **/, element);
                }
            }
        }

        protected void unsubscribe() { }

        protected void ManageElement(System.Windows.Automation.AutomationElement elment)
        {

        }

        public abstract void Start();
        public abstract void Stop();


    }
}
