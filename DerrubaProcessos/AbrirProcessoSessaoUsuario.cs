using System;
using System.Diagnostics;

namespace abrirSessaoUsuario
{
    public class abrirSessaoUsuarioClass
    {
        public static void AbrirAppSessaoCliente(string idProcesso, string caminhoProcesso)
        {
            // Caminho para o PsExec
            string psexecPath = @"C:\Scripts\PSTools\PsExec.exe";

            // Verifique se o caminho do executável é válido
            if (!System.IO.File.Exists(caminhoProcesso))
            {
                Console.WriteLine($"O caminho do executável não é válido: {caminhoProcesso}");
                return;
            }

            // Verifique se o PsExec existe no caminho especificado
            if (!System.IO.File.Exists(psexecPath))
            {
                Console.WriteLine($"O caminho para o PsExec não é válido: {psexecPath}");
                return;
            }

            // Construir o comando para executar o aplicativo na sessão remota
            string arguments = $"/accepteula -i {idProcesso} -s -d \"{caminhoProcesso}\"";

            try
            {
                // Configurar o processo para executar o PsExec
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = psexecPath,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                // Iniciar o processo
                using (Process process = Process.Start(startInfo))
                {
                    // Capturar a saída padrão e o erro padrão
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    // Verificar o código de saída do processo
                    if (process.ExitCode == 0)
                    {
                        Console.WriteLine("Aplicativo iniciado com sucesso.");
                        Console.WriteLine(output);
                    }
                    else
                    {
                        Console.WriteLine("Erro ao iniciar o aplicativo.");
                        Console.WriteLine(error);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao tentar iniciar o aplicativo: {ex.Message}");
            }
        }
    }
}
