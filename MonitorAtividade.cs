using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace MonitorProdutividade
{
    // CLASSE MonitorAtividade
    // Responsabilidade: o "cérebro" do programa. A cada segundo descobre
    // qual aplicativo está ativo (usando a Win32/user32.dll) e soma o tempo
    // no RegistroDeUso correspondente. Faz ASSOCIAÇÃO: contém vários
    // objetos RegistroDeUso.
    public class MonitorAtividade
    {
        private Dictionary<string, RegistroDeUso> registros;
        private bool ativo;

        public MonitorAtividade()
        {
            registros = new Dictionary<string, RegistroDeUso>();
            ativo = false;
        }

        public bool Ativo { get { return ativo; } }
        public string AppAtual { get; private set; }
        public string TituloAtual { get; private set; }

        public void Iniciar() { ativo = true; }
        public void Parar() { ativo = false; }

        // Chamado pelo Timer a cada tick. 'segundos' = duração do intervalo.
        public void Atualizar(int segundos)
        {
            if (!ativo) return;

            IntPtr hwnd = Win32.GetForegroundWindow();
            if (hwnd == IntPtr.Zero) return;

            string titulo = Win32.ObterTitulo(hwnd);
            string app = ObterNomeProcesso(hwnd);

            AppAtual = app;
            TituloAtual = titulo;

            // Se o app ainda não tem registro, cria um
            if (!registros.ContainsKey(app))
                registros[app] = new RegistroDeUso(app);

            registros[app].Adicionar(segundos);
        }

        // Usa o PID da janela (via user32) para achar o nome do processo.
        private string ObterNomeProcesso(IntPtr hwnd)
        {
            try
            {
                uint pid;
                Win32.GetWindowThreadProcessId(hwnd, out pid);
                Process p = Process.GetProcessById((int)pid);
                return p.ProcessName;
            }
            catch
            {
                return "Desconhecido";
            }
        }

        // Lista de registros ordenada do maior tempo para o menor
        public List<RegistroDeUso> ObterResumo()
        {
            List<RegistroDeUso> lista = new List<RegistroDeUso>(registros.Values);
            lista.Sort((a, b) => b.Tempo.CompareTo(a.Tempo));
            return lista;
        }

        // Monta o texto do relatório de uso (usado na tela e no e-mail)
        public string GerarRelatorio()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== RELATORIO DE USO DE APLICATIVOS ===");
            sb.AppendLine("Gerado em: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            sb.AppendLine();
            sb.AppendLine("Aplicativo".PadRight(25) + "Tempo de uso");
            sb.AppendLine("------------------------------------------");

            foreach (RegistroDeUso r in ObterResumo())
                sb.AppendLine(r.ToString());

            return sb.ToString();
        }
    }
}
