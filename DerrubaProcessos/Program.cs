using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Diagnostics;
using VerificaPermissaoAPP;
using System.DirectoryServices.ActiveDirectory;
using System.Windows.Forms;

namespace DerrubaProcessos
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new DerrubaProcessos());
            //Application.Run(new DerrubaHD());

            // Matar processo abaixo daquele erro na hora de abrir o combo.
            Process.GetProcessesByName("wscript").ToList().ForEach(p => p.Kill());

            //Descomenta as linhas abaixo antesd e colocar em produ��o, a linha abaixo vai definir a permiss�o de acesso, s� abre com o aplicativo completo se for Domain Admin.

            bool verificaSeDomainAdmin = VerificaPermissaoAPPClass.IsDomainAdmin();
            string verificaUsuario = Environment.UserName;

            if (nomeDominio().Contains("corp-domain"))
            {
                if (verificaSeDomainAdmin || verificaUsuario.ToUpper().Contains("SUPERVISOR"))
                {
                    Application.Run(new DerrubaProcessos());
                }
                else
                {
                    Application.Run(new DerrubaHD());
                }
            }
            else
            {
                MessageBox.Show("Voc� n�o tem permiss�o para executar fora do dom�nio corporativo!", "Acesso BLOQUEADO!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string nomeDominio()
        {
            Domain domain = Domain.GetCurrentDomain();
            return domain.Name;
        }
    }
}

