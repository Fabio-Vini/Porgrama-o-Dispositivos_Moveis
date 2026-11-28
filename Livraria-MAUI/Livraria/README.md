# Livraria

Prova final de CBTPRDM: cadastro de livros em .NET MAUI com SQLite.

Dupla: Aluno 1 e Aluno 2 (trocar o texto em `Pages/ListaPage.xaml`, no rodapé).

## Recursos

- Cadastro com nome do livro, nome do autor, e-mail do autor e ISBN
- Listar, criar, editar (toque no livro) e excluir
- Dados salvos em SQLite (`livraria.db3`, na pasta de dados do app)
- Botão "Mostrar minha localização" com latitude e longitude

## Como rodar

1. Visual Studio 2022 com a carga de trabalho **Desenvolvimento para dispositivos móveis com .NET (MAUI)**.
2. Abrir `Livraria.csproj`, escolher um emulador Android ou um celular com depuração USB e executar.
3. No emulador, definir a posição em `... > Location` (Extended Controls) antes de usar o botão de localização.
