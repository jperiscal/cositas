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
        protected string domain;
        protected string password;
        protected string ijpl;
        protected string fileName;
        public HCConsultasUno(string expresionRegular, string nombreProceso) : base(expresionRegular, nombreProceso)
        {
            this.usuario = "juanpp";
            this.domain = "central";
            this.password = "a$g8niOf$af8hof";
            this.ijpl = "https://axinweb.central.inditex.grp/aplicaciones/logisticacomercial/LOCMAPPCLI-HCConsulta1/run_pro.ijlp";
            this.fileName =@"C:\Program Files\AmigaLauncher\amglauncher.exe";
        }

        public override void Start()
        {
            System.Diagnostics.Process proc = new();
            proc.StartInfo.FileName = this.fileName;
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.user.name={this.usuario}");
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.user.password={this.password}");
            proc.StartInfo.ArgumentList.Add($"-J-Djnlp.remoteAccessDomain={this.domain}");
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
    }
}
