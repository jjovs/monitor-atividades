using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MonitorProdutividade
{
    // CLASSE Win32
    // Responsabilidade: concentrar o acesso à DLL de sistema user32.dll.
    // É aqui que o projeto usa "recursos do sistema operacional": as
    // funções abaixo são importadas da user32.dll via P/Invoke
    // (Platform Invocation Services).
    public static class Win32
    {
        // Devolve o "handle" (identificador) da janela que está em primeiro
        // plano (a janela ativa) naquele instante.
        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        // Copia o texto (título) da janela para um buffer.
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        // Tamanho do título da janela.
        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        // Descobre o ID do processo dono de uma janela.
        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        // Método auxiliar: devolve o título da janela como string.
        public static string ObterTitulo(IntPtr hwnd)
        {
            int tam = GetWindowTextLength(hwnd);
            if (tam == 0) return "(sem título)";

            StringBuilder sb = new StringBuilder(tam + 1);
            GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }
    }
}
