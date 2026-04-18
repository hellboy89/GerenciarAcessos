using Apps;
using ControleHW;
using EnviarMensagemUsuario;
using GerenciaProcessos;
using InfoServidor;
using LogArquivo;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using UsuariosListar;
using System.ServiceProcess;

namespace DerrubaProcessos
{
    public partial class DerrubaProcessos : Form
    {
        public DerrubaProcessos()
        {
            // No construtor ou Form_Load
            InitializeComponent();
            listViewListaUsuarios.View = View.Details;
            listViewListaUsuarios.FullRowSelect = true;
            listViewListaUsuarios.GridLines = true;
            listViewListaUsuarios.Columns.Add("Usuário", 120);
            listViewListaUsuarios.Columns.Add("Status", 160);
            listViewListaUsuarios.UseCompatibleStateImageBehavior = false;
            listViewListaUsuarios.Font = new Font("Segoe UI", 11f, FontStyle.Regular);
            listViewListaUsuarios.ColumnClick += ListViewListaUsuarios_ColumnClick;
            listViewListaUsuarios.HideSelection = false;
            var menuContexto = new ContextMenuStrip();
            menuContexto.Items.Add("👁 Acesso Visualizar", null, (s, e) => buttonVerSessao_Click(s, e));
            menuContexto.Items.Add("🎮 Acesso Controle", null, (s, e) => buttonControlarSessao_Click(s, e));
            menuContexto.Items.Add("🚪 Logoff", null, (s, e) => buttonLogoff_Click(s, e));
            menuContexto.Items.Add("📋 Copiar Nome", null, (s, e) =>
            {
                if (listViewListaUsuarios.SelectedItems.Count > 0)
                {
                    var nomes = listViewListaUsuarios.SelectedItems
                        .Cast<ListViewItem>()
                        .Select(i => i.Text);
                    Clipboard.SetText(string.Join(Environment.NewLine, nomes));
                }
            });
            menuContexto.Items.Add("🖥 Abrir Terminal", null, (s, e) =>
            {
                if (listViewListaUsuarios.SelectedItems.Count == 0) return;
                string usuario = listViewListaUsuarios.SelectedItems[0].Text;
                string caminho = $@"D:\RDS\user_profiles\{usuario}";
                if (!Directory.Exists(caminho))
                {
                    MessageBox.Show("Usuário sem terminal.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Process.Start("explorer.exe", caminho);
            });
            menuContexto.Items.Add("📂 Abrir Base", null, (s, e) =>
            {
                if (listViewListaUsuarios.SelectedItems.Count == 0) return;
                string usuario = listViewListaUsuarios.SelectedItems[0].Text;
                string dbfPath = $@"D:\RDS\user_profiles\{usuario}\WAREAS.DBF";
                if (!File.Exists(dbfPath))
                {
                    MessageBox.Show("Arquivo WAREAS.DBF não encontrado para este usuário.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                try
                {
                    string? diretorio = LerDiretorioWAREAS(dbfPath);
                    if (string.IsNullOrWhiteSpace(diretorio))
                    {
                        MessageBox.Show("Nenhum diretório encontrado no arquivo WAREAS.DBF.", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (!Directory.Exists(diretorio))
                    {
                        MessageBox.Show($"O diretório '{diretorio}' não existe.", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    Process.Start("explorer.exe", diretorio);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao ler WAREAS.DBF: {ex.Message}", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });

            menuContexto.Items.Add("-"); // separador
            menuContexto.Items.Add("📊 Relatório", null, (s, e) =>
            {
                if (listViewListaUsuarios.SelectedItems.Count == 0) return;
                string usuario = listViewListaUsuarios.SelectedItems[0].Text;
                AbrirRelatorioUsuario(usuario);
            });

            listViewListaUsuarios.ContextMenuStrip = menuContexto;

            listViewListaUsuarios.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    var item = listViewListaUsuarios.GetItemAt(e.X, e.Y);
                    if (item != null)
                    {
                        item.Selected = true;
                        listViewListaUsuarios.Focus();
                    }
                    else
                    {
                        menuContexto.Visible = false;
                    }
                }
            };

            var toolTipBase = new ToolTip();
            toolTipBase.InitialDelay = 500;
            toolTipBase.ShowAlways = true;
            ListViewItem? _ultimoItemTooltip = null;

            listViewListaUsuarios.MouseMove += (s, e) =>
            {
                var hit = listViewListaUsuarios.HitTest(e.X, e.Y);
                var item = hit.Item;
                if (item == null || hit.SubItem == null || item.SubItems.IndexOf(hit.SubItem) != 0)
                {
                    _ultimoItemTooltip = null;
                    toolTipBase.Hide(listViewListaUsuarios);
                    return;
                }
                if (item == _ultimoItemTooltip) return;
                _ultimoItemTooltip = item;

                string usuario = item.Text;
                string dbfPath = $@"D:\RDS\user_profiles\{usuario}\WAREAS.DBF";
                if (!File.Exists(dbfPath))
                {
                    toolTipBase.Hide(listViewListaUsuarios);
                    return;
                }
                try
                {
                    string? diretorio = LerDiretorioWAREAS(dbfPath);
                    if (string.IsNullOrWhiteSpace(diretorio))
                    {
                        toolTipBase.Hide(listViewListaUsuarios);
                        return;
                    }
                    string nomeBanco = diretorio.Split(new char[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries).Last();
                    toolTipBase.Show($"Base: {nomeBanco}", listViewListaUsuarios, e.X + 15, e.Y + 10, 5000);
                }
                catch
                {
                    toolTipBase.Hide(listViewListaUsuarios);
                }
            };

            listViewListaUsuarios.MouseLeave += (s, e) =>
            {
                _ultimoItemTooltip = null;
                toolTipBase.Hide(listViewListaUsuarios);
            };

            listViewServicos.View = View.Details;
            listViewServicos.FullRowSelect = true;
            listViewServicos.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            listViewServicos.Columns.Add("Nome", 190);
            listViewServicos.Columns.Add("Inicialização", 100);
            listViewServicos.Columns.Add("Status", 100);
            listViewServicos.GridLines = true;

            textBoxBuscaServico.TextChanged += TextBoxBuscaServico_TextChanged;

            var menuServicos = new ContextMenuStrip();
            menuServicos.Items.Add("▶ Iniciar Serviço", null, async (s, e) => await GerenciarServico("iniciar"));
            menuServicos.Items.Add("⏹ Parar Serviço", null, async (s, e) => await GerenciarServico("parar"));
            menuServicos.Items.Add("⚙ Inicialização Automática", null, async (s, e) => await GerenciarServico("automatico"));
            menuServicos.Items.Add("🚫 Desativar Serviço", null, async (s, e) => await GerenciarServico("desativar"));
            menuServicos.Items.Add("📁 Abrir Diretório", null, (s, e) =>
            {

                if (listViewServicos.SelectedItems.Count == 0) return;
                string nomeExibicao = listViewServicos.SelectedItems[0].Text;
                try
                {
                    var servico = ServiceController.GetServices()
                        .FirstOrDefault(sv => sv.DisplayName == nomeExibicao);

                    if (servico == null) return;

                    using var reg = Microsoft.Win32.Registry.LocalMachine
                        .OpenSubKey($"SYSTEM\\CurrentControlSet\\Services\\{servico.ServiceName}");

                    string imagePath = reg?.GetValue("ImagePath")?.ToString() ?? "";

                    // Remove aspas e argumentos, pega só o executável
                    imagePath = imagePath.Trim();
                    if (imagePath.StartsWith("\""))
                    {
                        // Caminho entre aspas: "C:\path\file.exe" argumentos
                        imagePath = imagePath.Substring(1, imagePath.IndexOf('"', 1) - 1);
                    }
                    else
                    {
                        // Sem aspas: C:\path\file.exe argumentos ou \SystemRoot\...
                        imagePath = imagePath.Split(' ')[0];
                    }

                    // Resolve variáveis como \SystemRoot\ ou %SystemRoot%
                    imagePath = Environment.ExpandEnvironmentVariables(imagePath)
                        .Replace("\\SystemRoot\\", Environment.GetEnvironmentVariable("SystemRoot") + "\\");

                    string diretorio = Path.GetDirectoryName(imagePath);

                    if (string.IsNullOrEmpty(diretorio) || !Directory.Exists(diretorio))
                    {
                        mensagemTesteStatus("Diretório não encontrado!");
                        return;
                    }

                    Process.Start("explorer.exe", diretorio);
                    mensagemTesteStatus($"✔ Abrindo diretório de '{nomeExibicao}'!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não foi possível abrir o diretório.\n\nMotivo: {ex.Message}",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });

            listViewServicos.ContextMenuStrip = menuServicos;

            listViewServicos.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    var item = listViewServicos.GetItemAt(e.X, e.Y);
                    if (item != null)
                    {
                        item.Selected = true;
                        listViewServicos.Focus();
                    }
                    else
                    {
                        menuServicos.Visible = false;
                    }
                }
            };

            listViewServicos.ColumnClick += ListViewServicos_ColumnClick;

            _ = AtualizarServicos();

            ConfigurarMenuCMD();

            listViewProcessos.View = View.Details;
            listViewProcessos.FullRowSelect = true;
            listViewProcessos.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            listViewProcessos.Columns.Add("Nome", 120);
            listViewProcessos.Columns.Add("Usuário", 100);
            listViewProcessos.Columns.Add("CPU", 80);
            listViewProcessos.Columns.Add("Memória", 80);
            listViewProcessos.Columns.Add("PID", 0);
            listViewProcessos.GridLines = true;

            listViewProcessos.ColumnClick += ListViewProcessos_ColumnClick;

            var menuProcessos = new ContextMenuStrip();
            menuProcessos.Items.Add("💀 Matar Processo", null, async (s, e) =>
            {
                if (listViewProcessos.SelectedItems.Count == 0) return;

                var itensSelecionados = listViewProcessos.SelectedItems.Cast<ListViewItem>().ToList();

                try
                {
                    await Task.Run(() =>
                    {
                        foreach (var itemSel in itensSelecionados)
                        {
                            int pid = int.Parse(itemSel.SubItems[4].Text);
                            try
                            {
                                var proc = Process.GetProcessById(pid);
                                proc.Kill();
                            }
                            catch { }
                        }
                    });

                    mensagemTesteStatus($"✔ Comando de encerramento enviado!");
                    await Task.Delay(1500);

                    foreach (var itemSel in itensSelecionados)
                    {
                        int pid = int.Parse(itemSel.SubItems[4].Text);
                        bool morreu = await Task.Run(() =>
                        {
                            try
                            {
                                var p = Process.GetProcessById(pid);
                                return p.HasExited;
                            }
                            catch
                            {
                                return true;
                            }
                        });

                        if (morreu)
                        {
                            listViewProcessos.Items.Remove(itemSel);
                            listarProcessosBuscaView.Remove(itemSel);
                        }
                        else
                        {
                            MessageBox.Show(
                                $"O processo '{itemSel.Text}' (PID: {pid}) não foi encerrado.\n\nPossível falta de permissão ou processo protegido pelo sistema.",
                                "Processo não encerrado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não foi possível encerrar o processo.\n\nMotivo: {ex.Message}",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
            menuProcessos.Items.Add("📁 Diretório do Processo", null, (s, e) =>
            {
                if (listViewProcessos.SelectedItems.Count == 0) return;
                string nome = listViewProcessos.SelectedItems[0].Text;
                try
                {
                    var proc = Process.GetProcessesByName(nome).FirstOrDefault();
                    if (proc == null) return;
                    string caminho = proc.MainModule?.FileName;
                    if (string.IsNullOrEmpty(caminho)) return;
                    string diretorio = Path.GetDirectoryName(caminho);
                    Process.Start("explorer.exe", diretorio);
                    mensagemTesteStatus($"✔ Abrindo diretório de '{nome}'!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não foi possível abrir o diretório.\n\nMotivo: {ex.Message}",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });

            listViewProcessos.ContextMenuStrip = menuProcessos;

            listViewProcessos.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    var item = listViewProcessos.GetItemAt(e.X, e.Y);
                    if (item != null)
                    {
                        item.Selected = true;
                        listViewProcessos.Focus();
                    }
                    else
                    {
                        menuProcessos.Visible = false;
                    }
                }
            };

            _ = AtualizarProcessosView();

            listViewAgenda.View = View.Details;
            listViewAgenda.FullRowSelect = true;
            listViewAgenda.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            listViewAgenda.GridLines = true;
            listViewAgenda.Columns.Add("Nome", 120);
            listViewAgenda.Columns.Add("Diretório", 90);
            listViewAgenda.Columns.Add("Status", 80);
            listViewAgenda.Columns.Add("Próxima Execução", 100);

            var menuAgenda = new ContextMenuStrip();
            menuAgenda.Items.Add("▶ Executar Tarefa", null, async (s, e) => await GerenciarTarefa("executar"));
            menuAgenda.Items.Add("⏹ Finalizar Tarefa", null, async (s, e) => await GerenciarTarefa("finalizar"));
            menuAgenda.Items.Add("✅ Ativar Tarefa", null, async (s, e) => await GerenciarTarefa("ativar"));
            menuAgenda.Items.Add("🚫 Desativar Tarefa", null, async (s, e) => await GerenciarTarefa("desativar"));
            menuAgenda.Items.Add("🗑 Excluir Tarefa", null, async (s, e) =>
            {
                if (listViewAgenda.SelectedItems.Count == 0) return;
                int qtd = listViewAgenda.SelectedItems.Count;
                string msg = qtd == 1
                    ? $"Deseja excluir a tarefa '{listViewAgenda.SelectedItems[0].Text}'?"
                    : $"Deseja excluir as {qtd} tarefas selecionadas?";
                var confirm = MessageBox.Show(msg, "Confirmar Exclusão",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                    await GerenciarTarefa("excluir");
            });
            menuAgenda.Items.Add("📁 Diretório Executável", null, (s, e) =>
            {
                if (listViewAgenda.SelectedItems.Count == 0) return;
                string nome = listViewAgenda.SelectedItems[0].Text;
                string pasta = listViewAgenda.SelectedItems[0].SubItems[1].Text;
                try
                {
                    using var ts = new Microsoft.Win32.TaskScheduler.TaskService();
                    var tarefa = ts.GetTask($"\\{pasta}\\{nome}");
                    if (tarefa == null) return;

                    // Pega a última action do tipo ExecAction
                    var acoes = tarefa.Definition.Actions
                        .OfType<Microsoft.Win32.TaskScheduler.ExecAction>()
                        .ToList();

                    if (!acoes.Any())
                    {
                        MessageBox.Show("Nenhum executável encontrado nesta tarefa.",
                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string exePath = acoes.Last().Path?.Trim('"') ?? "";
                    exePath = Environment.ExpandEnvironmentVariables(exePath);
                    string diretorio = Path.GetDirectoryName(exePath);

                    if (string.IsNullOrEmpty(diretorio) || !Directory.Exists(diretorio))
                    {
                        MessageBox.Show("Diretório não encontrado.",
                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Process.Start("explorer.exe", diretorio);
                    mensagemTesteStatus($"✔ Abrindo diretório de '{nome}'!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não foi possível abrir o diretório.\n\nMotivo: {ex.Message}",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
            menuAgenda.Items.Add("⚙ Propriedades", null, (s, e) =>
            {
                if (listViewAgenda.SelectedItems.Count == 0) return;
                string nome = listViewAgenda.SelectedItems[0].Text;
                string pasta = listViewAgenda.SelectedItems[0].SubItems[1].Text;
                try
                {
                    using var ts = new Microsoft.Win32.TaskScheduler.TaskService();
                    var tarefa = ts.GetTask($"\\{pasta}\\{nome}");
                    if (tarefa == null) return;

                    var dialog = new Microsoft.Win32.TaskScheduler.TaskEditDialog(tarefa, editable: true, registerOnAccept: true);
                    dialog.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não foi possível abrir propriedades.\n\nMotivo: {ex.Message}",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });

            listViewAgenda.ContextMenuStrip = menuAgenda;

            listViewAgenda.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    var item = listViewAgenda.GetItemAt(e.X, e.Y);
                    if (item != null)
                    {
                        item.Selected = true;
                        listViewAgenda.Focus();
                    }
                    else
                        menuAgenda.Visible = false;
                }
            };

            listViewAgenda.ColumnClick += ListViewAgenda_ColumnClick;

            textBoxBuscaAgenda.TextChanged += TextBoxBuscaAgenda_TextChanged;

            _ = AtualizarAgenda();

            var menuLogoff = new ContextMenuStrip();
            menuLogoff.Items.Add("🔌 Logoff DESCONECTADOS", null, async (s, e) =>
            {
                var desconectados = listarUsuariosBusca
                    .Where(i => i.SubItems[1].Text.Contains("Desconectado"))
                    .Select(i => i.Text)
                    .ToList();

                if (!desconectados.Any())
                {
                    mensagemTesteStatus("Nenhum usuário desconectado encontrado!");
                    return;
                }

                abrirTelaCarregamento();
                await System.Threading.Tasks.Task.Run(() =>
                {
                    foreach (var u in desconectados)
                        UsuariosListarClass.logoffUsuario(u);
                });
                toolStripStatusLabelGeral.Text = $"Logoff enviado para {desconectados.Count} usuário(s) desconectado(s)!";
                fecharTelaCarregamento();
                await AguardarLogoffEAtualizar(desconectados);
            });

            menuLogoff.Items.Add("💤 Logoff OCIOSOS", null, async (s, e) =>
            {
                var ociosos = listarUsuariosBusca
                    .Where(i => i.SubItems[1].Text.Contains("Ocioso"))
                    .Select(i => i.Text)
                    .ToList();

                if (!ociosos.Any())
                {
                    mensagemTesteStatus("Nenhum usuário ocioso encontrado!");
                    return;
                }

                abrirTelaCarregamento();
                await System.Threading.Tasks.Task.Run(() =>
                {
                    foreach (var u in ociosos)
                        UsuariosListarClass.logoffUsuario(u);
                });
                toolStripStatusLabelGeral.Text = $"Logoff enviado para {ociosos.Count} usuário(s) ocioso(s)!";
                fecharTelaCarregamento();
                await AguardarLogoffEAtualizar(ociosos);
            });

            buttonLogoff.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                    menuLogoff.Show(buttonLogoff, e.Location);
            };

            consumoHW();

            var timerHW = new System.Windows.Forms.Timer();
            timerHW.Interval = 3000;
            timerHW.Tick += (s, e) => consumoHW();
            timerHW.Start();

            quantTotLogados();

            infoServidor();

            textBoxContCaracteresMensagem.Text = $"Limite Caracteres: {limiteCaracteres.ToString()}";

            _ = AtualizarUsuarios();

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 60000;
            timer.Tick += async (s, e) =>
            {
                if (listViewListaUsuarios.SelectedItems.Count == 0 &&
                    textBoxBuscaUsuario.Text.Length == 0 &&
                    !_ordenacaoManualUsuarios) // ADICIONE essa condição
                    await AtualizarUsuarios();
            };
            timer.Start();

            // Configuração do listViewMostraEventos
            listViewMostraEventos.View = View.Details;
            listViewMostraEventos.FullRowSelect = true;
            listViewMostraEventos.GridLines = true;
            listViewMostraEventos.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            listViewMostraEventos.Columns.Add("Data", 115);
            listViewMostraEventos.Columns.Add("Nível", 40);
            listViewMostraEventos.Columns.Add("Fonte", 140);
            listViewMostraEventos.Columns.Add("Usuário", 100);
            listViewMostraEventos.DoubleClick += ListViewMostraEventos_DoubleClick;
            this.Load += (s, e) => CarregarEventos();
            this.Load += async (s, e) => await AtualizarImpressoras();

            listViewImpressoras.View = View.Details;
            listViewImpressoras.FullRowSelect = true;
            listViewImpressoras.GridLines = true;
            listViewImpressoras.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            listViewImpressoras.Columns.Add("Usuários", 80);
            listViewImpressoras.Columns.Add("Impressoras", 200);
            listViewImpressoras.Columns.Add("Detalhes", 110);
            listViewImpressoras.ColumnClick += ListViewImpressoras_ColumnClick;
            listViewImpressoras.MouseDown += ListViewImpressoras_MouseDown;

            buttonImpressoras.Click += async (s, e) => { textBoxBuscaImpressoras.Clear(); await AtualizarImpressoras(); };
            textBoxBuscaImpressoras.TextChanged += TextBoxBuscaImpressoras_TextChanged;
        }

        private int _ultimaColunaImpressoras = -1;
        private bool _ordenacaoAscendenteImpressoras = true;
        private List<ListViewItem> listarImpressorasBusca = new List<ListViewItem>();

        private void ListViewImpressoras_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            if (_ultimaColunaImpressoras == e.Column)
                _ordenacaoAscendenteImpressoras = !_ordenacaoAscendenteImpressoras;
            else
            {
                _ultimaColunaImpressoras = e.Column;
                _ordenacaoAscendenteImpressoras = true;
            }

            var itens = listViewImpressoras.Items.Cast<ListViewItem>().ToList();
            var ordenados = _ordenacaoAscendenteImpressoras
                ? itens.OrderBy(i => i.SubItems[e.Column].Text).ToList()
                : itens.OrderByDescending(i => i.SubItems[e.Column].Text).ToList();

            listViewImpressoras.Items.Clear();
            foreach (var item in ordenados)
                listViewImpressoras.Items.Add(item);
        }

        private int _colunaClicadaImpressoras = -1;

        private void ListViewImpressoras_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            var hit = listViewImpressoras.HitTest(e.Location);
            if (hit.Item == null) return;

            // Determina qual coluna foi clicada pela posição X
            int col = 0;
            int x = 0;
            for (int i = 0; i < listViewImpressoras.Columns.Count; i++)
            {
                x += listViewImpressoras.Columns[i].Width;
                if (e.X <= x) { col = i; break; }
            }
            _colunaClicadaImpressoras = col;

            var menu = new ContextMenuStrip();
            var itemCopiar = new ToolStripMenuItem("Copiar");
            itemCopiar.Click += (s, ev) =>
            {
                var item = listViewImpressoras.HitTest(e.Location).Item;
                if (item == null) return;
                string valor = _colunaClicadaImpressoras == 0
                    ? item.Text
                    : item.SubItems.Count > _colunaClicadaImpressoras
                        ? item.SubItems[_colunaClicadaImpressoras].Text
                        : string.Empty;
                if (!string.IsNullOrEmpty(valor))
                    Clipboard.SetText(valor);
            };
            menu.Items.Add(itemCopiar);
            menu.Show(listViewImpressoras, e.Location);
        }

        private void TextBoxBuscaImpressoras_TextChanged(object? sender, EventArgs e)
        {
            listViewImpressoras.Items.Clear();
            var busca = textBoxBuscaImpressoras.Text;

            foreach (ListViewItem item in listarImpressorasBusca)
            {
                bool usuarioMatch = item.Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;
                bool impressoraMatch = item.SubItems[1].Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;
                bool detalheMatch = item.SubItems[2].Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;

                if (usuarioMatch || impressoraMatch || detalheMatch)
                {
                    var clone = (ListViewItem)item.Clone();
                    clone.ForeColor = item.ForeColor;
                    clone.Font = listViewImpressoras.Font;
                    listViewImpressoras.Items.Add(clone);
                }
            }
        }

        private async Task AtualizarImpressoras()
        {
            listViewImpressoras.Items.Clear();
            listarImpressorasBusca.Clear();

            var sidPattern = new Regex(@"^S-1-5-21-\d+-\d+-\d+-\d+$");
            var tsPattern = new Regex(@"TS\d{3}");
            var redirPattern = new Regex(@"\((\d+) redirecionada\)$");
            var basePattern = new Regex(@" \(\d+ redirecionada\)$");

            var impressoras = await Task.Run(() =>
            {
                var lista = new List<(string Usuario, string Impressora, string Detalhe)>();

                try
                {
                    using var hkUsers = Microsoft.Win32.Registry.Users;
                    foreach (var sidName in hkUsers.GetSubKeyNames())
                    {
                        if (!sidPattern.IsMatch(sidName)) continue;

                        string usuario = sidName;
                        try
                        {
                            var sid = new System.Security.Principal.SecurityIdentifier(sidName);
                            string full = sid.Translate(typeof(System.Security.Principal.NTAccount)).Value;
                            int sep = full.IndexOf('\\');
                            usuario = sep >= 0 ? full.Substring(sep + 1) : full;
                        }
                        catch { }

                        string devicesPath = $@"{sidName}\Software\Microsoft\Windows NT\CurrentVersion\Devices";
                        using var devKey = hkUsers.OpenSubKey(devicesPath);
                        if (devKey == null) continue;

                        var entradas = new List<(string base_, int n, string nome, string valor)>();

                        foreach (var valueName in devKey.GetValueNames())
                        {
                            string val = devKey.GetValue(valueName)?.ToString() ?? "";
                            if (!tsPattern.IsMatch(val)) continue;

                            string base_ = basePattern.Replace(valueName, "");
                            int n = 0;
                            var m = redirPattern.Match(valueName);
                            if (m.Success) n = int.Parse(m.Groups[1].Value);

                            entradas.Add((base_, n, valueName, val));
                        }

                        var agrupados = entradas
                            .GroupBy(en => en.base_)
                            .Select(g => g.OrderByDescending(en => en.n).First());

                        foreach (var en in agrupados)
                            lista.Add((usuario, en.nome, en.valor));
                    }
                }
                catch { }

                return lista
                    .OrderBy(x => x.Usuario)
                    .ThenBy(x => x.Impressora)
                    .ToList();
            });

            foreach (var (usuario, impressora, detalhe) in impressoras)
            {
                var item = new ListViewItem(usuario);
                item.SubItems.Add(impressora);
                item.SubItems.Add(detalhe);
                listViewImpressoras.Items.Add(item);
                listarImpressorasBusca.Add(item);
            }

        }

        private int _ultimaColunaServicos = -1;
        private bool _ordenacaoAscendenteServicos = true;

        private void ListViewServicos_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (_ultimaColunaServicos == e.Column)
                _ordenacaoAscendenteServicos = !_ordenacaoAscendenteServicos;
            else
            {
                _ultimaColunaServicos = e.Column;
                _ordenacaoAscendenteServicos = true;
            }

            var itens = listViewServicos.Items.Cast<ListViewItem>().ToList();

            var ordenados = _ordenacaoAscendenteServicos
                ? itens.OrderBy(i => i.SubItems[e.Column].Text).ToList()
                : itens.OrderByDescending(i => i.SubItems[e.Column].Text).ToList();

            listViewServicos.Items.Clear();
            foreach (var item in ordenados)
                listViewServicos.Items.Add(item);
        }

        private int _ultimaColunaAgenda = -1;
        private bool _ordenacaoAscendenteAgenda = true;

        private void ListViewAgenda_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (_ultimaColunaAgenda == e.Column)
                _ordenacaoAscendenteAgenda = !_ordenacaoAscendenteAgenda;
            else
            {
                _ultimaColunaAgenda = e.Column;
                _ordenacaoAscendenteAgenda = true;
            }

            var itens = listViewAgenda.Items.Cast<ListViewItem>().ToList();

            var ordenados = _ordenacaoAscendenteAgenda
                ? itens.OrderBy(i => i.SubItems[e.Column].Text).ToList()
                : itens.OrderByDescending(i => i.SubItems[e.Column].Text).ToList();

            listViewAgenda.Items.Clear();
            foreach (var item in ordenados)
                listViewAgenda.Items.Add(item);
        }

        private void TextBoxBuscaAgenda_TextChanged(object sender, EventArgs e)
        {
            listViewAgenda.Items.Clear();

            var busca = textBoxBuscaAgenda.Text;

            foreach (ListViewItem item in listarAgendaBusca)
            {
                bool nomeMatch = item.Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;
                bool pastaMatch = item.SubItems[1].Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;

                if (nomeMatch || pastaMatch)
                {
                    var clone = (ListViewItem)item.Clone();
                    clone.ForeColor = item.ForeColor;
                    clone.Font = listViewAgenda.Font;
                    listViewAgenda.Items.Add(clone);
                }
            }
        }

        private async System.Threading.Tasks.Task GerenciarTarefa(string acao)
        {
            if (listViewAgenda.SelectedItems.Count == 0) return;

            var selecionados = listViewAgenda.SelectedItems
                .Cast<ListViewItem>()
                .Select(i => (nome: i.Text, pasta: i.SubItems[1].Text))
                .ToList();

            try
            {
                await System.Threading.Tasks.Task.Run(() =>
                {
                    foreach (var (nome, pasta) in selecionados)
                    {
                        using var ts = new Microsoft.Win32.TaskScheduler.TaskService();
                        var tarefa = ts.GetTask($"\\{pasta}\\{nome}");

                        if (tarefa == null) continue;

                        switch (acao)
                        {
                            case "executar":
                                tarefa.Run();
                                break;
                            case "finalizar":
                                tarefa.Stop();
                                break;
                            case "ativar":
                                tarefa.Enabled = true;
                                break;
                            case "desativar":
                                tarefa.Enabled = false;
                                break;
                            case "excluir":
                                ts.RootFolder.DeleteTask($"{pasta}\\{nome}");
                                break;
                        }
                    }
                });

                mensagemTesteStatus($"✔ Ação '{acao}' executada em {selecionados.Count} tarefa(s)!");
                await AtualizarAgenda();
                TextBoxBuscaAgenda_TextChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Não foi possível executar a ação.\n\nMotivo: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async Task AtualizarAgenda()
        {
            listViewAgenda.Items.Clear();
            listarAgendaBusca.Clear();

            var tarefas = await System.Threading.Tasks.Task.Run(() =>
            {
                var lista = new List<(string nome, string pasta, string status, string proxExec)>();
                var pastas = new[] { "INTEGRADOR", "RADAR" };

                try
                {
                    using var ts = new Microsoft.Win32.TaskScheduler.TaskService();
                    foreach (var pasta in pastas)
                    {
                        Microsoft.Win32.TaskScheduler.TaskFolder folder;
                        try { folder = ts.GetFolder("\\" + pasta); }
                        catch { continue; }

                        foreach (Microsoft.Win32.TaskScheduler.Task task in folder.Tasks)
                        {
                            string status = task.State switch
                            {
                                Microsoft.Win32.TaskScheduler.TaskState.Running => "Em Execução",
                                Microsoft.Win32.TaskScheduler.TaskState.Ready => "Pronto",
                                Microsoft.Win32.TaskScheduler.TaskState.Disabled => "Desativado",
                                _ => task.State.ToString()
                            };

                            string proxExec = task.NextRunTime == DateTime.MinValue
                                ? "Não agendado"
                                : task.NextRunTime.ToString("dd/MM/yyyy HH:mm");

                            lista.Add((task.Name, pasta, status, proxExec));
                        }
                    }
                }
                catch { }

                return lista;
            });

            foreach (var (nome, pasta, status, proxExec) in tarefas)
            {
                var item = new ListViewItem(nome);
                item.SubItems.Add(pasta);
                item.SubItems.Add(status);
                item.SubItems.Add(proxExec);

                item.ForeColor = status switch
                {
                    "Em Execução" => Color.Green,
                    "Desativado" => Color.Red,
                    _ => Color.Black
                };

                listViewAgenda.Items.Add(item);
                listarAgendaBusca.Add(item);
            }
        }

        private int _ultimaColunaProcessos = -1;
        private bool _ordenacaoAscendenteProcessos = true;
        List<ListViewItem> listarProcessosBuscaView = new List<ListViewItem>();
        List<ListViewItem> listarAgendaBusca = new List<ListViewItem>();
        private bool _ordenacaoManualUsuarios = false;

        private void TextBoxBuscarProcessoUser_TextChanged(object sender, EventArgs e)
        {
            listViewProcessos.Items.Clear();

            var busca = textBoxBuscarProcessoUser.Text;

            foreach (ListViewItem item in listarProcessosBuscaView)
            {
                bool nomeMatch = item.Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;
                bool usuarioMatch = item.SubItems[1].Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;

                if (nomeMatch || usuarioMatch)
                {
                    var clone = (ListViewItem)item.Clone();
                    clone.Font = listViewProcessos.Font;
                    listViewProcessos.Items.Add(clone);
                }
            }
        }

        private async Task AtualizarProcessosView()
        {
            listViewProcessos.Items.Clear();
            listarProcessosBuscaView.Clear();

            var items = await Task.Run(() =>
            {
                // WMI e enumeração de processos rodam em paralelo
                var cpuTask = Task.Run(() =>
                {
                    var cpuMap = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
                    try
                    {
                        using var searcher = new System.Management.ManagementObjectSearcher(
                            "SELECT Name, PercentProcessorTime FROM Win32_PerfFormattedData_PerfProc_Process");
                        foreach (System.Management.ManagementObject obj in searcher.Get())
                        {
                            string nome = obj["Name"]?.ToString() ?? "";
                            float cpu = float.Parse(obj["PercentProcessorTime"]?.ToString() ?? "0");
                            cpuMap[nome] = Math.Min(cpu / Environment.ProcessorCount, 100f);
                        }
                    }
                    catch { }
                    return cpuMap;
                });

                // GetProcessUser paralelizado via PLINQ
                var infos = Process.GetProcesses()
                    .AsParallel()
                    .Select(p =>
                    {
                        string usuario;
                        try { usuario = GerenciaProcessosClass.GetProcessUser(p); }
                        catch { usuario = "N/A"; }
                        return (p.ProcessName, usuario, memoria: p.WorkingSet64 / 1024 / 1024, p.Id);
                    })
                    .ToList();

                var cpuMap = cpuTask.GetAwaiter().GetResult();

                return infos
                    .Select(p =>
                    {
                        cpuMap.TryGetValue(p.ProcessName, out float cpu);
                        var item = new ListViewItem(p.ProcessName);
                        item.SubItems.Add(p.usuario);
                        item.SubItems.Add($"{cpu:F1}%");
                        item.SubItems.Add($"{p.memoria} MB");
                        item.SubItems.Add(p.Id.ToString());
                        return item;
                    })
                    .OrderByDescending(i => double.TryParse(
                        i.SubItems[2].Text.Replace("%", ""),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : 0)
                    .ToArray();
            });

            listViewProcessos.BeginUpdate();
            listViewProcessos.Items.AddRange(items);
            listarProcessosBuscaView.AddRange(items);
            listViewProcessos.EndUpdate();
        }

        private void ListViewProcessos_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (_ultimaColunaProcessos == e.Column)
                _ordenacaoAscendenteProcessos = !_ordenacaoAscendenteProcessos;
            else
            {
                _ultimaColunaProcessos = e.Column;
                _ordenacaoAscendenteProcessos = true;
            }

            var itens = listViewProcessos.Items.Cast<ListViewItem>().ToList();

            // Colunas CPU e Memória ordenam numericamente
            bool colunaNumérica = e.Column == 2 || e.Column == 3;

            List<ListViewItem> ordenados;

            if (colunaNumérica)
            {
                ordenados = _ordenacaoAscendenteProcessos
                    ? itens.OrderBy(i => double.TryParse(
                        i.SubItems[e.Column].Text.Replace("%", "").Replace(" MB", "").Trim(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : 0).ToList()
                    : itens.OrderByDescending(i => double.TryParse(
                        i.SubItems[e.Column].Text.Replace("%", "").Replace(" MB", "").Trim(),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double v) ? v : 0).ToList();
            }
            else
            {
                ordenados = _ordenacaoAscendenteProcessos
                    ? itens.OrderBy(i => i.SubItems[e.Column].Text).ToList()
                    : itens.OrderByDescending(i => i.SubItems[e.Column].Text).ToList();
            }

            listViewProcessos.Items.Clear();
            listarProcessosBuscaView.Clear();
            foreach (var item in ordenados)
            {
                listViewProcessos.Items.Add(item);
                listarProcessosBuscaView.Add(item);
            }
        }

        private async Task GerenciarServico(string acao)
        {
            if (listViewServicos.SelectedItems.Count == 0) return;

            string nomeExibicao = listViewServicos.SelectedItems[0].Text;

            try
            {
                await Task.Run(() =>
                {
                    // Busca o serviço pelo DisplayName
                    var servico = ServiceController.GetServices()
                        .FirstOrDefault(s => s.DisplayName == nomeExibicao);

                    if (servico == null)
                        throw new Exception($"Serviço '{nomeExibicao}' não encontrado.");

                    var timeout = TimeSpan.FromSeconds(30);

                    switch (acao)
                    {
                        case "iniciar":
                            if (servico.Status == ServiceControllerStatus.Running)
                                throw new Exception($"O serviço '{nomeExibicao}' já está em execução.");
                            servico.Start();
                            servico.WaitForStatus(ServiceControllerStatus.Running, timeout);
                            this.Invoke(() => mensagemTesteStatus($"✔ Serviço '{nomeExibicao}' iniciado!"));
                            break;

                        case "parar":
                            if (servico.Status == ServiceControllerStatus.Stopped)
                                throw new Exception($"O serviço '{nomeExibicao}' já está parado.");
                            servico.Stop();
                            servico.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
                            this.Invoke(() => mensagemTesteStatus($"✔ Serviço '{nomeExibicao}' parado!"));
                            break;

                        case "automatico":
                            using (var reg = Microsoft.Win32.Registry.LocalMachine
                                .OpenSubKey($"SYSTEM\\CurrentControlSet\\Services\\{servico.ServiceName}", true))
                            {
                                reg?.SetValue("Start", 2, Microsoft.Win32.RegistryValueKind.DWord);
                            }
                            this.Invoke(() => mensagemTesteStatus($"✔ Serviço '{nomeExibicao}' definido como Automático!"));
                            break;

                        case "desativar":
                            if (servico.Status != ServiceControllerStatus.Stopped)
                            {
                                servico.Stop();
                                servico.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
                            }
                            using (var reg = Microsoft.Win32.Registry.LocalMachine
                                .OpenSubKey($"SYSTEM\\CurrentControlSet\\Services\\{servico.ServiceName}", true))
                            {
                                reg?.SetValue("Start", 4, Microsoft.Win32.RegistryValueKind.DWord);
                            }
                            this.Invoke(() => mensagemTesteStatus($"✔ Serviço '{nomeExibicao}' desativado!"));
                            break;
                    }
                });

                await AtualizarServicoSelecionado(nomeExibicao);
            }
            catch (Exception ex)
            {
                string mensagemAmigavel = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(
                    $"Não foi possível executar a ação.\n\nMotivo: {mensagemAmigavel}",
                    "Erro ao Gerenciar Serviço",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async Task AtualizarServicoSelecionado(string nomeExibicao)
        {
            await Task.Run(() =>
            {
                var servico = ServiceController.GetServices()
                    .FirstOrDefault(s => s.DisplayName == nomeExibicao);

                if (servico == null) return;

                servico.Refresh();

                string status = servico.Status switch
                {
                    ServiceControllerStatus.Running => "Em Execução",
                    ServiceControllerStatus.Stopped => "Parado",
                    ServiceControllerStatus.Paused => "Pausado",
                    _ => "Desconhecido"
                };

                string inicializacao;
                using var reg = Microsoft.Win32.Registry.LocalMachine
                    .OpenSubKey($"SYSTEM\\CurrentControlSet\\Services\\{servico.ServiceName}");
                int start = (int)(reg?.GetValue("Start") ?? -1);
                inicializacao = start switch
                {
                    2 => "Automático",
                    3 => "Manual",
                    4 => "Desabilitado",
                    _ => "Desconhecido"
                };

                this.Invoke(() =>
                {
                    // Atualiza no ListView visível
                    foreach (ListViewItem item in listViewServicos.Items)
                    {
                        if (item.Text == nomeExibicao)
                        {
                            item.SubItems[1].Text = inicializacao;
                            item.SubItems[2].Text = status;
                            item.ForeColor = status switch
                            {
                                "Em Execução" => Color.Green,
                                "Parado" => Color.Red,
                                "Pausado" => Color.DarkOrange,
                                _ => Color.Gray
                            };
                        }
                    }

                    // Atualiza no cache também
                    foreach (ListViewItem item in listarServicosBusca)
                    {
                        if (item.Text == nomeExibicao)
                        {
                            item.SubItems[1].Text = inicializacao;
                            item.SubItems[2].Text = status;
                            item.ForeColor = status switch
                            {
                                "Em Execução" => Color.Green,
                                "Parado" => Color.Red,
                                "Pausado" => Color.DarkOrange,
                                _ => Color.Gray
                            };
                        }
                    }
                });
            });
        }

        List<ListViewItem> listarServicosBusca = new List<ListViewItem>();

        private void TextBoxBuscaServico_TextChanged(object sender, EventArgs e)
        {
            listViewServicos.Items.Clear();

            var busca = textBoxBuscaServico.Text;

            foreach (ListViewItem item in listarServicosBusca)
            {
                if (item.Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var clone = (ListViewItem)item.Clone();
                    clone.ForeColor = item.ForeColor;
                    clone.Font = listViewServicos.Font;
                    listViewServicos.Items.Add(clone);
                }
            }
        }

        private async Task AtualizarServicos()
        {
            listViewServicos.Items.Clear();
            listarServicosBusca.Clear();

            var servicos = await Task.Run(() =>
            {
                return ServiceController.GetServices()
                    .OrderBy(s => s.DisplayName)
                    .Select(s =>
                    {
                        string status;
                        try
                        {
                            status = s.Status switch
                            {
                                ServiceControllerStatus.Running => "Em Execução",
                                ServiceControllerStatus.Stopped => "Parado",
                                ServiceControllerStatus.Paused => "Pausado",
                                _ => "Desconhecido"
                            };
                        }
                        catch { status = "Erro"; }

                        string inicializacao;
                        try
                        {
                            using var reg = Microsoft.Win32.Registry.LocalMachine
                                .OpenSubKey($"SYSTEM\\CurrentControlSet\\Services\\{s.ServiceName}");
                            int start = (int)(reg?.GetValue("Start") ?? -1);
                            inicializacao = start switch
                            {
                                2 => "Automático",
                                3 => "Manual",
                                4 => "Desabilitado",
                                _ => "Desconhecido"
                            };
                        }
                        catch { inicializacao = "Desconhecido"; }

                        return (s.DisplayName, inicializacao, status);
                    }).ToList();
            });

            foreach (var (nome, inicializacao, status) in servicos)
            {
                var item = new ListViewItem(nome);
                item.SubItems.Add(inicializacao);
                item.SubItems.Add(status);

                item.ForeColor = status switch
                {
                    "Em Execução" => Color.Green,
                    "Parado" => Color.Red,
                    "Pausado" => Color.DarkOrange,
                    _ => Color.Gray
                };

                listViewServicos.Items.Add(item);
                listarServicosBusca.Add(item);
            }
        }

        private int _ultimaColuna = -1;
        private bool _ordenacaoAscendente = true;

        private void ListViewListaUsuarios_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (_ultimaColuna == e.Column)
                _ordenacaoAscendente = !_ordenacaoAscendente;
            else
            {
                _ultimaColuna = e.Column;
                _ordenacaoAscendente = true;
            }

            var itens = listViewListaUsuarios.Items.Cast<ListViewItem>().ToList();

            var ordenados = _ordenacaoAscendente
                ? itens.OrderBy(i => i.SubItems[e.Column].Text).ToList()
                : itens.OrderByDescending(i => i.SubItems[e.Column].Text).ToList();

            listViewListaUsuarios.Items.Clear();
            foreach (var item in ordenados)
                listViewListaUsuarios.Items.Add(item);

            listViewListaUsuarios.Items.Clear();
            foreach (var item in ordenados)
                listViewListaUsuarios.Items.Add(item);

            _ordenacaoManualUsuarios = true; // ADICIONE essa linha
        }

        // 2. Substitua seu botão atual por isso:
        private async void buttonTodosUsuarios_Click(object? sender, EventArgs e)
            => await AtualizarUsuarios();

        private async Task AguardarLogoffEAtualizar(IEnumerable<string> usuariosDerrubados)
        {
            var alvo = new HashSet<string>(usuariosDerrubados, StringComparer.OrdinalIgnoreCase);
            var timeout = DateTime.UtcNow.AddSeconds(60);
            await Task.Delay(1500);
            while (DateTime.UtcNow < timeout)
            {
                await AtualizarUsuarios();
                bool aindaPresentes = listarUsuariosBusca
                    .Any(i => alvo.Contains(i.Text));
                if (!aindaPresentes) break;
                await Task.Delay(2000);
            }
        }

        private async Task AtualizarUsuarios()
        {
            try
            {
                var selecionados = listViewListaUsuarios.SelectedItems
                    .Cast<ListViewItem>().Select(i => i.Text).ToHashSet();

                listarUsuariosBusca.Clear();

                var (usuarios, statusMap) = await Task.Run(() =>
                {
                    var lista = UsuariosListarClass.listaUsuariosTodos();
                    var mapa = ObterStatusTodosUsuarios();
                    return (lista, mapa);
                });

                listViewListaUsuarios.BeginUpdate();
                listViewListaUsuarios.Items.Clear();

                foreach (var usuario in usuarios)
                {
                    var (_, status) = statusMap.ContainsKey(usuario.ToLower())
                        ? statusMap[usuario.ToLower()]
                        : ("N/A", "N/A");

                    var item = new ListViewItem(usuario);
                    item.SubItems.Add(status);

                    if (status.Contains("Online"))
                        item.ForeColor = Color.Green;
                    else
                        item.ForeColor = Color.Red;

                    listViewListaUsuarios.Items.Add(item);
                    listarUsuariosBusca.Add(item);
                }

                foreach (ListViewItem item in listViewListaUsuarios.Items)
                    if (selecionados.Contains(item.Text))
                        item.Selected = true;

                listViewListaUsuarios.EndUpdate();

                quantTotLogados();
            }
            catch (Exception ex)
            {
                LogClass.escreverLog(ex.ToString());
                mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
            }
        }

        private Dictionary<string, (string idle, string status)> ObterStatusTodosUsuarios()
        {
            var resultado = new Dictionary<string, (string, string)>();

            try
            {
                var psi = new ProcessStartInfo("query.exe", "user")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using var proc = Process.Start(psi);
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();

                var linhas = output.Split('\n').Skip(1);

                foreach (var linha in linhas)
                {
                    if (string.IsNullOrWhiteSpace(linha)) continue;

                    var match = Regex.Match(linha,
                        @"^\s*>?(\S+)\s+\S*\s+\d+\s+(\S+)\s+(\S+)\s+");

                    if (!match.Success) continue;

                    string user = match.Groups[1].Value.Trim().ToLower();
                    string state = match.Groups[2].Value.Trim();
                    string idle = match.Groups[3].Value.Trim();

                    string idleDisplay = idle == "." ? "0" : idle;

                    string statusDisplay;

                    if (state.StartsWith("Disc", StringComparison.OrdinalIgnoreCase) ||
                        state.StartsWith("Desco", StringComparison.OrdinalIgnoreCase))
                    {
                        statusDisplay = "● Desconectado";
                    }
                    else if (idle == "." || (int.TryParse(idle, out int min) && min <= 1))
                    {
                        statusDisplay = "● Online";
                    }
                    else
                    {
                        string tempoFormatado;

                        if (int.TryParse(idle, out int minutos))
                        {
                            tempoFormatado = $"{minutos} minutos";
                        }
                        else if (Regex.IsMatch(idle, @"^\d+\+\d+:\d+$"))
                        {
                            // formato D+HH:MM (mais de 1 dia)
                            int dias = int.Parse(idle.Split('+')[0]);
                            tempoFormatado = dias == 1 ? "+ de 1 dia" : $"+ de {dias} dias";
                        }
                        else if (Regex.IsMatch(idle, @"^\d+:\d+$"))
                        {
                            var partes = idle.Split(':');
                            int horas = int.Parse(partes[0]);
                            int mins = int.Parse(partes[1]);

                            tempoFormatado = mins > 0
                                ? $"{horas}h {mins}min"
                                : $"{horas}h";
                        }
                        else
                        {
                            tempoFormatado = idle;
                        }

                        statusDisplay = $"● Ocioso ({tempoFormatado})";
                    }

                    resultado[user] = (idleDisplay, statusDisplay);
                }
            }
            catch { }

            return resultado;
        }


        public async void consumoHW()
        {
            try
            {
                var taskCpu = Task.Run(() => ControleHardwareConsumo.porcentagemConsumoCPU());
                var taskMemoria = Task.Run(() => ControleHardwareConsumo.porcentagemConsumoMemoria());
                var taskHorario = Task.Run(() => ControleHardwareConsumo.horario());

                await Task.WhenAll(taskCpu, taskMemoria, taskHorario);

                var cpuConsumo = taskCpu.Result;
                var memoriaConsumo = taskMemoria.Result;

                labelConsumoHW.Text = $"CPU: {cpuConsumo}% \nMemória: {memoriaConsumo}%";

                labelConsumoHW.BackColor = (cpuConsumo >= 70 || memoriaConsumo >= 70)
                    ? Color.Salmon
                    : default(Color);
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

        public void avisoCarregandoStatus()
        {
            toolStripStatusLabelGeral.Text = "Carregando!";
        }

        public void limpaStatus()
        {
            toolStripStatusLabelGeral.Text = "";
        }

        public void quantTotLogados()
        {
            int quantTotal = UsuariosListarClass.listaUsuariosTodos().Count;

            textBoxQuantLogados.Text = $"Logados: {quantTotal}";
        }


        private async void buttonLogoff_Click(object? sender, EventArgs e)
        {
            try
            {
                if (listViewListaUsuarios.SelectedItems.Count > 0)
                {
                    var selecionados = listViewListaUsuarios.SelectedItems
                        .Cast<ListViewItem>().Select(i => i.Text).ToList();

                    abrirTelaCarregamento();

                    await Task.Run(() =>
                    {
                        foreach (var u in selecionados)
                            UsuariosListarClass.logoffUsuario(u);
                    });

                    toolStripStatusLabelGeral.Text = $"Enviado Comando de LOGOFF nos Usuários!";
                    fecharTelaCarregamento();

                    await AguardarLogoffEAtualizar(selecionados);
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
                mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
            }
        }

        public HashSet<string> arrayUsuariosBuscaPos()
        {
            HashSet<string> listaUsuariosBusca = new HashSet<string>();

            foreach (string item in listViewListaUsuarios.Items)
            {
                listaUsuariosBusca.Add(item);
            }

            return listaUsuariosBusca;
        }

        public int limiteCaracteres = 100;

        private async void buttonEnviarMens_Click(object? sender, EventArgs e)
        {
            try
            {
                if (listViewListaUsuarios.SelectedItems.Count > 0)
                {
                    if (textBoxMensagemUsuario.TextLength > 0)
                    {
                        toolStripStatusLabelGeral.Text = "Calma, Enviando!...";

                        SendKeys.Send("{TAB}");

                        List<string> usuariosSelecionados = new List<string>();

                        foreach (ListViewItem item in listViewListaUsuarios.SelectedItems)
                        {
                            usuariosSelecionados.Add(item.Text);
                        }

                        string mensagem = textBoxMensagemUsuario.Text;
                        await Task.WhenAll(usuariosSelecionados.Select(item =>
                            Task.Run(() => EnviarMensagemUsuarioClass.EnviarMensagem(item, mensagem))));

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

        List<ListViewItem> listarUsuariosBusca = new List<ListViewItem>();
        //private async void buttonTodosUsuarios_Click(object? sender, EventArgs e)
        //{
        //    try
        //    {
        //        listarUsuariosBusca.Clear();

        //        listViewListaUsuarios.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFC0");
        //        listViewListaUsuarios.Items.Clear();

        //        // Executar a obtenção da lista de usuários em um thread separado
        //        var usuarios = await Task.Run(() => UsuariosListarClass.listaUsuariosTodos());

        //        // Atualiza a interface do usuário com a lista de usuários obtida
        //        foreach (var item in usuarios)
        //        {
        //            listViewListaUsuarios.Items.Add(item);
        //            listarUsuariosBusca.Add(item);
        //        }

        //        textBoxBuscaUsuario.Text = "";

        //        quantTotLogados();
        //    }
        //    catch (Exception ex)
        //    {
        //        LogClass.escreverLog(ex.ToString());
        //        mensagemTesteStatus("Deu um Bugzinho, tente novamente pf!");
        //    }
        //}

        private void buttonBuscarUsuario_Click(object? sender, EventArgs e)
        {
            listViewListaUsuarios.Items.Clear();

            if (textBoxBuscaUsuario.Text != "")
            {
                string usuarioBuscado = textBoxBuscaUsuario.Text;
                foreach (ListViewItem item in listarUsuariosBusca)
                {
                    if (item.Text.IndexOf(usuarioBuscado, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var clone = (ListViewItem)item.Clone();
                        clone.ForeColor = item.ForeColor;
                        clone.Font = listViewListaUsuarios.Font; // usa a fonte atual do ListView
                        listViewListaUsuarios.Items.Add(clone);
                    }
                }
            }
            else
            {
                foreach (ListViewItem item in listarUsuariosBusca)
                {
                    var clone = (ListViewItem)item.Clone();
                    clone.ForeColor = item.ForeColor;
                    clone.Font = listViewListaUsuarios.Font; // usa a fonte atual do ListView
                    listViewListaUsuarios.Items.Add(clone);
                }
            }
        }

        private void buttonReiniciar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("Tem certeza que deseja REINICIAR?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                DialogResult resultado2 = MessageBox.Show("ABSOLUTA? Pensa bem!", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado2 == DialogResult.Yes)
                {
                    ControleHardwareConsumo.reiniciaServidor();
                }
            }
        }

        private void DerrubaProcessos_MouseClick(object sender, MouseEventArgs e)
        {
            consumoHW();
        }

        private void pictureBoxLogo1_Click(object sender, EventArgs e)
        {
            consumoHW();
        }

        private void labelConsumoHW_Click(object sender, EventArgs e)
        {
            consumoHW();
        }

        private void label1Aviso_Click(object sender, EventArgs e)
        {
            consumoHW();
        }

        private void textBoxBuscaUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Chame a função desejada aqui
                buttonBuscarUsuario_Click(null, EventArgs.Empty);
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Chame a função desejada aqui
                buttonEnviarMens_Click(null, EventArgs.Empty);
            }
        }

        private void listViewListaUsuarios_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                // Chame a função desejada aqui
                buttonLogoff_Click(null, EventArgs.Empty);
            }

            if (e.KeyCode == Keys.F5)
            {
                // Chame a função desejada aqui
                // buttonTodosUsuarios_Click(null, EventArgs.Empty);
            }

        }

        private void DerrubaProcessos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                // Chame a função desejada aqui
                // buttonTodosUsuarios_Click(null, EventArgs.Empty);
            }
        }


        private void buttonSelecionaTudoUsuarios_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listViewListaUsuarios.Items)
                item.Selected = true;

            listViewListaUsuarios.Focus();
        }

        private void textBoxMensagemUsuario_TextChanged(object sender, EventArgs e)
        {
            int contadorCaracteresMensagem = textBoxMensagemUsuario.Text.Count();

            //limiteCaracteres--;

            int novaContagem = limiteCaracteres - contadorCaracteresMensagem;

            textBoxContCaracteresMensagem.Text = $"Limite Caracteres: {novaContagem}";
        }

        private void textBoxBuscaUsuario_TextChanged(object sender, EventArgs e)
        {
            buttonBuscarUsuario_Click(null, EventArgs.Empty);
        }


        public void esperaSleepNormal(int tempo)
        {
            Thread.Sleep(tempo);
        }

        public async void esperaSleepAssincrona(int tempo)
        {
            await Task.Delay(tempo);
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
            textBoxInfoDiscoCLivre.Text = InfoServidorClass.pegaDiscoLivre("C").ToString();

            try
            {
                textBoxInfoDiscoDTotal.Text = InfoServidorClass.pegaTotalDisco("D").ToString();
                textBoxInfoDiscoDLivre.Text = InfoServidorClass.pegaDiscoLivre("D").ToString();
            }
            catch (Exception ex)
            {
                textBoxInfoDiscoDTotal.Text = "Não possui";
                textBoxInfoDiscoDLivre.Text = "Não possui";
            }
        }

        private void buttonAgendadorTarefas_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("taskschd.msc");
        }

        private void buttonFileZilla_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("\"C:\\Program Files (x86)\\FileZilla Server\\FileZilla Server Interface.exe\"");
        }

        private void buttonGerenciadorTarefas_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("taskmgr");
        }

        private void buttonTesteComunicacao_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("inetmgr");
        }

        private void buttonGerenciamentoImpressao_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("printmanagement.msc");
        }

        private void buttonGerenciaServidores_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("wf.msc");
        }

        private void buttonServicos_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("services.msc");
        }

        private void buttonVisualizadorEventos_Click(object sender, EventArgs e)
        {
            // Procura o SentinelUI.exe dinamicamente na pasta do SentinelOne
            string sentinelBasePath = @"C:\Program Files\SentinelOne";
            string sentinelAgentPath = null;

            if (Directory.Exists(sentinelBasePath))
            {
                // Busca qualquer subpasta que contenha o SentinelUI.exe
                string[] subFolders = Directory.GetDirectories(sentinelBasePath, "Sentinel Agent*");

                foreach (string folder in subFolders)
                {
                    string exePath = Path.Combine(folder, "SentinelUI.exe");
                    if (File.Exists(exePath))
                    {
                        sentinelAgentPath = exePath;
                        break;
                    }
                }
            }

            // Abre o SentinelAgent se encontrado, caso contrário abre o Windows Defender
            if (sentinelAgentPath != null)
            {
                Process.Start(sentinelAgentPath);
            }
            else
            {
                Process.Start("explorer.exe", "windowsdefender://threat");
            }
        }

        private void buttonLogExpert_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("C:\\Scripts\\LogExpert\\LogExpert.exe");
        }

        private void buttonAbrirCMD_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("cmd");
        }

        private void ConfigurarMenuCMD()
        {
            var menuCMD = new ContextMenuStrip();

            var drives = DriveInfo.GetDrives()
                .Where(d => d.IsReady && d.DriveType == DriveType.Fixed);

            foreach (var drive in drives)
            {
                string letra = drive.Name.TrimEnd('\\'); // ex: "C:"
                var item = new ToolStripMenuItem($"🗑 Limpar Lixeira {letra}");
                item.Click += async (s, e) => await LimparLixeira(letra);
                menuCMD.Items.Add(item);
            }

            buttonAbrirCMD.ContextMenuStrip = menuCMD;

            buttonAbrirCMD.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                    menuCMD.Show(buttonAbrirCMD, e.Location);
            };
        }

        private async Task LimparLixeira(string letra)
        {
            string caminho = $@"{letra}\$Recycle.Bin";

            if (!Directory.Exists(caminho))
            {
                mensagemTesteStatus($"Lixeira {letra} não encontrada ou já vazia.");
                return;
            }

            try
            {
                abrirTelaCarregamento();

                long totalBytes = await Task.Run(() => CalcularTamanhoDir(caminho));

                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c rd /s /q \"{caminho}\"",
                    Verb = "runas",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                };

                await Task.Run(() =>
                {
                    using var proc = Process.Start(psi);
                    proc?.WaitForExit(10000);
                });

                string tamanho = FormatarBytes(totalBytes);
                mensagemTesteStatus($"✔ Lixeira {letra} limpa — {tamanho} removidos");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao limpar lixeira de {letra}:\n\n{ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                fecharTelaCarregamento();
            }
        }

        private long CalcularTamanhoDir(string caminho)
        {
            try
            {
                return new DirectoryInfo(caminho)
                    .EnumerateFiles("*", SearchOption.AllDirectories)
                    .Sum(f => { try { return f.Length; } catch { return 0; } });
            }
            catch { return 0; }
        }

        private string FormatarBytes(long bytes)
        {
            if (bytes >= 1_073_741_824) return $"{bytes / 1_073_741_824.0:F1} GB";
            if (bytes >= 1_048_576) return $"{bytes / 1_048_576.0:F1} MB";
            if (bytes >= 1_024) return $"{bytes / 1_024.0:F0} KB";
            return $"{bytes} bytes";
        }

        private void buttonTreesize_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("C:\\Program Files\\JAM Software\\TreeSize Free\\TreeSizeFree.exe");
        }

        private void buttonDiskManagement_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("diskmgmt.msc");
        }

        private void buttonPowershell_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("C:\\Windows\\System32\\eventvwr.exe");
        }


        private void buttonPastaCompatilhada_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("fsmgmt.msc");
        }

        private static string ResolverUsuario(System.Security.Principal.SecurityIdentifier sid)
        {
            if (sid == null) return "N/A";
            try
            {
                return sid.Translate(typeof(System.Security.Principal.NTAccount)).ToString();
            }
            catch
            {
                return sid.Value;
            }
        }

        public async void CarregarEventos()
        {
            // Coleta em background para não travar a UI
            var itens = await Task.Run(() =>
            {
                // Level=1 (Crítico) e Level=2 (Erro), últimas 24h = 86400000 ms
                const string xpath = "*[System[(Level=1 or Level=2) and TimeCreated[timediff(@SystemTime) <= 86400000]]]";
                var logs = new[] { "System", "Application" };
                var result = new List<(DateTime dt, string nivel, string fonte, string usuario, string descricao, long eventId)>();

                foreach (var logName in logs)
                {
                    try
                    {
                        var query = new System.Diagnostics.Eventing.Reader.EventLogQuery(
                            logName,
                            System.Diagnostics.Eventing.Reader.PathType.LogName,
                            xpath);

                        using var reader = new System.Diagnostics.Eventing.Reader.EventLogReader(query);
                        System.Diagnostics.Eventing.Reader.EventRecord rec;
                        while ((rec = reader.ReadEvent()) != null)
                        {
                            using (rec)
                            {
                                DateTime dt = (rec.TimeCreated ?? DateTime.MinValue).ToLocalTime();
                                string nivel = rec.Level == 1 ? "Crítico" : "Erro";
                                string fonte = rec.ProviderName ?? "";
                                string usuario = ResolverUsuario(rec.UserId);
                                string descricao = "";
                                try { descricao = rec.FormatDescription() ?? ""; } catch { }
                                if (string.IsNullOrWhiteSpace(descricao))
                                    descricao = "(sem descrição)";
                                long eventId = rec.Id;

                                result.Add((dt, nivel, fonte, usuario, descricao, eventId));
                            }
                        }
                    }
                    catch { }
                }

                result.Sort((a, b) => b.dt.CompareTo(a.dt));
                return result;
            });

            // Atualiza a UI na thread principal
            listViewMostraEventos.BeginUpdate();
            listViewMostraEventos.Items.Clear();
            foreach (var (dt, nivel, fonte, usuario, descricao, eventId) in itens)
            {
                var item = new ListViewItem(dt.ToString("dd/MM/yyyy HH:mm"));
                item.SubItems.Add(nivel);
                item.SubItems.Add(fonte);
                item.SubItems.Add(usuario);
                item.Tag = (descricao, eventId);
                listViewMostraEventos.Items.Add(item);
            }
            listViewMostraEventos.EndUpdate();
        }

        private void ListViewMostraEventos_DoubleClick(object? sender, EventArgs e)
        {
            if (listViewMostraEventos.SelectedItems.Count == 0) return;
            var item = listViewMostraEventos.SelectedItems[0];

            string data = item.SubItems[0].Text;
            string nivel = item.SubItems[1].Text;
            string fonte = item.SubItems[2].Text;
            string usuario = item.SubItems[3].Text;
            string descricao = "(sem descrição)";
            long eventId = 0;
            if (item.Tag is (string d, long id)) { descricao = d; eventId = id; }

            var sb = new StringBuilder();
            sb.AppendLine("=== DETALHES DO EVENTO ===");
            sb.AppendLine();
            sb.AppendLine($"Data/Hora:      {data}");
            sb.AppendLine($"Nível:          {nivel}");
            sb.AppendLine($"Fonte:          {fonte}");
            sb.AppendLine($"ID do Evento:   {eventId}");
            sb.AppendLine($"Usuário:        {usuario}");
            sb.AppendLine();
            sb.AppendLine("--- Descrição ---");
            sb.AppendLine(descricao);

            string tempFile = Path.Combine(Path.GetTempPath(), $"Evento_{DateTime.Now:yyyyMMddHHmmss}.txt");
            File.WriteAllText(tempFile, sb.ToString(), Encoding.UTF8);
            Process.Start("notepad.exe", tempFile);
        }

        private void DerrubaProcessos_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Quer SAIR mesmo?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Verificar a resposta do usuário
            if (result == DialogResult.No)
            {
                // Cancelar o fechamento do formulário
                e.Cancel = true;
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

        private void buttonAdicionarRemoverApp_Click(object sender, EventArgs e)
        {
            AppsClass.abrirProcessoApp("appwiz.cpl");
        }

        private void buttonGpUpdate_Click(object sender, EventArgs e)
        {
            AppsClass.executarGPUpdate();
        }

        private async void buttonVerSessao_Click(object sender, EventArgs e)
        {
            try
            {
                if (listViewListaUsuarios.SelectedItems.Count == 1)
                {
                    string usuario = listViewListaUsuarios.SelectedItems[0].Text;

                    Task.Run(() => UsuariosListarClass.controleSessao(usuario));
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

        private async void buttonControlarSessao_Click(object sender, EventArgs e)
        {
            try
            {
                if (listViewListaUsuarios.SelectedItems.Count == 1)
                {
                    string usuario = listViewListaUsuarios.SelectedItems[0].Text;

                    Task.Run(() => UsuariosListarClass.controleSessao(usuario, true));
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

        private void buttonTesteFunc_Click(object sender, EventArgs e)
        {

        }

        private void buttonTestVerHD_Click(object sender, EventArgs e)
        {
            DerrubaHD formDerrubaHD = new DerrubaHD();
            formDerrubaHD.ShowDialog();
        }

        private async void buttonListarUsuarios_Click(object? sender, EventArgs e)
        {
            _ordenacaoManualUsuarios = false;
            listViewListaUsuarios.SelectedItems.Clear();
            textBoxBuscaUsuario.Text = "";
            await AtualizarUsuarios();
        }

        private async void buttonAtualizaServicos_Click(object sender, EventArgs e)
        {
            textBoxBuscaServico.Text = "";
            await AtualizarServicos();
        }

        private void textBoxBuscaServico_TextChanged(object sender, EventArgs e)
        {

        }

        private async void buttonAtuProcessosView_Click_1(object sender, EventArgs e)
        {
            textBoxBuscarProcessoUser.Text = "";
            await AtualizarProcessosView();
        }

        private void textBoxBuscarProcessoUser_TextChanged_1(object sender, EventArgs e)
        {
            listViewProcessos.Items.Clear();

            var busca = textBoxBuscarProcessoUser.Text;

            foreach (ListViewItem item in listarProcessosBuscaView)
            {
                bool nomeMatch = item.Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;
                bool usuarioMatch = item.SubItems[1].Text.IndexOf(busca, StringComparison.OrdinalIgnoreCase) >= 0;

                if (nomeMatch || usuarioMatch)
                {
                    var clone = (ListViewItem)item.Clone();
                    clone.Font = listViewProcessos.Font;
                    listViewProcessos.Items.Add(clone);
                }
            }
        }

        private async void textBoxBuscaServico_Click(object sender, EventArgs e)
        {
            await AtualizarServicos();
        }

        private void tabControlGeral_Click(object sender, EventArgs e)
        {
            mensagemTesteStatus("");
        }

        private async void buttonAtuAgenda_Click(object sender, EventArgs e)
        {
            textBoxBuscaAgenda.Text = "";
            await AtualizarAgenda();
        }

        private void buttonAtuEventos_Click(object sender, EventArgs e)
        {
            CarregarEventos();
        }

        private void AbrirRelatorioUsuario(string usuario)
        {
            string pastaLogs = @"C:\Scripts\Logs\AccessLogs\TXTs";
            if (!Directory.Exists(pastaLogs))
            {
                MessageBox.Show("Diretório de logs não encontrado.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime limite = DateTime.Now.AddDays(-30);
            var linhas = new List<(DateTime data, string tipo, string texto)>();

            var arquivos = Directory.GetFiles(pastaLogs, "*.txt")
                .Where(f =>
                {
                    string nome = Path.GetFileNameWithoutExtension(f);
                    bool ehLog = nome.StartsWith("LogProcessos_", StringComparison.OrdinalIgnoreCase) ||
                                 nome.StartsWith("LogUsuarios_", StringComparison.OrdinalIgnoreCase);
                    if (!ehLog) return false;

                    // Extrair data do nome do arquivo (dd-MM-yyyy)
                    string[] partes = nome.Split('_');
                    if (partes.Length >= 2 && DateTime.TryParseExact(partes[1], "dd-MM-yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out DateTime dataArq))
                    {
                        return dataArq >= limite.Date;
                    }
                    return false;
                });

            foreach (string arquivo in arquivos)
            {
                string nomeArq = Path.GetFileNameWithoutExtension(arquivo);
                string tipo = nomeArq.StartsWith("LogProcessos", StringComparison.OrdinalIgnoreCase)
                    ? "Processo" : "Usuário";

                try
                {
                    foreach (string linha in File.ReadLines(arquivo, Encoding.Default))
                    {
                        if (string.IsNullOrWhiteSpace(linha)) continue;
                        if (linha.IndexOf($"Usuario: {usuario}", StringComparison.OrdinalIgnoreCase) < 0) continue;

                        // Extrair data/hora do início da linha (dd-MM-yyyy HH:mm:ss)
                        if (linha.Length >= 19 && DateTime.TryParseExact(linha.Substring(0, 19),
                            "dd-MM-yyyy HH:mm:ss",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out DateTime dataLinha))
                        {
                            linhas.Add((dataLinha, tipo, linha.Trim()));
                        }
                    }
                }
                catch { }
            }

            // Ordenar por data mais recente primeiro
            linhas.Sort((a, b) => b.data.CompareTo(a.data));

            // Criar formulário de relatório
            var form = new Form
            {
                Text = $"Relatório de Atividade — {usuario}",
                Width = 1050,
                Height = 650,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.Sizable,
                MinimumSize = new Size(700, 400)
            };

            var listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Consolas", 9.5f, FontStyle.Regular),
                HideSelection = false
            };

            listView.Columns.Add("Data/Hora", 160);
            listView.Columns.Add("Tipo", 75);
            listView.Columns.Add("Detalhe", 780);

            // Pré-processar itens para reutilizar na busca
            var todosItens = new List<(string dataStr, string tipo, string detalhe, Color cor)>();
            foreach (var (data, tipo, texto) in linhas)
            {
                string detalhe = texto;
                int posUsuario = texto.IndexOf("=> Usuario:", StringComparison.OrdinalIgnoreCase);
                if (posUsuario >= 0)
                {
                    int posApos = texto.IndexOf("=>", posUsuario + 11, StringComparison.OrdinalIgnoreCase);
                    if (posApos >= 0)
                        detalhe = texto.Substring(posApos + 2).Trim();
                    else
                    {
                        int posStatus = texto.LastIndexOf("=>");
                        if (posStatus > posUsuario)
                            detalhe = texto.Substring(posStatus + 2).Trim();
                        else
                            detalhe = texto.Substring(posUsuario + 11).Trim();
                    }
                }

                Color cor = Color.Black;
                if (tipo == "Usuário")
                    cor = detalhe.IndexOf("Conectado", StringComparison.OrdinalIgnoreCase) >= 0
                        && detalhe.IndexOf("Desconectado", StringComparison.OrdinalIgnoreCase) < 0
                        ? Color.DarkGreen : Color.DarkRed;

                todosItens.Add((data.ToString("dd/MM/yyyy HH:mm:ss"), tipo, detalhe, cor));
            }

            var labelInfo = new Label
            {
                Text = $"Registros encontrados: {linhas.Count}  |  Período: últimos 30 dias",
                Dock = DockStyle.Bottom,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5f),
                Padding = new Padding(5, 0, 0, 0)
            };

            // Função para popular o listView com filtro
            void PreencherListView(string filtro)
            {
                listView.BeginUpdate();
                listView.Items.Clear();
                int count = 0;
                foreach (var (dataStr, tipo, detalhe, cor) in todosItens)
                {
                    if (!string.IsNullOrEmpty(filtro) &&
                        dataStr.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0 &&
                        tipo.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0 &&
                        detalhe.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    var item = new ListViewItem(dataStr);
                    item.SubItems.Add(tipo);
                    item.SubItems.Add(detalhe);
                    item.ForeColor = cor;
                    listView.Items.Add(item);
                    count++;
                }
                listView.EndUpdate();
                labelInfo.Text = string.IsNullOrEmpty(filtro)
                    ? $"Registros encontrados: {todosItens.Count}  |  Período: últimos 30 dias"
                    : $"Exibindo: {count} de {todosItens.Count}  |  Filtro: \"{filtro}\"";
            }

            PreencherListView("");

            // Painel de busca no topo
            var painelBusca = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                Padding = new Padding(5, 5, 5, 5)
            };
            var labelBusca = new Label
            {
                Text = "🔍 Buscar:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10f),
                Location = new Point(8, 9)
            };
            var textBoxBusca = new TextBox
            {
                Font = new Font("Segoe UI", 10f),
                Location = new Point(85, 5),
                Width = 350
            };
            var buttonLimpar = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(442, 4),
                Width = 30,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            buttonLimpar.Click += (s, e) => { textBoxBusca.Text = ""; textBoxBusca.Focus(); };
            textBoxBusca.TextChanged += (s, e) => PreencherListView(textBoxBusca.Text.Trim());
            painelBusca.Controls.Add(labelBusca);
            painelBusca.Controls.Add(textBoxBusca);
            painelBusca.Controls.Add(buttonLimpar);

            var buttonSalvar = new Button
            {
                Text = "💾 Salvar em TXT",
                Dock = DockStyle.Bottom,
                Height = 35,
                Font = new Font("Segoe UI", 10f),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            buttonSalvar.Click += (s, e) =>
            {
                using var sfd = new SaveFileDialog
                {
                    Title = "Salvar Relatório",
                    Filter = "Arquivo de Texto (*.txt)|*.txt",
                    FileName = $"Relatorio_{usuario}_{DateTime.Now:dd-MM-yyyy_HHmmss}.txt"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"Relatório de Atividade — {usuario}");
                    sb.AppendLine($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                    sb.AppendLine($"Período: últimos 30 dias  |  Registros: {linhas.Count}");
                    sb.AppendLine(new string('═', 90));
                    sb.AppendLine();
                    foreach (var (data, tipo, texto) in linhas)
                    {
                        sb.AppendLine($"[{data:dd/MM/yyyy HH:mm:ss}] [{tipo}] {texto}");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Relatório salvo com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            form.Controls.Add(listView);
            form.Controls.Add(painelBusca);
            form.Controls.Add(buttonSalvar);
            form.Controls.Add(labelInfo);
            form.Show();
            textBoxBusca.Focus();
        }

        private async void buttonRelatorioCompleto_Click(object? sender, EventArgs e)
        {
            string pastaLogs = @"C:\Scripts\Logs\AccessLogs\TXTs";
            if (!Directory.Exists(pastaLogs))
            {
                MessageBox.Show("Diretório de logs não encontrado.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            abrirTelaCarregamento();

            var linhas = await Task.Run(() =>
            {
                DateTime limite = DateTime.Now.AddDays(-30);
                var resultado = new List<(DateTime data, string usuario, string tipo, string texto)>();

                var arquivos = Directory.GetFiles(pastaLogs, "*.txt")
                    .Where(f =>
                    {
                        string nome = Path.GetFileNameWithoutExtension(f);
                        bool ehLog = nome.StartsWith("LogProcessos_", StringComparison.OrdinalIgnoreCase) ||
                                     nome.StartsWith("LogUsuarios_", StringComparison.OrdinalIgnoreCase);
                        if (!ehLog) return false;
                        string[] partes = nome.Split('_');
                        if (partes.Length >= 2 && DateTime.TryParseExact(partes[1], "dd-MM-yyyy",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out DateTime dataArq))
                        {
                            return dataArq >= limite.Date;
                        }
                        return false;
                    });

                foreach (string arquivo in arquivos)
                {
                    string nomeArq = Path.GetFileNameWithoutExtension(arquivo);
                    string tipo = nomeArq.StartsWith("LogProcessos", StringComparison.OrdinalIgnoreCase)
                        ? "Processo" : "Usuário";

                    try
                    {
                        foreach (string linha in File.ReadLines(arquivo, Encoding.Default))
                        {
                            if (string.IsNullOrWhiteSpace(linha)) continue;

                            int posUsr = linha.IndexOf("Usuario: ", StringComparison.OrdinalIgnoreCase);
                            if (posUsr < 0) continue;
                            int inicioNome = posUsr + 9;
                            int fimNome = linha.IndexOf(" =>", inicioNome, StringComparison.OrdinalIgnoreCase);
                            string nomeUsuario = fimNome >= 0
                                ? linha.Substring(inicioNome, fimNome - inicioNome).Trim()
                                : linha.Substring(inicioNome).Trim();

                            if (linha.Length >= 19 && DateTime.TryParseExact(linha.Substring(0, 19),
                                "dd-MM-yyyy HH:mm:ss",
                                System.Globalization.CultureInfo.InvariantCulture,
                                System.Globalization.DateTimeStyles.None, out DateTime dataLinha))
                            {
                                resultado.Add((dataLinha, nomeUsuario, tipo, linha.Trim()));
                            }
                        }
                    }
                    catch { }
                }

                resultado.Sort((a, b) => b.data.CompareTo(a.data));
                return resultado;
            });

            fecharTelaCarregamento();

            // Pré-processar itens
            var todosItens = new List<(string dataStr, string usuario, string tipo, string detalhe, Color cor)>();
            foreach (var (data, usuario, tipo, texto) in linhas)
            {
                string detalhe = texto;
                int posUsuario = texto.IndexOf("=> Usuario:", StringComparison.OrdinalIgnoreCase);
                if (posUsuario >= 0)
                {
                    int posApos = texto.IndexOf("=>", posUsuario + 11, StringComparison.OrdinalIgnoreCase);
                    if (posApos >= 0)
                        detalhe = texto.Substring(posApos + 2).Trim();
                    else
                    {
                        int posStatus = texto.LastIndexOf("=>");
                        if (posStatus > posUsuario)
                            detalhe = texto.Substring(posStatus + 2).Trim();
                        else
                            detalhe = texto.Substring(posUsuario + 11).Trim();
                    }
                }

                Color cor = Color.Black;
                if (tipo == "Usuário")
                    cor = detalhe.IndexOf("Conectado", StringComparison.OrdinalIgnoreCase) >= 0
                        && detalhe.IndexOf("Desconectado", StringComparison.OrdinalIgnoreCase) < 0
                        ? Color.DarkGreen : Color.DarkRed;

                todosItens.Add((data.ToString("dd/MM/yyyy HH:mm:ss"), usuario, tipo, detalhe, cor));
            }

            // Criar formulário
            var form = new Form
            {
                Text = "Relatório Completo de Atividades",
                Width = 1150,
                Height = 700,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.Sizable,
                MinimumSize = new Size(800, 450)
            };

            var listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Consolas", 9.5f, FontStyle.Regular),
                HideSelection = false
            };

            listView.Columns.Add("Data/Hora", 150);
            listView.Columns.Add("Usuário", 130);
            listView.Columns.Add("Tipo", 75);
            listView.Columns.Add("Detalhe", 750);

            var labelInfo = new Label
            {
                Text = $"Registros encontrados: {todosItens.Count}  |  Período: últimos 30 dias",
                Dock = DockStyle.Bottom,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5f),
                Padding = new Padding(5, 0, 0, 0)
            };

            void PreencherListView(string filtro)
            {
                listView.BeginUpdate();
                listView.Items.Clear();
                int count = 0;
                foreach (var (dataStr, usuario, tipo, detalhe, cor) in todosItens)
                {
                    if (!string.IsNullOrEmpty(filtro) &&
                        dataStr.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0 &&
                        usuario.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0 &&
                        tipo.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0 &&
                        detalhe.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    var item = new ListViewItem(dataStr);
                    item.SubItems.Add(usuario);
                    item.SubItems.Add(tipo);
                    item.SubItems.Add(detalhe);
                    item.ForeColor = cor;
                    listView.Items.Add(item);
                    count++;
                }
                listView.EndUpdate();
                labelInfo.Text = string.IsNullOrEmpty(filtro)
                    ? $"Registros encontrados: {todosItens.Count}  |  Período: últimos 30 dias"
                    : $"Exibindo: {count} de {todosItens.Count}  |  Filtro: \"{filtro}\"";
            }

            PreencherListView("");

            // Painel de busca
            var painelBusca = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                Padding = new Padding(5, 5, 5, 5)
            };
            var labelBusca = new Label
            {
                Text = "🔍 Buscar:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10f),
                Location = new Point(8, 9)
            };
            var textBoxBusca = new TextBox
            {
                Font = new Font("Segoe UI", 10f),
                Location = new Point(85, 5),
                Width = 350
            };
            var buttonLimpar = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(442, 4),
                Width = 30,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            buttonLimpar.Click += (s2, e2) => { textBoxBusca.Text = ""; textBoxBusca.Focus(); };
            textBoxBusca.TextChanged += (s2, e2) => PreencherListView(textBoxBusca.Text.Trim());
            painelBusca.Controls.Add(labelBusca);
            painelBusca.Controls.Add(textBoxBusca);
            painelBusca.Controls.Add(buttonLimpar);

            // Botão salvar
            var buttonSalvar = new Button
            {
                Text = "💾 Salvar em TXT",
                Dock = DockStyle.Bottom,
                Height = 35,
                Font = new Font("Segoe UI", 10f),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            buttonSalvar.Click += (s2, e2) =>
            {
                using var sfd = new SaveFileDialog
                {
                    Title = "Salvar Relatório Completo",
                    Filter = "Arquivo de Texto (*.txt)|*.txt",
                    FileName = $"RelatorioCompleto_{DateTime.Now:dd-MM-yyyy_HHmmss}.txt"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Relatório Completo de Atividades");
                    sb.AppendLine($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                    sb.AppendLine($"Período: últimos 30 dias  |  Registros: {todosItens.Count}");
                    sb.AppendLine(new string('═', 100));
                    sb.AppendLine();
                    foreach (var (dataStr, usuario, tipo, detalhe, _) in todosItens)
                    {
                        sb.AppendLine($"[{dataStr}] [{usuario}] [{tipo}] {detalhe}");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Relatório salvo com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            form.Controls.Add(listView);
            form.Controls.Add(painelBusca);
            form.Controls.Add(buttonSalvar);
            form.Controls.Add(labelInfo);
            form.Show();
            textBoxBusca.Focus();
        }

        private static string? LerDiretorioWAREAS(string dbfPath)
        {
            using var fs = new FileStream(dbfPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var br = new BinaryReader(fs);

            // Cabeçalho DBF: 32 bytes fixos
            br.ReadByte();                     // versão
            br.ReadBytes(3);                   // data última atualização
            int numRecords = br.ReadInt32();
            int headerSize = (ushort)br.ReadInt16();
            int recordSize = (ushort)br.ReadInt16();
            br.ReadBytes(20);                  // reservado

            // Descritores de campo: 32 bytes cada, encerrados por 0x0D
            var fields = new System.Collections.Generic.List<(string Name, int Offset, int Length)>();
            int fieldOffset = 1; // byte 0 do registro é o flag de exclusão
            while (fs.Position < headerSize - 1)
            {
                byte first = br.ReadByte();
                if (first == 0x0D) break;

                // Usa ReadBytes() para garantir leitura completa dos 31 bytes restantes
                byte[] rest = br.ReadBytes(31);
                if (rest.Length < 31) break;

                // Bytes 0-10: nome do campo (11 bytes); byte 16: comprimento
                byte[] nameBytes = new byte[11];
                nameBytes[0] = first;
                Buffer.BlockCopy(rest, 0, nameBytes, 1, 10);
                string name = Encoding.ASCII.GetString(nameBytes).TrimEnd('\0');
                int length = rest[15]; // rest[15] = byte 16 do descritor original

                if (length > 0)
                {
                    fields.Add((name, fieldOffset, length));
                    fieldOffset += length;
                }
            }

            // Localiza coluna "Diretorio" (sem distinção de maiúsculas)
            var dirField = fields.FirstOrDefault(f =>
                string.Equals(f.Name, "Diretorio", StringComparison.OrdinalIgnoreCase));
            if (dirField.Name == null) return null;

            // Valida que o campo cabe dentro do tamanho do registro
            if (dirField.Offset < 0 || dirField.Length <= 0 ||
                dirField.Offset + dirField.Length > recordSize)
                return null;

            // Posiciona no início dos registros de dados
            fs.Seek(headerSize, SeekOrigin.Begin);

            var enc = Encoding.Latin1;
            byte[] record = new byte[recordSize];
            for (int i = 0; i < numRecords; i++)
            {
                int lido = 0;
                while (lido < recordSize)
                {
                    int n = fs.Read(record, lido, recordSize - lido);
                    if (n == 0) goto fim;
                    lido += n;
                }
                if (record[0] == 0x2A) continue; // '*' = registro excluído

                string value = enc.GetString(record, dirField.Offset, dirField.Length)
                    .Trim('\0', ' ');

                if (!string.IsNullOrEmpty(value))
                    return value;
            }
        fim:
            return null;
        }

        private void label23_Click(object sender, EventArgs e)
        {
            consumoHW();
        }
    }
}
