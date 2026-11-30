using System.Drawing;
using System.Windows.Forms;

namespace FugaPET_HML.Tests.Tela;

/// <summary>
/// 30/11/2026, ajustes pedidos na tela de Permissão: realce dos botões de janela pelo helper,
/// cartão de status do SAP fora do cabeçalho, e os botões do rodapé que apareciam "quebrados".
/// <para>
/// Os botões tinham três causas somadas: o texto era desenhado a partir de x=0 quando não havia
/// ícone (colado na borda), a largura era cravada em 124/140 px e o controle corta com
/// EndEllipsis, e o "Salvar Permissões" ainda vestia o vermelho (220,38,38) de antes do reskin.
/// </para>
/// </summary>
public sealed class PermissaoAjustes30NovTests
{
    [Fact] // botão SEM ícone centraliza o texto; com ícone, segue à esquerda como antes
    public void BotaoSemIcone_CentralizaOTexto()
    {
        string fonte = LerControle();

        Assert.Contains("bool temIcone = Image is not null;", fonte, StringComparison.Ordinal);
        Assert.Contains("int textLeft = temIcone ? iconLeft + iconSize + 6 : 8;", fonte, StringComparison.Ordinal);
        Assert.Contains(
            "TextFormatFlags alinhamento = temIcone ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;",
            fonte,
            StringComparison.Ordinal);
    }

    [Fact] // a largura sai da medida do texto, não de pixel cravado
    public void LarguraDosBotoes_SaiDaMedidaDoTexto()
    {
        string fonte = LerTela();

        Assert.Contains("private static int LarguraParaOTexto(RoundedIconButton botao)", fonte, StringComparison.Ordinal);
        Assert.Contains("salvar.Width = LarguraParaOTexto(salvar);", fonte, StringComparison.Ordinal);
        Assert.Contains("restaurar.Width = LarguraParaOTexto(restaurar);", fonte, StringComparison.Ordinal);
        // medir com o MESMO flag com que o controle desenha, senão a medida não vale
        Assert.Contains("TextFormatFlags.NoPadding", fonte, StringComparison.Ordinal);
    }

    [Fact] // a medida tem de caber o texto real: "Salvar Permissões" não cabia em 124 px
    public void MedidaDoTexto_CabeORotuloReal()
    {
        using Font fonte = new("Segoe UI", 8.5F, FontStyle.Bold);

        Size medida = TextRenderer.MeasureText(
            "Salvar Permissões",
            fonte,
            new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding);

        // 16 de folga de cada lado, como o cálculo da tela
        int larguraNecessaria = medida.Width + 32;

        Assert.True(
            larguraNecessaria > 124,
            $"o rótulo precisa de {larguraNecessaria}px e o Designer cravava 124 — a premissa do teste mudou");
    }

    [Fact] // os botões vêm dos campos; achar por texto quebra em silêncio ao renomear o rótulo
    public void Botoes_VemDosCamposENaoDeBuscaPorTexto()
    {
        string fonte = LerTela();

        Assert.Contains("RoundedIconButton salvar = salvarPermissoesButton;", fonte, StringComparison.Ordinal);
        Assert.Contains("RoundedIconButton restaurar = restaurarButton;", fonte, StringComparison.Ordinal);

        // Só o CÓDIGO conta: o comentário que explica a troca cita a busca antiga pelo nome.
        string codigo = SemComentarios(fonte);
        Assert.DoesNotContain("btn.Text.Contains(\"Salvar\"", codigo, StringComparison.Ordinal);
        Assert.DoesNotContain("btn.Text.Contains(\"Restaurar\"", codigo, StringComparison.Ordinal);
    }

    [Fact] // o vermelho de antes do reskin não pinta mais o chrome da tela
    public void VermelhoAntigo_NaoPintaMaisOsBotoes()
    {
        string designer = LerDesigner();

        Assert.DoesNotContain("Color.FromArgb(220, 38, 38)", designer, StringComparison.Ordinal);
        Assert.Contains("salvarPermissoesButton.BackColor = Color.FromArgb(200, 78, 10);", designer, StringComparison.Ordinal);
        Assert.Contains("_pesquisarFiltrosButton.BackColor = Color.FromArgb(200, 78, 10);", designer, StringComparison.Ordinal);
    }

    [Fact] // realce pelo helper e cartão de SAP fora, como nas telas irmãs
    public void Cabecalho_UsaOHelperESemCartaoDeSap()
    {
        string fonte = LerTela();
        string designer = LerDesigner();

        Assert.Contains("BarraDeTituloHelper.AplicarRealceDosBotoes(", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("ConfigureTitleButtonHover", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("Color.FromArgb(36, 46, 61)", fonte, StringComparison.Ordinal);
        Assert.DoesNotContain("sapStatus", fonte, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("sapStatus", designer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact] // o Clear() apagava a seleção recém-feita, e por isso só "pegava" no segundo clique
    public void RepovoarALista_PreservaOItemSelecionado()
    {
        using ListBox lista = new();
        lista.Items.AddRange(["CADASTRO", "CONFIGURACAO", "ETIQUETA"]);
        lista.SelectedIndex = 1;

        // o que a tela fazia antes: limpar e repovoar
        string? selecionadoAntes = lista.SelectedItem as string;
        lista.Items.Clear();
        lista.Items.AddRange(["CADASTRO", "CONFIGURACAO", "ETIQUETA"]);

        Assert.Equal("CONFIGURACAO", selecionadoAntes);
        Assert.Null(lista.SelectedItem);   // é esta perda que o usuário via como "não selecionou"

        // o que a tela faz agora: restaurar pelo item guardado
        int indice = lista.Items.IndexOf(selecionadoAntes!);
        lista.SelectedIndex = indice;

        Assert.Equal("CONFIGURACAO", lista.SelectedItem);
    }

    [Fact] // lista igual não é repovoada: sem Clear, não há seleção a perder nem piscada
    public void ListaIgual_NaoERepovoada()
    {
        string codigo = SemComentarios(LerTela());

        Assert.Contains("bool listaMudou = _modulosListBox.Items.Count != modulos.Count", codigo, StringComparison.Ordinal);
        Assert.Contains("if (listaMudou)", codigo, StringComparison.Ordinal);
    }

    [Fact] // restaurar a seleção dispara o evento de novo; a guarda evita reentrar no filtro
    public void RestauracaoDaSelecao_NaoReentraNoFiltro()
    {
        string codigo = SemComentarios(LerTela());

        Assert.Contains("private bool _repovoandoModulos;", codigo, StringComparison.Ordinal);
        Assert.Contains("_repovoandoModulos = true;", codigo, StringComparison.Ordinal);
        Assert.Contains("if (_repovoandoModulos)", codigo, StringComparison.Ordinal);
        // a bandeira tem de cair mesmo se algo falhar no meio
        Assert.Contains("finally", codigo, StringComparison.Ordinal);
    }

    private static string SemComentarios(string fonte)
        => string.Join(
            '\n',
            fonte.Split('\n').Where(l => !l.TrimStart().StartsWith("//", StringComparison.Ordinal)));

    private static string LerTela() => Ler("Tela", "Cadastro", "PermissaoForm.cs");

    private static string LerDesigner() => Ler("Tela", "Cadastro", "PermissaoForm.Designer.cs");

    private static string LerControle() => Ler("Tela", "Controls", "RoundedIconButton.cs");

    private static string Ler(params string[] partes)
    {
        string dir = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(dir) && !File.Exists(Path.Combine(dir, "FugaPET_HML.csproj")))
        {
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }
        return File.ReadAllText(Path.Combine(dir, Path.Combine(partes)));
    }
}
