namespace FinancasApp
{
    partial class FormLancamentos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.TextBox txtValor;

        // NOVO NOME PARA CATEGORIAS
        private System.Windows.Forms.ComboBox cboCategoria;
        // NOVO COMBOBOX PARA TIPO (Entrada/Saída)
        private System.Windows.Forms.ComboBox cboTipo;

        private System.Windows.Forms.DateTimePicker dtData;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnExcluir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.txtValor = new System.Windows.Forms.TextBox();

            // Inicialização dos novos ComboBoxes
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.cboCategoria = new System.Windows.Forms.ComboBox();

            this.dtData = new System.Windows.Forms.DateTimePicker();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.grid.Location = new System.Drawing.Point(12, 12);
            this.grid.Size = new System.Drawing.Size(760, 200);

            this.txtId.Location = new System.Drawing.Point(12, 230);
            this.txtId.PlaceholderText = "ID";

            this.txtDescricao.Location = new System.Drawing.Point(12, 260);
            this.txtDescricao.Width = 200;
            this.txtDescricao.PlaceholderText = "Descrição";

            this.txtValor.Location = new System.Drawing.Point(12, 290);
            this.txtValor.PlaceholderText = "Valor";

            // NOVO: cboTipo (Entrada/Saída)
            this.cboTipo.Location = new System.Drawing.Point(12, 320);
            this.cboTipo.Width = 200;
            this.cboTipo.Items.AddRange(new object[] { "Entrada", "Saída" });

            // RENOMEADO: cboCategoria (Antigo cboTipo) - Movido para baixo
            this.cboCategoria.Location = new System.Drawing.Point(12, 350);
            this.cboCategoria.Width = 200;
            this.cboCategoria.Items.AddRange(new object[] { "Alimentação", "Transporte", "Salário", "Investimento", "Outros" });

            // dtData - Movido para baixo para acomodar o novo campo Tipo
            this.dtData.Location = new System.Drawing.Point(12, 380);

            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.Location = new System.Drawing.Point(250, 260);
            this.btnSalvar.Click += btnSalvar_Click;

            this.btnEditar.Text = "Editar";
            this.btnEditar.Location = new System.Drawing.Point(250, 290);
            this.btnEditar.Click += btnEditar_Click;

            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.Location = new System.Drawing.Point(250, 320);
            this.btnExcluir.Click += btnExcluir_Click;

            // Ajuste o ClientSize e adicione o NOVO cboTipo aos Controls
            this.ClientSize = new System.Drawing.Size(800, 430);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.txtDescricao);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.cboTipo);      // ADICIONADO O NOVO TIPO
            this.Controls.Add(this.cboCategoria); // ANTIGO cboTipo RENOMEADO
            this.Controls.Add(this.dtData);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnExcluir);
            this.Load += FormLancamentos_Load;
            this.ResumeLayout(false);
        }
    }
}