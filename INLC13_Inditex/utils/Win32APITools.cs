using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Diagnostics;

class Win32APITools
{
    //https://juank.io/c-conseguir-handler-ventana-proceso/
    //https://en.wikibooks.org/wiki/Windows_Programming/Handles_and_Data_Types

    /// <summary>Almacena el ID de proceso y el handler de una ventana</summary> 
    private class AuxInfo
    {
        public int processID;
        public System.Collections.Generic.Dictionary<IntPtr, string> handler_Name;
        public bool encontrado;
        public int contadorBusquedas;
        public string regexVentanaPrincipal;

        public AuxInfo()
        {
            this.regexVentanaPrincipal = string.Empty;
            this.handler_Name = new System.Collections.Generic.Dictionary<IntPtr, string>();
            this.encontrado = false;
            this.contadorBusquedas = 0;
        }
    }

    /// <summary>
    /// Determines whether the system considers that a specified application is not responding.
    /// An application is considered to be not responding if it is not waiting for input,
    /// is not in startup processing, and has not called PeekMessage within the internal timeout period of 5 seconds.
    /// https://docs.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-ishungappwindow
    /// </summary>
    /// <param name="hwnd"></param>
    /// <returns>The return value is TRUE if the window stops responding; otherwise, it is FALSE. Ghost windows always return TRUE</returns>
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    public static extern bool IsHungAppWindow(IntPtr hwnd);

    /// <summary>
    /// Delegado para hacer de callback
    /// https://docs.microsoft.com/en-us/previous-versions/windows/desktop/legacy/ms633498(v=vs.85)
    /// </summary>
    /// <param name="hwnd" />handler de la ventana
    /// <param name="lParam" />paramétro con la informacion necesaria para el proceso
    /// <returns>Valor de retorno del proceso</returns>
    private delegate bool EnumWindowsProc(IntPtr hwnd, AuxInfo lParam);

    /// <summary>
    /// Recorre las ventanas y ejecuta un proceso para cada una de ellas.
    /// https://docs.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-enumdesktopwindows
    /// </summary>
    /// <param name="hDesktop"/>A handle to the desktop whose top-level windows are to be enumerated
    /// <param name="lpEnumFunc" />Delegado con el proceso a utilizar para cada ventana
    /// <param name="lParam" />paramétro con la informacion necesaria para el proceso
    /// <returns>Retorna true si se recorren todas las ventanas, de lo contrario false o segun determine el usuario a trabes del callback</returns>
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool EnumDesktopWindows(IntPtr hDesktop, EnumWindowsProc lpEnumFunc, AuxInfo lParam);

    /// <summary>
    /// Recorre las ventanas de un escritorio dado y ejecuta un proceso para cada una de ellas
    /// https://docs.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-enumwindows
    /// </summary>
    /// <param name="lpEnumFunc" />Delegado con el proceso a utilizar para cada ventana
    /// <param name="lParam" />paramétro con la informacion necesaria para el proceso
    /// <returns>Retorna true si se recorren todas las ventanas, de lo contrario false o segun determine el usuario a trabes del callback</returns>
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, AuxInfo lParam);

    /// <summary>
    /// Devuelve el ID del proceso al que pertenece el hilo de la ventana
    /// </summary>
    /// <param name="hwnd" />handler de la ventana
    /// <param name="lpdwProcessId" />ID del proceso (parámetro de salida)
    /// <returns>ID del Thread que creó la ventana</returns>
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out int lpdwProcessId);

    /// <summary>
    /// Indica si una ventana es o no visible
    /// </summary>
    /// <param name="hWnd" />handler de la ventana
    /// <returns>Indicador de si la v entana es o no visible</returns>
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetCursorPos(int X, int Y);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern void mouse_event(UInt32 dwFlags, UInt32 dx, UInt32 dy, UInt32 dwData, IntPtr dwExtraInfo);

    /// --------------------------------------------------------------------------------

    ///
    /// https://docs.microsoft.com/es-es/windows/win32/api/winuser/nf-winuser-mouse_event
    /// https://stackoverflow.com/questions/12662426/how-to-click-on-a-pane-using-ui-automation-library
    /// https://social.msdn.microsoft.com/Forums/es-ES/b86076f9-253c-4479-b4e7-d876a0efb909/click-automaticos-en-x-y-de-la-pantalla-alguien-sabe-como?forum=vsgenerales
    public static void click_raton_izquierdo(int x, int y)
    {
        // Mover el cursor a la posición del punto clicable
        SetCursorPos(x, y);

        UInt32 MOUSEEVENTF_LEFTDOWN = 0x0002;
        UInt32 MOUSEEVENTF_LEFTUP = 0x0004;

        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, IntPtr.Zero);
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, IntPtr.Zero);
    }


    /// <summary>
    /// Obtiene el handler de la ventana asociada a un proceso
    /// Este procedimiento es solo de utileria para usarse con EnumWindows 
    /// y no deberia ser invocado directamente
    /// </summary>
    /// <param name="hwnd" />handler de la ventana actual
    /// <param name="info" />informacion auxiliar para el proceso
    /// <returns>false si encuentra la ventana, true sino</returns>
    private static bool _GetProcessWindowHandler(IntPtr hwnd, AuxInfo info)
    {
        int processID;
        IntPtr _NativeWindowHandle;
        string nombreVentanaPrincipal;

        Win32APITools.GetWindowThreadProcessId(hwnd, out processID);

        if (Win32APITools.IsWindowVisible(hwnd)) return true;

        nombreVentanaPrincipal = System.Diagnostics.Process.GetProcessById(processID).MainWindowTitle;
        _NativeWindowHandle = System.Diagnostics.Process.GetProcessById(processID).MainWindowHandle;

        if (!string.IsNullOrEmpty(info.regexVentanaPrincipal))
        {
            var regex = new System.Text.RegularExpressions.Regex(info.regexVentanaPrincipal);
            if (regex.IsMatch(nombreVentanaPrincipal))
            {
                if (!info.handler_Name.ContainsKey(_NativeWindowHandle)) info.handler_Name.Add(_NativeWindowHandle, nombreVentanaPrincipal);
                info.encontrado = true;
                return true;
            }
        }
        else if (processID == info.processID)
        {
            if (!info.handler_Name.ContainsKey(_NativeWindowHandle)) info.handler_Name.Add(_NativeWindowHandle, nombreVentanaPrincipal);
            info.encontrado = true;
            return true;
        }
        else if (info.encontrado) return false;

        info.contadorBusquedas = info.contadorBusquedas + 1;

        return info.contadorBusquedas < 50;
    }

    /// <summary>
    /// Devuelve el handler de la ventana asociada al proceso
    /// </summary>
    /// <param name="pid" />Id del proceso
    /// <returns>handler de la ventana</returns>
    public static System.Collections.Generic.Dictionary<IntPtr, string> GetProcessWindowHandlerByPID(int pid)
    {

        //Delegado con el proceso auxiliar de búsqueda
        EnumWindowsProc getHandlerVentana = new EnumWindowsProc(_GetProcessWindowHandler);
        //Informacion auxiliar
        AuxInfo informacion = new AuxInfo();
        informacion.processID = pid;

        while (EnumDesktopWindows(IntPtr.Zero, getHandlerVentana, informacion)) ;

        return informacion.handler_Name;
    }

    /// <summary>
    /// Devuelve el handler de la ventana asociada al proceso
    /// </summary>
    /// <param name="pid" />Id del proceso
    /// <returns>handler de la ventana</returns>
    public static System.Collections.Generic.Dictionary<IntPtr, string> GetProcessWindowHandlerByName(string nombreVentana)
    {
        //Delegado con el proceso auxiliar de búsqueda
        EnumWindowsProc getHandlerVentana = new EnumWindowsProc(_GetProcessWindowHandler);
        //Informacion auxiliar
        AuxInfo informacion = new AuxInfo();
        informacion.regexVentanaPrincipal = nombreVentana;

        while (EnumDesktopWindows(IntPtr.Zero, getHandlerVentana, informacion)) ;

        return informacion.handler_Name;
    }

    // Importamos SendMessage
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    // Definición del mensaje fantasma
    public const uint WM_NULL = 0x0000;

    /// <summary>
    /// Espera hasta que una ventana (por handle) esté lista para interacción.
    /// Comprueba WindowPattern.ReadyForUserInteraction, disponibilidad de hijos en el árbol UIA,
    /// estado de respuesta (IsHungAppWindow) y realiza nudges con WM_NULL para sincronizar.
    /// Devuelve true si la ventana está lista antes del timeout.
    /// </summary>
    public static bool WaitForWindowReady(IntPtr hwnd, Process? process, int timeoutMs = 15000, Func<AutomationElement, bool>? readyPredicate = null)
    {
        if (hwnd == IntPtr.Zero) return false;

        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs)
        {
            try
            {
                if (IsHungAppWindow(hwnd))
                {
                    return false;
                }

                AutomationElement? element = null;
                try
                {
                    element = AutomationElement.FromHandle(hwnd);
                }
                catch
                {
                    element = null;
                }

                if (element != null)
                {
                    // Si se proporciona un predicado personalizado, usarlo
                    if (readyPredicate != null)
                    {
                        try
                        {
                            if (readyPredicate(element)) return true;
                        }
                        catch { /* no falle la espera por excepciones del predicado */ }
                    }
                    else
                    {
                        // Preferir WindowPattern si está disponible
                        if (element.TryGetCurrentPattern(WindowPattern.Pattern, out object pattern))
                        {
                            if (((WindowPattern)pattern).Current.WindowInteractionState == WindowInteractionState.ReadyForUserInteraction)
                                return true;
                        }

                        // Fallback: comprobar que el árbol UIA tiene hijos (indica que la ventana se ha poblado)
                        try
                        {
                            var descendants = element.FindAll(TreeScope.Descendants, Condition.TrueCondition);
                            if (descendants != null && descendants.Count > 0)
                            {
                                return true;
                            }
                        }
                        catch { /* Ignore transient UIA errors */ }
                    }
                }

                // Intentar sincronizar: esperar a que el proceso esté idle y enviar WM_NULL para "despertarlo"
                try
                {
                    if (process != null && !process.HasExited)
                    {
                        // WaitForInputIdle puede bloquear; usar tentativa corta si está disponible
                        try { process.WaitForInputIdle(100); } catch { try { process.WaitForInputIdle(); } catch { } }
                        SendMessage(hwnd, WM_NULL, IntPtr.Zero, IntPtr.Zero);
                    }
                }
                catch { /* no bloquear la espera por errores en el proceso */ }
            }
            catch { /* ignorar y reintentar */ }

            Thread.Sleep(200);
        }

        return false;
    }
}
