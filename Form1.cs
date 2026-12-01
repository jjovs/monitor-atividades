using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MonitorProdutividade
{
    // CLASSE Form1 (INTERFACE)
    // Só exibe o estado e dispara os métodos do Monitor e do ServicoEmail.
    // Um Timer chama o monitor a cada 1 segundo.
    public class Form1 : Form
    {
        private MonitorAtividade monitor;
        private ServicoEmail servicoEmail;
        private Timer timer;

        private Label lblTitulo;
        private Label lblAtual;
        private Label lblStatus;
        private ListView lista;
        private Button btnIniciar;
        private Button btnParar;
        private Button btnSalvar;
        private Button btnEmail;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblSenha;
        private TextBox txtSenha;

        public Form1()
        {
            monitor = new MonitorAtividade();
            servicoEmail = new ServicoEmail();
            ConstruirInterface();

            // Timer dispara a cada 1000 ms (1 segundo)
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += new EventHandler(Timer_Tick);
            timer.Start();
        }

        private void ConstruirInterface()
        {
            this.Text = "Monitor de Atividades - Time Tracker";
            this.Size = new Size(620, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            lblTitulo = new Label();
            lblTitulo.Text = "Monitor de Atividades (Time Tracker)";
            lblTitulo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;

            lblAtual = new Label();
            lblAtual.Text = "Janela ativa: ---";
            lblAtual.Location = new Point(20, 50);
            lblAtual.Size = new Size(560, 22);
            lblAtual.ForeColor = Color.DarkBlue;

            // Tabela de uso
            lista = new ListView();
            lista.Location = new Point(20, 80);
            lista.Size = new Size(560, 240);
            lista.View = View.Details;
            lista.FullRowSelect = true;
            lista.GridLines = true;
            lista.Columns.Add("Aplicativo", 380);
            lista.Columns.Add("Tempo de uso", 160);

            // Botões de controle
            btnIniciar = new Button();
            btnIniciar.Text = "Iniciar";
            btnIniciar.Location = new Point(20, 335);
            btnIniciar.Size = new Size(140, 40);
            btnIniciar.Click += new EventHandler(BtnIniciar_Click);

            btnParar = new Button();
            btnParar.Text = "Parar";
            btnParar.Location = new Point(170, 335);
            btnParar.Size = new Size(140, 40);
            btnParar.Enabled = false;
            btnParar.Click += new EventHandler(BtnParar_Click);

            btnSalvar = new Button();
            btnSalvar.Text = "Salvar Relatório (.txt)";
            btnSalvar.Location = new Point(320, 335);
            btnSalvar.Size = new Size(260, 40);
            btnSalvar.Click += new EventHandler(BtnSalvar_Click);

            // Área de e-mail
            lblEmail = new Label();
            lblEmail.Text = "Seu Gmail:";
            lblEmail.Location = new Point(20, 395);
            lblEmail.AutoSize = true;

            txtEmail = new TextBox();
            txtEmail.Location = new Point(110, 392);
            txtEmail.Size = new Size(230, 25);

            lblSenha = new Label();
            lblSenha.Text = "Senha de app:";
            lblSenha.Location = new Point(355, 395);
            lblSenha.AutoSize = true;

            txtSenha = new TextBox();
            txtSenha.Location = new Point(460, 392);
            txtSenha.Size = new Size(120, 25);
            txtSenha.UseSystemPasswordChar = true;

            btnEmail = new Button();
            btnEmail.Text = "Enviar Relatório por E-mail";
            btnEmail.Location = new Point(20, 430);
            btnEmail.Size = new Size(560, 40);
            btnEmail.Click += new EventHandler(BtnEmail_Click);

            lblStatus = new Label();
            lblStatus.Text = "Pronto. Clique em Iniciar para começar a monitorar.";
            lblStatus.Location = new Point(20, 485);
            lblStatus.Size = new Size(560, 22);
            lblStatus.ForeColor = Color.DimGray;

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblAtual);
            this.Controls.Add(lista);
            this.Controls.Add(btnIniciar);
            this.Controls.Add(btnParar);
            this.Controls.Add(btnSalvar);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnEmail);
            this.Controls.Add(lblStatus);
        }

        // Executado a cada segundo
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!monitor.Ativo) return;

            monitor.Atualizar(1);
            lblAtual.Text = "Janela ativa: " + monitor.AppAtual +
                            "  |  " + monitor.TituloAtual;
            AtualizarLista();
        }

        private void AtualizarLista()
        {
            lista.BeginUpdate();
            lista.Items.Clear();
            foreach (RegistroDeUso r in monitor.ObterResumo())
            {
                ListViewItem item = new ListViewItem(r.NomeApp);
                item.SubItems.Add(r.Tempo.ToString(@"hh\:mm\:ss"));
                lista.Items.Add(item);
            }
            lista.EndUpdate();
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            monitor.Iniciar();
            btnIniciar.Enabled = false;
            btnParar.Enabled = true;
            lblStatus.Text = "Monitorando... troque de janela para ver o tempo somar.";
        }

        private void BtnParar_Click(object sender, EventArgs e)
        {
            monitor.Parar();
            btnIniciar.Enabled = true;
            btnParar.Enabled = false;
            lblStatus.Text = "Monitoramento pausado.";
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            string caminho = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "relatorio_uso.txt");
            File.WriteAllText(caminho, monitor.GerarRelatorio());
            lblStatus.Text = "Relatório salvo em: " + caminho;
            MessageBox.Show("Relatório salvo em:\n" + caminho, "Salvo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEmail_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text.Length == 0 || txtSenha.Text.Length == 0)
            {
                MessageBox.Show("Preencha seu Gmail e a senha de app.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                servicoEmail.Enviar(
                    txtEmail.Text,
                    txtSenha.Text,
                    "Relatório de Uso - Time Tracker",
                    monitor.GerarRelatorio());

                lblStatus.Text = "E-mail enviado para " + txtEmail.Text;
                MessageBox.Show("Relatório enviado com sucesso!", "E-mail",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null)
                    msg += "\n\nCausa: " + ex.InnerException.Message;
                MessageBox.Show("Erro ao enviar e-mail:\n" + msg, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
