using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FugaPET_HML.Tela.Comum;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, pedido do usuário depois de ver a tela de Setor: "o cabeçalho deveria ser padrão nas
/// nossas telas, não sei porque eles mudam... faça uma validação em todas as telas, as que não
/// tiverem esse padrão de cabeçalho igual as telas de cadastros pode incluir, existem muitas telas
/// que não aparecem para mim pois estão vinculadas em outras".
/// <para>
/// É por causa desse "existem muitas telas que não aparecem" que a cobrança é uma VARREDURA. Uma
/// lista de nomes escrita à mão é a mesma doença que deixou nove telas sem o realce dos botões de
/// janela: assim, tela nova entra na cobrança sozinha.
/// </para>
/// <para>
/// O que o padrão exige, medido e não auditado: toda tela com cabeçalho passa pela identidade
/// FugaPET (logo branco, divisor branco), e o ícone do título é a versão CLARA. O assunto do ícone
/// muda de tela para tela; a cor, não. Era um ícone vermelho de cartão aceso sobre o cabeçalho
/// laranja.
/// </para>
/// </summary>
public sealed class CabecalhoPadraoTodasAsTelasTests
{
    /// <summary>
    /// Fração de pixels claros a partir da qual o ícone lê como desenho branco sobre o laranja.
    /// <para>
    /// O corte foi MEDIDO, não escolhido: o ícone vermelho de cartão dá 10% de pixels claros, e o
    /// mais escuro dos ícones aprovados pelo usuário — o de Cadastro de Usuário, um traço branco com
    /// contorno — dá 35%. Qualquer valor entre os dois separa os dois casos; 25% deixa folga para
    /// um desenho novo um pouco mais cheio sem deixar o vermelho passar.
    /// </para>
    /// </summary>
    private const double MinimoClaro = 0.25;

    [Fact]
    public void TodaTelaComCabecalho_PassaPelaIdentidadeFugaPet()
    {
        string[] semIdentidade =
        [
            .. TelasComCabecalho()
                .Where(t => !AplicaIdentidade(t.Fonte))
                .Select(t => Path.GetFileName(t.Caminho))
        ];

        Assert.True(
            semIdentidade.Length == 0,
            $"telas com cabecalho que NAO aplicam a identidade FugaPET: {string.Join(", ", semIdentidade)}");
    }

    [Fact]
    public void TodoIconeDeTitulo_EAVersaoClara()
    {
        List<string> escuros = [];

        foreach ((Type tipo, Image icone) in IconesDeTitulo())
        {
            double claro = FracaoClara(icone);
            if (claro < MinimoClaro)
            {
                escuros.Add($"{tipo.Name} ({claro:P0} claro)");
            }
        }

        Assert.True(escuros.Count == 0, $"icones de titulo escuros: {string.Join(", ", escuros)}");
    }

    /// <summary>
    /// As varreduras só valem se estiverem olhando alguma coisa: sem esta guarda, um erro de caminho
    /// ou de reflexão faria as listas virem vazias e os dois testes acima passarem sem medir nada.
    /// </summary>
    [Fact]
    public void AsVarreduras_AlcancamAsTelasDeVerdade()
    {
        Assert.True(TelasComCabecalho().Count >= 18, $"so {TelasComCabecalho().Count} telas com cabecalho");
        Assert.True(IconesDeTitulo().Count >= 15, $"so {IconesDeTitulo().Count} icones de titulo resolvidos");
    }

    /// <summary>
    /// O recurso vermelho continua existindo — ele é o dos CARTÕES. O que não pode é ele voltar CRU
    /// ao cabeçalho, que é de onde o usuário o viu saltando.
    /// <para>
    /// A tela de Recebimento de Mercadoria passa esse mesmo recurso por ExtrairTracosBrancos, que
    /// devolve só o desenho branco. Isso é o padrão sendo cumprido por outro caminho, não uma
    /// exceção a ele — e barrá-la seria o teste cobrando a letra em vez do resultado.
    /// </para>
    /// </summary>
    [Fact]
    public void OIconeVermelhoDeCartao_NaoVoltaCruAoCabecalho()
    {
        string[] comVermelho =
        [
            .. Directory
                .EnumerateFiles(Path.Combine(RaizProjeto(), "Tela"), "*.cs", SearchOption.AllDirectories)
                .Select(caminho => (Caminho: caminho, Fonte: File.ReadAllText(caminho)))
                .Where(t => Regex.Matches(
                        t.Fonte,
                        "headerTitleIconPictureBox(\\.Image)?\\s*=([^;]*production_title_icon[^;]*);")
                    .Any(m => !m.Groups[2].Value.Contains("ExtrairTracosBrancos", StringComparison.Ordinal)))
                .Select(t => Path.GetFileName(t.Caminho))
        ];

        Assert.True(comVermelho.Length == 0, $"cabecalhos com o icone vermelho: {string.Join(", ", comVermelho)}");
    }

    // ------------------------------------------------- varreduras

    private static List<(string Caminho, string Fonte)> TelasComCabecalho()
        =>
        [
            .. Directory
                .EnumerateFiles(Path.Combine(RaizProjeto(), "Tela"), "*Form.cs", SearchOption.AllDirectories)
                .Where(caminho => !caminho.EndsWith(".Designer.cs", StringComparison.Ordinal))
                .Select(caminho => (Caminho: caminho, Fonte: File.ReadAllText(caminho)))
                .Where(t => TemCabecalho(t.Caminho, t.Fonte))
        ];

    private static bool TemCabecalho(string caminho, string fonte)
    {
        if (UsaShellPadrao(fonte))
        {
            return true;
        }

        string designer = caminho[..^3] + ".Designer.cs";
        return File.Exists(designer)
            && File.ReadAllText(designer).Contains("companyLogoPictureBox", StringComparison.Ordinal);
    }

    private static bool UsaShellPadrao(string fonte)
        => fonte.Contains("ShellProcessoPadraoHelper", StringComparison.Ordinal)
        || fonte.Contains("ShellCadastroFluidoHelper", StringComparison.Ordinal);

    private static bool AplicaIdentidade(string fonte)
        => fonte.Contains("IdentidadeVisualFugaPet.AplicarNoCabecalho", StringComparison.Ordinal)
        || UsaShellPadrao(fonte);

    /// <summary>
    /// Resolve a imagem do ícone COMO A TELA a resolve: ou do recurso compartilhado, ou do .resx da
    /// própria tela. Sem isto só daria para medir as telas que abrem fora de uma thread STA — e três
    /// das telas de processo não abrem.
    /// </summary>
    private static List<(Type Tipo, Image Icone)> IconesDeTitulo()
    {
        List<(Type, Image)> encontrados = [];

        foreach (string designer in Directory.EnumerateFiles(
                     Path.Combine(RaizProjeto(), "Tela"), "*Form.Designer.cs", SearchOption.AllDirectories))
        {
            string fonte = File.ReadAllText(designer);
            Match atribuicao = Regex.Match(fonte, "headerTitleIconPictureBox\\.Image\\s*=\\s*([^;]+);");
            if (!atribuicao.Success)
            {
                continue;
            }

            string nomeDaTela = Path.GetFileName(designer);
            nomeDaTela = nomeDaTela[..^".Designer.cs".Length];

            Type? tipo = TipoDaTela(nomeDaTela);
            if (tipo is null)
            {
                continue;
            }

            Match compartilhado = Regex.Match(atribuicao.Groups[1].Value, "Properties\\.Resources\\.(\\w+)");
            Image? icone = compartilhado.Success
                ? (Image?)typeof(FugaPET_HML.Properties.Resources)
                    .GetProperty(compartilhado.Groups[1].Value, BindingFlags.NonPublic | BindingFlags.Static)
                    ?.GetValue(null)
                : new ComponentResourceManager(tipo).GetObject("headerTitleIconPictureBox.Image") as Image;

            if (icone is not null)
            {
                encontrados.Add((tipo, icone));
            }
        }

        return encontrados;
    }

    private static Type? TipoDaTela(string nome)
        => typeof(IdentidadeVisualFugaPet).Assembly
            .GetTypes()
            .FirstOrDefault(t => t.Name == nome && t.IsSubclassOf(typeof(Form)));

    private static double FracaoClara(Image imagem)
    {
        using Bitmap mapa = new(imagem);
        int opacos = 0;
        int claros = 0;

        for (int x = 0; x < mapa.Width; x++)
        {
            for (int y = 0; y < mapa.Height; y++)
            {
                Color pixel = mapa.GetPixel(x, y);
                if (pixel.A < 40)
                {
                    continue;
                }

                opacos++;
                if (pixel.GetBrightness() > 0.75f)
                {
                    claros++;
                }
            }
        }

        return opacos == 0 ? 0 : (double)claros / opacos;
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
