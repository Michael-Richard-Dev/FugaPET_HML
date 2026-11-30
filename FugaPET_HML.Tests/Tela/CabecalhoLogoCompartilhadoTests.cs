using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, relatado pelo usuário na tela de Controle de Apontamentos: "o cabeçalho não está no
/// padrão com logos".
/// <para>
/// CAUSA: cada tela guardava a SUA PRÓPRIA cópia do logo e do ícone do título, embutida no .resx.
/// A do Apontamentos era antiga — trazia a marca FUGA COUROS, e não a do FugaPET que o resto do
/// sistema usa. Nenhuma linha de código estava errada; o que estava errado era haver cópia.
/// </para>
/// <para>
/// A correção aponta as duas imagens para o recurso COMPARTILHADO, como o Produto Acabado já fazia.
/// O teste compara os BYTES da imagem que o controle carrega com os do recurso: dizer que a linha
/// cita Properties.Resources provaria que o fonte mudou, não que a tela mostra o logo certo.
/// </para>
/// </summary>
public sealed class CabecalhoLogoCompartilhadoTests
{
    [Fact]
    public void Apontamentos_UsaOLogoCompartilhado()
        => Assert.Equal(
            Bytes(FugaPET_HML.Properties.Resources.fuga_2026_logo),
            Bytes(ImagemDoCabecalho("companyLogoPictureBox")));

    [Fact]
    public void Apontamentos_UsaOIconeDeTituloCompartilhado()
        => Assert.Equal(
            Bytes(FugaPET_HML.Properties.Resources.production_title_icon),
            Bytes(ImagemDoCabecalho("headerTitleIconPictureBox")));

    /// <summary>
    /// O Produto Acabado é a referência: se ELE mudar de recurso, as duas telas deixam de combinar
    /// e esta cobrança deixa de significar o que promete.
    /// </summary>
    [Fact]
    public void ProdutoAcabado_ContinuaSendoAReferencia()
    {
        string designer = File.ReadAllText(Path.Combine(
            RaizProjeto(), "Tela", "Processo", "ProcessoProdutoAcabadoForm.Designer.cs"));

        Assert.Contains(
            "companyLogoPictureBox.Image = global::FugaPET_HML.Properties.Resources.fuga_2026_logo;",
            designer,
            StringComparison.Ordinal);
        Assert.Contains(
            "headerTitleIconPictureBox.Image = global::FugaPET_HML.Properties.Resources.production_title_icon;",
            designer,
            StringComparison.Ordinal);
    }

    /// <summary>
    /// E a cópia privada do Apontamentos não pode voltar: enquanto o .resx dele mandar no cabeçalho,
    /// basta alguém reabrir a tela no Designer para a marca antiga reaparecer.
    /// </summary>
    [Fact]
    public void Apontamentos_NaoBuscaMaisAsImagensDoProprioResx()
    {
        string designer = File.ReadAllText(Path.Combine(
            RaizProjeto(), "Tela", "Processo", "ProcessoControleApontamentosForm.Designer.cs"));

        Assert.DoesNotContain("resources.GetObject(\"companyLogoPictureBox.Image\")", designer, StringComparison.Ordinal);
        Assert.DoesNotContain("resources.GetObject(\"headerTitleIconPictureBox.Image\")", designer, StringComparison.Ordinal);
    }

    private static Image ImagemDoCabecalho(string nome)
    {
        using FugaPET_HML.Tela.Processo.ProcessoControleApontamentosForm form = new();

        return Varrer(form).OfType<PictureBox>().Single(p => p.Name == nome).Image!;
    }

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
