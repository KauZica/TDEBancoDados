
using SQLite;

namespace SQLApp.Model
{
    public class CCompra
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime DataCompra { get; set; }

        public double ValorTotal { get; set; }

        public int CodigoCliente { get; set; }
    }
}
