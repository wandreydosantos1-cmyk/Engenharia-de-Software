using CadastroProdutos.Models;
namespace CadastroProdutos.Services;
public class ProdutoService
{
    private readonly Dictionary<int, Produto> _produtos = new();

    public IEnumerable<Produto> Listar()
    {
        return _produtos.Values.ToList();
    }

    public Produto? BuscarPorCodigo(int codigo)
    {
        return _produtos.GetValueOrDefault(codigo);
    }

    public bool Adicionar(Produto produto)
    {
        if (_produtos.ContainsKey(produto.Codigo))
            return false;

        _produtos.Add(produto.Codigo, produto);
        return true;
    }

    public bool Atualizar(int codigo, Produto produto)
    {
        if (!_produtos.ContainsKey(codigo))
            return false;

        produto.Codigo = codigo;
        _produtos[codigo] = produto;
        return true;
    }

    public bool Excluir(int codigo)
    {
        return _produtos.Remove(codigo);
    }
}