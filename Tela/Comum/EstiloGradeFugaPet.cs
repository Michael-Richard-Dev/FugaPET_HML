using System.Drawing;
using System.Windows.Forms;

namespace FugaPET_HML.Tela.Comum;

/// <summary>
/// Cores das grades do FugaPET, em UM lugar só.
/// <para>
/// Os valores aqui são exatamente os que as 13 telas de cadastro já usam (e que você aprovou):
/// foram extraídos de <see cref="ShellCadastroFluidoHelper.EstilizarGrade"/>, sem mudar nenhum
/// deles. O helper de cadastro passou a lê-los daqui, de modo que não existem duas tintas.
/// </para>
/// <para>
/// Medido em 30/11/2026, as telas de Processo pintavam o cabeçalho cada uma do seu jeito —
/// grafite (17,24,39) na Paletização, laranja (200,78,10) no Produto Acabado e cinza
/// (249,250,251) nos dois Apontamentos —, e sete nem definiam, ficando com o cinza padrão do
/// WinForms. É o mesmo caso dos cards do Cadastro, que já resolvemos trazendo as cores para
/// uma fonte só.
/// </para>
/// <para>
/// <see cref="AplicarCoresDeCabecalho"/> mexe SÓ em cor. Altura, fonte e espaçamento continuam
/// como cada tela definiu, porque tela densa não suporta a escala das telas de cartão — mexer
/// nisso de passagem já custou duas reprovações visuais.
/// </para>
/// </summary>
public static class EstiloGradeFugaPet
{
    /// <summary>Texto escuro padrão (#0F172A).</summary>
    public static Color Tinta => Color.FromArgb(0x0F, 0x17, 0x2A);

    /// <summary>Fundo do cabeçalho das grades (#F8FAFC).</summary>
    public static Color FundoCabecalho => Color.FromArgb(0xF8, 0xFA, 0xFC);

    /// <summary>Linhas divisórias da grade (#E2E8F0).</summary>
    public static Color LinhaDaGrade => Color.FromArgb(0xE2, 0xE8, 0xF0);

    /// <summary>Texto das células (#333D4D).</summary>
    public static Color TintaCelula => Color.FromArgb(0x33, 0x3D, 0x4D);

    /// <summary>Fundo da linha selecionada (#FDE4D3).</summary>
    public static Color FundoSelecao => Color.FromArgb(0xFD, 0xE4, 0xD3);

    /// <summary>
    /// Fundo do cabeçalho nas telas de PROCESSO (#C84E0A). As telas de produção são laranja por
    /// decisão sua em 30/11/2026 — é a cara que o operador já conhece. O cinza acima continua
    /// valendo para as telas de cadastro; o que não existe mais é cada tela escolher a sua.
    /// </summary>
    public static Color FundoCabecalhoProcesso => Color.FromArgb(0xC8, 0x4E, 0x0A);

    /// <summary>Texto do cabeçalho nas telas de processo: branco sobre o laranja.</summary>
    public static Color TintaCabecalhoProcesso => Color.White;

    /// <summary>
    /// Deixa o cabeçalho da grade no laranja das telas de processo, preservando tudo o mais que a
    /// tela já definiu (altura, fonte, alinhamento, padding). A seleção do cabeçalho repete as
    /// mesmas cores, senão o Windows pinta o cabeçalho de azul ao clicar na coluna.
    /// <para>
    /// Chamar DEPOIS do <c>InitializeComponent</c> nas telas que têm Designer: assim a cor fica
    /// num lugar só, e o Designer continua intocado (editá-lo à mão é o que o Visual Studio
    /// desfaz sem avisar na próxima vez que alguém abre a tela no modo visual).
    /// </para>
    /// </summary>
    public static void AplicarCoresDeCabecalhoDeProcesso(DataGridView grade)
    {
        ArgumentNullException.ThrowIfNull(grade);

        // Sem isto o WinForms ignora as cores do cabeçalho e usa o tema do sistema.
        grade.EnableHeadersVisualStyles = false;
        grade.GridColor = LinhaDaGrade;

        DataGridViewCellStyle cabecalho = grade.ColumnHeadersDefaultCellStyle;
        cabecalho.BackColor = FundoCabecalhoProcesso;
        cabecalho.ForeColor = TintaCabecalhoProcesso;
        cabecalho.SelectionBackColor = FundoCabecalhoProcesso;
        cabecalho.SelectionForeColor = TintaCabecalhoProcesso;
    }
}
