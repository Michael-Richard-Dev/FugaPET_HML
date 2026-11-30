using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using FugaPET_HML.Tela.Comum;
using Xunit;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// O REALCE DOS BOTOES DE JANELA EM TODAS AS TELAS (pedido do usuario em 25/11/2026).
/// <para>
/// "Tem esse efeito que esta funcionando na tela inicial, com os botoes de minimizar, maximizar e
/// sair, quero que coloque esse efeito em todas as telas possiveis; a tela de cadastro de setor e
/// uma das que nao funciona."
/// </para>
/// <para>
/// CAUSA: o metodo do realce vivia como COPIA PRIVADA em cada Form — e nove telas nunca receberam
/// a copia. Cada copia ainda recebia a cor como literal, entao mesmo as que tinham podiam divergir.
/// </para>
/// <para>
/// Os testes DISPARAM o MouseEnter de verdade e olham a cor que o botao assume. Auditar o fonte
/// diria que a chamada existe, nao que o botao muda de cor.
/// </para>
/// </summary>
public sealed class BarraDeTituloTests
{
    private static readonly Color CabecalhoLaranja = Color.FromArgb(200, 78, 10);
    private static readonly Color CabecalhoEscuro = Color.FromArgb(15, 23, 42);

    // ------------------------------------------------- a regra da cor

    /// <summary>
    /// O cabecalho LARANJA escurece, e com exatamente o tom da tela inicial — a que o usuario
    /// apontou como referencia. "Mesmo aspecto" nao e "parecido".
    /// </summary>
    [Fact]
    public void CabecalhoLaranja_UsaORealceDaTelaInicial()
        => Assert.Equal(
            Color.FromArgb(160, 55, 5).ToArgb(),
            BarraDeTituloHelper.RealceParaCabecalho(CabecalhoLaranja).ToArgb());

    /// <summary>
    /// O cabecalho ESCURO CLAREIA, com o tom que as telas de consulta ja usam. Escurecer um
    /// cabecalho que ja e quase preto nao produziria realce visivel nenhum.
    /// </summary>
    [Fact]
    public void CabecalhoEscuro_Clareia_ComOTomDasConsultas()
    {
        Color realce = BarraDeTituloHelper.RealceParaCabecalho(CabecalhoEscuro);

        Assert.Equal(Color.FromArgb(36, 46, 61).ToArgb(), realce.ToArgb());
        Assert.True(
            realce.GetBrightness() > CabecalhoEscuro.GetBrightness(),
            "num cabecalho escuro o realce tem de ser MAIS CLARO que o fundo");
    }

    /// <summary>
    /// Cabecalho de cor desconhecida nao fica sem realce: cai na regra geral e ainda se AFASTA do
    /// fundo. Sem isso, uma tela nova repetiria o defeito que estamos corrigindo.
    /// </summary>
    [Fact]
    public void CabecalhoDesconhecido_AindaGeraRealceVisivel()
    {
        Color qualquer = Color.FromArgb(120, 180, 90);
        Color realce = BarraDeTituloHelper.RealceParaCabecalho(qualquer);

        Assert.NotEqual(qualquer.ToArgb(), realce.ToArgb());
        Assert.True(Math.Abs(realce.GetBrightness() - qualquer.GetBrightness()) > 0.03f);
    }

    // ------------------------------------------------- o efeito, disparado de verdade

    /// <summary>
    /// Entrar com o mouse PINTA o botao e sair DEVOLVE a cor original. A volta importa tanto quanto
    /// a ida: sem ela o botao ficaria realcado para sempre depois do primeiro passe.
    /// </summary>
    [Fact]
    public void OMouse_PintaEDevolveACorDoBotao()
    {
        using Panel cabecalho = new() { BackColor = CabecalhoLaranja };
        using Label botao = new() { BackColor = CabecalhoLaranja };
        cabecalho.Controls.Add(botao);

        BarraDeTituloHelper.AplicarRealceDosBotoes(cabecalho, botao);

        Disparar(botao, "OnMouseEnter");
        Assert.Equal(Color.FromArgb(160, 55, 5).ToArgb(), botao.BackColor.ToArgb());

        Disparar(botao, "OnMouseLeave");
        Assert.Equal(CabecalhoLaranja.ToArgb(), botao.BackColor.ToArgb());
    }

    // ------------------------------------------------- as telas que faltavam

    /// <summary>
    /// TODA TELA QUE TEM BOTAO DE FECHAR NO CABECALHO LIGA O REALCE PELO HELPER.
    /// <para>
    /// A lista e VARRIDA do projeto, nao escrita a mao. Uma lista fixa de nomes seria a mesma
    /// doenca que causou o defeito: alguem cria a tela seguinte, ninguem lembra de acrescenta-la, e
    /// alguns meses depois o usuario encontra a tela sem efeito. Assim, tela nova entra na cobranca
    /// sozinha — e tela sem os botoes fica de fora sozinha, porque nela nao ha efeito a aplicar.
    /// </para>
    /// <para>
    /// ATE 30/11/2026 A COBRANCA ACEITAVA AS COPIAS PRIVADAS, e o preco apareceu: cada copia
    /// guardava a cor escrita na epoca, e tres telas foram encontradas pelo usuario, uma a uma,
    /// acendendo PRETO (36,46,61) sobre o cabecalho laranja — a cor de um cabecalho escuro que nao
    /// existe mais. Migradas as dez restantes, a cobranca passou a ser "usa o HELPER": a cor sai da
    /// regra, nao de cada tela.
    /// </para>
    /// </summary>
    [Fact]
    public void TodaTelaComBotoesDeJanela_LigaORealcePeloHelper()
    {
        string[] semHelper =
        [
            .. Directory
                .EnumerateFiles(Path.Combine(RaizProjeto(), "Tela"), "*Form.cs", SearchOption.AllDirectories)
                .Where(caminho => !caminho.EndsWith(".Designer.cs", StringComparison.Ordinal))
                .Select(caminho => (Caminho: caminho, Fonte: File.ReadAllText(caminho)))
                .Where(t => t.Fonte.Contains("closeWindowLabel", StringComparison.Ordinal))
                .Where(t => !t.Fonte.Contains("BarraDeTituloHelper.AplicarRealceDosBotoes", StringComparison.Ordinal))
                .Select(t => Path.GetFileName(t.Caminho))
        ];

        Assert.True(
            semHelper.Length == 0,
            $"telas com botoes de janela que NAO usam o helper: {string.Join(", ", semHelper)}");
    }

    /// <summary>
    /// A COPIA PRIVADA NAO PODE VOLTAR, com nenhum dos dois nomes que ela ja teve. Sem isto, nada
    /// impede alguem de reintroduzir o metodo numa tela nova e cravar a cor de novo — e a tela
    /// passaria na cobranca acima, porque bastaria ela TAMBEM chamar o helper.
    /// </summary>
    [Fact]
    public void NenhumaTela_TemCopiaPrivadaDoRealce()
    {
        string[] comCopia =
        [
            .. Directory
                .EnumerateFiles(Path.Combine(RaizProjeto(), "Tela"), "*.cs", SearchOption.AllDirectories)
                .Select(caminho => (Caminho: caminho, Fonte: File.ReadAllText(caminho)))
                .Where(t => t.Fonte.Contains("ConfigureTitleButtonHover", StringComparison.Ordinal)
                         || t.Fonte.Contains("ConfigurarHoverBotaoTitulo", StringComparison.Ordinal))
                .Select(t => Path.GetFileName(t.Caminho))
        ];

        Assert.True(
            comCopia.Length == 0,
            $"telas com copia privada do realce: {string.Join(", ", comCopia)}");
    }

    /// <summary>
    /// O realce nao pode ser a cor de cabecalho ESCURO numa tela de cabecalho laranja. Era isso que
    /// o usuario via: (36,46,61) aplicado a mao sobre o #C84E0A.
    /// </summary>
    [Fact]
    public void NenhumaTela_CravaORealceEscuroAMao()
    {
        string[] comEscuro =
        [
            .. Directory
                .EnumerateFiles(Path.Combine(RaizProjeto(), "Tela"), "*Form.cs", SearchOption.AllDirectories)
                .Where(caminho => !caminho.EndsWith(".Designer.cs", StringComparison.Ordinal))
                .Select(caminho => (Caminho: caminho, Fonte: File.ReadAllText(caminho)))
                .Where(t => t.Fonte.Contains("closeWindowLabel", StringComparison.Ordinal))
                .Where(t => t.Fonte.Contains("Color.FromArgb(36, 46, 61)", StringComparison.Ordinal))
                .Select(t => Path.GetFileName(t.Caminho))
        ];

        Assert.True(
            comEscuro.Length == 0,
            $"telas que cravam o realce escuro a mao: {string.Join(", ", comEscuro)}");
    }

    /// <summary>
    /// A varredura acima so vale se ela estiver OLHANDO ALGUMA COISA: sem esta guarda, um erro de
    /// caminho faria a lista vir vazia e o teste passar sem ter examinado nada.
    /// </summary>
    [Fact]
    public void AVarredura_EncontraAsTelasComBotoes()
    {
        int comBotoes = Directory
            .EnumerateFiles(Path.Combine(RaizProjeto(), "Tela"), "*Form.cs", SearchOption.AllDirectories)
            .Where(caminho => !caminho.EndsWith(".Designer.cs", StringComparison.Ordinal))
            .Count(caminho => File.ReadAllText(caminho).Contains("closeWindowLabel", StringComparison.Ordinal));

        Assert.True(comBotoes >= 15, $"a varredura achou so {comBotoes} telas com botoes de janela");
    }

    /// <summary>A tela de Setor, que o usuario abriu e relatou, usa o helper.</summary>
    [Fact]
    public void Setor_UsaOHelper()
        => Assert.Contains(
            "BarraDeTituloHelper.AplicarRealceDosBotoes",
            File.ReadAllText(Path.Combine(RaizProjeto(), "Tela", "Cadastro", "SetorForm.cs")),
            StringComparison.Ordinal);

    /// <summary>
    /// A COR NAO E PARAMETRO no helper: era exatamente assim que cada tela podia errar a sua. Quem
    /// chama passa o CABECALHO, e a regra decide.
    /// </summary>
    [Fact]
    public void OHelper_NaoAceitaCorComoParametro()
    {
        MethodInfo metodo = typeof(BarraDeTituloHelper).GetMethod(
            "AplicarRealceDosBotoes", BindingFlags.NonPublic | BindingFlags.Static)!;

        Assert.DoesNotContain(metodo.GetParameters(), p => p.ParameterType == typeof(Color));
    }

    /// <summary>
    /// A tela de Resultado de Apontamento ganha tambem o ARRASTE pelo cabecalho: era a unica das
    /// nove sem ele, entao a janela nao se movia de jeito nenhum.
    /// </summary>
    [Fact]
    public void ResultadoApontamento_GanhaOArrastePeloCabecalho()
    {
        string fonte = File.ReadAllText(Path.Combine(
            RaizProjeto(), "Tela", "Processo", "ProcessoResultadoApontamentoForm.cs"));

        Assert.Contains("BarraDeTituloHelper.PermitirArrastarPeloCabecalho", fonte, StringComparison.Ordinal);
    }

    // ------------------------------------------------- apoio

    private static void Disparar(Control alvo, string evento)
        => typeof(Control)
            .GetMethod(evento, BindingFlags.NonPublic | BindingFlags.Instance, [typeof(EventArgs)])!
            .Invoke(alvo, [EventArgs.Empty]);

    private static string RaizProjeto()
    {
        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "FugaPET_HML.csproj")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Raiz do projeto nao encontrada.");
    }
}
