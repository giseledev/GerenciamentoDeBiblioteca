using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace v2Biblioteca
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ExibirAluno();
            dgvAluno.ClearSelection();
            ExibirLivro();
            ExibirEmprestimo();
        }

        //ALUNO:
        private void ExibirAluno()
        {
            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            DataTable dt = new DataTable();

            string sql = "SELECT * FROM aluno ORDER BY id_aluno";
            using (NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(sql, con))
            {
                adapt.Fill(dt);
            }

            dgvAluno.DataSource = dt;
            con.Close();
        }

        private void InserirAluno()
        {
            if (string.IsNullOrWhiteSpace(tbxNomeAluno.Text) || string.IsNullOrWhiteSpace(mtbCpf.Text) || string.IsNullOrWhiteSpace(tbxMatricula.Text))
            {
                MessageBox.Show("Preencha todos os campos corretamente", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else if ((!int.TryParse(tbxMatricula.Text, out int matricula)))
            {
                MessageBox.Show("Números inválidos!", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Aluno aluno = new Aluno(tbxNomeAluno.Text, mtbCpf.Text, tbxMatricula.Text);

            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            string sql = $"INSERT INTO aluno(nome, cpf, matricula) VALUES('{aluno.Nome}', '{aluno.Cpf}', {aluno.Matricula})";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
            con.Close();
            MessageBox.Show("Aluno cadastrado com sucesso!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ExibirAluno();
            tbxNomeAluno.Clear();
            mtbCpf.Clear();
            tbxMatricula.Clear();
        }

        private void AtualizarAluno()
        {
            if (string.IsNullOrWhiteSpace(tbxNomeAluno.Text) || string.IsNullOrWhiteSpace(mtbCpf.Text) || string.IsNullOrWhiteSpace(tbxMatricula.Text))
            {
                MessageBox.Show("Preencha todos os campos corretamente", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Aluno aluno = new Aluno(tbxNomeAluno.Text, mtbCpf.Text, tbxMatricula.Text);

            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            string sql = $"UPDATE aluno SET nome = '{aluno.Nome}', cpf = '{aluno.Cpf}', matricula = '{aluno.Matricula}' WHERE id_aluno = {dgvAluno.SelectedRows[0].Cells[0].Value}";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
            con.Close();
            MessageBox.Show("Aluno atualizado com sucesso!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ExibirAluno();
            tbxNomeAluno.Clear();
            mtbCpf.Clear();
            tbxMatricula.Clear();
        }

        private void ExcluirAluno()
        {
            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);

            try
            {
                con.Open();
                string sql = $"DELETE FROM aluno WHERE id_aluno = {dgvAluno.SelectedRows[0].Cells[0].Value}";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Aluno excluído com sucesso!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ExibirAluno();
                tbxNomeAluno.Clear();
            }

            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Não é possível excluir este aluno porque ele já está associado a um empréstimo!", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {
                con.Close();
            }
        }

        //Eventos de Aluno:
        private void btnInserirAluno_Click(object sender, EventArgs e)
        {
            InserirAluno();
        }

        private void btnExibirAluno_Click(object sender, EventArgs e)
        {
            ExibirAluno();
        }

        private void btnAtualizarAluno_Click(object sender, EventArgs e)
        {
            AtualizarAluno();
        }

        private void bntExcluirAluno_Click(object sender, EventArgs e)
        {
            ExcluirAluno();
        }


        //LIVRO:
        private void ExibirLivro()
        {
            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            DataTable dt = new DataTable();

            string sql = $"SELECT * FROM livro ORDER BY id_livro";
            using (NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(sql, con))
            {
                adapt.Fill(dt);
            }

            dgvLivro.DataSource = dt;
            con.Close();
        }

        private void InserirLivro()
        {
            if (string.IsNullOrWhiteSpace(tbxTitulo.Text) || string.IsNullOrWhiteSpace(tbxAutor.Text))
            {
                MessageBox.Show("Preencha todos os campos corretamente", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Livro livro = new Livro(tbxTitulo.Text, tbxAutor.Text);

            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            string sql = $"INSERT INTO livro(titulo, autor) VALUES('{livro.Titulo}', '{livro.Autor}')";
            using (NpgsqlCommand cmd  = new NpgsqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
            con.Close();
            MessageBox.Show("Livro cadastrado com sucesso!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ExibirLivro();
            tbxTitulo.Clear();
            tbxAutor.Clear();
        }

        private void AtualizarLivro()
        {
            if (string.IsNullOrWhiteSpace(tbxTitulo.Text) || string.IsNullOrWhiteSpace(tbxAutor.Text))
            {
                MessageBox.Show("Preencha todos os campos corretamente", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Livro livro = new Livro(tbxTitulo.Text, tbxAutor.Text);

            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            string sql = $"UPDATE livro SET titulo = '{livro.Titulo}', autor = '{livro.Autor}' WHERE id_livro = {dgvLivro.SelectedRows[0].Cells[0].Value}";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
            con.Close();
            MessageBox.Show("Livro atualizado com sucesso!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ExibirLivro();
            tbxTitulo.Clear();
            tbxAutor.Clear();
        }

        private void ExcluirLivro()
        {
            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            try
            {
            string sql = $"DELETE FROM livro WHERE id_livro = {dgvLivro.SelectedRows[0].Cells[0].Value}";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
            con.Close();
            MessageBox.Show("Livro excluído com sucesso!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Não é possível excluir este livro porque ele já está associado a um empréstimo!", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {
                con.Close();
                ExibirLivro();
                tbxTitulo.Clear();
                tbxAutor.Clear();
            }
        }

        //Eventos de Livro:
        private void btnInserirLivro_Click(object sender, EventArgs e)
        {
            InserirLivro();
        }

        private void btnExibirLivro_Click(object sender, EventArgs e)
        {
            ExibirLivro();
        }

        private void btnAtualizarLivro_Click(object sender, EventArgs e)
        {
            AtualizarLivro();
        }

        private void btnExcluirLivro_Click(object sender, EventArgs e)
        {
            ExcluirLivro();
        }


        //EMPRÉSTIMO:

        private void ExibirEmprestimo()
        {
            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();

            DataTable dt = new DataTable();

            string sql = $"SELECT e.id_emprestimo, a.nome AS aluno, l.titulo AS livro, e.data_emprestimo, e.data_devolucao FROM emprestimo e INNER JOIN aluno a ON a.id_aluno = e.id_aluno INNER JOIN livro l ON l.id_livro = e.id_livro ORDER BY e.id_emprestimo";
            using (NpgsqlDataAdapter adapt = new NpgsqlDataAdapter(sql, con))
            {
                adapt.Fill(dt);
            }

            dgvEmprestimo.DataSource = dt;
            con.Close();
        }

        private void InserirEmprestimo()
        {
            if (string.IsNullOrWhiteSpace(tbxCodAluno.Text) || string.IsNullOrWhiteSpace(tbxCodLivro.Text))
            {
                MessageBox.Show("Preencha todos os campos corretamente", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idAluno, idLivro;

            if (!int.TryParse(tbxCodAluno.Text, out idAluno))
            {
                MessageBox.Show("Insira um ID válido!", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (!int.TryParse(tbxCodLivro.Text, out idLivro))
            {
                MessageBox.Show("Insira um ID válido!", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if ((!int.TryParse(tbxCodAluno.Text, out idAluno) || (!int.TryParse(tbxCodLivro.Text, out idLivro))))
            {
                MessageBox.Show("Preencha somente com números", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Coverter os IDs (de aluno e livro) e o DateTime:
            DateTime dataEmprestimo = dtpEmprestimo.Value;
            DateTime dataDevolucao = dtpDevolucao.Value;

            Emprestimo emprestimo = new Emprestimo(idAluno, idLivro, dataEmprestimo, dataDevolucao);

            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);

            con.Open();
            string sql = $"INSERT INTO emprestimo(id_aluno, id_livro, data_emprestimo, data_devolucao) VALUES({idAluno}, {idLivro}, '{dataEmprestimo.ToString("yyyy-MM-dd")}', '{dataDevolucao.ToString("yyyy-MM-dd")}')";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
            con.Close();
            MessageBox.Show("Novo empréstimo realizado!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            con.Close();
            ExibirEmprestimo();
            tbxCodAluno.Clear();
            tbxCodLivro.Clear();
        }

        private void ExcluirEmprestimo()
        {
            ConexaoString stringConexao = new ConexaoString();
            string conexao = stringConexao.ConnString();
            NpgsqlConnection con = new NpgsqlConnection(conexao);
            con.Open();
                
            string sql = $"DELETE FROM emprestimo WHERE id_emprestimo = {dgvEmprestimo.SelectedRows[0].Cells[0].Value}";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Empréstimo excluído com sucesso!", "SUCESSO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ExibirEmprestimo();
            tbxCodAluno.Clear();
            tbxCodLivro.Clear();
            con.Close();
        }
        // Eventos de Empréstimo:
        private void btnInserirEmprestimo_Click(object sender, EventArgs e)
        {
            InserirEmprestimo();
        }

        private void btnExibirEmprestimo_Click(object sender, EventArgs e)
        {
            ExibirEmprestimo();
        }

        private void btnExcluirEmprestimo_Click(object sender, EventArgs e)
        {
            ExcluirEmprestimo();
        }
    }
}
