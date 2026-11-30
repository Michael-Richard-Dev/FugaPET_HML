namespace FugaPET_HML.Modelo.Processo;

/// <summary>
/// Material de embalagem do palete (PackagingMaterial do INT012). Regra CENTRALIZADA: a UI (campo
/// Material embalagem) e o guard PRÉ-CLAIM reutilizam este único ponto, evitando magic strings
/// duplicadas.
/// <para>
/// ATÉ 30/11/2026 ERA UMA CONSTANTE: <c>PALLET01</c>, o único homologado no MVP. Mas o material é
/// cadastro do SAP e **muda por mandante** — medido em 30/11: <c>PALLET01</c> não existe no mandante
/// 110 (<c>A_Product</c> devolve 0 registros), e o envio do palete morria com
/// <c>ZPP_CREATEHU/003 "Dados embalagem nao encontrado!"</c>. No QAS110 o material passou a ser
/// <c>34000004</c> (PALLETS MADEIRA, tipo VERP), por decisão do responsável pelo cadastro.
/// </para>
/// <para>
/// Por isso o material vem agora da configuração DA INSTALAÇÃO (<c>material_embalagem_palete</c> em
/// <c>configuracao.sap.json</c>), como já acontece com a tara física, que é chaveada por mandante +
/// centro + material. A trava continua existindo: o campo da tela é somente leitura e o guard
/// pré-claim recusa qualquer material diferente do configurado — o que ela deixou de ser é um valor
/// único cravado para os três ambientes.
/// </para>
/// </summary>
public static class PackagingMaterialMvp
{
    /// <summary>
    /// Material usado quando a instalação não declara <c>material_embalagem_palete</c>. É o valor
    /// histórico: instalação sem a chave continua se comportando exatamente como antes.
    /// </summary>
    public const string PadraoHistorico = "PALLET01";

    /// <summary>
    /// True quando <paramref name="material"/> (trim, case-insensitive) é exatamente o material
    /// <paramref name="configurado"/> para esta instalação. Qualquer um dos dois vazio/NULL ⇒ false
    /// (fail-closed: sem material declarado não se envia palete).
    /// </summary>
    public static bool Autorizado(string? material, string? configurado)
    {
        string esperado = (configurado ?? string.Empty).Trim();
        string informado = (material ?? string.Empty).Trim();

        return esperado.Length > 0
            && informado.Length > 0
            && string.Equals(informado, esperado, System.StringComparison.OrdinalIgnoreCase);
    }
}
