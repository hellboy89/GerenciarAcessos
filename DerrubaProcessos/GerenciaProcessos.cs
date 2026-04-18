using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GerenciaProcessos
{
    public static class GerenciaProcessosClass
    {
        public static string GetProcessUser(Process process)
        {
            IntPtr processHandle = IntPtr.Zero;
            try
            {
                OpenProcessToken(process.Handle, 8, out processHandle);
                WindowsIdentity wi = new WindowsIdentity(processHandle);
                // Dividindo a string pelo caractere de barra invertida e pegando apenas o nome do usuário
                string userName = wi.Name.Contains("\\") ? wi.Name.Split('\\')[1] : wi.Name;
                return userName;
            }
            catch
            {
                return "Desconhecido";
            }
            finally
            {
                if (processHandle != IntPtr.Zero)
                {
                    CloseHandle(processHandle);
                }
            }
        }

        [System.Runtime.InteropServices.DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        public static void matarProcesso(int processId)
        {
            try
            {
                Process process = Process.GetProcessById(processId);
                process.Kill();
                Console.WriteLine("Processo {0} finalizado com sucesso.", processId);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Processo {0} não encontrado: {1}", processId, ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao finalizar o processo {0}: {1}", processId, ex.Message);
            }
        }
    }
}

