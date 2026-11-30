using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, três defeitos relatados na mesma tela:
/// <list type="number">
/// <item>da QUINTA linha em diante a seleção pintava só as bordas, e Login e Cargo ficavam em
/// retângulos brancos — as quatro primeiras vêm do Designer, as demais são clonadas;</item>
/// <item>o minimizar e o maximizar acendiam PRETO sobre o cabeçalho laranja, porque a tela tinha
/// cópia própria do realce com a cor cravada;</item>
/// <item>"Novo Usuário" e "Excluir Usuário" quebravam em duas linhas, e anunciavam F6/F8 que a
/// tela não tratava.</item>
/// </list>
/// </summary>
public sealed class CadastroUsuarioLinhaEAcoesTests
{
    [Fact] // o clone não pode cravar o fundo: em Label ele é ambiente e tem de seguir o pai
    public void LinhaClonada_NaoCravaOFundoDoRotulo()
    {
        using Panel paiBranco = new() { BackColor = Color.White };
        using Label modelo = new() { Text = "APAULA" };
        paiBranco.Controls.Add(modelo);

        Label clone = Clonar(modelo, "profileRow9LoginLabel");

        using Panel linha = new() { BackColor = Color.FromArgb(253, 242, 240) };
        linha.Controls.Add(clone);

        Assert.Equal(linha.BackColor, clone.BackColor);
    }

    [Fact] // e o original do Designer se comporta assim — o clone só precisa não estragar
    public void RotuloDoDesigner_SegueOFundoDaLinha()
    {
        using Panel linha = new() { BackColor = Color.FromArgb(253, 242, 240) };
        using Label rotulo = new() { Text = "APAULA" };
        linha.Controls.Add(rotulo);

        Assert.Equal(linha.BackColor, rotulo.BackColor);
    }

    [Fact] // o realce dos botões de janela sai do helper, que deriva a cor do cabeçalho
    public void BotoesDeJanela_UsamOHelperEmVezDeCorCravada()
    {
        string fonte = Fonte();

        Assert.Contains("BarraDeTituloHelper.AplicarRealceDosBotoes(", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("ConfigureTitleButtonHover", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("Color.FromArgb(36, 46, 61)", fonte, StringComparison.Ordinal);
    }

    [Fact] // a tecla vai entre parênteses; a fileira de espaços quebrava o botão em duas linhas
    public void RotulosDasAcoes_LevamATeclaEntreParenteses()
    {
        string designer = FonteDesigner();

        Assert.Contains("\"Salvar Usuário (F5)\"", designer, StringComparison.Ordinal);
        Assert.Contains("\"Novo Usuário (F6)\"", designer, StringComparison.Ordinal);
        Assert.Contains("\"Excluir Usuário (F8)\"", designer, StringComparison.Ordinal);
        Assert.Contains("\"Salvar Alterações (F5)\"", Fonte(), StringComparison.Ordinal);
    }

    [Fact] // rótulo que anuncia tecla tem de ter tecla: F5, F6 e F8 passam a existir de verdade
    public void TeclasAnunciadas_ExistemDeVerdade()
    {
        string fonte = Fonte();

        Assert.Contains("ProcessCmdKey", fonte, StringComparison.Ordinal);
        Assert.Contains("case Keys.F5 when salvarButton.Visible", fonte, StringComparison.Ordinal);
        Assert.Contains("case Keys.F6 when novoButton.Visible", fonte, StringComparison.Ordinal);
        Assert.Contains("case Keys.F8 when excluirButton.Visible", fonte, StringComparison.Ordinal);
    }

    /// <summary>
    /// Chama o <c>ClonarRotulo</c> DA TELA, por reflexão.
    /// <para>
    /// Reproduzir o clone aqui dentro seria um teste que repete a própria lógica que deveria
    /// vigiar: se alguém voltar a cravar o BackColor no método real, uma cópia local continuaria
    /// verde e concordaria com o defeito.
    /// </para>
    /// </summary>
    private static Label Clonar(Label modelo, string nome)
    {
        MethodInfo metodo = typeof(FugaPET_HML.Tela.Cadastro.CadastroUsuarioForm)
            .GetMethod("ClonarRotulo", BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException("ClonarRotulo não encontrado na tela.");

        return (Label)metodo.Invoke(null, [modelo, nome])!;
    }

    private static string Fonte() => Ler("CadastroUsuarioForm.cs");

    private static string FonteDesigner() => Ler("CadastroUsuarioForm.Designer.cs");

    private static string Ler(string arquivo)
    {
        string dir = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(dir) && !File.Exists(Path.Combine(dir, "FugaPET_HML.csproj")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }
        return File.ReadAllText(Path.Combine(dir, "Tela", "Cadastro", arquivo));
    }
}
