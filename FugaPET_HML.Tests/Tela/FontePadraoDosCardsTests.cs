using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using FugaPET_HML.Tela;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, relatado pelo usuário: "o tamanho de algumas fontes estão diferentes da tela de
/// segurança para outras, deixe padrão, principalmente essa informação do módulo está maior em
/// segurança".
/// <para>
/// Eram duas divergências. O título da seção em Segurança vinha 18F, contra 14F em Cadastro e
/// Processo de Produção. E o card de Paletização, que é montado em CÓDIGO e não no Designer,
/// carregava fontes próprias: descrição 9F, selo 8F, atalho 9F regular e seta 16F.
/// </para>
/// <para>
/// O teste VARRE as telas e mede o controle de verdade, em vez de conferir uma lista de nomes
/// escrita à mão: card novo entra na cobrança sozinho, inclusive um montado em código.
/// </para>
/// </summary>
public sealed class FontePadraoDosCardsTests
{
    private const float TituloDaSecao = 14F;

    // O padrão sai do Designer, que é onde está a maioria esmagadora dos cards.
    private static readonly (float Tamanho, FontStyle Estilo) Titulo = (14F, FontStyle.Bold);
    private static readonly (float Tamanho, FontStyle Estilo) Descricao = (9.25F, FontStyle.Regular);
    private static readonly (float Tamanho, FontStyle Estilo) Selo = (8.5F, FontStyle.Bold);
    private static readonly (float Tamanho, FontStyle Estilo) Atalho = (8.5F, FontStyle.Bold);
    private static readonly (float Tamanho, FontStyle Estilo) Seta = (21F, FontStyle.Regular);

    public static TheoryData<string> Telas => new() { "Cadastro", "Processo", "Seguranca" };

    [Theory]
    [MemberData(nameof(Telas))]
    public void TituloDaSecao_TemOMesmoTamanhoNasTresTelas(string tela)
    {
        using Control form = Abrir(tela);
        Label titulo = Rotulo(form, "sectionTitleLabel");

        Assert.Equal(TituloDaSecao, titulo.Font.Size);
        Assert.Equal(FontStyle.Bold, titulo.Font.Style);
    }

    [Theory]
    [MemberData(nameof(Telas))]
    public void TodoCardDeModulo_VesteAFontePadrao(string tela)
    {
        using Control form = Abrir(tela);
        Control[] cards = Varrer(form)
            .Where(c => c.Name.EndsWith("Card", StringComparison.Ordinal))
            .ToArray();

        Assert.True(cards.Length > 0, $"a varredura nao achou card nenhum em {tela}");

        foreach (Control card in cards)
        {
            foreach (Label rotulo in Varrer(card).OfType<Label>())
            {
                (float, FontStyle)? esperado = Papel(rotulo);
                if (esperado is null)
                {
                    continue;   // o ícone usa fonte de glifo, que não entra nesta regra
                }

                Assert.Equal(
                    esperado.Value,
                    (rotulo.Font.Size, rotulo.Font.Style));
            }
        }
    }

    /// <summary>
    /// A varredura só vale se estiver olhando alguma coisa: sem esta guarda, um erro de reflexão
    /// faria as listas virem vazias e os testes acima passarem sem medir nada.
    /// </summary>
    [Fact]
    public void AVarredura_AlcancaTodosOsCardsDasTresTelas()
    {
        int total = 0;
        foreach (string tela in new[] { "Cadastro", "Processo", "Seguranca" })
        {
            using Control form = Abrir(tela);
            total += Varrer(form).Count(c => c.Name.EndsWith("Card", StringComparison.Ordinal));
        }

        Assert.True(total >= 17, $"a varredura achou so {total} cards nas tres telas");
    }

    /// <summary>
    /// O card de Paletização é o montado em CÓDIGO, e era ele que divergia. Cobrá-lo pelo nome,
    /// além da varredura, deixa a causa registrada: se alguém voltar a cravar fonte ali, o teste
    /// diz qual card é.
    /// </summary>
    [Fact]
    public void CardMontadoEmCodigo_SegueOMesmoPadraoDoDesigner()
    {
        using ProcessoProducaoForm form = new();

        Assert.Equal(Descricao, Medida(Campo(form, "paletizacaoDescriptionLabel")));
        Assert.Equal(Selo, Medida(Campo(form, "paletizacaoStatusLabel")));
        Assert.Equal(Atalho, Medida(Campo(form, "paletizacaoShortcutLabel")));
        Assert.Equal(Seta, Medida(Campo(form, "paletizacaoArrowLabel")));
        Assert.Equal(Titulo, Medida(Campo(form, "paletizacaoTitleLabel")));
    }

    /// <summary>
    /// Seguranca tinha uma linha de subtitulo que as outras duas nao tem, e por causa dela a faixa
    /// de cards comecava 38px mais abaixo. Saiu a pedido do usuario, em 30/11/2026.
    /// </summary>
    [Fact]
    public void Seguranca_NaoTemMaisSubtitulo()
    {
        using Control form = Abrir("Seguranca");

        Assert.DoesNotContain(Varrer(form).OfType<Label>(), l => l.Name == "sectionSubtitleLabel");
    }

    /// <summary>
    /// E a consequencia visivel do subtitulo: a faixa de cards das tres telas passa a comecar na
    /// MESMA altura. Medir a altura, e nao so a ausencia do rotulo, e o que prova que a tela ficou
    /// igual as outras aos olhos de quem usa.
    /// </summary>
    [Theory]
    [MemberData(nameof(Telas))]
    public void AFaixaDeCards_ComecaNaMesmaAlturaNasTresTelas(string tela)
    {
        using Control form = Abrir(tela);
        Control card = Varrer(form).First(c => c.Name.EndsWith("Card", StringComparison.Ordinal));

        int topo = 0;
        for (Control? atual = card; atual is not null && atual != form; atual = atual.Parent)
        {
            topo += atual.Top;
        }

        Assert.Equal(70, topo);
    }

    // ------------------------------------------------- apoio

    private static (float, FontStyle)? Papel(Label rotulo)
    {
        string texto = rotulo.Text.Trim();

        if (texto == "→") { return Seta; }
        if (texto == "Disponível" || texto == "Em breve") { return Selo; }
        if (texto.Length is 2 or 3 && texto[0] == 'F' && char.IsDigit(texto[1])) { return Atalho; }
        // O icone fica de fora: uns sao glifo em fonte propria, outros sao um caractere grande em
        // Segoe UI. Nenhum dos dois e texto de card, e o usuario nao reclamou deles.
        if (rotulo.Name.EndsWith("IconLabel", StringComparison.Ordinal)) { return null; }
        if (rotulo.Font.Name != "Segoe UI") { return null; }
        if (texto.Length == 0) { return null; }

        return rotulo.Font.Bold ? Titulo : Descricao;
    }

    private static (float, FontStyle) Medida(Label rotulo) => (rotulo.Font.Size, rotulo.Font.Style);

    private static Control Abrir(string tela)
        => tela switch
        {
            "Cadastro" => new CadastroForm(),
            "Processo" => new ProcessoProducaoForm(),
            "Seguranca" => new SegurancaForm(),
            _ => throw new ArgumentOutOfRangeException(nameof(tela))
        };

    private static Label Rotulo(Control form, string nome)
        => Varrer(form).OfType<Label>().Single(l => l.Name == nome);

    private static Label Campo(Control form, string nome)
        => (Label)form.GetType()
            .GetField(nome, BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(form)!;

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
}
