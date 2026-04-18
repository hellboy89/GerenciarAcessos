using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PegarDadosMemoriaRAM
{
    public class PegarDadosMemoriaRAMClass
    {

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;

            public MEMORYSTATUSEX()
            {
                dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        public static void GetMemoryStatus(out double totalMemoryGB, out double availableMemoryGB)
        {
            var memoryStatus = new MEMORYSTATUSEX();
            if (GlobalMemoryStatusEx(memoryStatus))
            {
                totalMemoryGB = ConvertBytesToGB(memoryStatus.ullTotalPhys);
                availableMemoryGB = ConvertBytesToGB(memoryStatus.ullAvailPhys);
            }
            else
            {
                throw new InvalidOperationException("Failed to retrieve memory status.");
            }
        }
        private static double ConvertBytesToGB(ulong bytes)
        {
            return bytes / (1024.0 * 1024.0 * 1024.0);
        }

    }
}
