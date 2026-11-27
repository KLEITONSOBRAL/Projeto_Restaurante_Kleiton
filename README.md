# Sistema de Pedidos para Restaurante

## Executar

Requisitos: .NET 8 SDK e acesso ao NuGet na primeira restauração. Abra ProjetoMVC.csproj no Visual Studio 2022 (com ASP.NET e desenvolvimento Web) e execute com Ctrl+F5, ou abra um terminal nesta pasta:

    dotnet restore
    dotnet run

Acesse http://localhost:5080. O banco SQLite restaurante.db é criado automaticamente pela migration Inicial.

Para aplicar migrations manualmente, se necessário:

    dotnet tool restore
    dotnet ef database update

## Utilização

1. Cadastre uma categoria, por exemplo Lanches.
2. Cadastre um produto nessa categoria, por exemplo Hambúrguer por 20,00 (use ponto no campo numérico se necessário).
3. Cadastre um cliente.
4. Crie um pedido para o cliente e abra Detalhes / Itens.
5. Adicione duas unidades do Hambúrguer. O total esperado é R$ 40,00.
6. Edite a quantidade para três unidades. O total esperado é R$ 60,00.
7. Remova o item. O total esperado é R$ 0,00.

## Regras

O total é recalculado a cada inclusão, edição ou remoção de item. Quantidades e preços devem ser positivos. O preço registrado no item é preservado quando o preço do cardápio muda. Categorias, clientes e produtos vinculados não podem ser excluídos. Ao excluir um pedido, seus itens também são removidos.

A arquitetura utiliza controllers, services, repositories genéricos, EF Core e SQLite, com interfaces registradas por injeção de dependência. As telas Razor utilizam Bootstrap local.
