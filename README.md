# ProjetoSOLID – CRUD de Produtos e Compras

Aplicação de console em C# (.NET 8) com **arquitetura MVC**, princípios **SOLID** e persistência em **SQLite**.

## Funcionalidades
- CRUD de **Produto**
- CRUD de **Compra** (relação **n:n** com Produto, via tabela associativa `CompraProduto`)

## Como executar
```bash
dotnet run --project ProjetoSOLID            # usa SQLite (arquivo loja.db criado automaticamente)
dotnet run --project ProjetoSOLID -- --memoria   # usa repositórios em memória
```
O caminho do banco pode ser alterado com a variável de ambiente `PROJETOSOLID_DB`.

## Arquitetura (MVC)
| Camada | Pasta | Conteúdo |
|---|---|---|
| Model | `model/` | `Produto`, `Compra`, `ItemCompra`, `DadosCompra` |
| View | `view/` | Interfaces e implementações de console (menus, cadastros, exibição) |
| Controller | `controller/` | `ProdutoController`, `CompraController`, `MenuController` |
| Dados | `dados/` | `IRepository<T>` + implementações SQLite e em memória |

## Modelo de dados (n:n)
```
Produto (Id, Nome, Preco, Descricao)
Compra  (Id, Cliente, DataCompra)
CompraProduto (CompraId, ProdutoId, Quantidade, PrecoUnitario)   PK(CompraId, ProdutoId)
```
- Excluir uma compra remove seus itens (`ON DELETE CASCADE`).
- Produto vinculado a compras não pode ser excluído (`ON DELETE RESTRICT`).
- `PrecoUnitario` guarda o preço no momento da compra.

## SOLID
- **S** – cada classe tem uma responsabilidade: modelo valida regras, View faz E/S, Controller orquestra, Repositório persiste.
- **O** – novas opções de menu entram como `OpcaoMenu` sem alterar o laço de navegação; novas entidades reutilizam `IRepository<T>` e `ICadastroView<T>`.
- **L** – `ListaProdutos`/`SqliteProdutoRepository` (e os de compra) são intercambiáveis por `IRepository<T>`.
- **I** – interfaces pequenas e específicas: `IProdutoView`, `ICompraView`, `ICadastroView<T>`, `IEntradaView`, `IMenuView`, `IConexaoFactory`.
- **D** – controllers e repositórios dependem de abstrações; `Program` é o único ponto que instancia classes concretas.

## CI (GitHub Actions)
`.github/workflows/ci.yml` restaura, compila, publica, roda um teste de fumaça (cria o banco SQLite) e envia o artefato.
