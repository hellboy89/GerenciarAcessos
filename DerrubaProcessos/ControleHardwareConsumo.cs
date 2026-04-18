using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace ControleHW
{
    public static class ControleHardwareConsumo
    {
        // Contadores estáticos reutilizáveis — evita recriar a cada leitura
        private static readonly PerformanceCounter _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        private static readonly PerformanceCounter _ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
        private static readonly object _cpuLock = new object();
        private static readonly object _ramLock = new object();

        static ControleHardwareConsumo()
        {
            // Primeira leitura sempre retorna 0; descartamos aqui
            _cpuCounter.NextValue();
            _ramCounter.NextValue();
        }

        public static int porcentagemConsumoCPU()
        {
            // Sem Sleep: com intervalo de 5s entre chamadas, a leitura já é precisa
            lock (_cpuLock)
            {
                return Convert.ToInt32(_cpuCounter.NextValue());
            }
        }

        public static int porcentagemConsumoMemoria()
        {
            lock (_ramLock)
            {
                return Convert.ToInt32(_ramCounter.NextValue());
            }
        }

        public static string reiniciaServidor()
        {
            ProcessStartInfo processStartInfo = new ProcessStartInfo("shutdown", "/r /t 0"); // "/r" é para reiniciar, "/t 0" define o tempo de espera para 0 segundos
            processStartInfo.CreateNoWindow = true; // Não criar uma janela para o processo
            processStartInfo.UseShellExecute = false; // Não usar o shell do sistema para executar o processo
            Process process = Process.Start(processStartInfo); // Inicia o processo de reinicialização
            process.WaitForExit(); // Espera o processo terminar
            int exitCode = process.ExitCode; // Pode ser usado para verificar se a reinicialização foi iniciada com sucesso
            return "Reinicialização iniciada com sucesso.";

        }

        public static string horario()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
