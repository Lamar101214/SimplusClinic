#nullable enable

namespace SimplusClinic.WinForms;

partial class AddressSelector
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel mainLayout;

    private Label lblRegion;
    private Label lblProvince;
    private Label lblMunicipality;
    private Label lblBarangay;
    private Label lblHouseNo;
    private Label lblStreet;
    private Label lblZipCode;
    private Label lblPreviewTitle;
    private Label lblPreview;

    private ComboBox cmbRegion;
    private ComboBox cmbProvince;
    private ComboBox cmbMunicipality;
    private ComboBox cmbBarangay;

    private TextBox txtHouseNo;
    private TextBox txtStreet;
    private TextBox txtZipCode;

    private Panel previewPanel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components =
            new System.ComponentModel.Container();

        mainLayout = new TableLayoutPanel();

        lblRegion = new Label();
        lblProvince = new Label();
        lblMunicipality = new Label();
        lblBarangay = new Label();
        lblHouseNo = new Label();
        lblStreet = new Label();
        lblZipCode = new Label();
        lblPreviewTitle = new Label();
        lblPreview = new Label();

        cmbRegion = new ComboBox();
        cmbProvince = new ComboBox();
        cmbMunicipality = new ComboBox();
        cmbBarangay = new ComboBox();

        txtHouseNo = new TextBox();
        txtStreet = new TextBox();
        txtZipCode = new TextBox();

        previewPanel = new Panel();

        SuspendLayout();
        mainLayout.SuspendLayout();
        previewPanel.SuspendLayout();

        // =============================================
        // COLORS
        // =============================================

        Color background =
            Color.FromArgb(30, 30, 46);

        Color elevated =
            Color.FromArgb(37, 37, 56);

        Color foreground =
            Color.FromArgb(238, 238, 238);

        Color muted =
            Color.FromArgb(160, 160, 180);

        Color accent =
            Color.FromArgb(0, 173, 181);

        // =============================================
        // MAIN LAYOUT
        // =============================================

        mainLayout.Name = "mainLayout";
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.BackColor = background;

        mainLayout.ColumnCount = 2;
        mainLayout.RowCount = 5;

        mainLayout.Padding = new Padding(8);

        mainLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        mainLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 68));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 68));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 68));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 68));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        // =============================================
        // LABELS
        // =============================================

        ConfigureLabel(
            lblRegion, "Region *", muted);

        ConfigureLabel(
            lblProvince, "Province", muted);

        ConfigureLabel(
            lblMunicipality,
            "City / Municipality *",
            muted);

        ConfigureLabel(
            lblBarangay, "Barangay *", muted);

        ConfigureLabel(
            lblHouseNo, "House number", muted);

        ConfigureLabel(
            lblStreet, "Street / Subdivision", muted);

        ConfigureLabel(
            lblZipCode, "ZIP code", muted);

        // =============================================
        // REGION COMBOBOX
        // =============================================

        ConfigureCombo(
            cmbRegion,
            "cmbRegion",
            elevated,
            foreground);

        cmbRegion.AccessibleName = "Region";
        cmbRegion.TabIndex = 0;

        // =============================================
        // PROVINCE COMBOBOX
        // =============================================

        ConfigureCombo(
            cmbProvince,
            "cmbProvince",
            elevated,
            foreground);

        cmbProvince.AccessibleName = "Province";
        cmbProvince.Enabled = false;
        cmbProvince.TabIndex = 1;

        // =============================================
        // MUNICIPALITY COMBOBOX
        // =============================================

        ConfigureCombo(
            cmbMunicipality,
            "cmbMunicipality",
            elevated,
            foreground);

        cmbMunicipality.AccessibleName =
            "City or Municipality";

        cmbMunicipality.Enabled = false;
        cmbMunicipality.TabIndex = 2;

        // =============================================
        // BARANGAY COMBOBOX
        // =============================================

        ConfigureCombo(
            cmbBarangay,
            "cmbBarangay",
            elevated,
            foreground);

        cmbBarangay.AccessibleName = "Barangay";
        cmbBarangay.Enabled = false;
        cmbBarangay.TabIndex = 3;

        // =============================================
        // HOUSE NUMBER
        // =============================================

        ConfigureTextBox(
            txtHouseNo,
            "txtHouseNo",
            "Enter house number",
            elevated,
            foreground);

        txtHouseNo.MaxLength = 30;
        txtHouseNo.TabIndex = 4;

        // =============================================
        // ZIP CODE
        // =============================================

        ConfigureTextBox(
            txtZipCode,
            "txtZipCode",
            "Enter ZIP code",
            elevated,
            foreground);

        txtZipCode.MaxLength = 4;
        txtZipCode.TabIndex = 5;

        // =============================================
        // STREET
        // =============================================

        ConfigureTextBox(
            txtStreet,
            "txtStreet",
            "Enter street or subdivision",
            elevated,
            foreground);

        txtStreet.MaxLength = 120;
        txtStreet.TabIndex = 6;

        // =============================================
        // ADD CONTROLS TO LAYOUT
        // =============================================

        mainLayout.Controls.Add(
            CreateField(lblRegion, cmbRegion),
            0, 0);

        mainLayout.Controls.Add(
            CreateField(lblProvince, cmbProvince),
            1, 0);

        mainLayout.Controls.Add(
            CreateField(
                lblMunicipality,
                cmbMunicipality),
            0, 1);

        mainLayout.Controls.Add(
            CreateField(lblBarangay, cmbBarangay),
            1, 1);

        mainLayout.Controls.Add(
            CreateField(lblHouseNo, txtHouseNo),
            0, 2);

        mainLayout.Controls.Add(
            CreateField(lblZipCode, txtZipCode),
            1, 2);

        var streetField =
            CreateField(lblStreet, txtStreet);

        mainLayout.Controls.Add(streetField, 0, 3);

        mainLayout.SetColumnSpan(streetField, 2);

        // =============================================
        // ADDRESS PREVIEW PANEL
        // =============================================

        previewPanel.Name = "previewPanel";
        previewPanel.Dock = DockStyle.Fill;
        previewPanel.BackColor = elevated;

        previewPanel.Padding = new Padding(12);

        previewPanel.Margin =
            new Padding(4, 4, 4, 4);

        // Preview title

        lblPreviewTitle.Name = "lblPreviewTitle";

        lblPreviewTitle.Text =
            "COMPLETE ADDRESS";

        lblPreviewTitle.ForeColor = muted;

        lblPreviewTitle.Font = new Font(
            "Segoe UI",
            9F,
            FontStyle.Bold);

        lblPreviewTitle.Dock = DockStyle.Top;
        lblPreviewTitle.Height = 24;

        // Preview content

        lblPreview.Name = "lblPreview";

        lblPreview.Text =
            "Select your Philippine address.";

        lblPreview.ForeColor = accent;

        lblPreview.Font = new Font(
            "Segoe UI",
            10F,
            FontStyle.Regular);

        lblPreview.Dock = DockStyle.Fill;

        lblPreview.TextAlign =
            ContentAlignment.TopLeft;

        lblPreview.AutoEllipsis = true;

        previewPanel.Controls.Add(lblPreview);
        previewPanel.Controls.Add(lblPreviewTitle);

        mainLayout.Controls.Add(previewPanel, 0, 4);

        mainLayout.SetColumnSpan(previewPanel, 2);

        // =============================================
        // USER CONTROL
        // =============================================

        AutoScaleDimensions = new SizeF(96F, 96F);

        AutoScaleMode = AutoScaleMode.Dpi;

        BackColor = background;
        ForeColor = foreground;

        Font = new Font(
            "Segoe UI",
            10F,
            FontStyle.Regular);

        Name = "AddressSelector";

        Size = new Size(740, 380);

        MinimumSize = new Size(0, 380);

        Controls.Add(mainLayout);

        previewPanel.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    // =============================================
    // LABEL STYLING
    // =============================================

    private static void ConfigureLabel(
        Label label,
        string text,
        Color foreground)
    {
        label.Text = text;
        label.ForeColor = foreground;

        label.Font = new Font(
            "Segoe UI",
            9F,
            FontStyle.Regular);

        label.Dock = DockStyle.Top;
        label.Height = 24;
        label.AutoSize = false;
    }

    // =============================================
    // COMBOBOX STYLING
    // =============================================

    private static void ConfigureCombo(
        ComboBox combo,
        string name,
        Color background,
        Color foreground)
    {
        combo.Name = name;

        combo.BackColor = background;
        combo.ForeColor = foreground;

        combo.Font = new Font(
            "Segoe UI",
            10F,
            FontStyle.Regular);

        combo.Dock = DockStyle.Top;

        combo.DropDownStyle =
            ComboBoxStyle.DropDownList;

        combo.FlatStyle = FlatStyle.Flat;

        combo.IntegralHeight = false;
        combo.MaxDropDownItems = 12;
        combo.DropDownHeight = 260;

        combo.AutoCompleteSource =
            AutoCompleteSource.ListItems;

        combo.AutoCompleteMode =
            combo.AutoCompleteMode = AutoCompleteMode.Suggest;
    }

    // =============================================
    // TEXTBOX STYLING
    // =============================================

    private static void ConfigureTextBox(
        TextBox textBox,
        string name,
        string placeholder,
        Color background,
        Color foreground)
    {
        textBox.Name = name;

        textBox.BackColor = background;
        textBox.ForeColor = foreground;

        textBox.Font = new Font(
            "Segoe UI",
            10F,
            FontStyle.Regular);

        textBox.BorderStyle =
            BorderStyle.FixedSingle;

        textBox.PlaceholderText = placeholder;

        textBox.Dock = DockStyle.Top;
    }

    // =============================================
    // FIELD CONTAINER
    // =============================================

    private static Panel CreateField(
        Label label,
        Control input)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,

            Margin = new Padding(
                4, 2, 12, 4)
        };

        panel.Controls.Add(input);
        panel.Controls.Add(label);

        return panel;
    }
}
