using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using FugaPET_HML.Tela.Comum;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, relatado pelo usuário: "segue print da tela de cadastro de setor, quero nesse
/// padrão, a nossa ficou bem diferente... o cabeçalho deveria ser padrão nas nossas telas, não sei
/// porque eles mudam".
/// <para>
/// CAUSA: o padrão JÁ EXISTE num lugar só desde o GATE 127A — <see cref="IdentidadeVisualFugaPet"/>
/// troca o branding antigo Fuga Couros pelo logo FugaPET branco e leva o divisor a branco. As telas
/// de cadastro o chamam; a de Controle de Apontamentos nunca chamou, e por isso exibia a marca
/// antiga. Não faltava um recurso novo: faltava a chamada.
/// </para>
/// <para>
/// O ícone do título é outra coisa: é o assunto da tela, um por tela. O que o padrão exige dele é a
/// VERSÃO BRANCA, que é como o Setor mostra o seu — e o do Apontamentos vinha na versão vermelha.
/// </para>
/// </summary>
public sealed class CabecalhoLogoCompartilhadoTests
{
    /// <summary>
    /// A prova é no CONTROLE, não no fonte: o helper carimba a Tag justamente para que dê para
    /// medir que o logo trocado é o dele. Auditar a chamada diria que a linha existe, não que o
    /// cabeçalho mudou.
    /// </summary>
    [Fact]
    public void Apontamentos_RecebeAIdentidadeFugaPetNoLogo()
    {
        using FugaPET_HML.Tela.Processo.ProcessoControleApontamentosForm form = new();
        PictureBox logo = Caixa(form, "companyLogoPictureBox");

        Assert.Equal(IdentidadeVisualFugaPet.TagLogo, logo.Tag);
    }

    /// <summary>E mostra o MESMO logo que a tela de Setor, que o usuário apontou como referência.</summary>
    [Fact]
    public void Apontamentos_MostraOMesmoLogoQueOSetor()
    {
        using FugaPET_HML.Tela.Cadastro.SetorForm setor = new();
        using FugaPET_HML.Tela.Processo.ProcessoControleApontamentosForm apontamentos = new();

        Assert.Equal(
            Bytes(Caixa(setor, "companyLogoPictureBox").Image!),
            Bytes(Caixa(apontamentos, "companyLogoPictureBox").Image!));
    }

    /// <summary>O divisor também é do padrão: branco, como nas telas de cadastro.</summary>
    [Fact]
    public void Apontamentos_TemODivisorBrancoComoOSetor()
    {
        using FugaPET_HML.Tela.Cadastro.SetorForm setor = new();
        using FugaPET_HML.Tela.Processo.ProcessoControleApontamentosForm apontamentos = new();

        Assert.Equal(
            Rotulo(setor, "headerDividerLabel").BackColor.ToArgb(),
            Rotulo(apontamentos, "headerDividerLabel").BackColor.ToArgb());
    }

    /// <summary>
    /// O ícone do título passa a ser a versão BRANCA. A vermelha (production_title_icon) é a dos
    /// cartões, e era ela que aparecia como um quadrado vermelho no meio de um cabeçalho laranja.
    /// </summary>
    [Fact]
    public void Apontamentos_UsaOIconeDeTituloBranco()
    {
        using FugaPET_HML.Tela.Processo.ProcessoControleApontamentosForm form = new();

        Assert.Equal(
            Bytes(FugaPET_HML.Properties.Resources.clipboard_white),
            Bytes(Caixa(form, "headerTitleIconPictureBox").Image!));
    }

    /// <summary>
    /// A cópia privada do ícone não pode voltar: enquanto o .resx da tela mandar nele, basta alguém
    /// reabrir a tela no Designer para o vermelho reaparecer.
    /// </summary>
    [Fact]
    public void Apontamentos_NaoBuscaMaisOIconeDoProprioResx()
    {
        string designer = File.ReadAllText(Path.Combine(
            RaizProjeto(), "Tela", "Processo", "ProcessoControleApontamentosForm.Designer.cs"));

        Assert.DoesNotContain("resources.GetObject(\"headerTitleIconPictureBox.Image\")", designer, StringComparison.Ordinal);
    }

    private static PictureBox Caixa(Control raiz, string nome)
        => Varrer(raiz).OfType<PictureBox>().Single(p => p.Name == nome);

    private static Label Rotulo(Control raiz, string nome)
        => Varrer(raiz).OfType<Label>().Single(l => l.Name == nome);

    private static byte[] Bytes(Image imagem)
    {
        using MemoryStream memoria = new();
        imagem.Save(memoria, ImageFormat.Png);
        return memoria.ToArray();
    }

    private static IEnumerable<Control> Varrer(Control raiz)
    {
        foreach (Control filho in raiz.Controls)
        {
            yield return filho;

            foreach (Control neto in Varrer(filho))
            {
                yield return neto;
            }
        }
    }

    private static string RaizProjeto()
    {
        string dir = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(dir) && !File.Exists(Path.Combine(dir, "FugaPET_HML.csproj")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }

        return dir;
    }
}
