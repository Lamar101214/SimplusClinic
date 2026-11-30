using System.Drawing.Drawing2D;

namespace SimplusClinic.WinForms;

internal static class Theme
{
    // Core dark-mode color palette shared across all forms and controls
    public static readonly Color Background = ColorTranslator.FromHtml("#1E1E2E");
    public static readonly Color Surface = ColorTranslator.FromHtml("#252538");
    public static readonly Color Elevated = ColorTranslator.FromHtml("#303048");
    public static readonly Color Accent = ColorTranslator.FromHtml("#00ADB5");
    public static readonly Color Blue = ColorTranslator.FromHtml("#3A86FF");
    public static readonly Color Text = ColorTranslator.FromHtml("#EEEEEE");
    public static readonly Color Muted = ColorTranslator.FromHtml("#AAAABD");
    public static readonly Color Danger = ColorTranslator.FromHtml("#FF718B");
    public static readonly Color Success = ColorTranslator.FromHtml("#59D6B0");

    // Applies base background, foreground, and font styling to a container control
    public static void Apply(Control c)
    {
        c.BackColor = Background;
        c.ForeColor = Text;
        c.Font = new Font("Segoe UI", 10F);
    }

    // Creates a top-left-aligned label with consistent typography and bottom spacing
    public static Label Label(string text, int size = 10, Color? color = null)
        => new AlignedLabel
        {
            Text = text,
            AutoSize = true,
            ForeColor = color ?? Text,
            Font = new Font("Segoe UI", size),
            Margin = new Padding(0, 0, 0, 8),
            Padding = Padding.Empty,
            TextAlign = ContentAlignment.TopLeft
        };

    // Creates a styled primary action button with rounded corners and optional click handler
    public static Button Button(string text, EventHandler? click = null)
    {
        var b = new RoundedButton
        {
            Text = text,
            AutoSize = false,
            Size = new Size(130, 40),
            Margin = new Padding(0, 0, 10, 0)
        };

        if (click != null)
            b.Click += click;

        return b;
    }

    // Creates a standardized dark-themed text input box
    public static TextBox Input() => new()
    {
        BackColor = Elevated,
        ForeColor = Text,
        BorderStyle = BorderStyle.FixedSingle,
        Width = 185,
        MaxLength = 250
    };

    // Creates a standardized non-editable dark-themed dropdown list
    public static ComboBox Combo() => new()
    {
        BackColor = Elevated,
        ForeColor = Text,
        FlatStyle = FlatStyle.Flat,
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 240
    };

    // Builds a read-only, full-row-select DataGridView with dark styling and status-based text coloring
    public static DataGridView Grid()
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Surface,
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false,
            GridColor = Elevated,
            ColumnHeadersHeight = 44,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        };

        g.ColumnHeadersDefaultCellStyle = new()
        {
            BackColor = Elevated,
            ForeColor = Muted,
            Font = new Font("Segoe UI Semibold", 10),
            Padding = new Padding(10, 0, 0, 0),
            SelectionBackColor = Elevated
        };

        g.DefaultCellStyle = new()
        {
            BackColor = Surface,
            ForeColor = Text,
            SelectionBackColor = ColorTranslator.FromHtml("#164B57"),
            SelectionForeColor = Text,
            Padding = new Padding(10, 0, 0, 0),
            NullValue = "—"
        };

        g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#28283D");
        g.RowTemplate.Height = 46;

        // Color-code appointment status cells (Completed = green, Cancelled = red, Scheduled = blue)
        g.CellFormatting += (_, e) =>
        {
            if (e.Value is string s && s is "Scheduled" or "Completed" or "Cancelled")
                e.CellStyle!.ForeColor = s == "Completed" ? Success : s == "Cancelled" ? Danger : Blue;
        };

        return g;
    }

    // Appends proportional, non-sortable bound text columns to a DataGridView
    public static void Columns(DataGridView grid, params (string Property, string Title, int Weight)[] columns)
    {
        foreach (var c in columns)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = c.Property,
                HeaderText = c.Title,
                FillWeight = c.Weight,
                MinimumWidth = 70,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
    }
}

// Flat button with custom hover/active colors and a rounded-rectangle window region
internal sealed class RoundedButton : Button
{
    public RoundedButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Theme.Accent;
        ForeColor = Color.White;
        FlatAppearance.MouseOverBackColor = Theme.Blue;
        FlatAppearance.MouseDownBackColor = Theme.Elevated;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Semibold", 10);
        UseVisualStyleBackColor = false;
    }

    // Clips the button bounds to an 8px corner radius whenever resized
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Width < 16 || Height < 16)
            return;

        using var path = new GraphicsPath();
        const int d = 16;
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d, 0, d, d, 270, 90);
        path.AddArc(Width - d, Height - d, d, d, 0, 90);
        path.AddArc(0, Height - d, d, d, 90, 90);
        path.CloseFigure();

        var previous = Region;
        Region = new Region(path);
        previous?.Dispose();
    }
}

// Custom-painted label using GDI TextRenderer to avoid default GDI+ padding and mnemonic '&' parsing
internal sealed class AlignedLabel : Label
{
    protected override void OnPaint(PaintEventArgs e)
    {
        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            ClientRectangle,
            ForeColor,
            TextFormatFlags.Left |
            TextFormatFlags.Top |
            TextFormatFlags.NoPadding |
            TextFormatFlags.NoPrefix);
    }
}