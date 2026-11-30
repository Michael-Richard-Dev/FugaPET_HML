namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, a pedido do usuário: o "Duplicar" sai da tela de Perfis de Acesso, as ações descem
/// para o rodapé do cartão de DADOS (como no Cadastro de Usuário) e o cartão da direita fica só
/// com o resumo do perfil.
/// </summary>
public sealed class PerfilAcessoAcoesNoCartaoTests
{
    [Fact] // o Duplicar não pode voltar por nenhum caminho — nem botão, nem painel, nem ícone
    public void Duplicar_NaoExisteMaisNaTela()
    {
        // Só o CÓDIGO conta: o comentário que explica por que o botão saiu cita o nome dele, e
        // comentário nenhum põe botão de volta na tela.
        string designer = SemComentarios(Fonte("PerfilAcessoForm.Designer.cs"));
        string form = SemComentarios(Fonte("PerfilAcessoForm.cs"));

        Assert.DoesNotContain("duplicar", designer, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("duplicar", form, StringComparison.OrdinalIgnoreCase);
    }

    private static string SemComentarios(string fonte)
        => string.Join(
            '\n',
            fonte.Split('\n').Where(l => !l.TrimStart().StartsWith("//", StringComparison.Ordinal)));

    [Fact] // as três ações pertencem ao cartão de dados, não ao de resumo
    public void Acoes_MoramNoCartaoDeDados()
    {
        string designer = Fonte("PerfilAcessoForm.Designer.cs");

        foreach (string botao in new[] { "salvarButton", "novoButton", "excluirButton" })
        {
            Assert.Contains($"detailsCard.Controls.Add({botao});", designer, StringComparison.Ordinal);
            Assert.DoesNotContain($"summaryCard.Controls.Add({botao});", designer, StringComparison.Ordinal);
        }
    }

    [Fact] // o cartão da direita não posiciona mais botão nenhum
    public void CartaoDeResumo_NaoPosicionaMaisAcoes()
    {
        string layout = Bloco(Fonte("PerfilAcessoForm.cs"), "private void LayoutSummaryCard()");

        foreach (string botao in new[] { "salvarButton", "novoButton", "excluirButton" })
        {
            Assert.DoesNotContain(botao, layout, StringComparison.Ordinal);
        }
    }

    [Fact] // só os botões VISÍVEIS dividem a faixa, senão sobra buraco do tamanho do que sumiu
    public void BarraDeAcoes_ContaApenasOsBotoesVisiveis()
    {
        string layout = Bloco(Fonte("PerfilAcessoForm.cs"), "private void LayoutDetailsCard()");

        Assert.Contains("if (salvarButton.Visible)", layout, StringComparison.Ordinal);
        Assert.Contains("if (novoButton.Visible)", layout, StringComparison.Ordinal);
        Assert.Contains("if (excluirButton.Visible)", layout, StringComparison.Ordinal);
        Assert.Contains("acoes.Count", layout, StringComparison.Ordinal);
    }

    [Fact] // trocar de modo refaz a faixa; sem isto os botões ficam onde estavam
    public void TrocaDeModo_RefazABarraDeAcoes()
    {
        string metodo = Bloco(Fonte("PerfilAcessoForm.cs"), "private void AtualizarBotoesAcao(");

        Assert.Contains("LayoutDetailsCard();", metodo, StringComparison.Ordinal);
    }

    /// <summary>Trecho da fonte a partir da assinatura até a próxima declaração de membro.</summary>
    private static string Bloco(string fonte, string assinatura)
    {
        int inicio = fonte.IndexOf(assinatura, StringComparison.Ordinal);
        Assert.True(inicio >= 0, $"Método não encontrado: {assinatura}");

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
