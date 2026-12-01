using System.Text.RegularExpressions;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 01/12/2026, a pedido do usuário: "alinhe os botões da tela de cadastro de setor, deixe no padrão
/// da tela de cadastro de usuário, no card central".
/// <para>
/// As ações moravam EMPILHADAS no cartão de resumo, uma embaixo da outra e ocupando a largura
/// inteira dele. Descem para o rodapé do cartão de DADOS, na mesma faixa de quatro colunas do
/// Cadastro de Usuário e do Perfil de Acesso, e o cartão da direita fica só com a informação do
/// setor.
/// </para>
/// </summary>
public sealed class SetorAcoesNoCartaoTests
{
    private static readonly string[] Acoes = ["salvarButton", "BtnEditar", "excluirButton"];

    [Fact] // as três ações pertencem ao cartão de dados, não ao de resumo
    public void Acoes_MoramNoCartaoDeDados()
    {
        string designer = Fonte("SetorForm.Designer.cs");

        foreach (string botao in Acoes)
        {
            Assert.Contains($"detailsCard.Controls.Add({botao});", designer, StringComparison.Ordinal);
            Assert.DoesNotContain($"summaryCard.Controls.Add({botao});", designer, StringComparison.Ordinal);
        }
    }

    [Fact] // o cartão da direita não posiciona mais botão nenhum
    public void CartaoDeResumo_NaoPosicionaMaisAcoes()
    {
        string layout = Bloco(Fonte("SetorForm.cs"), "private void LayoutSummaryCard()");

        foreach (string botao in Acoes)
        {
            Assert.DoesNotContain(botao, layout, StringComparison.Ordinal);
        }
    }

    [Fact] // só os botões VISÍVEIS dividem a faixa, senão sobra buraco do tamanho do que sumiu
    public void BarraDeAcoes_ContaApenasOsBotoesVisiveis()
    {
        string layout = Bloco(Fonte("SetorForm.cs"), "private void LayoutDetailsCard()");

        foreach (string botao in Acoes)
        {
            Assert.Contains($"if ({botao}.Visible)", layout, StringComparison.Ordinal);
        }

        Assert.Contains("acoes.Count", layout, StringComparison.Ordinal);
    }

    [Fact] // a faixa reserva QUATRO colunas, senão dois botões esticam e ocupam meia tela
    public void BarraDeAcoes_ReservaEspacoParaQuatro()
    {
        string layout = Bloco(Fonte("SetorForm.cs"), "private void LayoutDetailsCard()");

        Assert.Contains("const int ColunasDaFaixa = 4;", layout, StringComparison.Ordinal);
        Assert.Contains("(ColunasDaFaixa - 1))) / ColunasDaFaixa", layout, StringComparison.Ordinal);

        // A largura não pode voltar a depender de quantos botões estão visíveis.
        Assert.DoesNotContain("/ acoes.Count", layout, StringComparison.Ordinal);
    }

    /// <summary>
    /// Trocar de modo muda QUAIS botões aparecem, e a faixa é calculada sobre os visíveis. Sem
    /// refazer o layout, eles ficariam onde o modo anterior os deixou — que é o defeito que a tela
    /// de Perfil de Acesso já teve.
    /// </summary>
    [Fact]
    public void TrocaDeModo_RefazABarraDeAcoes()
    {
        string metodo = Bloco(Fonte("SetorForm.cs"), "private void AtualizarBotoesAcao(");

        Assert.Contains("LayoutDetailsCard();", metodo, StringComparison.Ordinal);
    }

    /// <summary>
    /// A medida do botão sai IGUAL à das telas irmãs: mesma conta, mesma folga, mesmas quatro
    /// colunas. É isso que o usuário quer dizer com "no padrão da tela de cadastro de usuário" —
    /// e comparar as contas é o que prova, já que a largura final depende do tamanho do cartão.
    /// </summary>
    [Fact]
    public void AContaDaLargura_EAMesmaDoPerfilDeAcesso()
    {
        string setor = Bloco(Fonte("SetorForm.cs"), "private void LayoutDetailsCard()");
        string perfil = Bloco(Fonte("PerfilAcessoForm.cs"), "private void LayoutDetailsCard()");

        const string conta =
            "int larguraDaAcao = Math.Max(90, (cardInnerWidth - (folgaDaAcao * (ColunasDaFaixa - 1))) / ColunasDaFaixa);";

        Assert.Contains(conta, setor, StringComparison.Ordinal);
        Assert.Contains(conta, perfil, StringComparison.Ordinal);
    }

    /// <summary>
    /// O RÓTULO NO MESMO FORMATO DA TELA DE REFERÊNCIA.
    /// <para>
    /// 01/12/2026: depois de mover os botões, o usuário mandou o print do Perfil de Acesso e disse
    /// "a tela do setor não está". Faltava isto: o Setor empurrava a tecla para a direita com uma
    /// fileira de espaços — sobra de quando o botão ocupava a largura inteira do cartão de resumo.
    /// Num botão de um quarto da largura, aquilo vira texto cortado no meio.
    /// </para>
    /// </summary>
    [Fact]
    public void Rotulos_AnunciamATeclaEntreParenteses()
    {
        string designer = Fonte("SetorForm.Designer.cs");
        string form = Fonte("SetorForm.cs");

        Assert.Contains("\"Salvar Setor (F5)\"", designer, StringComparison.Ordinal);
        Assert.Contains("\"Salvar Alterações (F6)\"", designer, StringComparison.Ordinal);
        Assert.Contains("\"Inativar Setor (F8)\"", designer, StringComparison.Ordinal);
        Assert.Contains("\"Reativar Setor (F8)\"", form, StringComparison.Ordinal);

        // E a fileira de espaços não pode voltar por nenhum dos dois arquivos.
        Regex espacos = new("\\.Text = \"[^\"]*  +F\\d\"");
        Assert.DoesNotMatch(espacos, designer);
        Assert.DoesNotMatch(espacos, form);
    }

    /// <summary>Trecho da fonte a partir da assinatura até a próxima declaração de membro.</summary>
    private static string Bloco(string fonte, string assinatura)
    {
        int inicio = fonte.IndexOf(assinatura, StringComparison.Ordinal);
        Assert.True(inicio >= 0, $"Metodo nao encontrado: {assinatura}");

        int proximo = fonte.IndexOf("\n    private ", inicio + assinatura.Length, StringComparison.Ordinal);
        return proximo > inicio ? fonte[inicio..proximo] : fonte[inicio..];
    }

    private static string Fonte(string arquivo)
    {
        string dir = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(dir) && !File.Exists(Path.Combine(dir, "FugaPET_HML.csproj")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }

        return File.ReadAllText(Path.Combine(dir, "Tela", "Cadastro", arquivo));
    }
}
