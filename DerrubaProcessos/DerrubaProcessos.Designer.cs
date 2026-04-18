namespace DerrubaProcessos
{
    partial class DerrubaProcessos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DerrubaProcessos));
            buttonLogoff = new Button();
            tabControlGeral = new TabControl();
            tabPageDerrubaUsuarios = new TabPage();
            buttonRelatorioCompleto = new Button();
            label18 = new Label();
            label15 = new Label();
            buttonListarUsuarios = new Button();
            listViewListaUsuarios = new ListView();
            buttonControlarSessao = new Button();
            buttonVerSessao = new Button();
            label16 = new Label();
            labelAvisoBuscar = new Label();
            textBoxContCaracteresMensagem = new TextBox();
            buttonSelecionaTudoUsuarios = new Button();
            textBoxBuscaUsuario = new TextBox();
            buttonEnviarMens = new Button();
            textBoxQuantLogados = new TextBox();
            labelMensagem = new Label();
            textBoxMensagemUsuario = new TextBox();
            tabPageProcessos = new TabPage();
            label19 = new Label();
            textBoxBuscarProcessoUser = new TextBox();
            listViewProcessos = new ListView();
            buttonAtuProcessosView = new Button();
            tabPage1 = new TabPage();
            label17 = new Label();
            textBoxBuscaServico = new TextBox();
            buttonAtualizaServicos = new Button();
            listViewServicos = new ListView();
            tabPageAgendador = new TabPage();
            label20 = new Label();
            textBoxBuscaAgenda = new TextBox();
            buttonAtuAgenda = new Button();
            listViewAgenda = new ListView();
            tabPageImpressoras = new TabPage();
            label22 = new Label();
            textBoxBuscaImpressoras = new TextBox();
            buttonImpressoras = new Button();
            listViewImpressoras = new ListView();
            tabPageEventos = new TabPage();
            label21 = new Label();
            buttonAtuEventos = new Button();
            listViewMostraEventos = new ListView();
            tabPageApps = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            buttonGpUpdate = new Button();
            buttonAdicionarRemoverApp = new Button();
            buttonVisualizadorEventos = new Button();
            buttonAbrirCMD = new Button();
            buttonServicos = new Button();
            buttonGerenciadorTarefas = new Button();
            buttonFileZilla = new Button();
            buttonAgendadorTarefas = new Button();
            buttonDiskManagement = new Button();
            buttonTreesize = new Button();
            buttonGerenciaServidores = new Button();
            buttonPowershell = new Button();
            buttonTesteComunicacao = new Button();
            buttonGerenciamentoImpressao = new Button();
            buttonPastaCompatilhada = new Button();
            buttonLogExpert = new Button();
            tabPageInfo = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            textBoxInfoDataInicializacao = new TextBox();
            textBoxInfoSO = new TextBox();
            textBoxInfoCoresCPU = new TextBox();
            textBoxInfoMemoria = new TextBox();
            textBoxInfoHostname = new TextBox();
            textBoxInfoIP = new TextBox();
            textBoxInfoDiscoCTotal = new TextBox();
            textBoxInfoDiscoCLivre = new TextBox();
            textBoxInfoDiscoDTotal = new TextBox();
            textBoxInfoDiscoDLivre = new TextBox();
            buttonTestVerHD = new Button();
            label1Aviso = new Label();
            labelAviso = new Label();
            buttonReiniciar = new Button();
            pictureBoxLogo1 = new PictureBox();
            statusStripGeral = new StatusStrip();
            toolStripStatusLabelGeral = new ToolStripStatusLabel();
            labelConsumoHW = new Label();
            fileSystemWatcher1 = new FileSystemWatcher();
            label23 = new Label();
            tabControlGeral.SuspendLayout();
            tabPageDerrubaUsuarios.SuspendLayout();
            tabPageProcessos.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPageAgendador.SuspendLayout();
            tabPageImpressoras.SuspendLayout();
            tabPageEventos.SuspendLayout();
            tabPageApps.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tabPageInfo.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo1).BeginInit();
            statusStripGeral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // buttonLogoff
            // 
            buttonLogoff.BackColor = SystemColors.ActiveCaptionText;
            buttonLogoff.Cursor = Cursors.Hand;
            buttonLogoff.FlatStyle = FlatStyle.Popup;
            buttonLogoff.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLogoff.ForeColor = SystemColors.ButtonHighlight;
            buttonLogoff.Image = ImagensSistema.logoff3;
            buttonLogoff.ImageAlign = ContentAlignment.MiddleRight;
            buttonLogoff.Location = new Point(328, 280);
            buttonLogoff.Name = "buttonLogoff";
            buttonLogoff.Size = new Size(91, 40);
            buttonLogoff.TabIndex = 1;
            buttonLogoff.Text = "Logoff";
            buttonLogoff.TextAlign = ContentAlignment.MiddleLeft;
            buttonLogoff.UseVisualStyleBackColor = false;
            buttonLogoff.Click += buttonLogoff_Click;
            // 
            // tabControlGeral
            // 
            tabControlGeral.Controls.Add(tabPageDerrubaUsuarios);
            tabControlGeral.Controls.Add(tabPageProcessos);
            tabControlGeral.Controls.Add(tabPage1);
            tabControlGeral.Controls.Add(tabPageAgendador);
            tabControlGeral.Controls.Add(tabPageImpressoras);
            tabControlGeral.Controls.Add(tabPageEventos);
            tabControlGeral.Controls.Add(tabPageApps);
            tabControlGeral.Controls.Add(tabPageInfo);
            tabControlGeral.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabControlGeral.Location = new Point(12, 11);
            tabControlGeral.Margin = new Padding(3, 2, 3, 2);
            tabControlGeral.Name = "tabControlGeral";
            tabControlGeral.SelectedIndex = 0;
            tabControlGeral.Size = new Size(436, 479);
            tabControlGeral.TabIndex = 6;
            tabControlGeral.Click += tabControlGeral_Click;
            // 
            // tabPageDerrubaUsuarios
            // 
            tabPageDerrubaUsuarios.BackColor = Color.FromArgb(220, 238, 251);
            tabPageDerrubaUsuarios.Controls.Add(buttonRelatorioCompleto);
            tabPageDerrubaUsuarios.Controls.Add(label18);
            tabPageDerrubaUsuarios.Controls.Add(label15);
            tabPageDerrubaUsuarios.Controls.Add(buttonListarUsuarios);
            tabPageDerrubaUsuarios.Controls.Add(listViewListaUsuarios);
            tabPageDerrubaUsuarios.Controls.Add(buttonControlarSessao);
            tabPageDerrubaUsuarios.Controls.Add(buttonVerSessao);
            tabPageDerrubaUsuarios.Controls.Add(label16);
            tabPageDerrubaUsuarios.Controls.Add(labelAvisoBuscar);
            tabPageDerrubaUsuarios.Controls.Add(textBoxContCaracteresMensagem);
            tabPageDerrubaUsuarios.Controls.Add(buttonSelecionaTudoUsuarios);
            tabPageDerrubaUsuarios.Controls.Add(textBoxBuscaUsuario);
            tabPageDerrubaUsuarios.Controls.Add(buttonEnviarMens);
            tabPageDerrubaUsuarios.Controls.Add(textBoxQuantLogados);
            tabPageDerrubaUsuarios.Controls.Add(labelMensagem);
            tabPageDerrubaUsuarios.Controls.Add(textBoxMensagemUsuario);
            tabPageDerrubaUsuarios.Controls.Add(buttonLogoff);
            tabPageDerrubaUsuarios.Location = new Point(4, 26);
            tabPageDerrubaUsuarios.Margin = new Padding(3, 2, 3, 2);
            tabPageDerrubaUsuarios.Name = "tabPageDerrubaUsuarios";
            tabPageDerrubaUsuarios.Padding = new Padding(3, 2, 3, 2);
            tabPageDerrubaUsuarios.Size = new Size(428, 449);
            tabPageDerrubaUsuarios.TabIndex = 0;
            tabPageDerrubaUsuarios.Text = "Usuários";
            // 
            // buttonRelatorioCompleto
            // 
            buttonRelatorioCompleto.BackColor = Color.FromArgb(255, 192, 128);
            buttonRelatorioCompleto.Cursor = Cursors.Hand;
            buttonRelatorioCompleto.FlatStyle = FlatStyle.Popup;
            buttonRelatorioCompleto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRelatorioCompleto.Location = new Point(181, 319);
            buttonRelatorioCompleto.Name = "buttonRelatorioCompleto";
            buttonRelatorioCompleto.Size = new Size(140, 22);
            buttonRelatorioCompleto.TabIndex = 32;
            buttonRelatorioCompleto.Text = "Relatório Completo";
            buttonRelatorioCompleto.UseVisualStyleBackColor = false;
            buttonRelatorioCompleto.Click += buttonRelatorioCompleto_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(327, 14);
            label18.Name = "label18";
            label18.Size = new Size(88, 13);
            label18.TabIndex = 31;
            label18.Text = "Atualizar Status:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(344, 262);
            label15.Name = "label15";
            label15.Size = new Size(59, 13);
            label15.TabIndex = 30;
            label15.Text = "CUIDADO!";
            // 
            // buttonListarUsuarios
            // 
            buttonListarUsuarios.BackColor = Color.Bisque;
            buttonListarUsuarios.Cursor = Cursors.Hand;
            buttonListarUsuarios.FlatStyle = FlatStyle.Popup;
            buttonListarUsuarios.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonListarUsuarios.Image = ImagensSistema.atualizar;
            buttonListarUsuarios.ImageAlign = ContentAlignment.MiddleRight;
            buttonListarUsuarios.Location = new Point(328, 32);
            buttonListarUsuarios.Name = "buttonListarUsuarios";
            buttonListarUsuarios.Size = new Size(84, 36);
            buttonListarUsuarios.TabIndex = 29;
            buttonListarUsuarios.Text = "Listar";
            buttonListarUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            buttonListarUsuarios.UseVisualStyleBackColor = false;
            buttonListarUsuarios.Click += buttonListarUsuarios_Click;
            // 
            // listViewListaUsuarios
            // 
            listViewListaUsuarios.Location = new Point(20, 17);
            listViewListaUsuarios.Name = "listViewListaUsuarios";
            listViewListaUsuarios.Size = new Size(301, 296);
            listViewListaUsuarios.TabIndex = 28;
            listViewListaUsuarios.UseCompatibleStateImageBehavior = false;
            // 
            // buttonControlarSessao
            // 
            buttonControlarSessao.BackColor = Color.PowderBlue;
            buttonControlarSessao.Cursor = Cursors.Hand;
            buttonControlarSessao.FlatStyle = FlatStyle.Popup;
            buttonControlarSessao.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonControlarSessao.Image = ImagensSistema.controleSessao;
            buttonControlarSessao.ImageAlign = ContentAlignment.MiddleRight;
            buttonControlarSessao.Location = new Point(328, 208);
            buttonControlarSessao.Name = "buttonControlarSessao";
            buttonControlarSessao.Size = new Size(84, 36);
            buttonControlarSessao.TabIndex = 27;
            buttonControlarSessao.Text = "Acesso";
            buttonControlarSessao.TextAlign = ContentAlignment.MiddleLeft;
            buttonControlarSessao.UseVisualStyleBackColor = false;
            buttonControlarSessao.Click += buttonControlarSessao_Click;
            // 
            // buttonVerSessao
            // 
            buttonVerSessao.BackColor = Color.PowderBlue;
            buttonVerSessao.Cursor = Cursors.Hand;
            buttonVerSessao.FlatStyle = FlatStyle.Popup;
            buttonVerSessao.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonVerSessao.Image = ImagensSistema.verSessao;
            buttonVerSessao.ImageAlign = ContentAlignment.MiddleRight;
            buttonVerSessao.Location = new Point(328, 166);
            buttonVerSessao.Name = "buttonVerSessao";
            buttonVerSessao.Size = new Size(84, 36);
            buttonVerSessao.TabIndex = 26;
            buttonVerSessao.Text = "Acesso";
            buttonVerSessao.TextAlign = ContentAlignment.MiddleLeft;
            buttonVerSessao.UseVisualStyleBackColor = false;
            buttonVerSessao.Click += buttonVerSessao_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(332, 361);
            label16.Name = "label16";
            label16.Size = new Size(60, 13);
            label16.TabIndex = 22;
            label16.Text = "Ou ENTER!";
            // 
            // labelAvisoBuscar
            // 
            labelAvisoBuscar.AutoSize = true;
            labelAvisoBuscar.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAvisoBuscar.Location = new Point(328, 119);
            labelAvisoBuscar.Name = "labelAvisoBuscar";
            labelAvisoBuscar.Size = new Size(85, 13);
            labelAvisoBuscar.TabIndex = 20;
            labelAvisoBuscar.Text = "Buscar Usuário:";
            // 
            // textBoxContCaracteresMensagem
            // 
            textBoxContCaracteresMensagem.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxContCaracteresMensagem.Location = new Point(87, 416);
            textBoxContCaracteresMensagem.Name = "textBoxContCaracteresMensagem";
            textBoxContCaracteresMensagem.ReadOnly = true;
            textBoxContCaracteresMensagem.Size = new Size(150, 22);
            textBoxContCaracteresMensagem.TabIndex = 18;
            // 
            // buttonSelecionaTudoUsuarios
            // 
            buttonSelecionaTudoUsuarios.BackColor = Color.FromArgb(119, 221, 119);
            buttonSelecionaTudoUsuarios.Cursor = Cursors.Hand;
            buttonSelecionaTudoUsuarios.FlatStyle = FlatStyle.Popup;
            buttonSelecionaTudoUsuarios.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSelecionaTudoUsuarios.Location = new Point(20, 319);
            buttonSelecionaTudoUsuarios.Name = "buttonSelecionaTudoUsuarios";
            buttonSelecionaTudoUsuarios.Size = new Size(155, 22);
            buttonSelecionaTudoUsuarios.TabIndex = 17;
            buttonSelecionaTudoUsuarios.Text = "Selecionar Tudo";
            buttonSelecionaTudoUsuarios.UseVisualStyleBackColor = false;
            buttonSelecionaTudoUsuarios.Click += buttonSelecionaTudoUsuarios_Click;
            // 
            // textBoxBuscaUsuario
            // 
            textBoxBuscaUsuario.AcceptsReturn = true;
            textBoxBuscaUsuario.Location = new Point(328, 135);
            textBoxBuscaUsuario.Name = "textBoxBuscaUsuario";
            textBoxBuscaUsuario.Size = new Size(84, 25);
            textBoxBuscaUsuario.TabIndex = 15;
            textBoxBuscaUsuario.TextChanged += textBoxBuscaUsuario_TextChanged;
            textBoxBuscaUsuario.KeyDown += textBoxBuscaUsuario_KeyDown;
            // 
            // buttonEnviarMens
            // 
            buttonEnviarMens.BackColor = Color.DimGray;
            buttonEnviarMens.Cursor = Cursors.Hand;
            buttonEnviarMens.FlatStyle = FlatStyle.Popup;
            buttonEnviarMens.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEnviarMens.ForeColor = SystemColors.ButtonHighlight;
            buttonEnviarMens.Image = ImagensSistema.enviar;
            buttonEnviarMens.ImageAlign = ContentAlignment.MiddleRight;
            buttonEnviarMens.Location = new Point(315, 377);
            buttonEnviarMens.Name = "buttonEnviarMens";
            buttonEnviarMens.Size = new Size(98, 34);
            buttonEnviarMens.TabIndex = 11;
            buttonEnviarMens.Text = "Enviar";
            buttonEnviarMens.TextAlign = ContentAlignment.MiddleLeft;
            buttonEnviarMens.UseVisualStyleBackColor = false;
            buttonEnviarMens.Click += buttonEnviarMens_Click;
            // 
            // textBoxQuantLogados
            // 
            textBoxQuantLogados.Location = new Point(328, 73);
            textBoxQuantLogados.Margin = new Padding(3, 2, 3, 2);
            textBoxQuantLogados.Name = "textBoxQuantLogados";
            textBoxQuantLogados.ReadOnly = true;
            textBoxQuantLogados.Size = new Size(85, 25);
            textBoxQuantLogados.TabIndex = 8;
            // 
            // labelMensagem
            // 
            labelMensagem.AutoSize = true;
            labelMensagem.Location = new Point(6, 351);
            labelMensagem.Name = "labelMensagem";
            labelMensagem.Size = new Size(78, 17);
            labelMensagem.TabIndex = 7;
            labelMensagem.Text = "Mensagem:";
            // 
            // textBoxMensagemUsuario
            // 
            textBoxMensagemUsuario.Location = new Point(87, 351);
            textBoxMensagemUsuario.Margin = new Padding(3, 2, 3, 2);
            textBoxMensagemUsuario.MaxLength = 100;
            textBoxMensagemUsuario.Multiline = true;
            textBoxMensagemUsuario.Name = "textBoxMensagemUsuario";
            textBoxMensagemUsuario.Size = new Size(222, 60);
            textBoxMensagemUsuario.TabIndex = 10;
            textBoxMensagemUsuario.TextChanged += textBoxMensagemUsuario_TextChanged;
            textBoxMensagemUsuario.KeyDown += textBox2_KeyDown;
            // 
            // tabPageProcessos
            // 
            tabPageProcessos.BackColor = Color.FromArgb(208, 240, 192);
            tabPageProcessos.Controls.Add(label19);
            tabPageProcessos.Controls.Add(textBoxBuscarProcessoUser);
            tabPageProcessos.Controls.Add(listViewProcessos);
            tabPageProcessos.Controls.Add(buttonAtuProcessosView);
            tabPageProcessos.Location = new Point(4, 26);
            tabPageProcessos.Margin = new Padding(3, 2, 3, 2);
            tabPageProcessos.Name = "tabPageProcessos";
            tabPageProcessos.Padding = new Padding(3, 2, 3, 2);
            tabPageProcessos.Size = new Size(428, 449);
            tabPageProcessos.TabIndex = 1;
            tabPageProcessos.Text = "Processos";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(44, 14);
            label19.Name = "label19";
            label19.Size = new Size(160, 17);
            label19.TabIndex = 24;
            label19.Text = "Buscar Processo/Usuário:";
            // 
            // textBoxBuscarProcessoUser
            // 
            textBoxBuscarProcessoUser.AcceptsReturn = true;
            textBoxBuscarProcessoUser.Location = new Point(212, 11);
            textBoxBuscarProcessoUser.Name = "textBoxBuscarProcessoUser";
            textBoxBuscarProcessoUser.Size = new Size(156, 25);
            textBoxBuscarProcessoUser.TabIndex = 23;
            textBoxBuscarProcessoUser.TextChanged += textBoxBuscarProcessoUser_TextChanged_1;
            // 
            // listViewProcessos
            // 
            listViewProcessos.Location = new Point(6, 45);
            listViewProcessos.Name = "listViewProcessos";
            listViewProcessos.Size = new Size(416, 357);
            listViewProcessos.TabIndex = 7;
            listViewProcessos.UseCompatibleStateImageBehavior = false;
            // 
            // buttonAtuProcessosView
            // 
            buttonAtuProcessosView.BackColor = Color.Turquoise;
            buttonAtuProcessosView.Cursor = Cursors.Hand;
            buttonAtuProcessosView.FlatStyle = FlatStyle.Popup;
            buttonAtuProcessosView.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonAtuProcessosView.Image = ImagensSistema.atualizar;
            buttonAtuProcessosView.ImageAlign = ContentAlignment.MiddleRight;
            buttonAtuProcessosView.Location = new Point(155, 408);
            buttonAtuProcessosView.Name = "buttonAtuProcessosView";
            buttonAtuProcessosView.Size = new Size(112, 36);
            buttonAtuProcessosView.TabIndex = 6;
            buttonAtuProcessosView.Text = "Atualizar";
            buttonAtuProcessosView.TextAlign = ContentAlignment.MiddleLeft;
            buttonAtuProcessosView.UseVisualStyleBackColor = false;
            buttonAtuProcessosView.Click += buttonAtuProcessosView_Click_1;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.PowderBlue;
            tabPage1.Controls.Add(label17);
            tabPage1.Controls.Add(textBoxBuscaServico);
            tabPage1.Controls.Add(buttonAtualizaServicos);
            tabPage1.Controls.Add(listViewServicos);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(428, 449);
            tabPage1.TabIndex = 5;
            tabPage1.Text = "Serviços";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(81, 15);
            label17.Name = "label17";
            label17.Size = new Size(99, 17);
            label17.TabIndex = 22;
            label17.Text = "Buscar Serviço:";
            // 
            // textBoxBuscaServico
            // 
            textBoxBuscaServico.AcceptsReturn = true;
            textBoxBuscaServico.Location = new Point(183, 12);
            textBoxBuscaServico.Name = "textBoxBuscaServico";
            textBoxBuscaServico.Size = new Size(156, 25);
            textBoxBuscaServico.TabIndex = 21;
            textBoxBuscaServico.TextChanged += textBoxBuscaServico_TextChanged;
            // 
            // buttonAtualizaServicos
            // 
            buttonAtualizaServicos.BackColor = Color.Turquoise;
            buttonAtualizaServicos.Cursor = Cursors.Hand;
            buttonAtualizaServicos.FlatStyle = FlatStyle.Popup;
            buttonAtualizaServicos.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonAtualizaServicos.Image = ImagensSistema.atualizar;
            buttonAtualizaServicos.ImageAlign = ContentAlignment.MiddleRight;
            buttonAtualizaServicos.Location = new Point(155, 407);
            buttonAtualizaServicos.Name = "buttonAtualizaServicos";
            buttonAtualizaServicos.Size = new Size(112, 36);
            buttonAtualizaServicos.TabIndex = 4;
            buttonAtualizaServicos.Text = "Atualizar";
            buttonAtualizaServicos.TextAlign = ContentAlignment.MiddleLeft;
            buttonAtualizaServicos.UseVisualStyleBackColor = false;
            buttonAtualizaServicos.Click += buttonAtualizaServicos_Click;
            // 
            // listViewServicos
            // 
            listViewServicos.Location = new Point(6, 46);
            listViewServicos.MultiSelect = false;
            listViewServicos.Name = "listViewServicos";
            listViewServicos.Size = new Size(416, 355);
            listViewServicos.TabIndex = 0;
            listViewServicos.UseCompatibleStateImageBehavior = false;
            // 
            // tabPageAgendador
            // 
            tabPageAgendador.BackColor = Color.MistyRose;
            tabPageAgendador.Controls.Add(label20);
            tabPageAgendador.Controls.Add(textBoxBuscaAgenda);
            tabPageAgendador.Controls.Add(buttonAtuAgenda);
            tabPageAgendador.Controls.Add(listViewAgenda);
            tabPageAgendador.Location = new Point(4, 26);
            tabPageAgendador.Name = "tabPageAgendador";
            tabPageAgendador.Padding = new Padding(3);
            tabPageAgendador.Size = new Size(428, 449);
            tabPageAgendador.TabIndex = 6;
            tabPageAgendador.Text = "Agendador";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.Location = new Point(76, 12);
            label20.Name = "label20";
            label20.Size = new Size(102, 17);
            label20.TabIndex = 26;
            label20.Text = "Buscar Agenda:";
            // 
            // textBoxBuscaAgenda
            // 
            textBoxBuscaAgenda.AcceptsReturn = true;
            textBoxBuscaAgenda.Location = new Point(181, 9);
            textBoxBuscaAgenda.Name = "textBoxBuscaAgenda";
            textBoxBuscaAgenda.Size = new Size(156, 25);
            textBoxBuscaAgenda.TabIndex = 25;
            // 
            // buttonAtuAgenda
            // 
            buttonAtuAgenda.BackColor = Color.Turquoise;
            buttonAtuAgenda.Cursor = Cursors.Hand;
            buttonAtuAgenda.FlatStyle = FlatStyle.Popup;
            buttonAtuAgenda.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonAtuAgenda.Image = ImagensSistema.atualizar;
            buttonAtuAgenda.ImageAlign = ContentAlignment.MiddleRight;
            buttonAtuAgenda.Location = new Point(155, 404);
            buttonAtuAgenda.Name = "buttonAtuAgenda";
            buttonAtuAgenda.Size = new Size(112, 36);
            buttonAtuAgenda.TabIndex = 24;
            buttonAtuAgenda.Text = "Atualizar";
            buttonAtuAgenda.TextAlign = ContentAlignment.MiddleLeft;
            buttonAtuAgenda.UseVisualStyleBackColor = false;
            buttonAtuAgenda.Click += buttonAtuAgenda_Click;
            // 
            // listViewAgenda
            // 
            listViewAgenda.Location = new Point(6, 43);
            listViewAgenda.Name = "listViewAgenda";
            listViewAgenda.Size = new Size(416, 355);
            listViewAgenda.TabIndex = 23;
            listViewAgenda.UseCompatibleStateImageBehavior = false;
            // 
            // tabPageImpressoras
            // 
            tabPageImpressoras.Controls.Add(label22);
            tabPageImpressoras.Controls.Add(textBoxBuscaImpressoras);
            tabPageImpressoras.Controls.Add(buttonImpressoras);
            tabPageImpressoras.Controls.Add(listViewImpressoras);
            tabPageImpressoras.Location = new Point(4, 26);
            tabPageImpressoras.Name = "tabPageImpressoras";
            tabPageImpressoras.Padding = new Padding(3);
            tabPageImpressoras.Size = new Size(428, 449);
            tabPageImpressoras.TabIndex = 8;
            tabPageImpressoras.Text = "Impressoras";
            tabPageImpressoras.UseVisualStyleBackColor = true;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(33, 12);
            label22.Name = "label22";
            label22.Size = new Size(174, 17);
            label22.TabIndex = 30;
            label22.Text = "Buscar Impressora/Usuário:";
            // 
            // textBoxBuscaImpressoras
            // 
            textBoxBuscaImpressoras.AcceptsReturn = true;
            textBoxBuscaImpressoras.Location = new Point(211, 9);
            textBoxBuscaImpressoras.Name = "textBoxBuscaImpressoras";
            textBoxBuscaImpressoras.Size = new Size(156, 25);
            textBoxBuscaImpressoras.TabIndex = 29;
            // 
            // buttonImpressoras
            // 
            buttonImpressoras.BackColor = Color.Turquoise;
            buttonImpressoras.Cursor = Cursors.Hand;
            buttonImpressoras.FlatStyle = FlatStyle.Popup;
            buttonImpressoras.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonImpressoras.Image = ImagensSistema.atualizar;
            buttonImpressoras.ImageAlign = ContentAlignment.MiddleRight;
            buttonImpressoras.Location = new Point(155, 404);
            buttonImpressoras.Name = "buttonImpressoras";
            buttonImpressoras.Size = new Size(112, 36);
            buttonImpressoras.TabIndex = 28;
            buttonImpressoras.Text = "Atualizar";
            buttonImpressoras.TextAlign = ContentAlignment.MiddleLeft;
            buttonImpressoras.UseVisualStyleBackColor = false;
            // 
            // listViewImpressoras
            // 
            listViewImpressoras.Location = new Point(6, 43);
            listViewImpressoras.Name = "listViewImpressoras";
            listViewImpressoras.Size = new Size(416, 355);
            listViewImpressoras.TabIndex = 27;
            listViewImpressoras.UseCompatibleStateImageBehavior = false;
            // 
            // tabPageEventos
            // 
            tabPageEventos.BackColor = Color.LightYellow;
            tabPageEventos.Controls.Add(label21);
            tabPageEventos.Controls.Add(buttonAtuEventos);
            tabPageEventos.Controls.Add(listViewMostraEventos);
            tabPageEventos.Location = new Point(4, 26);
            tabPageEventos.Name = "tabPageEventos";
            tabPageEventos.Padding = new Padding(3);
            tabPageEventos.Size = new Size(428, 449);
            tabPageEventos.TabIndex = 7;
            tabPageEventos.Text = "Eventos";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(18, 5);
            label21.Name = "label21";
            label21.Size = new Size(384, 17);
            label21.TabIndex = 29;
            label21.Text = "ℹ️ Eventos do Windows das últimas 24 horas listados abaixo.";
            // 
            // buttonAtuEventos
            // 
            buttonAtuEventos.BackColor = Color.Turquoise;
            buttonAtuEventos.Cursor = Cursors.Hand;
            buttonAtuEventos.FlatStyle = FlatStyle.Popup;
            buttonAtuEventos.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            buttonAtuEventos.Image = ImagensSistema.atualizar;
            buttonAtuEventos.ImageAlign = ContentAlignment.MiddleRight;
            buttonAtuEventos.Location = new Point(155, 404);
            buttonAtuEventos.Name = "buttonAtuEventos";
            buttonAtuEventos.Size = new Size(112, 36);
            buttonAtuEventos.TabIndex = 28;
            buttonAtuEventos.Text = "Atualizar";
            buttonAtuEventos.TextAlign = ContentAlignment.MiddleLeft;
            buttonAtuEventos.UseVisualStyleBackColor = false;
            buttonAtuEventos.Click += buttonAtuEventos_Click;
            // 
            // listViewMostraEventos
            // 
            listViewMostraEventos.Location = new Point(6, 28);
            listViewMostraEventos.Name = "listViewMostraEventos";
            listViewMostraEventos.Size = new Size(416, 370);
            listViewMostraEventos.TabIndex = 27;
            listViewMostraEventos.UseCompatibleStateImageBehavior = false;
            // 
            // tabPageApps
            // 
            tabPageApps.BackColor = Color.MistyRose;
            tabPageApps.Controls.Add(tableLayoutPanel2);
            tabPageApps.Location = new Point(4, 26);
            tabPageApps.Name = "tabPageApps";
            tabPageApps.Padding = new Padding(3);
            tabPageApps.Size = new Size(428, 449);
            tabPageApps.TabIndex = 4;
            tabPageApps.Text = "APPs";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(buttonGpUpdate, 0, 12);
            tableLayoutPanel2.Controls.Add(buttonAdicionarRemoverApp, 0, 11);
            tableLayoutPanel2.Controls.Add(buttonVisualizadorEventos, 1, 1);
            tableLayoutPanel2.Controls.Add(buttonAbrirCMD, 0, 3);
            tableLayoutPanel2.Controls.Add(buttonServicos, 1, 2);
            tableLayoutPanel2.Controls.Add(buttonGerenciadorTarefas, 0, 0);
            tableLayoutPanel2.Controls.Add(buttonFileZilla, 0, 1);
            tableLayoutPanel2.Controls.Add(buttonAgendadorTarefas, 1, 0);
            tableLayoutPanel2.Controls.Add(buttonDiskManagement, 0, 5);
            tableLayoutPanel2.Controls.Add(buttonTreesize, 0, 2);
            tableLayoutPanel2.Controls.Add(buttonGerenciaServidores, 1, 4);
            tableLayoutPanel2.Controls.Add(buttonPowershell, 1, 3);
            tableLayoutPanel2.Controls.Add(buttonTesteComunicacao, 0, 4);
            tableLayoutPanel2.Controls.Add(buttonGerenciamentoImpressao, 1, 5);
            tableLayoutPanel2.Controls.Add(buttonPastaCompatilhada, 0, 11);
            tableLayoutPanel2.Controls.Add(buttonLogExpert, 1, 12);
            tableLayoutPanel2.Location = new Point(6, 6);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 13;
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(416, 437);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // buttonGpUpdate
            // 
            buttonGpUpdate.BackColor = Color.LightCyan;
            buttonGpUpdate.Cursor = Cursors.Hand;
            buttonGpUpdate.FlatStyle = FlatStyle.Popup;
            buttonGpUpdate.Image = ImagensSistema.gpupdate;
            buttonGpUpdate.ImageAlign = ContentAlignment.MiddleRight;
            buttonGpUpdate.Location = new Point(3, 381);
            buttonGpUpdate.Name = "buttonGpUpdate";
            buttonGpUpdate.Size = new Size(202, 48);
            buttonGpUpdate.TabIndex = 25;
            buttonGpUpdate.Text = "GPUpdate /Force";
            buttonGpUpdate.TextAlign = ContentAlignment.MiddleLeft;
            buttonGpUpdate.UseVisualStyleBackColor = false;
            buttonGpUpdate.Click += buttonGpUpdate_Click;
            // 
            // buttonAdicionarRemoverApp
            // 
            buttonAdicionarRemoverApp.BackColor = Color.LightCyan;
            buttonAdicionarRemoverApp.Cursor = Cursors.Hand;
            buttonAdicionarRemoverApp.FlatStyle = FlatStyle.Popup;
            buttonAdicionarRemoverApp.Image = ImagensSistema.adicionar_remover;
            buttonAdicionarRemoverApp.ImageAlign = ContentAlignment.MiddleRight;
            buttonAdicionarRemoverApp.Location = new Point(211, 327);
            buttonAdicionarRemoverApp.Name = "buttonAdicionarRemoverApp";
            buttonAdicionarRemoverApp.Size = new Size(202, 48);
            buttonAdicionarRemoverApp.TabIndex = 24;
            buttonAdicionarRemoverApp.Text = "Adicionar e Remover APP";
            buttonAdicionarRemoverApp.TextAlign = ContentAlignment.MiddleLeft;
            buttonAdicionarRemoverApp.UseVisualStyleBackColor = false;
            buttonAdicionarRemoverApp.Click += buttonAdicionarRemoverApp_Click;
            // 
            // buttonVisualizadorEventos
            // 
            buttonVisualizadorEventos.BackColor = Color.LightCyan;
            buttonVisualizadorEventos.Cursor = Cursors.Hand;
            buttonVisualizadorEventos.FlatStyle = FlatStyle.Popup;
            buttonVisualizadorEventos.Image = ImagensSistema.avg;
            buttonVisualizadorEventos.ImageAlign = ContentAlignment.MiddleRight;
            buttonVisualizadorEventos.Location = new Point(211, 57);
            buttonVisualizadorEventos.Name = "buttonVisualizadorEventos";
            buttonVisualizadorEventos.Size = new Size(202, 48);
            buttonVisualizadorEventos.TabIndex = 17;
            buttonVisualizadorEventos.Text = "Antivírus";
            buttonVisualizadorEventos.TextAlign = ContentAlignment.MiddleLeft;
            buttonVisualizadorEventos.UseVisualStyleBackColor = false;
            buttonVisualizadorEventos.Click += buttonVisualizadorEventos_Click;
            // 
            // buttonAbrirCMD
            // 
            buttonAbrirCMD.BackColor = Color.LightCyan;
            buttonAbrirCMD.Cursor = Cursors.Hand;
            buttonAbrirCMD.FlatStyle = FlatStyle.Popup;
            buttonAbrirCMD.Image = ImagensSistema.cmd;
            buttonAbrirCMD.ImageAlign = ContentAlignment.MiddleRight;
            buttonAbrirCMD.Location = new Point(3, 165);
            buttonAbrirCMD.Name = "buttonAbrirCMD";
            buttonAbrirCMD.Size = new Size(202, 48);
            buttonAbrirCMD.TabIndex = 19;
            buttonAbrirCMD.Text = "CMD Prompt";
            buttonAbrirCMD.TextAlign = ContentAlignment.MiddleLeft;
            buttonAbrirCMD.UseVisualStyleBackColor = false;
            buttonAbrirCMD.Click += buttonAbrirCMD_Click;
            // 
            // buttonServicos
            // 
            buttonServicos.BackColor = Color.LightCyan;
            buttonServicos.Cursor = Cursors.Hand;
            buttonServicos.FlatStyle = FlatStyle.Popup;
            buttonServicos.Image = ImagensSistema.services;
            buttonServicos.ImageAlign = ContentAlignment.MiddleRight;
            buttonServicos.Location = new Point(211, 111);
            buttonServicos.Name = "buttonServicos";
            buttonServicos.Size = new Size(202, 48);
            buttonServicos.TabIndex = 16;
            buttonServicos.Text = "Serviços";
            buttonServicos.TextAlign = ContentAlignment.MiddleLeft;
            buttonServicos.UseVisualStyleBackColor = false;
            buttonServicos.Click += buttonServicos_Click;
            // 
            // buttonGerenciadorTarefas
            // 
            buttonGerenciadorTarefas.BackColor = Color.LightCyan;
            buttonGerenciadorTarefas.Cursor = Cursors.Hand;
            buttonGerenciadorTarefas.FlatStyle = FlatStyle.Popup;
            buttonGerenciadorTarefas.Image = ImagensSistema.gerenciador;
            buttonGerenciadorTarefas.ImageAlign = ContentAlignment.MiddleRight;
            buttonGerenciadorTarefas.Location = new Point(3, 3);
            buttonGerenciadorTarefas.Name = "buttonGerenciadorTarefas";
            buttonGerenciadorTarefas.Size = new Size(202, 48);
            buttonGerenciadorTarefas.TabIndex = 12;
            buttonGerenciadorTarefas.Text = "Gerenciador de Tarefas";
            buttonGerenciadorTarefas.TextAlign = ContentAlignment.MiddleLeft;
            buttonGerenciadorTarefas.UseVisualStyleBackColor = false;
            buttonGerenciadorTarefas.Click += buttonGerenciadorTarefas_Click;
            // 
            // buttonFileZilla
            // 
            buttonFileZilla.BackColor = Color.LightCyan;
            buttonFileZilla.Cursor = Cursors.Hand;
            buttonFileZilla.FlatStyle = FlatStyle.Popup;
            buttonFileZilla.Image = ImagensSistema.filezilla;
            buttonFileZilla.ImageAlign = ContentAlignment.MiddleRight;
            buttonFileZilla.Location = new Point(3, 57);
            buttonFileZilla.Name = "buttonFileZilla";
            buttonFileZilla.Size = new Size(202, 48);
            buttonFileZilla.TabIndex = 11;
            buttonFileZilla.Text = "FileZilla";
            buttonFileZilla.TextAlign = ContentAlignment.MiddleLeft;
            buttonFileZilla.UseVisualStyleBackColor = false;
            buttonFileZilla.Click += buttonFileZilla_Click;
            // 
            // buttonAgendadorTarefas
            // 
            buttonAgendadorTarefas.BackColor = Color.LightCyan;
            buttonAgendadorTarefas.Cursor = Cursors.Hand;
            buttonAgendadorTarefas.FlatStyle = FlatStyle.Popup;
            buttonAgendadorTarefas.Image = ImagensSistema.agendador;
            buttonAgendadorTarefas.ImageAlign = ContentAlignment.MiddleRight;
            buttonAgendadorTarefas.Location = new Point(211, 3);
            buttonAgendadorTarefas.Name = "buttonAgendadorTarefas";
            buttonAgendadorTarefas.Size = new Size(202, 48);
            buttonAgendadorTarefas.TabIndex = 10;
            buttonAgendadorTarefas.Text = "Agendador";
            buttonAgendadorTarefas.TextAlign = ContentAlignment.MiddleLeft;
            buttonAgendadorTarefas.UseVisualStyleBackColor = false;
            buttonAgendadorTarefas.Click += buttonAgendadorTarefas_Click;
            // 
            // buttonDiskManagement
            // 
            buttonDiskManagement.BackColor = Color.LightCyan;
            buttonDiskManagement.Cursor = Cursors.Hand;
            buttonDiskManagement.FlatStyle = FlatStyle.Popup;
            buttonDiskManagement.Image = ImagensSistema.diskmanagement;
            buttonDiskManagement.ImageAlign = ContentAlignment.MiddleRight;
            buttonDiskManagement.Location = new Point(3, 273);
            buttonDiskManagement.Name = "buttonDiskManagement";
            buttonDiskManagement.Size = new Size(202, 48);
            buttonDiskManagement.TabIndex = 21;
            buttonDiskManagement.Text = "Gerencia Discos";
            buttonDiskManagement.TextAlign = ContentAlignment.MiddleLeft;
            buttonDiskManagement.UseVisualStyleBackColor = false;
            buttonDiskManagement.Click += buttonDiskManagement_Click;
            // 
            // buttonTreesize
            // 
            buttonTreesize.BackColor = Color.LightCyan;
            buttonTreesize.Cursor = Cursors.Hand;
            buttonTreesize.FlatStyle = FlatStyle.Popup;
            buttonTreesize.Image = ImagensSistema.treesize;
            buttonTreesize.ImageAlign = ContentAlignment.MiddleRight;
            buttonTreesize.Location = new Point(3, 111);
            buttonTreesize.Name = "buttonTreesize";
            buttonTreesize.Size = new Size(202, 48);
            buttonTreesize.TabIndex = 20;
            buttonTreesize.Text = "TreeSize";
            buttonTreesize.TextAlign = ContentAlignment.MiddleLeft;
            buttonTreesize.UseVisualStyleBackColor = false;
            buttonTreesize.Click += buttonTreesize_Click;
            // 
            // buttonGerenciaServidores
            // 
            buttonGerenciaServidores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonGerenciaServidores.BackColor = Color.LightCyan;
            buttonGerenciaServidores.Cursor = Cursors.Hand;
            buttonGerenciaServidores.FlatStyle = FlatStyle.Popup;
            buttonGerenciaServidores.Image = ImagensSistema.firewall;
            buttonGerenciaServidores.ImageAlign = ContentAlignment.MiddleRight;
            buttonGerenciaServidores.Location = new Point(211, 219);
            buttonGerenciaServidores.Name = "buttonGerenciaServidores";
            buttonGerenciaServidores.Size = new Size(202, 48);
            buttonGerenciaServidores.TabIndex = 15;
            buttonGerenciaServidores.Text = "Firewall";
            buttonGerenciaServidores.TextAlign = ContentAlignment.MiddleLeft;
            buttonGerenciaServidores.UseVisualStyleBackColor = false;
            buttonGerenciaServidores.Click += buttonGerenciaServidores_Click;
            // 
            // buttonPowershell
            // 
            buttonPowershell.BackColor = Color.LightCyan;
            buttonPowershell.Cursor = Cursors.Hand;
            buttonPowershell.FlatStyle = FlatStyle.Popup;
            buttonPowershell.Image = ImagensSistema.eventvwr2;
            buttonPowershell.ImageAlign = ContentAlignment.MiddleRight;
            buttonPowershell.Location = new Point(211, 165);
            buttonPowershell.Name = "buttonPowershell";
            buttonPowershell.Size = new Size(202, 48);
            buttonPowershell.TabIndex = 22;
            buttonPowershell.Text = "Log Eventos";
            buttonPowershell.TextAlign = ContentAlignment.MiddleLeft;
            buttonPowershell.UseVisualStyleBackColor = false;
            buttonPowershell.Click += buttonPowershell_Click;
            // 
            // buttonTesteComunicacao
            // 
            buttonTesteComunicacao.BackColor = Color.LightCyan;
            buttonTesteComunicacao.Cursor = Cursors.Hand;
            buttonTesteComunicacao.FlatStyle = FlatStyle.Popup;
            buttonTesteComunicacao.Image = ImagensSistema.iis;
            buttonTesteComunicacao.ImageAlign = ContentAlignment.MiddleRight;
            buttonTesteComunicacao.Location = new Point(3, 219);
            buttonTesteComunicacao.Name = "buttonTesteComunicacao";
            buttonTesteComunicacao.Size = new Size(202, 48);
            buttonTesteComunicacao.TabIndex = 13;
            buttonTesteComunicacao.Text = "IIS (Web)";
            buttonTesteComunicacao.TextAlign = ContentAlignment.MiddleLeft;
            buttonTesteComunicacao.UseVisualStyleBackColor = false;
            buttonTesteComunicacao.Click += buttonTesteComunicacao_Click;
            // 
            // buttonGerenciamentoImpressao
            // 
            buttonGerenciamentoImpressao.BackColor = Color.LightCyan;
            buttonGerenciamentoImpressao.Cursor = Cursors.Hand;
            buttonGerenciamentoImpressao.FlatStyle = FlatStyle.Popup;
            buttonGerenciamentoImpressao.Image = ImagensSistema.printmanagement;
            buttonGerenciamentoImpressao.ImageAlign = ContentAlignment.MiddleRight;
            buttonGerenciamentoImpressao.Location = new Point(211, 273);
            buttonGerenciamentoImpressao.Name = "buttonGerenciamentoImpressao";
            buttonGerenciamentoImpressao.Size = new Size(202, 48);
            buttonGerenciamentoImpressao.TabIndex = 14;
            buttonGerenciamentoImpressao.Text = "Gerencia Impressão";
            buttonGerenciamentoImpressao.TextAlign = ContentAlignment.MiddleLeft;
            buttonGerenciamentoImpressao.UseVisualStyleBackColor = false;
            buttonGerenciamentoImpressao.Click += buttonGerenciamentoImpressao_Click;
            // 
            // buttonPastaCompatilhada
            // 
            buttonPastaCompatilhada.BackColor = Color.LightCyan;
            buttonPastaCompatilhada.Cursor = Cursors.Hand;
            buttonPastaCompatilhada.FlatStyle = FlatStyle.Popup;
            buttonPastaCompatilhada.Image = ImagensSistema.pasta_compartilhada;
            buttonPastaCompatilhada.ImageAlign = ContentAlignment.MiddleRight;
            buttonPastaCompatilhada.Location = new Point(3, 327);
            buttonPastaCompatilhada.Name = "buttonPastaCompatilhada";
            buttonPastaCompatilhada.Size = new Size(202, 48);
            buttonPastaCompatilhada.TabIndex = 23;
            buttonPastaCompatilhada.Text = "Pastas Compartilhadas";
            buttonPastaCompatilhada.TextAlign = ContentAlignment.MiddleLeft;
            buttonPastaCompatilhada.UseVisualStyleBackColor = false;
            buttonPastaCompatilhada.Click += buttonPastaCompatilhada_Click;
            // 
            // buttonLogExpert
            // 
            buttonLogExpert.BackColor = Color.LightCyan;
            buttonLogExpert.Cursor = Cursors.Hand;
            buttonLogExpert.FlatStyle = FlatStyle.Popup;
            buttonLogExpert.Image = ImagensSistema.logExpert;
            buttonLogExpert.ImageAlign = ContentAlignment.MiddleRight;
            buttonLogExpert.Location = new Point(211, 381);
            buttonLogExpert.Name = "buttonLogExpert";
            buttonLogExpert.Size = new Size(202, 48);
            buttonLogExpert.TabIndex = 18;
            buttonLogExpert.Text = "LogExpert";
            buttonLogExpert.TextAlign = ContentAlignment.MiddleLeft;
            buttonLogExpert.UseVisualStyleBackColor = false;
            buttonLogExpert.Click += buttonLogExpert_Click;
            // 
            // tabPageInfo
            // 
            tabPageInfo.BackColor = Color.WhiteSmoke;
            tabPageInfo.Controls.Add(tableLayoutPanel1);
            tabPageInfo.Location = new Point(4, 26);
            tabPageInfo.Margin = new Padding(3, 2, 3, 2);
            tabPageInfo.Name = "tabPageInfo";
            tabPageInfo.Padding = new Padding(3, 2, 3, 2);
            tabPageInfo.Size = new Size(428, 449);
            tabPageInfo.TabIndex = 3;
            tabPageInfo.Text = "INFO";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31.25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68.75F));
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label5, 0, 4);
            tableLayoutPanel1.Controls.Add(label6, 0, 5);
            tableLayoutPanel1.Controls.Add(label7, 0, 6);
            tableLayoutPanel1.Controls.Add(label8, 0, 7);
            tableLayoutPanel1.Controls.Add(label9, 0, 8);
            tableLayoutPanel1.Controls.Add(label10, 0, 9);
            tableLayoutPanel1.Controls.Add(label11, 0, 10);
            tableLayoutPanel1.Controls.Add(label12, 0, 11);
            tableLayoutPanel1.Controls.Add(label13, 0, 12);
            tableLayoutPanel1.Controls.Add(label14, 0, 13);
            tableLayoutPanel1.Controls.Add(textBoxInfoDataInicializacao, 1, 1);
            tableLayoutPanel1.Controls.Add(textBoxInfoSO, 1, 3);
            tableLayoutPanel1.Controls.Add(textBoxInfoCoresCPU, 1, 4);
            tableLayoutPanel1.Controls.Add(textBoxInfoMemoria, 1, 5);
            tableLayoutPanel1.Controls.Add(textBoxInfoHostname, 1, 7);
            tableLayoutPanel1.Controls.Add(textBoxInfoIP, 1, 8);
            tableLayoutPanel1.Controls.Add(textBoxInfoDiscoCTotal, 1, 10);
            tableLayoutPanel1.Controls.Add(textBoxInfoDiscoCLivre, 1, 11);
            tableLayoutPanel1.Controls.Add(textBoxInfoDiscoDTotal, 1, 12);
            tableLayoutPanel1.Controls.Add(textBoxInfoDiscoDLivre, 1, 13);
            tableLayoutPanel1.Controls.Add(buttonTestVerHD, 1, 0);
            tableLayoutPanel1.Location = new Point(6, 5);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 14;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7.142858F));
            tableLayoutPanel1.Size = new Size(416, 439);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.InactiveCaption;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(124, 31);
            label1.TabIndex = 0;
            label1.Text = "INFO BÁSICAS <==";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Location = new Point(3, 31);
            label2.Name = "label2";
            label2.Size = new Size(124, 31);
            label2.TabIndex = 1;
            label2.Text = "Inicialização:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.InactiveCaption;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(3, 62);
            label3.Name = "label3";
            label3.Size = new Size(124, 31);
            label3.TabIndex = 2;
            label3.Text = "HARDWARE";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.Location = new Point(3, 93);
            label4.Name = "label4";
            label4.Size = new Size(124, 31);
            label4.TabIndex = 3;
            label4.Text = "SO: ";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Location = new Point(3, 124);
            label5.Name = "label5";
            label5.Size = new Size(124, 31);
            label5.TabIndex = 4;
            label5.Text = "Cores CPU:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.Location = new Point(3, 155);
            label6.Name = "label6";
            label6.Size = new Size(124, 31);
            label6.TabIndex = 5;
            label6.Text = "Memória (GB):";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            label7.BackColor = SystemColors.InactiveCaption;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(3, 186);
            label7.Name = "label7";
            label7.Size = new Size(124, 31);
            label7.TabIndex = 6;
            label7.Text = "REDE";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            label8.Location = new Point(3, 217);
            label8.Name = "label8";
            label8.Size = new Size(124, 31);
            label8.TabIndex = 7;
            label8.Text = "Hostname:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            label9.Location = new Point(3, 248);
            label9.Name = "label9";
            label9.Size = new Size(124, 31);
            label9.TabIndex = 8;
            label9.Text = "IP Privado:";
            label9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            label10.BackColor = SystemColors.InactiveCaption;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label10.Location = new Point(3, 279);
            label10.Name = "label10";
            label10.Size = new Size(124, 31);
            label10.TabIndex = 9;
            label10.Text = "DISCOS";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            label11.Location = new Point(3, 310);
            label11.Name = "label11";
            label11.Size = new Size(124, 31);
            label11.TabIndex = 10;
            label11.Text = "Disco C: (Total):";
            label11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            label12.Location = new Point(3, 341);
            label12.Name = "label12";
            label12.Size = new Size(124, 31);
            label12.TabIndex = 11;
            label12.Text = "Disco C: (Livre):";
            label12.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            label13.Location = new Point(3, 372);
            label13.Name = "label13";
            label13.Size = new Size(124, 31);
            label13.TabIndex = 12;
            label13.Text = "Disco D: (Total):";
            label13.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            label14.Location = new Point(3, 403);
            label14.Name = "label14";
            label14.Size = new Size(124, 31);
            label14.TabIndex = 13;
            label14.Text = "Disco D (Livre):";
            label14.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBoxInfoDataInicializacao
            // 
            textBoxInfoDataInicializacao.Location = new Point(133, 34);
            textBoxInfoDataInicializacao.Name = "textBoxInfoDataInicializacao";
            textBoxInfoDataInicializacao.ReadOnly = true;
            textBoxInfoDataInicializacao.Size = new Size(254, 25);
            textBoxInfoDataInicializacao.TabIndex = 14;
            // 
            // textBoxInfoSO
            // 
            textBoxInfoSO.Location = new Point(133, 96);
            textBoxInfoSO.Name = "textBoxInfoSO";
            textBoxInfoSO.ReadOnly = true;
            textBoxInfoSO.Size = new Size(254, 25);
            textBoxInfoSO.TabIndex = 15;
            // 
            // textBoxInfoCoresCPU
            // 
            textBoxInfoCoresCPU.Location = new Point(133, 127);
            textBoxInfoCoresCPU.Name = "textBoxInfoCoresCPU";
            textBoxInfoCoresCPU.ReadOnly = true;
            textBoxInfoCoresCPU.Size = new Size(254, 25);
            textBoxInfoCoresCPU.TabIndex = 16;
            // 
            // textBoxInfoMemoria
            // 
            textBoxInfoMemoria.Location = new Point(133, 158);
            textBoxInfoMemoria.Name = "textBoxInfoMemoria";
            textBoxInfoMemoria.ReadOnly = true;
            textBoxInfoMemoria.Size = new Size(254, 25);
            textBoxInfoMemoria.TabIndex = 17;
            // 
            // textBoxInfoHostname
            // 
            textBoxInfoHostname.Location = new Point(133, 220);
            textBoxInfoHostname.Name = "textBoxInfoHostname";
            textBoxInfoHostname.ReadOnly = true;
            textBoxInfoHostname.Size = new Size(254, 25);
            textBoxInfoHostname.TabIndex = 18;
            // 
            // textBoxInfoIP
            // 
            textBoxInfoIP.Location = new Point(133, 251);
            textBoxInfoIP.Name = "textBoxInfoIP";
            textBoxInfoIP.ReadOnly = true;
            textBoxInfoIP.Size = new Size(254, 25);
            textBoxInfoIP.TabIndex = 19;
            // 
            // textBoxInfoDiscoCTotal
            // 
            textBoxInfoDiscoCTotal.Location = new Point(133, 313);
            textBoxInfoDiscoCTotal.Name = "textBoxInfoDiscoCTotal";
            textBoxInfoDiscoCTotal.ReadOnly = true;
            textBoxInfoDiscoCTotal.Size = new Size(254, 25);
            textBoxInfoDiscoCTotal.TabIndex = 20;
            // 
            // textBoxInfoDiscoCLivre
            // 
            textBoxInfoDiscoCLivre.Location = new Point(133, 344);
            textBoxInfoDiscoCLivre.Name = "textBoxInfoDiscoCLivre";
            textBoxInfoDiscoCLivre.ReadOnly = true;
            textBoxInfoDiscoCLivre.Size = new Size(254, 25);
            textBoxInfoDiscoCLivre.TabIndex = 21;
            // 
            // textBoxInfoDiscoDTotal
            // 
            textBoxInfoDiscoDTotal.Location = new Point(133, 375);
            textBoxInfoDiscoDTotal.Name = "textBoxInfoDiscoDTotal";
            textBoxInfoDiscoDTotal.ReadOnly = true;
            textBoxInfoDiscoDTotal.Size = new Size(254, 25);
            textBoxInfoDiscoDTotal.TabIndex = 22;
            // 
            // textBoxInfoDiscoDLivre
            // 
            textBoxInfoDiscoDLivre.Location = new Point(133, 406);
            textBoxInfoDiscoDLivre.Name = "textBoxInfoDiscoDLivre";
            textBoxInfoDiscoDLivre.ReadOnly = true;
            textBoxInfoDiscoDLivre.Size = new Size(254, 25);
            textBoxInfoDiscoDLivre.TabIndex = 23;
            // 
            // buttonTestVerHD
            // 
            buttonTestVerHD.Cursor = Cursors.Hand;
            buttonTestVerHD.Dock = DockStyle.Right;
            buttonTestVerHD.Location = new Point(305, 3);
            buttonTestVerHD.Name = "buttonTestVerHD";
            buttonTestVerHD.Size = new Size(108, 25);
            buttonTestVerHD.TabIndex = 24;
            buttonTestVerHD.Text = "Testar Ver. HD";
            buttonTestVerHD.UseVisualStyleBackColor = true;
            buttonTestVerHD.Click += buttonTestVerHD_Click;
            // 
            // label1Aviso
            // 
            label1Aviso.AutoSize = true;
            label1Aviso.Location = new Point(156, 495);
            label1Aviso.Name = "label1Aviso";
            label1Aviso.Size = new Size(97, 15);
            label1Aviso.TabIndex = 20;
            label1Aviso.Text = "Click P/ Atualizar";
            label1Aviso.Click += label1Aviso_Click;
            // 
            // labelAviso
            // 
            labelAviso.AutoSize = true;
            labelAviso.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAviso.Location = new Point(12, 507);
            labelAviso.Name = "labelAviso";
            labelAviso.Size = new Size(107, 20);
            labelAviso.TabIndex = 19;
            labelAviso.Text = "Cuidado Hein!";
            // 
            // buttonReiniciar
            // 
            buttonReiniciar.BackColor = Color.DarkSalmon;
            buttonReiniciar.Cursor = Cursors.Hand;
            buttonReiniciar.FlatStyle = FlatStyle.Popup;
            buttonReiniciar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonReiniciar.Image = ImagensSistema.reiniciar;
            buttonReiniciar.ImageAlign = ContentAlignment.MiddleRight;
            buttonReiniciar.Location = new Point(12, 530);
            buttonReiniciar.Name = "buttonReiniciar";
            buttonReiniciar.Size = new Size(105, 42);
            buttonReiniciar.TabIndex = 17;
            buttonReiniciar.Text = "Reiniciar";
            buttonReiniciar.TextAlign = ContentAlignment.MiddleLeft;
            buttonReiniciar.UseVisualStyleBackColor = false;
            buttonReiniciar.Click += buttonReiniciar_Click;
            // 
            // pictureBoxLogo1
            // 
            pictureBoxLogo1.BackgroundImage = ImagensSistema.logo_iuven;
            pictureBoxLogo1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxLogo1.ImageLocation = "";
            pictureBoxLogo1.Location = new Point(295, 527);
            pictureBoxLogo1.Name = "pictureBoxLogo1";
            pictureBoxLogo1.Size = new Size(149, 54);
            pictureBoxLogo1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo1.TabIndex = 10;
            pictureBoxLogo1.TabStop = false;
            pictureBoxLogo1.Click += pictureBoxLogo1_Click;
            // 
            // statusStripGeral
            // 
            statusStripGeral.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            statusStripGeral.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelGeral });
            statusStripGeral.Location = new Point(0, 597);
            statusStripGeral.Name = "statusStripGeral";
            statusStripGeral.Size = new Size(460, 22);
            statusStripGeral.SizingGrip = false;
            statusStripGeral.TabIndex = 7;
            // 
            // toolStripStatusLabelGeral
            // 
            toolStripStatusLabelGeral.Name = "toolStripStatusLabelGeral";
            toolStripStatusLabelGeral.Size = new Size(0, 17);
            // 
            // labelConsumoHW
            // 
            labelConsumoHW.AutoSize = true;
            labelConsumoHW.BackColor = Color.White;
            labelConsumoHW.BorderStyle = BorderStyle.FixedSingle;
            labelConsumoHW.Font = new Font("Impact", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConsumoHW.Location = new Point(141, 516);
            labelConsumoHW.Name = "labelConsumoHW";
            labelConsumoHW.Size = new Size(142, 27);
            labelConsumoHW.TabIndex = 21;
            labelConsumoHW.Text = "Status Servidor!";
            labelConsumoHW.Click += labelConsumoHW_Click;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(131, 574);
            label23.Name = "label23";
            label23.Size = new Size(149, 15);
            label23.TabIndex = 22;
            label23.Text = "Atualiza a cada 3 segundos";
            label23.Click += label23_Click;
            // 
            // DerrubaProcessos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(460, 619);
            Controls.Add(label23);
            Controls.Add(labelConsumoHW);
            Controls.Add(statusStripGeral);
            Controls.Add(label1Aviso);
            Controls.Add(tabControlGeral);
            Controls.Add(labelAviso);
            Controls.Add(pictureBoxLogo1);
            Controls.Add(buttonReiniciar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "DerrubaProcessos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerenciar Acessos";
            KeyDown += DerrubaProcessos_KeyDown;
            MouseClick += DerrubaProcessos_MouseClick;
            tabControlGeral.ResumeLayout(false);
            tabPageDerrubaUsuarios.ResumeLayout(false);
            tabPageDerrubaUsuarios.PerformLayout();
            tabPageProcessos.ResumeLayout(false);
            tabPageProcessos.PerformLayout();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPageAgendador.ResumeLayout(false);
            tabPageAgendador.PerformLayout();
            tabPageImpressoras.ResumeLayout(false);
            tabPageImpressoras.PerformLayout();
            tabPageEventos.ResumeLayout(false);
            tabPageEventos.PerformLayout();
            tabPageApps.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tabPageInfo.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo1).EndInit();
            statusStripGeral.ResumeLayout(false);
            statusStripGeral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonLogoff;
        private TabControl tabControlGeral;
        private TabPage tabPageDerrubaUsuarios;
        private TabPage tabPageProcessos;
        private Label labelMensagem;
        private TextBox textBoxMensagemUsuario;
        private TabPage tabPageInfo;
        private TextBox textBoxQuantLogados;
        private PictureBox pictureBoxLogo1;
        private StatusStrip statusStripGeral;
        private Button buttonEnviarMens;
        private ToolStripStatusLabel toolStripStatusLabelGeral;
        private TextBox textBoxBuscaUsuario;
        private Button buttonReiniciar;
        private Label labelAviso;
        private Label label1Aviso;
        private Label labelConsumoHW;
        private Button buttonSelecionaTudoUsuarios;
        private TextBox textBoxContCaracteresMensagem;
        private Label labelAvisoBuscar;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox textBoxInfoDataInicializacao;
        private TextBox textBoxInfoSO;
        private TextBox textBoxInfoCoresCPU;
        private TextBox textBoxInfoMemoria;
        private TextBox textBoxInfoHostname;
        private TextBox textBoxInfoIP;
        private TextBox textBoxInfoDiscoCTotal;
        private TextBox textBoxInfoDiscoCLivre;
        private TextBox textBoxInfoDiscoDTotal;
        private TextBox textBoxInfoDiscoDLivre;
        private TabPage tabPageApps;
        private TableLayoutPanel tableLayoutPanel2;
        private Button buttonAgendadorTarefas;
        private Button buttonFileZilla;
        private Button buttonGerenciadorTarefas;
        private Button buttonTesteComunicacao;
        private Button buttonGerenciamentoImpressao;
        private Button buttonGerenciaServidores;
        private Button buttonServicos;
        private Button buttonVisualizadorEventos;
        private Button buttonLogExpert;
        private Button buttonAbrirCMD;
        private Button buttonTreesize;
        private Button buttonDiskManagement;
        private Button buttonPowershell;
        private Label label16;
        private Button buttonPastaCompatilhada;
        private FileSystemWatcher fileSystemWatcher1;
        private Button buttonGpUpdate;
        private Button buttonAdicionarRemoverApp;
        private Button buttonControlarSessao;
        private Button buttonVerSessao;
        private Button buttonTestVerHD;
        private TabPage tabPage1;
        private ListView listViewListaUsuarios;
        private Button buttonListarUsuarios;
        private Label label15;
        private Label label18;
        private Button buttonAtualizaServicos;
        private ListView listViewServicos;
        private Label label17;
        private TextBox textBoxBuscaServico;
        private ListView listViewProcessos;
        private Button buttonAtuProcessosView;
        private Label label19;
        private TextBox textBoxBuscarProcessoUser;
        private TabPage tabPageAgendador;
        private Label label20;
        private TextBox textBoxBuscaAgenda;
        private Button buttonAtuAgenda;
        private ListView listViewAgenda;
        private TabPage tabPageEventos;
        private Button buttonAtuEventos;
        private ListView listViewMostraEventos;
        private Label label21;
        private TabPage tabPageImpressoras;
        private Label label22;
        private TextBox textBoxBuscaImpressoras;
        private Button buttonImpressoras;
        private ListView listViewImpressoras;
        private Button buttonRelatorioCompleto;
        private Label label23;
    }
}
