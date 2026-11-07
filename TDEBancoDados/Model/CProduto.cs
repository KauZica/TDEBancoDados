
using SQLite;

namespace SQLApp.Model
{
    public class CProduto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nome { get; set; }

        public string Tipo { get; set; }

        public double Preco { get; set; }

        public int Estoque { get; set; }
    }
}
