using Livraria.Models;
using SQLite;

namespace Livraria.Data;

public class LivroRepositorio
{
    public static readonly LivroRepositorio Instancia = new();

    private SQLiteAsyncConnection? _conexao;

    private async Task<SQLiteAsyncConnection> Conectar()
    {
        if (_conexao is not null) return _conexao;

        var caminho = Path.Combine(FileSystem.AppDataDirectory, "livraria.db3");
        _conexao = new SQLiteAsyncConnection(caminho);
        await _conexao.CreateTableAsync<Livro>();
        return _conexao;
    }

    public async Task<List<Livro>> Listar()
    {
        var conexao = await Conectar();
        return await conexao.Table<Livro>().OrderBy(l => l.Titulo).ToListAsync();
    }

    public async Task Salvar(Livro livro)
    {
        var conexao = await Conectar();
        if (livro.Id == 0)
            await conexao.InsertAsync(livro);
        else
            await conexao.UpdateAsync(livro);
    }

    public async Task Excluir(Livro livro)
    {
        var conexao = await Conectar();
        await conexao.DeleteAsync(livro);
    }
}
