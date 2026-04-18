using Cassia;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace UsuariosListar
{
    public static class UsuariosListarClass
    {
        public static void logoffUsuario(string userName)
        {
            ITerminalServicesManager manager = new TerminalServicesManager();
            using (ITerminalServer server = manager.GetLocalServer())
            {
                server.Open();
                foreach (ITerminalServicesSession session in server.GetSessions())
                {
                    NTAccount account = session.UserAccount;
                    if (account != null)
                    {
                        string[] parts = account.ToString().Split('\\');
                        string sessionUser = parts.Length > 1 ? parts[1] : parts[0];
                        if (sessionUser.Equals(userName, StringComparison.OrdinalIgnoreCase))
                        {
                            session.Logoff();
                            break;
                        }
                    }
                }
            }
        }

        public static List<string> listaUsuariosDesconectados()
        {
            
            ITerminalServicesManager manager = new TerminalServicesManager();
            using (ITerminalServer server = manager.GetLocalServer())
            {
                server.Open();
                Console.WriteLine("Usuários desconectados via RDP:");
                List<string> users = new List<string>();
                foreach (ITerminalServicesSession session in server.GetSessions())
                {
                    // Verifica se o estado da sessão é desconectado
                    if (session.ConnectionState == ConnectionState.Disconnected)
                    {
                        NTAccount account = session.UserAccount;
                        if (account != null)
                        {
                            string[] parts = account.ToString().Split('\\');
                            string username = parts.Length > 1 ? parts[1] : parts[0];
                            users.Add(username);
                        }
                    }
                }
                users.Sort();

                return users;
            }
        }

        public static List<string> listaUsuariosTodos()
        {
            ITerminalServicesManager manager = new TerminalServicesManager();
            using (ITerminalServer server = manager.GetLocalServer())
            {
                server.Open();

                // Obtém o nome de usuário do usuário atual
                string meuUsuario = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\').Last();

                List<string> users = new List<string>();
                foreach (ITerminalServicesSession session in server.GetSessions())
                {
                    NTAccount account = session.UserAccount;
                    if (account != null)
                    {
                        string[] parts = account.ToString().Split('\\');
                        string username = parts.Length > 1 ? parts[1] : parts[0];
                        // Verifica se o nome de usuário atual é diferente do nome de usuário da sessão
                        if (!username.Equals(meuUsuario, StringComparison.OrdinalIgnoreCase))
                        {
                            users.Add(username);
                        }
                    }
                }

                users.Sort();

                return users;
            }
        }

        public static void controleSessao(string usuario, bool mexerSessao = false)
        {
            string id = pegarIDUsuarios(usuario);

            string command = $"mstsc /shadow:{id} /noConsentPrompt";

            if (mexerSessao == true)
            {
                command = $"mstsc /shadow:{id} /control /noConsentPrompt";
            }

            // Create a new process info structure
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-Command \"{command}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // Create the process
            using (Process process = new Process())
            {
                process.StartInfo = psi;

                // Start the process
                process.Start();

                // Read the output (if needed)
                string output = process.StandardOutput.ReadToEnd();
                string errors = process.StandardError.ReadToEnd();

                process.WaitForExit();

                Console.WriteLine("Output: " + output);
                Console.WriteLine("Errors: " + errors);
            }
        }

        public static void controleSessaoHD(string usuario, bool mexerSessao = false)
        {
            string id = pegarIDUsuarios(usuario);

            string command = $"mstsc /shadow:{id}";

            if (mexerSessao == true)
            {
                command = $"mstsc /shadow:{id} /control";
            }

            // Create a new process info structure
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-Command \"{command}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // Create the process
            using (Process process = new Process())
            {
                process.StartInfo = psi;

                // Start the process
                process.Start();

                // Read the output (if needed)
                string output = process.StandardOutput.ReadToEnd();
                string errors = process.StandardError.ReadToEnd();

                process.WaitForExit();

                Console.WriteLine("Output: " + output);
                Console.WriteLine("Errors: " + errors);
            }
        }

        public static string pegarIDUsuarios(string usuario)
        {
            Process process = new Process();
            process.StartInfo.FileName = "qwinsta";
            process.StartInfo.Arguments = "/server:localhost";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.Start();

            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            var lines = output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3 && parts[1].Equals(usuario, StringComparison.OrdinalIgnoreCase))
                {
                    return parts[2];
                }
            }

            return null;
        }
    }
}
