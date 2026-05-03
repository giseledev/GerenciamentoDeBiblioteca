namespace v2Biblioteca
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControlEmprestimo = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvAluno = new System.Windows.Forms.DataGridView();
            this.btnExibirAluno = new System.Windows.Forms.Button();
            this.btnAtualizarAluno = new System.Windows.Forms.Button();
            this.bntExcluirAluno = new System.Windows.Forms.Button();
            this.btnInserirAluno = new System.Windows.Forms.Button();
            this.tbxMatricula = new System.Windows.Forms.TextBox();
            this.mtbCpf = new System.Windows.Forms.MaskedTextBox();
            this.tbxNomeAluno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvLivro = new System.Windows.Forms.DataGridView();
            this.btnExibirLivro = new System.Windows.Forms.Button();
            this.btnAtualizarLivro = new System.Windows.Forms.Button();
            this.btnExcluirLivro = new System.Windows.Forms.Button();
            this.btnInserirLivro = new System.Windows.Forms.Button();
            this.tbxAutor = new System.Windows.Forms.TextBox();
            this.tbxTitulo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnExcluirEmprestimo = new System.Windows.Forms.Button();
            this.dgvEmprestimo = new System.Windows.Forms.DataGridView();
            this.btnInserirEmprestimo = new System.Windows.Forms.Button();
            this.btnExibirEmprestimo = new System.Windows.Forms.Button();
            this.dtpDevolucao = new System.Windows.Forms.DateTimePicker();
            this.dtpEmprestimo = new System.Windows.Forms.DateTimePicker();
            this.tbxCodLivro = new System.Windows.Forms.TextBox();
            this.tbxCodAluno = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControlEmprestimo.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAluno)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivro)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmprestimo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlEmprestimo
            // 
            this.tabControlEmprestimo.Controls.Add(this.tabPage1);
            this.tabControlEmprestimo.Controls.Add(this.tabPage2);
            this.tabControlEmprestimo.Controls.Add(this.tabPage3);
            this.tabControlEmprestimo.Location = new System.Drawing.Point(1, -1);
            this.tabControlEmprestimo.Name = "tabControlEmprestimo";
            this.tabControlEmprestimo.SelectedIndex = 0;
            this.tabControlEmprestimo.Size = new System.Drawing.Size(800, 449);
            this.tabControlEmprestimo.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvAluno);
            this.tabPage1.Controls.Add(this.btnExibirAluno);
            this.tabPage1.Controls.Add(this.btnAtualizarAluno);
            this.tabPage1.Controls.Add(this.bntExcluirAluno);
            this.tabPage1.Controls.Add(this.btnInserirAluno);
            this.tabPage1.Controls.Add(this.tbxMatricula);
            this.tabPage1.Controls.Add(this.mtbCpf);
            this.tabPage1.Controls.Add(this.tbxNomeAluno);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 420);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Alunos";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvAluno
            // 
            this.dgvAluno.AllowUserToAddRows = false;
            this.dgvAluno.AllowUserToDeleteRows = false;
            this.dgvAluno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAluno.Location = new System.Drawing.Point(85, 240);
            this.dgvAluno.Name = "dgvAluno";
            this.dgvAluno.ReadOnly = true;
            this.dgvAluno.RowHeadersWidth = 51;
            this.dgvAluno.RowTemplate.Height = 24;
            this.dgvAluno.Size = new System.Drawing.Size(605, 166);
            this.dgvAluno.TabIndex = 10;
            // 
            // btnExibirAluno
            // 
            this.btnExibirAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExibirAluno.Location = new System.Drawing.Point(228, 186);
            this.btnExibirAluno.Name = "btnExibirAluno";
            this.btnExibirAluno.Size = new System.Drawing.Size(90, 33);
            this.btnExibirAluno.TabIndex = 9;
            this.btnExibirAluno.Text = "Exibir";
            this.btnExibirAluno.UseVisualStyleBackColor = true;
            this.btnExibirAluno.Click += new System.EventHandler(this.btnExibirAluno_Click);
            // 
            // btnAtualizarAluno
            // 
            this.btnAtualizarAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizarAluno.Location = new System.Drawing.Point(431, 186);
            this.btnAtualizarAluno.Name = "btnAtualizarAluno";
            this.btnAtualizarAluno.Size = new System.Drawing.Size(110, 33);
            this.btnAtualizarAluno.TabIndex = 8;
            this.btnAtualizarAluno.Text = "Atualizar";
            this.btnAtualizarAluno.UseVisualStyleBackColor = true;
            this.btnAtualizarAluno.Click += new System.EventHandler(this.btnAtualizarAluno_Click);
            // 
            // bntExcluirAluno
            // 
            this.bntExcluirAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntExcluirAluno.Location = new System.Drawing.Point(644, 187);
            this.bntExcluirAluno.Name = "bntExcluirAluno";
            this.bntExcluirAluno.Size = new System.Drawing.Size(92, 32);
            this.bntExcluirAluno.TabIndex = 7;
            this.bntExcluirAluno.Text = "Excluir";
            this.bntExcluirAluno.UseVisualStyleBackColor = true;
            this.bntExcluirAluno.Click += new System.EventHandler(this.bntExcluirAluno_Click);
            // 
            // btnInserirAluno
            // 
            this.btnInserirAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInserirAluno.Location = new System.Drawing.Point(47, 187);
            this.btnInserirAluno.Name = "btnInserirAluno";
            this.btnInserirAluno.Size = new System.Drawing.Size(97, 33);
            this.btnInserirAluno.TabIndex = 6;
            this.btnInserirAluno.Text = "Inserir";
            this.btnInserirAluno.UseVisualStyleBackColor = true;
            this.btnInserirAluno.Click += new System.EventHandler(this.btnInserirAluno_Click);
            // 
            // tbxMatricula
            // 
            this.tbxMatricula.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxMatricula.Location = new System.Drawing.Point(157, 44);
            this.tbxMatricula.Name = "tbxMatricula";
            this.tbxMatricula.Size = new System.Drawing.Size(346, 24);
            this.tbxMatricula.TabIndex = 5;
            // 
            // mtbCpf
            // 
            this.mtbCpf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mtbCpf.Location = new System.Drawing.Point(157, 113);
            this.mtbCpf.Mask = "000,000,000-00";
            this.mtbCpf.Name = "mtbCpf";
            this.mtbCpf.Size = new System.Drawing.Size(134, 24);
            this.mtbCpf.TabIndex = 4;
            this.mtbCpf.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // tbxNomeAluno
            // 
            this.tbxNomeAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxNomeAluno.Location = new System.Drawing.Point(157, 78);
            this.tbxNomeAluno.Name = "tbxNomeAluno";
            this.tbxNomeAluno.Size = new System.Drawing.Size(346, 24);
            this.tbxNomeAluno.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(43, 46);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Matrícula:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(43, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "CPF:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(43, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nome:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvLivro);
            this.tabPage2.Controls.Add(this.btnExibirLivro);
            this.tabPage2.Controls.Add(this.btnAtualizarLivro);
            this.tabPage2.Controls.Add(this.btnExcluirLivro);
            this.tabPage2.Controls.Add(this.btnInserirLivro);
            this.tabPage2.Controls.Add(this.tbxAutor);
            this.tabPage2.Controls.Add(this.tbxTitulo);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 420);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Livros";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvLivro
            // 
            this.dgvLivro.AllowUserToAddRows = false;
            this.dgvLivro.AllowUserToDeleteRows = false;
            this.dgvLivro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLivro.Location = new System.Drawing.Point(148, 224);
            this.dgvLivro.Name = "dgvLivro";
            this.dgvLivro.ReadOnly = true;
            this.dgvLivro.RowHeadersWidth = 51;
            this.dgvLivro.RowTemplate.Height = 24;
            this.dgvLivro.Size = new System.Drawing.Size(499, 175);
            this.dgvLivro.TabIndex = 8;
            // 
            // btnExibirLivro
            // 
            this.btnExibirLivro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExibirLivro.Location = new System.Drawing.Point(236, 162);
            this.btnExibirLivro.Name = "btnExibirLivro";
            this.btnExibirLivro.Size = new System.Drawing.Size(93, 34);
            this.btnExibirLivro.TabIndex = 7;
            this.btnExibirLivro.Text = "Exibir";
            this.btnExibirLivro.UseVisualStyleBackColor = true;
            this.btnExibirLivro.Click += new System.EventHandler(this.btnExibirLivro_Click);
            // 
            // btnAtualizarLivro
            // 
            this.btnAtualizarLivro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizarLivro.Location = new System.Drawing.Point(442, 162);
            this.btnAtualizarLivro.Name = "btnAtualizarLivro";
            this.btnAtualizarLivro.Size = new System.Drawing.Size(117, 34);
            this.btnAtualizarLivro.TabIndex = 6;
            this.btnAtualizarLivro.Text = "Atualizar";
            this.btnAtualizarLivro.UseVisualStyleBackColor = true;
            this.btnAtualizarLivro.Click += new System.EventHandler(this.btnAtualizarLivro_Click);
            // 
            // btnExcluirLivro
            // 
            this.btnExcluirLivro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluirLivro.Location = new System.Drawing.Point(655, 162);
            this.btnExcluirLivro.Name = "btnExcluirLivro";
            this.btnExcluirLivro.Size = new System.Drawing.Size(90, 34);
            this.btnExcluirLivro.TabIndex = 5;
            this.btnExcluirLivro.Text = "Excluir";
            this.btnExcluirLivro.UseVisualStyleBackColor = true;
            this.btnExcluirLivro.Click += new System.EventHandler(this.btnExcluirLivro_Click);
            // 
            // btnInserirLivro
            // 
            this.btnInserirLivro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInserirLivro.Location = new System.Drawing.Point(51, 162);
            this.btnInserirLivro.Name = "btnInserirLivro";
            this.btnInserirLivro.Size = new System.Drawing.Size(89, 34);
            this.btnInserirLivro.TabIndex = 4;
            this.btnInserirLivro.Text = "Inserir";
            this.btnInserirLivro.UseVisualStyleBackColor = true;
            this.btnInserirLivro.Click += new System.EventHandler(this.btnInserirLivro_Click);
            // 
            // tbxAutor
            // 
            this.tbxAutor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxAutor.Location = new System.Drawing.Point(129, 85);
            this.tbxAutor.Name = "tbxAutor";
            this.tbxAutor.Size = new System.Drawing.Size(442, 24);
            this.tbxAutor.TabIndex = 3;
            // 
            // tbxTitulo
            // 
            this.tbxTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxTitulo.Location = new System.Drawing.Point(129, 45);
            this.tbxTitulo.Name = "tbxTitulo";
            this.tbxTitulo.Size = new System.Drawing.Size(442, 24);
            this.tbxTitulo.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(47, 85);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 24);
            this.label5.TabIndex = 1;
            this.label5.Text = "Autor:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(47, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "Título:";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnExcluirEmprestimo);
            this.tabPage3.Controls.Add(this.dgvEmprestimo);
            this.tabPage3.Controls.Add(this.btnInserirEmprestimo);
            this.tabPage3.Controls.Add(this.btnExibirEmprestimo);
            this.tabPage3.Controls.Add(this.dtpDevolucao);
            this.tabPage3.Controls.Add(this.dtpEmprestimo);
            this.tabPage3.Controls.Add(this.tbxCodLivro);
            this.tabPage3.Controls.Add(this.tbxCodAluno);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.label7);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(792, 420);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Empréstimos";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnExcluirEmprestimo
            // 
            this.btnExcluirEmprestimo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluirEmprestimo.Location = new System.Drawing.Point(301, 188);
            this.btnExcluirEmprestimo.Name = "btnExcluirEmprestimo";
            this.btnExcluirEmprestimo.Size = new System.Drawing.Size(93, 35);
            this.btnExcluirEmprestimo.TabIndex = 11;
            this.btnExcluirEmprestimo.Text = "Excluir";
            this.btnExcluirEmprestimo.UseVisualStyleBackColor = true;
            this.btnExcluirEmprestimo.Click += new System.EventHandler(this.btnExcluirEmprestimo_Click);
            // 
            // dgvEmprestimo
            // 
            this.dgvEmprestimo.AllowUserToAddRows = false;
            this.dgvEmprestimo.AllowUserToDeleteRows = false;
            this.dgvEmprestimo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmprestimo.Location = new System.Drawing.Point(25, 240);
            this.dgvEmprestimo.Name = "dgvEmprestimo";
            this.dgvEmprestimo.ReadOnly = true;
            this.dgvEmprestimo.RowHeadersWidth = 51;
            this.dgvEmprestimo.RowTemplate.Height = 24;
            this.dgvEmprestimo.Size = new System.Drawing.Size(738, 162);
            this.dgvEmprestimo.TabIndex = 10;
            // 
            // btnInserirEmprestimo
            // 
            this.btnInserirEmprestimo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInserirEmprestimo.Location = new System.Drawing.Point(53, 188);
            this.btnInserirEmprestimo.Name = "btnInserirEmprestimo";
            this.btnInserirEmprestimo.Size = new System.Drawing.Size(93, 35);
            this.btnInserirEmprestimo.TabIndex = 9;
            this.btnInserirEmprestimo.Text = "Inserir";
            this.btnInserirEmprestimo.UseVisualStyleBackColor = true;
            this.btnInserirEmprestimo.Click += new System.EventHandler(this.btnInserirEmprestimo_Click);
            // 
            // btnExibirEmprestimo
            // 
            this.btnExibirEmprestimo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExibirEmprestimo.Location = new System.Drawing.Point(183, 188);
            this.btnExibirEmprestimo.Name = "btnExibirEmprestimo";
            this.btnExibirEmprestimo.Size = new System.Drawing.Size(89, 35);
            this.btnExibirEmprestimo.TabIndex = 8;
            this.btnExibirEmprestimo.Text = "Exibir";
            this.btnExibirEmprestimo.UseVisualStyleBackColor = true;
            this.btnExibirEmprestimo.Click += new System.EventHandler(this.btnExibirEmprestimo_Click);
            // 
            // dtpDevolucao
            // 
            this.dtpDevolucao.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDevolucao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDevolucao.Location = new System.Drawing.Point(230, 139);
            this.dtpDevolucao.Name = "dtpDevolucao";
            this.dtpDevolucao.Size = new System.Drawing.Size(127, 24);
            this.dtpDevolucao.TabIndex = 7;
            // 
            // dtpEmprestimo
            // 
            this.dtpEmprestimo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEmprestimo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEmprestimo.Location = new System.Drawing.Point(230, 102);
            this.dtpEmprestimo.Name = "dtpEmprestimo";
            this.dtpEmprestimo.Size = new System.Drawing.Size(127, 24);
            this.dtpEmprestimo.TabIndex = 6;
            // 
            // tbxCodLivro
            // 
            this.tbxCodLivro.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxCodLivro.Location = new System.Drawing.Point(174, 62);
            this.tbxCodLivro.Name = "tbxCodLivro";
            this.tbxCodLivro.Size = new System.Drawing.Size(326, 24);
            this.tbxCodLivro.TabIndex = 5;
            // 
            // tbxCodAluno
            // 
            this.tbxCodAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxCodAluno.Location = new System.Drawing.Point(174, 25);
            this.tbxCodAluno.Name = "tbxCodAluno";
            this.tbxCodAluno.Size = new System.Drawing.Size(326, 24);
            this.tbxCodAluno.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(45, 139);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(149, 20);
            this.label9.TabIndex = 3;
            this.label9.Text = "Data Devolução:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(45, 102);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(161, 20);
            this.label8.TabIndex = 2;
            this.label8.Text = "Data Empréstimo:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(45, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(108, 20);
            this.label7.TabIndex = 1;
            this.label7.Text = "ID do Livro:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(45, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "ID do Aluno:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControlEmprestimo);
            this.Name = "Form1";
            this.Text = "Gerenciamento de Biblioteca";
            this.tabControlEmprestimo.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAluno)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivro)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmprestimo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlEmprestimo;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExibirAluno;
        private System.Windows.Forms.Button btnAtualizarAluno;
        private System.Windows.Forms.Button bntExcluirAluno;
        private System.Windows.Forms.Button btnInserirAluno;
        private System.Windows.Forms.TextBox tbxMatricula;
        private System.Windows.Forms.MaskedTextBox mtbCpf;
        private System.Windows.Forms.TextBox tbxNomeAluno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvAluno;
        private System.Windows.Forms.TextBox tbxTitulo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbxAutor;
        private System.Windows.Forms.Button btnExibirLivro;
        private System.Windows.Forms.Button btnAtualizarLivro;
        private System.Windows.Forms.Button btnExcluirLivro;
        private System.Windows.Forms.Button btnInserirLivro;
        private System.Windows.Forms.DataGridView dgvLivro;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbxCodAluno;
        private System.Windows.Forms.DateTimePicker dtpDevolucao;
        private System.Windows.Forms.DateTimePicker dtpEmprestimo;
        private System.Windows.Forms.TextBox tbxCodLivro;
        private System.Windows.Forms.Button btnExibirEmprestimo;
        private System.Windows.Forms.Button btnInserirEmprestimo;
        private System.Windows.Forms.DataGridView dgvEmprestimo;
        private System.Windows.Forms.Button btnExcluirEmprestimo;
    }
}

