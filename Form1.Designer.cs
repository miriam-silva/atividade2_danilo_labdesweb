namespace MiriamSqlServer
{
    partial class Form1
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
            buttonCriarTabela = new Button();
            buttonInserirItem = new Button();
            buttonAtualizarItem = new Button();
            buttonPegarItens = new Button();
            buttonApagarItem = new Button();
            buttonVariaveis = new Button();
            buttonDeletarTabela = new Button();
            SuspendLayout();
            // 
            // buttonCriarTabela
            // 
            buttonCriarTabela.Location = new Point(60, 20);
            buttonCriarTabela.Name = "buttonCriarTabela";
            buttonCriarTabela.Size = new Size(130, 29);
            buttonCriarTabela.TabIndex = 0;
            buttonCriarTabela.Text = "Criar Tabela";
            buttonCriarTabela.UseVisualStyleBackColor = true;
            buttonCriarTabela.Click += CriarTabela;
            // 
            // buttonInserirItem
            // 
            buttonInserirItem.Location = new Point(60, 64);
            buttonInserirItem.Name = "buttonInserirItem";
            buttonInserirItem.Size = new Size(130, 29);
            buttonInserirItem.TabIndex = 1;
            buttonInserirItem.Text = "Inserir Item";
            buttonInserirItem.UseVisualStyleBackColor = true;
            buttonInserirItem.Click += InserirItem;
            // 
            // buttonAtualizarItem
            // 
            buttonAtualizarItem.Location = new Point(60, 108);
            buttonAtualizarItem.Name = "buttonAtualizarItem";
            buttonAtualizarItem.Size = new Size(130, 29);
            buttonAtualizarItem.TabIndex = 2;
            buttonAtualizarItem.Text = "Atualizar Item";
            buttonAtualizarItem.UseVisualStyleBackColor = true;
            buttonAtualizarItem.Click += AtualizarItem;
            // 
            // buttonPegarItens
            // 
            buttonPegarItens.Location = new Point(60, 151);
            buttonPegarItens.Name = "buttonPegarItens";
            buttonPegarItens.Size = new Size(130, 29);
            buttonPegarItens.TabIndex = 3;
            buttonPegarItens.Text = "Pegar Itens";
            buttonPegarItens.UseVisualStyleBackColor = true;
            buttonPegarItens.Click += PegarItens;
            // 
            // buttonApagarItem
            // 
            buttonApagarItem.Location = new Point(60, 241);
            buttonApagarItem.Name = "buttonApagarItem";
            buttonApagarItem.Size = new Size(130, 29);
            buttonApagarItem.TabIndex = 4;
            buttonApagarItem.Text = "Apagar Item";
            buttonApagarItem.UseVisualStyleBackColor = true;
            buttonApagarItem.Click += ApagarItem;
            // 
            // buttonVariaveis
            // 
            buttonVariaveis.Location = new Point(60, 195);
            buttonVariaveis.Name = "buttonVariaveis";
            buttonVariaveis.Size = new Size(130, 29);
            buttonVariaveis.TabIndex = 5;
            buttonVariaveis.Text = "Variaveis";
            buttonVariaveis.UseVisualStyleBackColor = true;
            buttonVariaveis.Click += Variaveis;
            // 
            // buttonDeletarTabela
            // 
            buttonDeletarTabela.Location = new Point(60, 288);
            buttonDeletarTabela.Name = "buttonDeletarTabela";
            buttonDeletarTabela.Size = new Size(130, 29);
            buttonDeletarTabela.TabIndex = 6;
            buttonDeletarTabela.Text = "Deletar Tabela";
            buttonDeletarTabela.UseVisualStyleBackColor = true;
            buttonDeletarTabela.Click += DeletarTabela;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonDeletarTabela);
            Controls.Add(buttonVariaveis);
            Controls.Add(buttonApagarItem);
            Controls.Add(buttonPegarItens);
            Controls.Add(buttonAtualizarItem);
            Controls.Add(buttonInserirItem);
            Controls.Add(buttonCriarTabela);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonCriarTabela;
        private Button buttonInserirItem;
        private Button buttonAtualizarItem;
        private Button buttonPegarItens;
        private Button buttonApagarItem;
        private Button buttonVariaveis;
        private Button buttonDeletarTabela;
    }
}
