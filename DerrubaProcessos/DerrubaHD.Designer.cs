namespace DerrubaProcessos
{
    partial class DerrubaHD
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DerrubaHD));
            tabControlGeral = new TabControl();
            tabPageDerrubaUsuarios = new TabPage();
            buttonControlarSessao = new Button();
            buttonVerSessao = new Button();
            label22 = new Label();
            label21 = new Label();
            label15 = new Label();
            label16 = new Label();
            labelAvisoBuscar = new Label();
            labelAvisoAtualizarDados = new Label();
            textBoxContCaracteresMensagem = new TextBox();
            buttonSelecionaTudoUsuarios = new Button();
            textBoxBuscaUsuario = new TextBox();
            buttonDesconectados = new Button();
            buttonTodosUsuarios = new Button();
            listBoxListaUsuarios = new ListBox();
            buttonEnviarMens = new Button();
            textBoxQuantLogados = new TextBox();
            labelMensagem = new Label();
            textBoxMensagemUsuario = new TextBox();
            buttonLogoff = new Button();
            buttonBuscarUsuario = new Button();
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
            labelConsumoHW = new Label();
            label1Aviso = new Label();
            pictureBoxLogo1 = new PictureBox();
            statusStripGeral = new StatusStrip();
            toolStripStatusLabelGeral = new ToolStripStatusLabel();
            button1Logoff = new Button();
            tabControlGeral.SuspendLayout();
            tabPageDerrubaUsuarios.SuspendLayout();
            tabPageInfo.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo1).BeginInit();
            statusStripGeral.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlGeral
            // 
            tabControlGeral.Controls.Add(tabPageDerrubaUsuarios);
            tabControlGeral.Controls.Add(tabPageInfo);
            tabControlGeral.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabControlGeral.Location = new Point(12, 11);
            tabControlGeral.Margin = new Padding(3, 2, 3, 2);
            tabControlGeral.Name = "tabControlGeral";
            tabControlGeral.SelectedIndex = 0;
            tabControlGeral.Size = new Size(436, 479);
            tabControlGeral.TabIndex = 7;
            // 
            // tabPageDerrubaUsuarios
            // 
            tabPageDerrubaUsuarios.BackColor = Color.PowderBlue;
            tabPageDerrubaUsuarios.Controls.Add(buttonControlarSessao);
            tabPageDerrubaUsuarios.Controls.Add(buttonVerSessao);
            tabPageDerrubaUsuarios.Controls.Add(label22);
            tabPageDerrubaUsuarios.Controls.Add(label21);
            tabPageDerrubaUsuarios.Controls.Add(label15);
            tabPageDerrubaUsuarios.Controls.Add(label16);
            tabPageDerrubaUsuarios.Controls.Add(labelAvisoBuscar);
            tabPageDerrubaUsuarios.Controls.Add(labelAvisoAtualizarDados);
            tabPageDerrubaUsuarios.Controls.Add(textBoxContCaracteresMensagem);
            tabPageDerrubaUsuarios.Controls.Add(buttonSelecionaTudoUsuarios);
            tabPageDerrubaUsuarios.Controls.Add(textBoxBuscaUsuario);
            tabPageDerrubaUsuarios.Controls.Add(buttonDesconectados);
            tabPageDerrubaUsuarios.Controls.Add(buttonTodosUsuarios);
            tabPageDerrubaUsuarios.Controls.Add(listBoxListaUsuarios);
            tabPageDerrubaUsuarios.Controls.Add(buttonEnviarMens);
            tabPageDerrubaUsuarios.Controls.Add(textBoxQuantLogados);
            tabPageDerrubaUsuarios.Controls.Add(labelMensagem);
            tabPageDerrubaUsuarios.Controls.Add(textBoxMensagemUsuario);
            tabPageDerrubaUsuarios.Controls.Add(buttonLogoff);
            tabPageDerrubaUsuarios.Controls.Add(buttonBuscarUsuario);
            tabPageDerrubaUsuarios.Location = new Point(4, 26);
            tabPageDerrubaUsuarios.Margin = new Padding(3, 2, 3, 2);
            tabPageDerrubaUsuarios.Name = "tabPageDerrubaUsuarios";
            tabPageDerrubaUsuarios.Padding = new Padding(3, 2, 3, 2);
            tabPageDerrubaUsuarios.Size = new Size(428, 449);
            tabPageDerrubaUsuarios.TabIndex = 0;
            tabPageDerrubaUsuarios.Text = "Usuários";
            // 
            // buttonControlarSessao
            // 
            buttonControlarSessao.BackColor = Color.AliceBlue;
            buttonControlarSessao.Cursor = Cursors.Hand;
            buttonControlarSessao.FlatStyle = FlatStyle.Popup;
            buttonControlarSessao.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonControlarSessao.Image = ImagensSistema.controleSessao;
            buttonControlarSessao.ImageAlign = ContentAlignment.MiddleRight;
            buttonControlarSessao.Location = new Point(315, 170);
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
            buttonVerSessao.BackColor = Color.AliceBlue;
            buttonVerSessao.Cursor = Cursors.Hand;
            buttonVerSessao.FlatStyle = FlatStyle.Popup;
            buttonVerSessao.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonVerSessao.Image = ImagensSistema.verSessao;
            buttonVerSessao.ImageAlign = ContentAlignment.MiddleRight;
            buttonVerSessao.Location = new Point(225, 170);
            buttonVerSessao.Name = "buttonVerSessao";
            buttonVerSessao.Size = new Size(84, 36);
            buttonVerSessao.TabIndex = 26;
            buttonVerSessao.Text = "Acesso";
            buttonVerSessao.TextAlign = ContentAlignment.MiddleLeft;
            buttonVerSessao.UseVisualStyleBackColor = false;
            buttonVerSessao.Click += buttonVerSessao_Click;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(371, 79);
            label22.Name = "label22";
            label22.Size = new Size(35, 13);
            label22.TabIndex = 25;
            label22.Text = "ou F6";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.Location = new Point(371, 35);
            label21.Name = "label21";
            label21.Size = new Size(35, 13);
            label21.TabIndex = 24;
            label21.Text = "ou F5";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(237, 243);
            label15.Name = "label15";
            label15.Size = new Size(61, 13);
            label15.TabIndex = 23;
            label15.Text = "Ou DELETE";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(335, 358);
            label16.Name = "label16";
            label16.Size = new Size(60, 13);
            label16.TabIndex = 22;
            label16.Text = "Ou ENTER!";
            // 
            // labelAvisoBuscar
            // 
            labelAvisoBuscar.AutoSize = true;
            labelAvisoBuscar.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAvisoBuscar.Location = new Point(228, 115);
            labelAvisoBuscar.Name = "labelAvisoBuscar";
            labelAvisoBuscar.Size = new Size(85, 13);
            labelAvisoBuscar.TabIndex = 20;
            labelAvisoBuscar.Text = "Buscar Usuário:";
            // 
            // labelAvisoAtualizarDados
            // 
            labelAvisoAtualizarDados.AutoSize = true;
            labelAvisoAtualizarDados.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAvisoAtualizarDados.Location = new Point(227, 7);
            labelAvisoAtualizarDados.Name = "labelAvisoAtualizarDados";
            labelAvisoAtualizarDados.Size = new Size(100, 13);
            labelAvisoAtualizarDados.TabIndex = 19;
            labelAvisoAtualizarDados.Text = "Clique P/ Atualizar";
            // 
            // textBoxContCaracteresMensagem
            // 
            textBoxContCaracteresMensagem.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxContCaracteresMensagem.Location = new Point(87, 411);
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
            buttonSelecionaTudoUsuarios.Location = new Point(35, 306);
            buttonSelecionaTudoUsuarios.Name = "buttonSelecionaTudoUsuarios";
            buttonSelecionaTudoUsuarios.Size = new Size(165, 22);
            buttonSelecionaTudoUsuarios.TabIndex = 17;
            buttonSelecionaTudoUsuarios.Text = "Selecionar Tudo";
            buttonSelecionaTudoUsuarios.UseVisualStyleBackColor = false;
            buttonSelecionaTudoUsuarios.Click += buttonSelecionaTudoUsuarios_Click;
            // 
            // textBoxBuscaUsuario
            // 
            textBoxBuscaUsuario.AcceptsReturn = true;
            textBoxBuscaUsuario.Location = new Point(224, 130);
            textBoxBuscaUsuario.Name = "textBoxBuscaUsuario";
            textBoxBuscaUsuario.Size = new Size(114, 25);
            textBoxBuscaUsuario.TabIndex = 15;
            textBoxBuscaUsuario.TextChanged += textBoxBuscaUsuario_TextChanged;
            // 
            // buttonDesconectados
            // 
            buttonDesconectados.BackColor = Color.FromArgb(255, 197, 165);
            buttonDesconectados.Cursor = Cursors.Hand;
            buttonDesconectados.FlatStyle = FlatStyle.Popup;
            buttonDesconectados.Image = ImagensSistema.desconectado;
            buttonDesconectados.ImageAlign = ContentAlignment.MiddleRight;
            buttonDesconectados.Location = new Point(224, 62);
            buttonDesconectados.Name = "buttonDesconectados";
            buttonDesconectados.Size = new Size(139, 40);
            buttonDesconectados.TabIndex = 14;
            buttonDesconectados.Text = "Desconectados";
            buttonDesconectados.TextAlign = ContentAlignment.MiddleLeft;
            buttonDesconectados.UseVisualStyleBackColor = false;
            buttonDesconectados.Click += buttonDesconectados_Click;
            // 
            // buttonTodosUsuarios
            // 
            buttonTodosUsuarios.BackColor = Color.FromArgb(255, 255, 192);
            buttonTodosUsuarios.Cursor = Cursors.Hand;
            buttonTodosUsuarios.FlatStyle = FlatStyle.Popup;
            buttonTodosUsuarios.Image = ImagensSistema.todos;
            buttonTodosUsuarios.ImageAlign = ContentAlignment.MiddleRight;
            buttonTodosUsuarios.Location = new Point(224, 21);
            buttonTodosUsuarios.Name = "buttonTodosUsuarios";
            buttonTodosUsuarios.Size = new Size(139, 35);
            buttonTodosUsuarios.TabIndex = 13;
            buttonTodosUsuarios.Text = "Todos";
            buttonTodosUsuarios.TextAlign = ContentAlignment.MiddleLeft;
            buttonTodosUsuarios.UseVisualStyleBackColor = false;
            buttonTodosUsuarios.Click += buttonTodosUsuarios_Click;
            // 
            // listBoxListaUsuarios
            // 
            listBoxListaUsuarios.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBoxListaUsuarios.FormattingEnabled = true;
            listBoxListaUsuarios.ItemHeight = 20;
            listBoxListaUsuarios.Location = new Point(35, 21);
            listBoxListaUsuarios.Name = "listBoxListaUsuarios";
            listBoxListaUsuarios.Size = new Size(165, 284);
            listBoxListaUsuarios.TabIndex = 0;
            listBoxListaUsuarios.KeyDown += listBoxListaUsuarios_KeyDown;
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
            buttonEnviarMens.Location = new Point(315, 372);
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
            textBoxQuantLogados.Location = new Point(210, 302);
            textBoxQuantLogados.Margin = new Padding(3, 2, 3, 2);
            textBoxQuantLogados.Name = "textBoxQuantLogados";
            textBoxQuantLogados.ReadOnly = true;
            textBoxQuantLogados.Size = new Size(101, 25);
            textBoxQuantLogados.TabIndex = 8;
            // 
            // labelMensagem
            // 
            labelMensagem.AutoSize = true;
            labelMensagem.Location = new Point(9, 348);
            labelMensagem.Name = "labelMensagem";
            labelMensagem.Size = new Size(78, 17);
            labelMensagem.TabIndex = 7;
            labelMensagem.Text = "Mensagem:";
            // 
            // textBoxMensagemUsuario
            // 
            textBoxMensagemUsuario.Location = new Point(87, 346);
            textBoxMensagemUsuario.Margin = new Padding(3, 2, 3, 2);
            textBoxMensagemUsuario.MaxLength = 100;
            textBoxMensagemUsuario.Multiline = true;
            textBoxMensagemUsuario.Name = "textBoxMensagemUsuario";
            textBoxMensagemUsuario.Size = new Size(222, 60);
            textBoxMensagemUsuario.TabIndex = 10;
            textBoxMensagemUsuario.TextChanged += textBoxMensagemUsuario_TextChanged;
            textBoxMensagemUsuario.KeyDown += textBoxMensagemUsuario_KeyDown;
            // 
            // buttonLogoff
            // 
            buttonLogoff.BackColor = SystemColors.ActiveCaptionText;
            buttonLogoff.Cursor = Cursors.Hand;
            buttonLogoff.FlatStyle = FlatStyle.Popup;
            buttonLogoff.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLogoff.ForeColor = SystemColors.ButtonHighlight;
            buttonLogoff.Image = ImagensSistema.logoff3;
            buttonLogoff.ImageAlign = ContentAlignment.MiddleRight;
            buttonLogoff.Location = new Point(210, 257);
            buttonLogoff.Name = "buttonLogoff";
            buttonLogoff.Size = new Size(114, 40);
            buttonLogoff.TabIndex = 1;
            buttonLogoff.Text = "Logoff";
            buttonLogoff.TextAlign = ContentAlignment.MiddleLeft;
            buttonLogoff.UseVisualStyleBackColor = false;
            buttonLogoff.Click += buttonLogoff_Click;
            // 
            // buttonBuscarUsuario
            // 
            buttonBuscarUsuario.BackColor = Color.SkyBlue;
            buttonBuscarUsuario.Cursor = Cursors.Hand;
            buttonBuscarUsuario.FlatStyle = FlatStyle.Popup;
            buttonBuscarUsuario.Image = ImagensSistema.lupa;
            buttonBuscarUsuario.ImageAlign = ContentAlignment.MiddleRight;
            buttonBuscarUsuario.Location = new Point(344, 130);
            buttonBuscarUsuario.Name = "buttonBuscarUsuario";
            buttonBuscarUsuario.Size = new Size(59, 25);
            buttonBuscarUsuario.TabIndex = 16;
            buttonBuscarUsuario.Text = "Buscar";
            buttonBuscarUsuario.TextAlign = ContentAlignment.MiddleLeft;
            buttonBuscarUsuario.UseVisualStyleBackColor = false;
            buttonBuscarUsuario.Click += buttonBuscarUsuario_Click;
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
            // labelConsumoHW
            // 
            labelConsumoHW.AutoSize = true;
            labelConsumoHW.BackColor = Color.White;
            labelConsumoHW.BorderStyle = BorderStyle.FixedSingle;
            labelConsumoHW.Font = new Font("Impact", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelConsumoHW.Location = new Point(148, 513);
            labelConsumoHW.Name = "labelConsumoHW";
            labelConsumoHW.Size = new Size(142, 27);
            labelConsumoHW.TabIndex = 24;
            labelConsumoHW.Text = "Status Servidor!";
            labelConsumoHW.Click += labelConsumoHW_Click;
            // 
            // label1Aviso
            // 
            label1Aviso.AutoSize = true;
            label1Aviso.Location = new Point(163, 492);
            label1Aviso.Name = "label1Aviso";
            label1Aviso.Size = new Size(97, 15);
            label1Aviso.TabIndex = 23;
            label1Aviso.Text = "Click P/ Atualizar";
            label1Aviso.Click += label1Aviso_Click;
            // 
            // pictureBoxLogo1
            // 
            pictureBoxLogo1.BackgroundImage = ImagensSistema.logo_iuven;
            pictureBoxLogo1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxLogo1.ImageLocation = "";
            pictureBoxLogo1.Location = new Point(295, 526);
            pictureBoxLogo1.Name = "pictureBoxLogo1";
            pictureBoxLogo1.Size = new Size(149, 54);
            pictureBoxLogo1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo1.TabIndex = 22;
            pictureBoxLogo1.TabStop = false;
            pictureBoxLogo1.Click += pictureBoxLogo1_Click;
            // 
            // statusStripGeral
            // 
            statusStripGeral.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            statusStripGeral.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelGeral });
            statusStripGeral.Location = new Point(0, 583);
            statusStripGeral.Name = "statusStripGeral";
            statusStripGeral.Size = new Size(460, 22);
            statusStripGeral.SizingGrip = false;
            statusStripGeral.TabIndex = 25;
            // 
            // toolStripStatusLabelGeral
            // 
            toolStripStatusLabelGeral.Name = "toolStripStatusLabelGeral";
            toolStripStatusLabelGeral.Size = new Size(0, 17);
            // 
            // button1Logoff
            // 
            button1Logoff.BackColor = Color.DarkSalmon;
            button1Logoff.Cursor = Cursors.Hand;
            button1Logoff.FlatStyle = FlatStyle.Popup;
            button1Logoff.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            button1Logoff.Image = ImagensSistema.logout;
            button1Logoff.ImageAlign = ContentAlignment.MiddleRight;
            button1Logoff.Location = new Point(12, 509);
            button1Logoff.Name = "button1Logoff";
            button1Logoff.Size = new Size(121, 56);
            button1Logoff.TabIndex = 28;
            button1Logoff.Text = "Sair/Logoff";
            button1Logoff.TextAlign = ContentAlignment.MiddleLeft;
            button1Logoff.UseVisualStyleBackColor = false;
            button1Logoff.Click += button1Logoff_Click;
            // 
            // DerrubaHD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(460, 605);
            Controls.Add(button1Logoff);
            Controls.Add(statusStripGeral);
            Controls.Add(labelConsumoHW);
            Controls.Add(label1Aviso);
            Controls.Add(pictureBoxLogo1);
            Controls.Add(tabControlGeral);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "DerrubaHD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerenciar Acessos";
            MouseClick += DerrubaHD_MouseClick;
            tabControlGeral.ResumeLayout(false);
            tabPageDerrubaUsuarios.ResumeLayout(false);
            tabPageDerrubaUsuarios.PerformLayout();
            tabPageInfo.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo1).EndInit();
            statusStripGeral.ResumeLayout(false);
            statusStripGeral.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControlGeral;
        private TabPage tabPageDerrubaUsuarios;
        private Button buttonControlarSessao;
        private Button buttonVerSessao;
        private Label label22;
        private Label label21;
        private Label label15;
        private Label label16;
        private Label labelAvisoBuscar;
        private Label labelAvisoAtualizarDados;
        private TextBox textBoxContCaracteresMensagem;
        private Button buttonSelecionaTudoUsuarios;
        private TextBox textBoxBuscaUsuario;
        private Button buttonDesconectados;
        private Button buttonTodosUsuarios;
        private ListBox listBoxListaUsuarios;
        private Button buttonEnviarMens;
        private TextBox textBoxQuantLogados;
        private Label labelMensagem;
        private TextBox textBoxMensagemUsuario;
        private Button buttonLogoff;
        private Button buttonBuscarUsuario;
        private TabPage tabPageInfo;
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
        private Label labelConsumoHW;
        private Label label1Aviso;
        private PictureBox pictureBoxLogo1;
        private StatusStrip statusStripGeral;
        private ToolStripStatusLabel toolStripStatusLabelGeral;
        private Button button1Logoff;
    }
}