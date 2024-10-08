using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INLC13_Inditex
{
    internal class HCConsultasUno : Aplicacion
    {
        protected string usuario;
        protected string dominio;
        protected string password;
        protected string ijpl;
        protected string fileName;
        public HCConsultasUno(string usuario, string dominio, string pwd, string ijlp, string launcher, string expresionRegular, string nombreProceso) : base(expresionRegular, nombreProceso)
        {
            this.usuario = usuario;
            this.dominio = dominio;
            this.password = pwd;
            this.ijpl = ijlp;
            this.fileName = launcher;
        }

        public override void Start()
        {
            System.Diagnostics.Process proc = new();
            proc.StartInfo.FileName = this.fileName;
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.user.name={this.usuario}");
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.user.password={this.password}");
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.remoteAccessDomain={this.dominio}");
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.remoteAccessUser={this.usuario}");
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.remoteAccessPassword={this.password}");
            proc.StartInfo.ArgumentList.Add($"-J-Dauthentication.user={this.usuario}");
            proc.StartInfo.ArgumentList.Add($"-J-Dauthentication.pass={this.password}");
            proc.StartInfo.ArgumentList.Add($"-J-Dservice.user={this.usuario}");
            proc.StartInfo.ArgumentList.Add($"-J-Dservice.password={this.password}");
            proc.StartInfo.ArgumentList.Add("-J-Djnlp.url.authentication.mode=BASIC");
            proc.StartInfo.ArgumentList.Add(this.ijpl);

            proc.Start();

            this.subscribe();
        }

        public override void Stop()
        {
            throw new NotImplementedException();
        }

        public enum App
        {
            RK,EV,MT,AH
        }

        public void abreApp(App app)
        {
            throw new NotImplementedException();
        }

        public void setFecha()
        {
            throw new NotImplementedException();
        }

        public void setSeccion(string seccion)
        {
            throw new NotImplementedException();
        }
        public void setCampaña(int temporada, int anno)
        {
            throw new NotImplementedException();
        }
        public void setCriterioVenta(string criterio)
        {
            throw new NotImplementedException();
        }
        public void setConfiguracion(string configuracion)
        {
            throw new NotImplementedException();
        }
        public void setDoblesReferencias(bool check)
        {
            throw new NotImplementedException();
        }
        public void setNivelPresentacion(string[] niveles)
        {
            throw new NotImplementedException();
        }
    }
}
