using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace LogArquivo
{
    public static class LogClass
    {
        private static string URLLog = @"C:\Scripts\Logs\LOG_ProcessManager.log";

        public static void escreverLog(string mensagemLog)
        {
            // Obtém a data e hora atual formatada
            criarArqLog();

            // Formata a mensagem de log
            string logEntry = $"{pegarData()} => Usuário: {nomeUsuario()} => Mensagem: {mensagemLog}";

            // Escreve a mensagem de log no arquivo
            using (StreamWriter sw = File.AppendText(URLLog))
            {
                sw.WriteLine(logEntry);
            }
        }

        private static string nomeUsuario()
        {
            return Environment.UserName;
        }

        private static string pegarData()
        {
            // Obtém a data e hora atual
            DateTime now = DateTime.Now;

            // Formata a data e hora no padrão DD/MM/AAAA HH:MM:SS
            string formattedDate = now.ToString("dd/MM/yyyy HH:mm:ss");

            return formattedDate;
        }

        private static void criarArqLog()
        {
            string logFilePath = URLLog;
            diretorioLog(logFilePath);
        }

        private static void diretorioLog(string logFilePath)
        {
            // Obtém o diretório do arquivo
            string directoryPath = Path.GetDirectoryName(logFilePath);

            // Verifica se o diretório existe, caso contrário, cria-o
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                Console.WriteLine("Diretório criado: " + directoryPath);
            }

            // Verifica se o arquivo existe, caso contrário, cria-o
            if (!File.Exists(logFilePath))
            {
                File.Create(logFilePath).Close();
                Console.WriteLine("Arquivo de log criado: " + logFilePath);
            }
            else
            {
                Console.WriteLine("Arquivo de log já existe: " + logFilePath);
            }
        }

    }

}
