using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apps
{
    public class AppsClass
    {
        public static void abrirProcessoApp(string diretorioApp)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo(diretorioApp)
            {
                UseShellExecute = true
            };
            Process.Start(startInfo);
        }

        public static void executarGPUpdate()
        {
            string fileName = "cmd.exe";
            string arguments = "/c gpupdate /force & pause";

            ProcessStartInfo procInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = true,
                Verb = "runas"
            };

            Process proc = new Process
            {
                StartInfo = procInfo
            };
            proc.Start();
            proc.WaitForExit();
        }
    }
}
