using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using DerrubaProcessos;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using PegarDadosMemoriaRAM;
using System.Net.NetworkInformation;
using System.Net;
using System.Net.Sockets;

namespace InfoServidor
{
    public class InfoServidorClass
    {
        public static DateTime dataInicializacaoWin()
        {
            var uptime = new PerformanceCounter("System", "System Up Time");
            uptime.NextValue(); // Primeira chamada deve ser ignorada
            TimeSpan upTimeSpan = TimeSpan.FromSeconds(uptime.NextValue());

            DateTime lastBootTime = DateTime.Now - upTimeSpan;
            return lastBootTime;
        }

        public static string pegaOSVersao()
        {
            string productName = string.Empty;
            try
            {
                // Abrir chave do registro onde a informação do SO está armazenada
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        // Obter o nome do produto do sistema operacional
                        object productNameObj = key.GetValue("ProductName");
                        if (productNameObj != null)
                        {
                            productName = productNameObj.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                productName = "Erro ao obter a versão do sistema operacional: " + ex.Message;
            }

            return productName;
        }

        public static int pegaCoresCPU()
        {
            return Environment.ProcessorCount;
        }

        public static int pegaMemoriaGB()
        {
            double totalMemoryGB, availableMemoryGB;
            PegarDadosMemoriaRAMClass.GetMemoryStatus(out totalMemoryGB, out availableMemoryGB);

            int convertParaInt = (int)Math.Ceiling(totalMemoryGB);

            return convertParaInt;
        }

        public static string pegaHostnameServidor()
        {
            string hostname = Dns.GetHostName();
            return hostname;
        }

        public static string pegaIPPrivado()
        {
            string localIP = String.Empty;

            // Obtém a lista de endereços IP associados ao host local
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                // Filtra endereços IPv4
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }

            return localIP;
        }

        public static int pegaTotalDisco(string letraDisco)
        {
            DriveInfo drive = new DriveInfo(letraDisco);

            // Converte o tamanho total de bytes para gigabytes e arredonda para cima
            long totalSizeBytes = drive.TotalSize;
            double totalSizeGB = (double)totalSizeBytes / (1024 * 1024 * 1024);
            int roundedTotalSizeGB = (int)Math.Ceiling(totalSizeGB);
            return roundedTotalSizeGB;
        }

        public static int pegaDiscoLivre(string letraDisco)
        {
            DriveInfo drive = new DriveInfo(letraDisco);

            // Converte o espaço livre de bytes para gigabytes e arredonda para cima
            long freeSpaceBytes = drive.AvailableFreeSpace;
            double freeSpaceGB = (double)freeSpaceBytes / (1024 * 1024 * 1024);
            int roundedFreeSpaceGB = (int)Math.Ceiling(freeSpaceGB);
            return roundedFreeSpaceGB;
        }
    }
}
