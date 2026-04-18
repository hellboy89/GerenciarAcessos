using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System;
using System.Diagnostics;
using System.Security.Principal;
using Cassia;
using System.Threading;
using System.Configuration;
using ControleHW;
using UsuariosListar;
using EnviarMensagemUsuario;
using System.Windows.Forms;
using GerenciaProcessos;
using InfoServidor;
using Apps;
using System.Text;
using LogArquivo;
using System.Linq.Expressions;
using Microsoft.VisualBasic.ApplicationServices;
using abrirSessaoUsuario;
using System.Runtime.InteropServices;

namespace DerrubaProcessos
{
    public partial class DerrubaHD : Form
    {
        public DerrubaHD()
        {
            InitializeComponent();

            consumoHW();

            var timerHW = new System.Windows.Forms.Timer();
            timerHW.Interval = 3000;
            timerHW.Tick += (s, e) => consumoHW();
            timerHW.Start();

            quantTotLogados();

            buttonTodosUsuarios_Click(null, EventArgs.Empty);

            infoServidor();

            textBoxContCaracteresMensagem.Text = $"Limite Caracteres: {limiteCaracteres.ToString()}";
        }

        public async void consumoHW()
        {
            avisoCarregandoStatus();

            var cpuConsumo = await Task.Run(() => ControleHardwareConsumo.porcentagemConsumoCPU());
            var memoriaConsumo = await Task.Run(() => ControleHardwareConsumo.porcentagemConsumoMemoria());
            var horario = await Task.Run(() => ControleHardwareConsumo.horario());

            labelConsumoHW.Text = $"CPU: {cpuConsumo}% \nMemória: {memoriaConsumo}%";

            if (cpuConsumo >= 70 || memoriaConsumo >= 70)
            {
                labelConsumoHW.BackColor = Color.Salmon;
            }
            else if (cpuConsumo < 70 || memoriaConsumo < 70)
            {
                labelConsumoHW.BackColor = default(Color);
            }

            limpaStatus();
        }

        public List<string> usuariosNaoListar = new List<string>
        {
            "user.ti1",
            "user.ti2",
            "admincloud",
            "administrator",
            "administrador"
        };

        public int contadorUsuariosAdmin = 0;

        HashSet<string> listarUsuariosBusca = new HashSet<string>();
        private async void buttonTodosUsuarios_Click(object? sender, EventArgs e)
        {
            try
            {
                listarUsuariosBusca.Clear();

                contadorUsuariosAdmin = 0;

                listBoxListaUsuarios.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFC0");
                listBoxListaUsuarios.Items.Clear();

                // Executar a obtenção da lista de usuários em um thread separado
                var usuarios = await Task.Run(() => UsuariosListarClass.listaUsuariosTodos());
                //var usuarios = UsuariosListarClass.listaUsuariosTodos();

                // Atualiza a interface do usuário com a lista de usuários obtida
                foreach (var item in usuarios)
                {
                    if (!usuariosNaoListar.Any(u => u.Equals(item, StringComparison.OrdinalIgnoreCase)))
                    {
                        listBoxListaUsuarios.Items.Add(item);
                        listarUsuariosBusca.Add(item);
                    }
                    else
                    {
                        contadorUsuariosAdmin++;
                    }
                }

                textBoxBuscaUsuario.Text = "";

                quantTotLogados();
            }
            catch (Exception ex)
            {
                LogClass.escreverLog(ex.ToString());
                mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
            }
        }

        public void quantTotLogados()
        {
            int quantTotal = UsuariosListarClass.listaUsuariosTodos().Count;

            textBoxQuantLogados.Text = $"Logados: {quantTotal - contadorUsuariosAdmin}";
        }

        private async void buttonDesconectados_Click(object? sender, EventArgs e)
        {
            try
            {
                avisoCarregandoStatus();

                listBoxListaUsuarios.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFC5A5");
                listBoxListaUsuarios.Items.Clear();

                var usuarios = await Task.Run(() => UsuariosListarClass.listaUsuariosDesconectados());
                //var usuarios = UsuariosListarClass.listaUsuariosDesconectados();

                foreach (var item in usuarios)
                {
                    if (!usuariosNaoListar.Contains(item))
                    {
                        listBoxListaUsuarios.Items.Add(item);
                    }
                }

                // Selecionar TODOS os desconectados, para derrubar mais fácil.
                foreach (int i in Enumerable.Range(0, listBoxListaUsuarios.Items.Count))
                {
                    listBoxListaUsuarios.SetSelected(i, true);
                }

                textBoxBuscaUsuario.Text = "";
                limpaStatus();
            }
            catch (Exception ex)
            {
                LogClass.escreverLog(ex.ToString());
                mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
            }
        }

        public void limpaStatus()
        {
            toolStripStatusLabelGeral.Text = "";
        }

        public void avisoCarregandoStatus()
        {
            toolStripStatusLabelGeral.Text = "Carregando!";
        }

        private async void buttonVerSessao_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxListaUsuarios.SelectedItems.Count == 1)
                {
                    DialogResult resultado = MessageBox.Show("Será enviado na sessão do usuário uma CONFIRMAÇÃO para acesso, deseja prosseguir?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {
                        string usuario = listBoxListaUsuarios.SelectedItems[0].ToString();

                        Task tarefa1 = Task.Run(() => UsuariosListarClass.controleSessaoHD(usuario));

                        await Task.Delay(15000);

                        string pegarIDUsuario = UsuariosListarClass.pegarIDUsuarios(usuario);

                        abrirSessaoUsuarioClass.AbrirAppSessaoCliente(pegarIDUsuario, @"C:\Scripts\UserAlert\UserAlertProcess.exe");

                        LogClass.escreverLog($"Visto Sessão do Usuário: {usuario}");

                        await tarefa1;
                    }
                }
                else
                {
                    mensagemTesteStatus("Só pode selecionar 1 usuário!");
                }
            }
            catch (Exception ex)
            {
                LogClass.escreverLog(ex.ToString());
                mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
            }
        }

        public void mensagemTesteStatus(string mensagem)
        {
            toolStripStatusLabelGeral.Text = mensagem;
        }

        private async void buttonControlarSessao_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult resultado = MessageBox.Show("Será enviado na sessão do usuário uma CONFIRMAÇÃO para acesso, deseja prosseguir?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    if (listBoxListaUsuarios.SelectedItems.Count == 1)
                    {
                        string usuario = listBoxListaUsuarios.SelectedItems[0].ToString();

                        Task tarefa1 = Task.Run(() => UsuariosListarClass.controleSessaoHD(usuario, true));

                        await Task.Delay(15000);

                        abrirSessaoUsuarioClass.AbrirAppSessaoCliente(UsuariosListarClass.pegarIDUsuarios(usuario), @"C:\Scripts\UserAlert\UserAlertProcess.exe");

                        LogClass.escreverLog($"Controlado Sessão do Usuário: {usuario}");

                        await tarefa1;
                    }
                    else
                    {
                        mensagemTesteStatus("Só pode selecionar 1 usuário!");
                    }
                }
            }
            catch (Exception ex)
            {
                LogClass.escreverLog(ex.ToString());
                mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
            }
        }

        private void buttonBuscarUsuario_Click(object? sender, EventArgs e)
        {
            if (textBoxBuscaUsuario.Text != "")
            {
                listBoxListaUsuarios.Items.Clear();

                string usuarioBuscado = textBoxBuscaUsuario.Text;

                foreach (string item in listarUsuariosBusca)
                {
                    if (item.IndexOf(usuarioBuscado, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        listBoxListaUsuarios.Items.Add(item);
                    }
                }
            }
            else
            {
                buttonTodosUsuarios_Click(null, EventArgs.Empty);
            }
        }

        private async void buttonLogoff_Click(object? sender, EventArgs e)
        {
            try
            {
                if (listBoxListaUsuarios.SelectedItems.Count > 0)
                {
                    abrirTelaCarregamento();

                    //int tempoSegundos = listBoxListaUsuarios.SelectedItems.Count * 500;
                    await Task.Delay(500);

                    foreach (string item in listBoxListaUsuarios.SelectedItems)
                    {
                        //await Task.Run(() => UsuariosListarClass.logoffUsuario(item));
                        UsuariosListarClass.logoffUsuario(item);

                        LogClass.escreverLog($"Feito Logoff no Usuário: {item}");
                    }

                    await Task.Delay(2000);



                    toolStripStatusLabelGeral.Text = $"Enviado Comando de LOGOFF nos Usuários!";
                    fecharTelaCarregamento();
                }
                else
                {
                    mensagemTesteStatus("Precisa SELECIONAR o usuário!");
                }
            }
            catch (Exception ex)
            {
                LogClass.escreverLog(ex.ToString());
                fecharTelaCarregamento();
                mensagemTesteStatus("Gerou um ERRO, mas nada demais, chama o TI!");
            }
        }

        public TelaCarregamento? telaCarregamento;
        public void abrirTelaCarregamento()
        {

            if (telaCarregamento == null || telaCarregamento.IsDisposed)
            {
                telaCarregamento = new TelaCarregamento();
                telaCarregamento.Show();
            }

        }

        public void fecharTelaCarregamento()
        {
            if (telaCarregamento != null && !telaCarregamento.IsDisposed)
            {
                telaCarregamento.Close();
                telaCarregamento = null;
            }
        }

        public int limiteCaracteres = 100;
        private async void buttonEnviarMens_Click(object? sender, EventArgs e)
        {
            try
            {
                if (listBoxListaUsuarios.SelectedItems.Count > 0)
                {
                    if (textBoxMensagemUsuario.TextLength > 0)
                    {
                        toolStripStatusLabelGeral.Text = "Calma, Enviando!...";

                        SendKeys.Send("{TAB}");

                        List<string> usuariosSelecionados = new List<string>();

                        foreach (string item in listBoxListaUsuarios.SelectedItems)
                        {
                            usuariosSelecionados.Add(item);
                        }

                        foreach (var item in usuariosSelecionados)
                        {
                            await Task.Run(() => EnviarMensagemUsuarioClass.EnviarMensagem(item, textBoxMensagemUsuario.Text.ToString()));

                            LogClass.escreverLog($"Enviado Mensagem: {textBoxMensagemUsuario.Text.ToString()}, para o usuário: {item}");
                        }

                        limiteCaracteres = 100;

                        textBoxMensagemUsuario.Text = "";

                        toolStripStatusLabelGeral.Text = "Mensagens Enviadas!";
                    }
                    else
                    {
                        mensagemTesteStatus("Precisa escrever algo na MENSAGEM!");
                    }
                }
                else
                {
                    mensagemTesteStatus("Precisa SELECIONAR o Usuário!");
                }
            }
            catch (Exception ex)
            {
                LogClass.escreverLog(ex.ToString());
                mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
            }
        }

        private void buttonSelecionaTudoUsuarios_Click(object sender, EventArgs e)
        {
            int quantListados = listBoxListaUsuarios.Items.Count;

            for (int i = 0; i < quantListados; i++)
            {
                listBoxListaUsuarios.SetSelected(i, true);
            }
        }

        public void infoServidor()
        {
            textBoxInfoDataInicializacao.Text = InfoServidorClass.dataInicializacaoWin().ToString();
            textBoxInfoSO.Text = InfoServidorClass.pegaOSVersao();
            textBoxInfoCoresCPU.Text = InfoServidorClass.pegaCoresCPU().ToString();
            textBoxInfoMemoria.Text = InfoServidorClass.pegaMemoriaGB().ToString();
            textBoxInfoHostname.Text = InfoServidorClass.pegaHostnameServidor();
            textBoxInfoIP.Text = InfoServidorClass.pegaIPPrivado();
            textBoxInfoDiscoCTotal.Text = InfoServidorClass.pegaTotalDisco("C").ToString();
            textBoxInfoDiscoDTotal.Text = InfoServidorClass.pegaTotalDisco("D").ToString();
            textBoxInfoDiscoCLivre.Text = InfoServidorClass.pegaDiscoLivre("C").ToString();
            textBoxInfoDiscoDLivre.Text = InfoServidorClass.pegaDiscoLivre("D").ToString();
        }

        private void DerrubaHD_MouseClick(object sender, MouseEventArgs e)
        {
            consumoHW();
        }

        private void labelConsumoHW_Click(object sender, EventArgs e)
        {
            consumoHW();
        }

        private void pictureBoxLogo1_Click(object sender, EventArgs e)
        {
            consumoHW();
        }

        private void label1Aviso_Click(object sender, EventArgs e)
        {
            consumoHW();
        }

        private void textBoxMensagemUsuario_TextChanged(object sender, EventArgs e)
        {
            int contadorCaracteresMensagem = textBoxMensagemUsuario.Text.Count();

            //limiteCaracteres--;

            int novaContagem = limiteCaracteres - contadorCaracteresMensagem;

            textBoxContCaracteresMensagem.Text = $"Limite Caracteres: {novaContagem}";
        }

        private void listBoxListaUsuarios_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                // Chame a função desejada aqui
                buttonLogoff_Click(null, EventArgs.Empty);
            }

            if (e.KeyCode == Keys.F5)
            {
                // Chame a função desejada aqui
                buttonTodosUsuarios_Click(null, EventArgs.Empty);
            }

            if (e.KeyCode == Keys.F6)
            {
                // Chame a função desejada aqui
                buttonDesconectados_Click(null, EventArgs.Empty);
            }
        }

        private void textBoxMensagemUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Chame a função desejada aqui
                buttonEnviarMens_Click(null, EventArgs.Empty);
            }
        }

        private void textBoxBuscaUsuario_TextChanged(object sender, EventArgs e)
        {
            buttonBuscarUsuario_Click(null, EventArgs.Empty);
        }

        private void buttonTestarFunc_Click(object sender, EventArgs e)
        {
            string applicationPath = @"C:\Scripts\UserAlert\UserAlertProcess.exe";

            try
            {
                abrirSessaoUsuarioClass.AbrirAppSessaoCliente("15", applicationPath);
            }
            catch (Exception ex)
            {
                ExibirAlerta(ex.Message);
            }

        }

        public void ExibirAlerta(string mensagem)
        {
            MessageBox.Show(mensagem, "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1Logoff_Click(object sender, EventArgs e)
        {
            Process.Start("shutdown", "/l");
        }
    }
}
