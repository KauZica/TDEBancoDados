
using SQLite;

namespace SQLApp.Dados
{
    public class BancoDados
    {
        public static SQLiteAsyncConnection Conexao()
        {
            const string nomeBanco = "TDEBancoDados.db3";

            string caminho = Path.Combine(
                FileSystem.AppDataDirectory,
                nomeBanco);

            return new SQLiteAsyncConnection(caminho);
        }
    }
}
