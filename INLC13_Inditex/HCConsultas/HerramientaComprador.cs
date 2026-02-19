using INLC13_Inditex.core;
using INLC13_Inditex.utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;

namespace INLC13_Inditex.HCConsultas
{
    public class HerramientaComprador:Ventana
    {
        public enum App
        {
            RK, EV, MT, AH
        }

        //TODO: completar el metodo
        public void abreApp<T>(/*App app, */out T ventana, int timeout = 60000) where T : Ventana, new()
        {
            Rect rect = Rect.Empty;
            string nombreVentana = string.Empty;

            switch (typeof(T))
            {
                case Type type when type == typeof(Multitransferencia):
                    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\MT.jpg");
                    nombreVentana = ".*Multitransferencia.*";
                    break;
                //case Type type when type == typeof(Ranking):
                //    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\RK.jpg");
                //    nombreVentana = ".*Ranking.*";
                //    break;
                //case Type type when type == typeof(EnviadoVendido):
                //    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\EV.jpg");
                //    nombreVentana = ".*Enviado / Vendido.*";
                //    break;
                //case Type type when type == typeof(AnalisisHistorico):
                //    rect = ImageFinder.FindImageOnScreen(@"C:\Users\jperiscal\source\repos\INLC13_Inditex_Testing-Tools\INLC13_Inditex\HCConsultas\data\AH.jpg");
                //    nombreVentana = ".*Análisis.*";
                //    break;
                case Type type when type == typeof(Ventana):
                    break;
                default:
                    throw new NotImplementedException();
            }
            //this.AplicationAutomationElements["principal"].SetFocus();

            var element = AutomationElement.FromPoint(new System.Windows.Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2));

            if (element is null) throw new Exception("No se ha encontrado elemento por imagen en el metodo 'abreApp'");

            Aplicacion.click(element);

            ventana = this.app.EsperaPorVentanaPorNombre<T>(nombreVentana).GetAwaiter().GetResult();
        }
    }
}
