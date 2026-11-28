using System.Text.RegularExpressions;
using Livraria.Data;
using Livraria.Models;

namespace Livraria.Pages;

public partial class FormularioPage : ContentPage
{
    private static readonly Regex PadraoEmail = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    private readonly Livro _livro;

    public FormularioPage(Livro? livro)
    {
        InitializeComponent();

        _livro = livro ?? new Livro();
        var editando = livro is not null;

        Title = editando ? "Editar livro" : "Novo livro";
        BotaoExcluir.IsVisible = editando;

        CampoTitulo.Text = _livro.Titulo;
        CampoAutor.Text = _livro.Autor;
        CampoEmail.Text = _livro.EmailAutor;
        CampoIsbn.Text = _livro.Isbn;
    }

    private static string Limpar(string? texto) =>
        Regex.Replace((texto ?? "").Trim(), @"\s+", " ");

    private async void Salvar_Clicked(object? sender, EventArgs e)
    {
        var titulo = Limpar(CampoTitulo.Text);
        var autor = Limpar(CampoAutor.Text);
        var email = (CampoEmail.Text ?? "").Trim();
        var isbn = new string((CampoIsbn.Text ?? "")
            .Where(c => char.IsDigit(c) || c == 'X' || c == 'x')
            .ToArray()).ToUpperInvariant();

        if (titulo.Length == 0)
        {
            Erro.Text = "Informe o nome do livro.";
            return;
        }

        if (autor.Length == 0)
        {
            Erro.Text = "Informe o nome do autor.";
            return;
        }

        if (!PadraoEmail.IsMatch(email))
        {
            Erro.Text = "Informe um e-mail válido para o autor.";
            return;
        }

        if (isbn.Length != 10 && isbn.Length != 13)
        {
            Erro.Text = "O ISBN precisa ter 10 ou 13 dígitos.";
            return;
        }

        _livro.Titulo = titulo;
        _livro.Autor = autor;
        _livro.EmailAutor = email;
        _livro.Isbn = isbn;

        await LivroRepositorio.Instancia.Salvar(_livro);
        await Navigation.PopAsync();
    }

    private async void Excluir_Clicked(object? sender, EventArgs e)
    {
        var confirmou = await DisplayAlert("Excluir", $"Excluir \"{_livro.Titulo}\"?", "Excluir", "Cancelar");
        if (!confirmou) return;

        await LivroRepositorio.Instancia.Excluir(_livro);
        await Navigation.PopAsync();
    }
}
