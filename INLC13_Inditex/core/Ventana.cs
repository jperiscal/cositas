using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INLC13_Inditex.core;

public class Ventana
{
    public Aplicacion app { get; set; }
    public System.Text.RegularExpressions.Regex RegexTitulo { get; set; }
    public nint WindowHandler { get; set; }
    public string titulo { get; set; }
    public System.Windows.Automation.AutomationElement ElementoVentana { get; set; }
}
