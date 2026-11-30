namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, a pedido do usuário: Consumo de Matéria-Prima, Consumo de Químicos e Produto
/// Semi-Acabado saem da tela de Processo de Produção, porque quem as chama é o Controle de
/// Apontamentos, já com a OP do contexto.
/// <para>
/// As TELAS continuam existindo e funcionando — o que sai é a porta de entrada. Por isso o teste
/// cobra as duas coisas: nenhum caminho na tela de Produção, e o caminho do Apontamentos intacto.
/// </para>
/// </summary>
public sealed class ProcessoProducaoTresCardsRemovidosTests
{
    [Fact] // os cards não existem mais, nem no Designer nem no código da tela
    public void OsTresCards_SairamDaTelaDeProducao()
    {
        string designer = Ler("Tela", "ProcessoProducaoForm.Designer.cs");
        string form = Ler("Tela", "ProcessoProducaoForm.cs");

        foreach (string card in new[]
                 {
                     "processoConsumoMaterialCard",
                     "processoConsumoQuimicosCard",
                     "processoSemiAcabadoCard",
                 })
        {
            Assert.DoesNotContain(card, designer, StringComparison.Ordinal);
            Assert.DoesNotContain(card, form, StringComparison.Ordinal);
        }
    }

    [Fact] // a porta pelo TECLADO também sai: sem isto a remoção seria só aparente
    public void NenhumaTecla_AbreMaisAsTresTelasPelaTelaDeProducao()
    {
        string painel = Ler("Tela", "PainelInicialForm.cs");

        // O que tem de sumir é o DESTINO, não a tecla: F2, F3 e F4 continuam existindo — passaram a
        // abrir Produto Acabado, Ordens e Apontamentos, porque os cinco módulos restantes ocupam
        // F1..F5 sem lacuna (GATE 077).
        Assert.DoesNotContain("OpenProcessoConsumoMaterialAsync", painel, StringComparison.Ordinal);
        Assert.DoesNotContain("OpenProcessoSemiAcabadoAsync", painel, StringComparison.Ordinal);

        foreach (string tecla in new[] { "F1", "F2", "F3", "F4" })
        {
            Assert.Contains(
                $"e.KeyCode == Keys.{tecla} && _currentContentView == _processoProducaoForm",
                painel,
                StringComparison.Ordinal);
        }

        // e as teclas que sobravam das portas antigas não ficaram penduradas
        foreach (string tecla in new[] { "F5", "F6", "F7", "F8" })
        {
            Assert.DoesNotContain(
                $"e.KeyCode == Keys.{tecla} && _currentContentView == _processoProducaoForm",
                painel,
                StringComparison.Ordinal);
        }
    }

    [Fact] // nada de porta falsa: os eventos e os métodos que ninguém mais chama saíram junto
    public void NaoSobrouCaminhoMortoNoPainelInicial()
    {
        string painel = Ler("Tela", "PainelInicialForm.cs");
        string form = Ler("Tela", "ProcessoProducaoForm.cs");

        Assert.DoesNotContain("ProcessoConsumoMaterialRequested", form, StringComparison.Ordinal);
        Assert.DoesNotContain("ProcessoConsumoQuimicosRequested", form, StringComparison.Ordinal);
        Assert.DoesNotContain("ProcessoSemiAcabadoRequested", form, StringComparison.Ordinal);

        Assert.DoesNotContain("OpenProcessoConsumoMaterialAsync", painel, StringComparison.Ordinal);
        Assert.DoesNotContain("OpenProcessoSemiAcabadoAsync", painel, StringComparison.Ordinal);
    }

    [Fact] // E AS TELAS CONTINUAM VIVAS: o Apontamentos as abre, já com o contexto da OP
    public void AsTresTelas_ContinuamSendoAbertasPeloApontamentos()
    {
        string apontamentos = Ler("Tela", "Processo", "ProcessoControleApontamentosForm.cs");

        // o Consumo abre nos DOIS modos, pelo mesmo caminho: quem escolhe e o TipoProcesso do contexto
        Assert.Contains("ProcessoConsumoMaterialForm form = new(modo, contexto);", apontamentos, StringComparison.Ordinal);
        Assert.Contains("ProcessoSemiAcabadoForm form = new(contexto);", apontamentos, StringComparison.Ordinal);
    }

    [Fact] // e os arquivos das telas não foram apagados
    public void OsArquivosDasTresTelas_ContinuamNoProjeto()
    {
        foreach (string arquivo in new[] { "ProcessoConsumoMaterialForm.cs", "ProcessoSemiAcabadoForm.cs" })
        {
            Assert.True(
                File.Exists(Path.Combine(Raiz(), "Tela", "Processo", arquivo)),
                $"a tela {arquivo} nao pode ter sido apagada: ela e aberta pelo Apontamentos");
        }
    }

    private static string Ler(params string[] partes)
        => File.ReadAllText(Path.Combine(Raiz(), Path.Combine(partes)));

    private static string Raiz()
    {
        string dir = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(dir) && !File.Exists(Path.Combine(dir, "FugaPET_HML.csproj")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }
        return dir;
    }
}
