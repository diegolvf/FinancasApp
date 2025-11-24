using System;
using System.Windows.Forms;

namespace FinancasApp
{
    public partial class FormLancamentos : Form
    {
        private DataAccess db = new DataAccess();

        public FormLancamentos()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // Validação de segurança para o Valor
            if (decimal.TryParse(txtValor.Text, out decimal valor))
            {
                db.InserirLancamento(
                    txtDescricao.Text,
                    valor,
                    cboTipo.Text,       // 1. O novo campo Tipo (Entrada/Saída)
                    cboCategoria.Text,  // 2. O campo Categoria (Alimentação, etc.)
                    dtData.Value
                );
                CarregarGrid();
            }
            else
            {
                MessageBox.Show("O Valor digitado é inválido. Por favor, corrija o campo Valor.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Validação de segurança para ID e Valor
            if (int.TryParse(txtId.Text, out int id) && decimal.TryParse(txtValor.Text, out decimal valor))
            {
                db.EditarLancamento(
                    id,
                    txtDescricao.Text,
                    valor,
                    cboTipo.Text,       // 1. O novo campo Tipo (Entrada/Saída)
                    cboCategoria.Text,  // 2. O campo Categoria (Alimentação, etc.)
                    dtData.Value
                );
                CarregarGrid();
            }
            else
            {
                MessageBox.Show("Verifique se o ID e o Valor são números válidos.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            // Validação de segurança para ID
            if (int.TryParse(txtId.Text, out int id))
            {
                db.ExcluirLancamento(id);
                CarregarGrid();
            }
            else
            {
                MessageBox.Show("Por favor, digite um ID válido para excluir.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormLancamentos_Load(object sender, EventArgs e)
        {
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            grid.DataSource = db.ObterLancamentos();
        }
    }
}