using System;

namespace MonitorProdutividade
{
    // CLASSE RegistroDeUso
    // Responsabilidade: guardar quanto tempo foi usado UM aplicativo.
    // Sabe: nome do app e tempo acumulado. Faz: acumular tempo.
    public class RegistroDeUso
    {
        private string nomeApp;   // ENCAPSULAMENTO: atributos privados
        private TimeSpan tempo;

        public RegistroDeUso(string nomeApp)  // CONSTRUTOR
        {
            this.nomeApp = nomeApp;
            this.tempo = TimeSpan.Zero;
        }

        public string NomeApp { get { return nomeApp; } }
        public TimeSpan Tempo { get { return tempo; } }

        // Acumula os segundos passados no aplicativo
        public void Adicionar(int segundos)
        {
            tempo = tempo.Add(TimeSpan.FromSeconds(segundos));
        }

        public override string ToString()
        {
            return nomeApp.PadRight(25) + tempo.ToString(@"hh\:mm\:ss");
        }
    }
}
