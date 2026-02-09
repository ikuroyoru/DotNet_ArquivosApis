using DotNet_ArquivosApis;
using System.Text.Json;

using (HttpClient client = new HttpClient())
{
    try
    {
        // pega dados da api
        var resposta = await client.GetAsync("https://www.cheapshark.com/api/1.0/deals");
        // converte resposta para string
        var json = await resposta.Content.ReadAsStringAsync();
        // desserializa string para lista de objetos
        var produtos = JsonSerializer.Deserialize<List<ProdutoResposta>>(json);

        if (produtos == null)
        {
            Console.WriteLine("No products found.");
            return;
        }

        int qtdPromocoes = 0;

        foreach (var produto in produtos)
        {
            Console.WriteLine($"Produto: {produto.title}");
            Console.WriteLine($"Preço normal: {produto.normalPrice}");
            Console.WriteLine($"Preço promocional: {produto.salePrice}");
            Console.WriteLine($"Desconto: {produto.savings} %\n");

            qtdPromocoes++;
        }

        Console.WriteLine($"Total de jogos em promocao: {qtdPromocoes}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }

    Console.ReadKey();
}
