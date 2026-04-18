using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.DirectoryServices;
using static System.Net.Mime.MediaTypeNames;

namespace EnviarMensagemUsuario
{
    public static class EnviarMensagemUsuarioClass
    {
        public static void EnviarMensagem(string usuario, string mensagem)
        {
            var pegaID = pegaIDUsuario(usuario);

            ExecutarComandoPowerShell($"Send-RDUserMessage -HostServer 'localhost' -UnifiedSessionID '{pegaID}' -MessageTitle '{mensagem}' -MessageBody ' '");
        }

        public static int pegaIDUsuario(string usuario)
        {
            // Executa o comando query session para obter as sessões ativas
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "query.exe",
                    Arguments = $"session {usuario}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };

            process.Start();

            // Lê a saída do comando
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            // Processa a saída para encontrar o ID da sessão
            string[] lines = output.Split('\n');
            foreach (string line in lines)
            {
                if (line.Contains(usuario, StringComparison.OrdinalIgnoreCase))
                {
                    string[] tokens = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (tokens.Length > 2 && int.TryParse(tokens[2], out int sessionId))
                    {
                        return sessionId;  // Retorna o ID da sessão
                    }
                }
            }

            return -1;  // Retorna -1 se o usuário não for encontrado
        }

        static void ExecutarComandoPowerShell(string comando)
        {
            try
            {
                // Criação de um processo para executar o PowerShell
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "powershell.exe";
                psi.Arguments = $"-NoProfile -Command {comando}";
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;

                // Inicia o processo
                Process processo = Process.Start(psi);

                // Lê e exibe a saída padrão
                string output = processo.StandardOutput.ReadToEnd();
                Console.WriteLine(output);

                // Lê e exibe a saída de erro
                string error = processo.StandardError.ReadToEnd();
                Console.WriteLine(error);

                // Espera até que o processo seja concluído
                processo.WaitForExit();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }
    }
}
