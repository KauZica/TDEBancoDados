
using System;
using System.Collections.Generic;
using System.Text;

using SQLite;

namespace SQLApp.Model
{
    public class CCliente
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nome { get; set; }

        public string RG { get; set; }

        public string Telefone { get; set; }
    }
}
