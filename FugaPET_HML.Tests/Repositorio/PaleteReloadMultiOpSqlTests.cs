namespace FugaPET_HML.Tests.Repositorio;

/// <summary>
/// 30/11/2026: a releitura dos paletes por ordem de produção recortava os ITENS do palete, em vez de
/// usar a OP apenas para escolher QUAIS paletes trazer.
/// <para>
/// Medido no QAS110 com o palete 4 (7 caixas da OP 1000452 + 3 da OP 1000453), contra o banco real:
/// a consulta antiga devolvia 7 linhas filtrando por 1000452 e 3 filtrando por 1000453; a nova
/// devolve 10 nos dois casos, e 0 para uma OP que não participa do palete. O palete foi ao SAP
/// completo — o pedido gravado tem as 10 HUs —, mas a tela passava a mostrar 7 depois da releitura.
/// </para>
/// <para>
/// Estes são testes de FONTE: as duas consultas vivem como constantes SQL e só o banco as executa.
/// A prova semântica foi feita contra o banco do QAS110 e está descrita acima; aqui o que se guarda
/// é a forma da consulta, para que o recorte por item não volte sem alguém notar.
/// </para>
/// </summary>
public sealed class PaleteReloadMultiOpSqlTests
{
    [Fact] // a OP escolhe o PALETE (EXISTS correlacionado), não a linha do item
    public void ReloadPorOrdem_UsaExistsNoPalete_NaoFiltraALinhaDoItem()
    {
        string sql = ConsultaPorOrdem();

        Assert.Contains("EXISTS (", sql, StringComparison.Ordinal);
        Assert.Contains("i2.codigo_hu_palete = h.codigo_hu_palete", sql, StringComparison.Ordinal);
        Assert.Contains("c2.numero_ordem_producao = $1", sql, StringComparison.Ordinal);
    }

    [Fact] // o recorte antigo não pode voltar: ele cortava o palete multi-OP pela metade
    public void ReloadPorOrdem_NaoRecortaItensPelaOpDaCaixa()
    {
        string sql = ConsultaPorOrdem();

        Assert.DoesNotContain("WHERE c.numero_ordem_producao = $1", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("AND c.numero_ordem_producao = $1", sql, StringComparison.Ordinal);
    }

    [Fact] // o terminal continua filtrando o cabeçalho, como antes
    public void ReloadPorOrdem_PreservaOFiltroOpcionalDeTerminal()
        => Assert.Contains("($2::text IS NULL OR h.terminal = $2)", ConsultaPorOrdem(), StringComparison.Ordinal);

    [Fact] // a releitura por TERMINAL nunca teve filtro de OP e continua sem
    public void ReloadPorTerminal_NaoGanhouFiltroDeOrdem()
    {
        string sql = ConsultaPorTerminal();

        Assert.Contains("WHERE h.terminal = $1", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("numero_ordem_producao = $", sql, StringComparison.Ordinal);
    }

    private static string ConsultaPorOrdem()
        => Bloco("LerComposicaoPaletesLocaisPorOrdemAsync");

    private static string ConsultaPorTerminal()
        => Bloco("LerComposicaoPaletesLocaisPorTerminalAsync");

    /// <summary>Trecho da fonte a partir do método indicado até o fim da constante SQL dele.</summary>
    private static string Bloco(string metodo)
    {
        string fonte = LerProjeto("AcessoDados", "Repositorio", "ProdutoAcabadoPipeline045NpgsqlExecutor.cs");

        int inicio = fonte.IndexOf(metodo, StringComparison.Ordinal);
        Assert.True(inicio >= 0, $"Método não encontrado na fonte: {metodo}");

        int abre = fonte.IndexOf("const string sql = \"\"\"", inicio, StringComparison.Ordinal);
        Assert.True(abre > inicio, $"Constante SQL não encontrada depois de {metodo}");

        int fecha = fonte.IndexOf("\"\"\";", abre, StringComparison.Ordinal);
        Assert.True(fecha > abre, $"Fim da constante SQL não encontrado em {metodo}");

        return fonte[abre..fecha];
    }

    private static string LerProjeto(params string[] partes)
    {
        string dir = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(dir) && !File.Exists(Path.Combine(dir, "FugaPET_HML.csproj")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }
        return File.ReadAllText(Path.Combine(dir, Path.Combine(partes)));
    }
}
