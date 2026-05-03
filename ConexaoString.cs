using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace v2Biblioteca
{
    internal class ConexaoString
    {
        private string serverName = "localhost";
        private string port = "5432";
        private string userName = "postgres";
        private string password = "SUA_SENHA";
        private string databaseName = "NOME_DO_SEU_BANCO";

        public string ConnString()
        {
            return $"Server = {serverName};Port = {port};Username = {userName};Password = {password};Database = {databaseName};";
        }
    }
}
