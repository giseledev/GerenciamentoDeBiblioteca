using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace v2Biblioteca
{
    internal class Emprestimo
    {
        private int idAluno;
        private int idLivro;
        private DateTime dataEmprestimo;
        private DateTime dataDevolucao;

        public Emprestimo(int idAluno, int idLivro, DateTime dataEmprestimo, DateTime dataDevolucao)
        {
            this.IdAluno = idAluno;
            this.IdLivro = idLivro;
            this.DataEmprestimo = dataEmprestimo;
            this.DataDevolucao = dataDevolucao;
        }

        public int IdAluno { get => idAluno; set => idAluno = value; }
        public int IdLivro { get => idLivro; set => idLivro = value; }
        public DateTime DataEmprestimo { get => dataEmprestimo; set => dataEmprestimo = value; }
        public DateTime DataDevolucao { get => dataDevolucao; set => dataDevolucao = value; }
    }
}
