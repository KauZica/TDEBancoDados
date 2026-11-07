
using SQLite;

namespace SQLApp.Model
{
    public class CItemCompra
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int CodigoProduto { get; set; }

        public int CodigoCompra { get; set; }

        public int Quantidade { get; set; }

        public double ValorParcial { get; set; }
    }
}
