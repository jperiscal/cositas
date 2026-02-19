using INLC13_Inditex.core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;

namespace INLC13_Inditex.HCConsultas
{
    public class Multitransferencia : Ventana
    {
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
        public void setConfiguracion(string configuracion)
        {
            var configuraciones = this.ElementoVentana
                .FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.NameProperty, "Mis Configuraciones:")).CachedParent
                .FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.ClassNameProperty, "ComboBox"));

            var patterns = configuraciones?.GetSupportedPatterns();

            throw new NotImplementedException();
        }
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
