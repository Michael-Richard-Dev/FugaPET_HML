using FugaPET_HML.Tela.Controls;

namespace FugaPET_HML.Tela;

partial class ProcessoProducaoForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel contentPanel;
    private Label sectionTitleLabel;
    private RoundedPanel processoProdutoAcabadoCard;
    private RoundedPanel processIconPanel;
    private Label processIconLabel;
    private Label processTitleLabel;
    private Label processDescriptionLabel;
    private Label processStatusLabel;
    private Label processShortcutLabel;
    private Label processArrowLabel;
    private RoundedPanel ordensAndamentoCard;
    private RoundedPanel ordensIconPanel;
    private Label ordensIconLabel;
    private Label ordensTitleLabel;
    private Label ordensDescriptionLabel;
    private Label ordensStatusLabel;
    private Label ordensShortcutLabel;
    private Label ordensArrowLabel;
    private RoundedPanel controleApontamentosCard;
    private RoundedPanel apontamentosIconPanel;
    private Label apontamentosIconLabel;
    private Label apontamentosTitleLabel;
    private Label apontamentosDescriptionLabel;
    private Label apontamentosStatusLabel;
    private Label apontamentosShortcutLabel;
    private Label apontamentosArrowLabel;
    private RoundedPanel entradaProdutoCard;
    private RoundedPanel entradaIconPanel;
    private Label entradaIconLabel;
    private Label entradaTitleLabel;
    private Label entradaDescriptionLabel;
    private Label entradaStatusLabel;
    private Label entradaShortcutLabel;
    private Label entradaArrowLabel;
    // Tarefa Entrada 24.1b: card "Entrada de Químicos".
    private RoundedPanel entradaQuimicosCard;
    private RoundedPanel entradaQuimicosIconPanel;
    private Label entradaQuimicosIconLabel;
    private Label entradaQuimicosTitleLabel;
    private Label entradaQuimicosDescriptionLabel;
    private Label entradaQuimicosStatusLabel;
    private Label entradaQuimicosShortcutLabel;
    private Label entradaQuimicosArrowLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        contentPanel = new Panel();
        sectionTitleLabel = new Label();
        processoProdutoAcabadoCard = new RoundedPanel();
        processIconPanel = new RoundedPanel();
        processIconLabel = new Label();
        processTitleLabel = new Label();
        processDescriptionLabel = new Label();
        processStatusLabel = new Label();
        processShortcutLabel = new Label();
        processArrowLabel = new Label();
        ordensAndamentoCard = new RoundedPanel();
        ordensIconPanel = new RoundedPanel();
        ordensIconLabel = new Label();
        ordensTitleLabel = new Label();
        ordensDescriptionLabel = new Label();
        ordensStatusLabel = new Label();
        ordensShortcutLabel = new Label();
        ordensArrowLabel = new Label();
        controleApontamentosCard = new RoundedPanel();
        apontamentosIconPanel = new RoundedPanel();
        apontamentosIconLabel = new Label();
        apontamentosTitleLabel = new Label();
        apontamentosDescriptionLabel = new Label();
        apontamentosStatusLabel = new Label();
        apontamentosShortcutLabel = new Label();
        apontamentosArrowLabel = new Label();
        entradaProdutoCard = new RoundedPanel();
        entradaIconPanel = new RoundedPanel();
        entradaIconLabel = new Label();
        entradaTitleLabel = new Label();
        entradaDescriptionLabel = new Label();
        entradaStatusLabel = new Label();
        entradaShortcutLabel = new Label();
        entradaArrowLabel = new Label();
        entradaQuimicosCard = new RoundedPanel();
        entradaQuimicosIconPanel = new RoundedPanel();
        entradaQuimicosIconLabel = new Label();
        entradaQuimicosTitleLabel = new Label();
        entradaQuimicosDescriptionLabel = new Label();
        entradaQuimicosStatusLabel = new Label();
        entradaQuimicosShortcutLabel = new Label();
        entradaQuimicosArrowLabel = new Label();
        contentPanel.SuspendLayout();
        processoProdutoAcabadoCard.SuspendLayout();
        processIconPanel.SuspendLayout();
        ordensAndamentoCard.SuspendLayout();
        ordensIconPanel.SuspendLayout();
        entradaProdutoCard.SuspendLayout();
        entradaIconPanel.SuspendLayout();
        entradaQuimicosCard.SuspendLayout();
        entradaQuimicosIconPanel.SuspendLayout();
        SuspendLayout();
        // 
        // contentPanel
        // 
        contentPanel.BackColor = Color.FromArgb(247, 248, 250);
        contentPanel.Controls.Add(sectionTitleLabel);
        contentPanel.Controls.Add(entradaProdutoCard);
        contentPanel.Controls.Add(processoProdutoAcabadoCard);
        contentPanel.Controls.Add(ordensAndamentoCard);
        contentPanel.Controls.Add(controleApontamentosCard);
        contentPanel.Controls.Add(entradaQuimicosCard);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(0, 0);
        contentPanel.Name = "contentPanel";
        contentPanel.Padding = new Padding(28, 24, 28, 24);
        contentPanel.Size = new Size(900, 560);
        contentPanel.TabIndex = 0;
        // 
        // sectionTitleLabel
        // 
        sectionTitleLabel.BackColor = Color.Transparent;
        sectionTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        sectionTitleLabel.ForeColor = Color.FromArgb(17, 24, 39);
        sectionTitleLabel.Location = new Point(28, 24);
        sectionTitleLabel.Name = "sectionTitleLabel";
        sectionTitleLabel.Size = new Size(280, 28);
        sectionTitleLabel.TabIndex = 0;
        sectionTitleLabel.Text = "Módulos de Leitura";
        sectionTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // processoProdutoAcabadoCard
        // 
        processoProdutoAcabadoCard.BackColor = Color.Transparent;
        processoProdutoAcabadoCard.BorderColor = Color.FromArgb(226, 232, 240);
        processoProdutoAcabadoCard.Controls.Add(processIconPanel);
        processoProdutoAcabadoCard.Controls.Add(processTitleLabel);
        processoProdutoAcabadoCard.Controls.Add(processDescriptionLabel);
        processoProdutoAcabadoCard.Controls.Add(processStatusLabel);
        processoProdutoAcabadoCard.Controls.Add(processShortcutLabel);
        processoProdutoAcabadoCard.Controls.Add(processArrowLabel);
        processoProdutoAcabadoCard.Cursor = Cursors.Hand;
        processoProdutoAcabadoCard.Location = new Point(284, 336);
        processoProdutoAcabadoCard.Name = "processoProdutoAcabadoCard";
        processoProdutoAcabadoCard.ShadowBlur = 0;
        processoProdutoAcabadoCard.ShadowOffsetY = 0;
        processoProdutoAcabadoCard.Size = new Size(240, 250);
        processoProdutoAcabadoCard.TabIndex = 1;
        // 
        // processIconPanel
        // 
        processIconPanel.BackColor = Color.Transparent;
        processIconPanel.BorderRadius = 9;
        processIconPanel.Controls.Add(processIconLabel);
        processIconPanel.Cursor = Cursors.Hand;
        processIconPanel.FillColor = Color.FromArgb(253, 228, 211);
        processIconPanel.Location = new Point(92, 20);
        processIconPanel.Name = "processIconPanel";
        processIconPanel.ShadowBlur = 0;
        processIconPanel.ShadowOffsetY = 0;
        processIconPanel.Size = new Size(56, 56);
        processIconPanel.TabIndex = 0;
        // 
        // processIconLabel
        // 
        processIconLabel.BackColor = Color.Transparent;
        processIconLabel.Cursor = Cursors.Hand;
        processIconLabel.Dock = DockStyle.Fill;
        processIconLabel.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        processIconLabel.ForeColor = Color.FromArgb(200, 78, 10);
        processIconLabel.Image = (Image)Properties.Resources.ResourceManager.GetObject("producao_24x_red");
        processIconLabel.ImageAlign = ContentAlignment.MiddleCenter;
        processIconLabel.Location = new Point(0, 0);
        processIconLabel.Name = "processIconLabel";
        processIconLabel.Size = new Size(56, 56);
        processIconLabel.TabIndex = 0;
        processIconLabel.Text = "";
        processIconLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // processTitleLabel
        // 
        processTitleLabel.BackColor = Color.Transparent;
        processTitleLabel.Cursor = Cursors.Hand;
        processTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        processTitleLabel.ForeColor = Color.FromArgb(17, 24, 39);
        processTitleLabel.Location = new Point(20, 92);
        processTitleLabel.Name = "processTitleLabel";
        processTitleLabel.Size = new Size(202, 62);
        processTitleLabel.TabIndex = 1;
        processTitleLabel.Text = "Produto\r\nAcabado";
        processTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // processDescriptionLabel
        // 
        processDescriptionLabel.BackColor = Color.Transparent;
        processDescriptionLabel.Cursor = Cursors.Hand;
        processDescriptionLabel.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        processDescriptionLabel.ForeColor = Color.FromArgb(75, 85, 99);
        processDescriptionLabel.Location = new Point(20, 156);
        processDescriptionLabel.Name = "processDescriptionLabel";
        processDescriptionLabel.Size = new Size(175, 46);
        processDescriptionLabel.TabIndex = 2;
        processDescriptionLabel.Text = "Leitura e controle do\r\nproduto acabado.";
        processDescriptionLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // processStatusLabel
        // 
        processStatusLabel.BackColor = Color.FromArgb(220, 252, 231);
        processStatusLabel.Cursor = Cursors.Hand;
        processStatusLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        processStatusLabel.ForeColor = Color.FromArgb(22, 163, 74);
        processStatusLabel.Location = new Point(20, 214);
        processStatusLabel.Name = "processStatusLabel";
        processStatusLabel.Size = new Size(82, 28);
        processStatusLabel.TabIndex = 3;
        processStatusLabel.Text = "Disponível";
        processStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // processShortcutLabel
        // 
        processShortcutLabel.BackColor = Color.FromArgb(243, 244, 246);
        processShortcutLabel.Cursor = Cursors.Hand;
        processShortcutLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        processShortcutLabel.ForeColor = Color.FromArgb(75, 85, 99);
        processShortcutLabel.Location = new Point(110, 214);
        processShortcutLabel.Name = "processShortcutLabel";
        processShortcutLabel.Size = new Size(38, 28);
        processShortcutLabel.TabIndex = 4;
        processShortcutLabel.Text = "F2";
        processShortcutLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // processArrowLabel
        // 
        processArrowLabel.BackColor = Color.Transparent;
        processArrowLabel.Cursor = Cursors.Hand;
        processArrowLabel.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
        processArrowLabel.ForeColor = Color.FromArgb(200, 78, 10);
        processArrowLabel.Location = new Point(190, 207);
        processArrowLabel.Name = "processArrowLabel";
        processArrowLabel.Size = new Size(32, 36);
        processArrowLabel.TabIndex = 5;
        processArrowLabel.Text = "→";
        processArrowLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ordensAndamentoCard
        //
        ordensAndamentoCard.BackColor = Color.Transparent;
        ordensAndamentoCard.BorderColor = Color.FromArgb(226, 232, 240);
        ordensAndamentoCard.Controls.Add(ordensIconPanel);
        ordensAndamentoCard.Controls.Add(ordensTitleLabel);
        ordensAndamentoCard.Controls.Add(ordensDescriptionLabel);
        ordensAndamentoCard.Controls.Add(ordensStatusLabel);
        ordensAndamentoCard.Controls.Add(ordensShortcutLabel);
        ordensAndamentoCard.Controls.Add(ordensArrowLabel);
        ordensAndamentoCard.Cursor = Cursors.Hand;
        ordensAndamentoCard.Location = new Point(540, 336);
        ordensAndamentoCard.Name = "ordensAndamentoCard";
        ordensAndamentoCard.ShadowBlur = 0;
        ordensAndamentoCard.ShadowOffsetY = 0;
        ordensAndamentoCard.Size = new Size(240, 250);
        ordensAndamentoCard.TabIndex = 3;
        //
        // ordensIconPanel
        //
        ordensIconPanel.BackColor = Color.Transparent;
        ordensIconPanel.BorderRadius = 9;
        ordensIconPanel.Controls.Add(ordensIconLabel);
        ordensIconPanel.Cursor = Cursors.Hand;
        ordensIconPanel.FillColor = Color.FromArgb(253, 228, 211);
        ordensIconPanel.Location = new Point(92, 20);
        ordensIconPanel.Name = "ordensIconPanel";
        ordensIconPanel.ShadowBlur = 0;
        ordensIconPanel.ShadowOffsetY = 0;
        ordensIconPanel.Size = new Size(56, 56);
        ordensIconPanel.TabIndex = 0;
        //
        // ordensIconLabel
        //
        ordensIconLabel.BackColor = Color.Transparent;
        ordensIconLabel.Cursor = Cursors.Hand;
        ordensIconLabel.Dock = DockStyle.Fill;
        ordensIconLabel.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        ordensIconLabel.ForeColor = Color.FromArgb(200, 78, 10);
        ordensIconLabel.ImageAlign = ContentAlignment.MiddleCenter;
        ordensIconLabel.Location = new Point(0, 0);
        ordensIconLabel.Name = "ordensIconLabel";
        ordensIconLabel.Size = new Size(56, 56);
        ordensIconLabel.TabIndex = 0;
        ordensIconLabel.Text = "";
        ordensIconLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ordensTitleLabel
        //
        ordensTitleLabel.BackColor = Color.Transparent;
        ordensTitleLabel.Cursor = Cursors.Hand;
        ordensTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        ordensTitleLabel.ForeColor = Color.FromArgb(17, 24, 39);
        ordensTitleLabel.Location = new Point(20, 92);
        ordensTitleLabel.Name = "ordensTitleLabel";
        ordensTitleLabel.Size = new Size(202, 62);
        ordensTitleLabel.TabIndex = 1;
        ordensTitleLabel.Text = "Ordens em\r\nAndamento";
        ordensTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ordensDescriptionLabel
        //
        ordensDescriptionLabel.BackColor = Color.Transparent;
        ordensDescriptionLabel.Cursor = Cursors.Hand;
        ordensDescriptionLabel.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        ordensDescriptionLabel.ForeColor = Color.FromArgb(75, 85, 99);
        ordensDescriptionLabel.Location = new Point(20, 156);
        ordensDescriptionLabel.Name = "ordensDescriptionLabel";
        ordensDescriptionLabel.Size = new Size(175, 46);
        ordensDescriptionLabel.TabIndex = 2;
        ordensDescriptionLabel.Text = "Consulta das ordens em\r\nexecução / Integração SAP.";
        ordensDescriptionLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ordensStatusLabel
        //
        ordensStatusLabel.BackColor = Color.FromArgb(220, 252, 231);
        ordensStatusLabel.Cursor = Cursors.Hand;
        ordensStatusLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        ordensStatusLabel.ForeColor = Color.FromArgb(22, 163, 74);
        ordensStatusLabel.Location = new Point(20, 214);
        ordensStatusLabel.Name = "ordensStatusLabel";
        ordensStatusLabel.Size = new Size(82, 28);
        ordensStatusLabel.TabIndex = 3;
        ordensStatusLabel.Text = "Disponível";
        ordensStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ordensShortcutLabel
        //
        ordensShortcutLabel.BackColor = Color.FromArgb(243, 244, 246);
        ordensShortcutLabel.Cursor = Cursors.Hand;
        ordensShortcutLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        ordensShortcutLabel.ForeColor = Color.FromArgb(75, 85, 99);
        ordensShortcutLabel.Location = new Point(110, 214);
        ordensShortcutLabel.Name = "ordensShortcutLabel";
        ordensShortcutLabel.Size = new Size(38, 28);
        ordensShortcutLabel.TabIndex = 4;
        ordensShortcutLabel.Text = "F3";
        ordensShortcutLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ordensArrowLabel
        //
        ordensArrowLabel.BackColor = Color.Transparent;
        ordensArrowLabel.Cursor = Cursors.Hand;
        ordensArrowLabel.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
        ordensArrowLabel.ForeColor = Color.FromArgb(200, 78, 10);
        ordensArrowLabel.Location = new Point(190, 207);
        ordensArrowLabel.Name = "ordensArrowLabel";
        ordensArrowLabel.Size = new Size(32, 36);
        ordensArrowLabel.TabIndex = 5;
        ordensArrowLabel.Text = "→";
        ordensArrowLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // controleApontamentosCard
        //
        controleApontamentosCard.BackColor = Color.Transparent;
        controleApontamentosCard.BorderColor = Color.FromArgb(226, 232, 240);
        controleApontamentosCard.Controls.Add(apontamentosIconPanel);
        controleApontamentosCard.Controls.Add(apontamentosTitleLabel);
        controleApontamentosCard.Controls.Add(apontamentosDescriptionLabel);
        controleApontamentosCard.Controls.Add(apontamentosStatusLabel);
        controleApontamentosCard.Controls.Add(apontamentosShortcutLabel);
        controleApontamentosCard.Controls.Add(apontamentosArrowLabel);
        controleApontamentosCard.Cursor = Cursors.Hand;
        controleApontamentosCard.Location = new Point(796, 336);
        controleApontamentosCard.Name = "controleApontamentosCard";
        controleApontamentosCard.ShadowBlur = 0;
        controleApontamentosCard.ShadowOffsetY = 0;
        controleApontamentosCard.Size = new Size(240, 250);
        controleApontamentosCard.TabIndex = 4;
        //
        // apontamentosIconPanel
        //
        apontamentosIconPanel.BackColor = Color.Transparent;
        apontamentosIconPanel.BorderRadius = 9;
        apontamentosIconPanel.Controls.Add(apontamentosIconLabel);
        apontamentosIconPanel.Cursor = Cursors.Hand;
        apontamentosIconPanel.FillColor = Color.FromArgb(253, 228, 211);
        apontamentosIconPanel.Location = new Point(92, 20);
        apontamentosIconPanel.Name = "apontamentosIconPanel";
        apontamentosIconPanel.ShadowBlur = 0;
        apontamentosIconPanel.ShadowOffsetY = 0;
        apontamentosIconPanel.Size = new Size(56, 56);
        apontamentosIconPanel.TabIndex = 0;
        //
        // apontamentosIconLabel
        //
        apontamentosIconLabel.BackColor = Color.Transparent;
        apontamentosIconLabel.Cursor = Cursors.Hand;
        apontamentosIconLabel.Dock = DockStyle.Fill;
        apontamentosIconLabel.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        apontamentosIconLabel.ForeColor = Color.FromArgb(200, 78, 10);
        apontamentosIconLabel.ImageAlign = ContentAlignment.MiddleCenter;
        apontamentosIconLabel.Location = new Point(0, 0);
        apontamentosIconLabel.Name = "apontamentosIconLabel";
        apontamentosIconLabel.Size = new Size(56, 56);
        apontamentosIconLabel.TabIndex = 0;
        apontamentosIconLabel.Text = "";
        apontamentosIconLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // apontamentosTitleLabel
        //
        apontamentosTitleLabel.BackColor = Color.Transparent;
        apontamentosTitleLabel.Cursor = Cursors.Hand;
        apontamentosTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        apontamentosTitleLabel.ForeColor = Color.FromArgb(17, 24, 39);
        apontamentosTitleLabel.Location = new Point(20, 92);
        apontamentosTitleLabel.Name = "apontamentosTitleLabel";
        apontamentosTitleLabel.Size = new Size(202, 62);
        apontamentosTitleLabel.TabIndex = 1;
        apontamentosTitleLabel.Text = "Controle de\r\nApontamentos";
        apontamentosTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // apontamentosDescriptionLabel
        //
        apontamentosDescriptionLabel.BackColor = Color.Transparent;
        apontamentosDescriptionLabel.Cursor = Cursors.Hand;
        apontamentosDescriptionLabel.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        apontamentosDescriptionLabel.ForeColor = Color.FromArgb(75, 85, 99);
        apontamentosDescriptionLabel.Location = new Point(20, 156);
        apontamentosDescriptionLabel.Name = "apontamentosDescriptionLabel";
        apontamentosDescriptionLabel.Size = new Size(202, 46);
        apontamentosDescriptionLabel.TabIndex = 2;
        apontamentosDescriptionLabel.Text = "Leitura e controle das\r\noperações da ordem de produção.";
        apontamentosDescriptionLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // apontamentosStatusLabel
        //
        apontamentosStatusLabel.BackColor = Color.FromArgb(220, 252, 231);
        apontamentosStatusLabel.Cursor = Cursors.Hand;
        apontamentosStatusLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        apontamentosStatusLabel.ForeColor = Color.FromArgb(22, 163, 74);
        apontamentosStatusLabel.Location = new Point(20, 214);
        apontamentosStatusLabel.Name = "apontamentosStatusLabel";
        apontamentosStatusLabel.Size = new Size(82, 28);
        apontamentosStatusLabel.TabIndex = 3;
        apontamentosStatusLabel.Text = "Disponível";
        apontamentosStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // apontamentosShortcutLabel
        //
        apontamentosShortcutLabel.BackColor = Color.FromArgb(243, 244, 246);
        apontamentosShortcutLabel.Cursor = Cursors.Hand;
        apontamentosShortcutLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        apontamentosShortcutLabel.ForeColor = Color.FromArgb(75, 85, 99);
        apontamentosShortcutLabel.Location = new Point(110, 214);
        apontamentosShortcutLabel.Name = "apontamentosShortcutLabel";
        apontamentosShortcutLabel.Size = new Size(38, 28);
        apontamentosShortcutLabel.TabIndex = 4;
        apontamentosShortcutLabel.Text = "F4";
        apontamentosShortcutLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // apontamentosArrowLabel
        //
        apontamentosArrowLabel.BackColor = Color.Transparent;
        apontamentosArrowLabel.Cursor = Cursors.Hand;
        apontamentosArrowLabel.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
        apontamentosArrowLabel.ForeColor = Color.FromArgb(200, 78, 10);
        apontamentosArrowLabel.Location = new Point(190, 207);
        apontamentosArrowLabel.Name = "apontamentosArrowLabel";
        apontamentosArrowLabel.Size = new Size(32, 36);
        apontamentosArrowLabel.TabIndex = 5;
        apontamentosArrowLabel.Text = "→";
        apontamentosArrowLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaProdutoCard
        //
        entradaProdutoCard.BackColor = Color.Transparent;
        entradaProdutoCard.BorderColor = Color.FromArgb(226, 232, 240);
        entradaProdutoCard.Controls.Add(entradaIconPanel);
        entradaProdutoCard.Controls.Add(entradaTitleLabel);
        entradaProdutoCard.Controls.Add(entradaDescriptionLabel);
        entradaProdutoCard.Controls.Add(entradaStatusLabel);
        entradaProdutoCard.Controls.Add(entradaShortcutLabel);
        entradaProdutoCard.Controls.Add(entradaArrowLabel);
        entradaProdutoCard.Cursor = Cursors.Hand;
        entradaProdutoCard.Location = new Point(28, 70);
        entradaProdutoCard.Name = "entradaProdutoCard";
        entradaProdutoCard.ShadowBlur = 0;
        entradaProdutoCard.ShadowOffsetY = 0;
        entradaProdutoCard.Size = new Size(240, 250);
        entradaProdutoCard.TabIndex = 4;
        //
        // entradaIconPanel
        //
        entradaIconPanel.BackColor = Color.Transparent;
        entradaIconPanel.BorderRadius = 9;
        entradaIconPanel.Controls.Add(entradaIconLabel);
        entradaIconPanel.Cursor = Cursors.Hand;
        entradaIconPanel.FillColor = Color.FromArgb(253, 228, 211);
        entradaIconPanel.Location = new Point(92, 20);
        entradaIconPanel.Name = "entradaIconPanel";
        entradaIconPanel.ShadowBlur = 0;
        entradaIconPanel.ShadowOffsetY = 0;
        entradaIconPanel.Size = new Size(56, 56);
        entradaIconPanel.TabIndex = 0;
        //
        // entradaIconLabel
        //
        entradaIconLabel.BackColor = Color.Transparent;
        entradaIconLabel.Cursor = Cursors.Hand;
        entradaIconLabel.Dock = DockStyle.Fill;
        entradaIconLabel.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        entradaIconLabel.ForeColor = Color.FromArgb(200, 78, 10);
        entradaIconLabel.ImageAlign = ContentAlignment.MiddleCenter;
        entradaIconLabel.Location = new Point(0, 0);
        entradaIconLabel.Name = "entradaIconLabel";
        entradaIconLabel.Size = new Size(56, 56);
        entradaIconLabel.TabIndex = 0;
        entradaIconLabel.Text = "";
        entradaIconLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaTitleLabel
        //
        entradaTitleLabel.BackColor = Color.Transparent;
        entradaTitleLabel.Cursor = Cursors.Hand;
        entradaTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        entradaTitleLabel.ForeColor = Color.FromArgb(17, 24, 39);
        entradaTitleLabel.Location = new Point(20, 92);
        entradaTitleLabel.Name = "entradaTitleLabel";
        entradaTitleLabel.Size = new Size(202, 62);
        entradaTitleLabel.TabIndex = 1;
        entradaTitleLabel.Text = "Recebimento de\r\nMercadoria";
        entradaTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaDescriptionLabel
        //
        entradaDescriptionLabel.BackColor = Color.Transparent;
        entradaDescriptionLabel.Cursor = Cursors.Hand;
        entradaDescriptionLabel.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        entradaDescriptionLabel.ForeColor = Color.FromArgb(75, 85, 99);
        entradaDescriptionLabel.Location = new Point(20, 156);
        entradaDescriptionLabel.Name = "entradaDescriptionLabel";
        entradaDescriptionLabel.Size = new Size(175, 46);
        entradaDescriptionLabel.TabIndex = 2;
        entradaDescriptionLabel.Text = "Pesagem e recebimento de mercadorias\r\nvia pedido de compra / SAP.";
        entradaDescriptionLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaStatusLabel
        //
        entradaStatusLabel.BackColor = Color.FromArgb(220, 252, 231);
        entradaStatusLabel.Cursor = Cursors.Hand;
        entradaStatusLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        entradaStatusLabel.ForeColor = Color.FromArgb(22, 163, 74);
        entradaStatusLabel.Location = new Point(20, 214);
        entradaStatusLabel.Name = "entradaStatusLabel";
        entradaStatusLabel.Size = new Size(82, 28);
        entradaStatusLabel.TabIndex = 3;
        entradaStatusLabel.Text = "Disponível";
        entradaStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaShortcutLabel
        //
        entradaShortcutLabel.BackColor = Color.FromArgb(243, 244, 246);
        entradaShortcutLabel.Cursor = Cursors.Hand;
        entradaShortcutLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        entradaShortcutLabel.ForeColor = Color.FromArgb(75, 85, 99);
        entradaShortcutLabel.Location = new Point(110, 214);
        entradaShortcutLabel.Name = "entradaShortcutLabel";
        entradaShortcutLabel.Size = new Size(38, 28);
        entradaShortcutLabel.TabIndex = 4;
        entradaShortcutLabel.Text = "F1";
        entradaShortcutLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaArrowLabel
        //
        entradaArrowLabel.BackColor = Color.Transparent;
        entradaArrowLabel.Cursor = Cursors.Hand;
        entradaArrowLabel.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
        entradaArrowLabel.ForeColor = Color.FromArgb(200, 78, 10);
        entradaArrowLabel.Location = new Point(190, 207);
        entradaArrowLabel.Name = "entradaArrowLabel";
        entradaArrowLabel.Size = new Size(32, 36);
        entradaArrowLabel.TabIndex = 5;
        entradaArrowLabel.Text = "→";
        entradaArrowLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaQuimicosCard
        //
        entradaQuimicosCard.BackColor = Color.Transparent;
        entradaQuimicosCard.BorderColor = Color.FromArgb(226, 232, 240);
        entradaQuimicosCard.Controls.Add(entradaQuimicosIconPanel);
        entradaQuimicosCard.Controls.Add(entradaQuimicosTitleLabel);
        entradaQuimicosCard.Controls.Add(entradaQuimicosDescriptionLabel);
        entradaQuimicosCard.Controls.Add(entradaQuimicosStatusLabel);
        entradaQuimicosCard.Controls.Add(entradaQuimicosShortcutLabel);
        entradaQuimicosCard.Controls.Add(entradaQuimicosArrowLabel);
        entradaQuimicosCard.Cursor = Cursors.Hand;
        entradaQuimicosCard.Location = new Point(284, 70);
        entradaQuimicosCard.Name = "entradaQuimicosCard";
        entradaQuimicosCard.ShadowBlur = 0;
        entradaQuimicosCard.ShadowOffsetY = 0;
        entradaQuimicosCard.Size = new Size(240, 250);
        entradaQuimicosCard.TabIndex = 10;
        // GATE 073: a porta de "Entrada de Químicos" deixa de existir para o operador (Recebimento de
        // Mercadoria absorve ROH+HIBE). Card oculto e não navegável; F3..F9 permanecem inalterados.
        entradaQuimicosCard.Visible = false;
        //
        // entradaQuimicosIconPanel
        //
        entradaQuimicosIconPanel.BackColor = Color.Transparent;
        entradaQuimicosIconPanel.BorderRadius = 9;
        entradaQuimicosIconPanel.Controls.Add(entradaQuimicosIconLabel);
        entradaQuimicosIconPanel.Cursor = Cursors.Hand;
        entradaQuimicosIconPanel.FillColor = Color.FromArgb(253, 228, 211);
        entradaQuimicosIconPanel.Location = new Point(92, 20);
        entradaQuimicosIconPanel.Name = "entradaQuimicosIconPanel";
        entradaQuimicosIconPanel.ShadowBlur = 0;
        entradaQuimicosIconPanel.ShadowOffsetY = 0;
        entradaQuimicosIconPanel.Size = new Size(56, 56);
        entradaQuimicosIconPanel.TabIndex = 0;
        //
        // entradaQuimicosIconLabel
        //
        entradaQuimicosIconLabel.BackColor = Color.Transparent;
        entradaQuimicosIconLabel.Cursor = Cursors.Hand;
        entradaQuimicosIconLabel.Dock = DockStyle.Fill;
        entradaQuimicosIconLabel.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        entradaQuimicosIconLabel.ForeColor = Color.FromArgb(200, 78, 10);
        entradaQuimicosIconLabel.ImageAlign = ContentAlignment.MiddleCenter;
        entradaQuimicosIconLabel.Location = new Point(0, 0);
        entradaQuimicosIconLabel.Name = "entradaQuimicosIconLabel";
        entradaQuimicosIconLabel.Size = new Size(56, 56);
        entradaQuimicosIconLabel.TabIndex = 0;
        entradaQuimicosIconLabel.Text = "";
        entradaQuimicosIconLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaQuimicosTitleLabel
        //
        entradaQuimicosTitleLabel.BackColor = Color.Transparent;
        entradaQuimicosTitleLabel.Cursor = Cursors.Hand;
        entradaQuimicosTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        entradaQuimicosTitleLabel.ForeColor = Color.FromArgb(17, 24, 39);
        entradaQuimicosTitleLabel.Location = new Point(20, 92);
        entradaQuimicosTitleLabel.Name = "entradaQuimicosTitleLabel";
        entradaQuimicosTitleLabel.Size = new Size(202, 62);
        entradaQuimicosTitleLabel.TabIndex = 1;
        entradaQuimicosTitleLabel.Text = "Entrada de\r\nQuímicos";
        entradaQuimicosTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaQuimicosDescriptionLabel
        //
        entradaQuimicosDescriptionLabel.BackColor = Color.Transparent;
        entradaQuimicosDescriptionLabel.Cursor = Cursors.Hand;
        entradaQuimicosDescriptionLabel.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        entradaQuimicosDescriptionLabel.ForeColor = Color.FromArgb(75, 85, 99);
        entradaQuimicosDescriptionLabel.Location = new Point(20, 156);
        entradaQuimicosDescriptionLabel.Name = "entradaQuimicosDescriptionLabel";
        entradaQuimicosDescriptionLabel.Size = new Size(175, 46);
        entradaQuimicosDescriptionLabel.TabIndex = 2;
        entradaQuimicosDescriptionLabel.Text = "Entrada 101 de químicos\r\nvia pedido de compra / SAP.";
        entradaQuimicosDescriptionLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaQuimicosStatusLabel
        //
        entradaQuimicosStatusLabel.BackColor = Color.FromArgb(220, 252, 231);
        entradaQuimicosStatusLabel.Cursor = Cursors.Hand;
        entradaQuimicosStatusLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        entradaQuimicosStatusLabel.ForeColor = Color.FromArgb(22, 163, 74);
        entradaQuimicosStatusLabel.Location = new Point(20, 214);
        entradaQuimicosStatusLabel.Name = "entradaQuimicosStatusLabel";
        entradaQuimicosStatusLabel.Size = new Size(82, 28);
        entradaQuimicosStatusLabel.TabIndex = 3;
        entradaQuimicosStatusLabel.Text = "Disponível";
        entradaQuimicosStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaQuimicosShortcutLabel
        //
        entradaQuimicosShortcutLabel.BackColor = Color.FromArgb(243, 244, 246);
        entradaQuimicosShortcutLabel.Cursor = Cursors.Hand;
        entradaQuimicosShortcutLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        entradaQuimicosShortcutLabel.ForeColor = Color.FromArgb(75, 85, 99);
        entradaQuimicosShortcutLabel.Location = new Point(110, 214);
        entradaQuimicosShortcutLabel.Name = "entradaQuimicosShortcutLabel";
        entradaQuimicosShortcutLabel.Size = new Size(38, 28);
        entradaQuimicosShortcutLabel.TabIndex = 4;
        entradaQuimicosShortcutLabel.Text = "";
        entradaQuimicosShortcutLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // entradaQuimicosArrowLabel
        //
        entradaQuimicosArrowLabel.BackColor = Color.Transparent;
        entradaQuimicosArrowLabel.Cursor = Cursors.Hand;
        entradaQuimicosArrowLabel.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
        entradaQuimicosArrowLabel.ForeColor = Color.FromArgb(200, 78, 10);
        entradaQuimicosArrowLabel.Location = new Point(190, 207);
        entradaQuimicosArrowLabel.Name = "entradaQuimicosArrowLabel";
        entradaQuimicosArrowLabel.Size = new Size(32, 36);
        entradaQuimicosArrowLabel.TabIndex = 5;
        entradaQuimicosArrowLabel.Text = "→";
        entradaQuimicosArrowLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ProcessoProducaoForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 248, 250);
        Controls.Add(contentPanel);
        Name = "ProcessoProducaoForm";
        Size = new Size(900, 560);
        contentPanel.ResumeLayout(false);
        processoProdutoAcabadoCard.ResumeLayout(false);
        processIconPanel.ResumeLayout(false);
        ordensAndamentoCard.ResumeLayout(false);
        ordensIconPanel.ResumeLayout(false);
        entradaProdutoCard.ResumeLayout(false);
        entradaIconPanel.ResumeLayout(false);
        entradaQuimicosCard.ResumeLayout(false);
        entradaQuimicosIconPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}





