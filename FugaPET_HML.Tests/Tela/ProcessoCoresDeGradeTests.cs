using System.Text.RegularExpressions;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026: a cor do cabeçalho das grades passou a sair de <c>EstiloGradeFugaPet</c>, um lugar
/// só. Antes cada tela de Processo escolhia a sua — grafite (17,24,39) na Paletização, laranja
/// (200,78,10) no Produto Acabado, cinza (249,250,251) nos dois Apontamentos — e as quatro telas
/// com Designer ainda traziam laranja numa grade e cinza (245,247,250) na outra.
/// <para>
/// Estes testes VARREM a pasta Tela, em vez de listar telas pelo nome. Listar nomes é o que deixa
/// a próxima tela passar batida: foi varrendo que achamos a terceira cópia do realce dos botões
/// de janela.
/// </para>
/// </summary>
public sealed class ProcessoCoresDeGradeTests
{
    [Fact] // nenhuma tela pode pintar o cabeçalho da grade por conta própria
    public void NenhumaTela_PintaOCabecalhoDaGradeComCorPropria()
    {
        List<string> infratores = [];

        foreach (string arquivo in ArquivosDeTela())
        {
            // O helper compartilhado é justamente quem PODE atribuir essas cores.
            if (Path.GetFileName(arquivo) is "EstiloGradeFugaPet.cs" or "ShellCadastroFluidoHelper.cs")
            {
                continue;
            }

            foreach (string linha in File.ReadLines(arquivo))
            {
                bool pintaCabecalho =
                    linha.Contains("ColumnHeadersDefaultCellStyle", StringComparison.Ordinal)
                    && (linha.Contains("BackColor", StringComparison.Ordinal)
                        || linha.Contains("ForeColor", StringComparison.Ordinal));

                if (pintaCabecalho)
                {
                    infratores.Add($"{Path.GetFileName(arquivo)}: {linha.Trim()}");
                }
            }
        }

        Assert.True(
            infratores.Count == 0,
            "Cabeçalho de grade pintado fora de EstiloGradeFugaPet:\n  " + string.Join("\n  ", infratores));
    }

    [Fact] // as grades das telas de Processo usam o laranja, que é o padrão escolhido
    public void TelasDeProcesso_UsamOLaranjaCompartilhado()
    {
        string helper = File.ReadAllText(CaminhoTela("Comum", "EstiloGradeFugaPet.cs"));

        Assert.Contains("FundoCabecalhoProcesso => Color.FromArgb(0xC8, 0x4E, 0x0A)", helper, StringComparison.Ordinal);
        Assert.Contains("TintaCabecalhoProcesso => Color.White", helper, StringComparison.Ordinal);
    }

    [Fact] // toda grade de uma tela de Processo tem de passar pelo helper
    public void TodaGradeDeProcesso_PassaPeloHelper()
    {
        List<string> semHelper = [];

        foreach (string arquivo in Directory.EnumerateFiles(CaminhoTela("Processo"), "*.cs"))
        {
            if (arquivo.EndsWith(".Designer.cs", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string fonte = File.ReadAllText(arquivo);
            string designer = Path.ChangeExtension(arquivo, null) + ".Designer.cs";
            string tudo = fonte + (File.Exists(designer) ? File.ReadAllText(designer) : string.Empty);

            // Só interessam as grades cuja COR de cabeçalho a tela define: as que recebem um
            // DataGridViewCellStyle inteiro (o Designer monta um com BackColor/ForeColor) e as que
            // atribuem cor direto. Mexer apenas na FONTE do cabeçalho é legítimo e não entra aqui —
            // LegibilidadeRecebimentoMercadoria faz exatamente isso ao escalar a tela por DPI, e a
            // primeira versão deste teste o acusou à toa.
            MatchCollection grades = Regex.Matches(
                tudo,
                @"(\w+)\.ColumnHeadersDefaultCellStyle(?: = |\.(?:BackColor|ForeColor))");

            HashSet<string> nomes = [.. grades.Select(m => m.Groups[1].Value)];
            foreach (string nome in nomes)
            {
                if (!fonte.Contains($"AplicarCoresDeCabecalhoDeProcesso({nome})", StringComparison.Ordinal))
                {
                    semHelper.Add($"{Path.GetFileName(arquivo)}: {nome}");
                }
            }
        }

        Assert.True(
            semHelper.Count == 0,
            "Grade de tela de Processo sem passar por EstiloGradeFugaPet:\n  " + string.Join("\n  ", semHelper));
    }

    private static IEnumerable<string> ArquivosDeTela()
        => Directory.EnumerateFiles(CaminhoTela(), "*.cs", SearchOption.AllDirectories);

    private static string CaminhoTela(params string[] partes)
    {
        string dir = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(dir) && !File.Exists(Path.Combine(dir, "FugaPET_HML.csproj")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }
        return Path.Combine(dir, "Tela", Path.Combine(partes));
    }
}
