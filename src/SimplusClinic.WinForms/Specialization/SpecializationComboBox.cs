using System.ComponentModel.DataAnnotations;

namespace SimplusClinic.WinForms;

internal sealed class SpecializationComboBox : ComboBox
{
    private string[] names = [];
    private bool updating;
    private bool loaded;

    public SpecializationComboBox()
    {
        DropDownStyle = ComboBoxStyle.DropDown;
        AutoCompleteMode = AutoCompleteMode.None;
        MaxDropDownItems = 10;
        BackColor = Color.FromArgb(37, 37, 56);
        ForeColor = Color.FromArgb(238, 238, 238);
        FlatStyle = FlatStyle.Flat;
        TextUpdate += (_, _) => RefreshSuggestions();
    }

    public void LoadNames(IEnumerable<string> options, string? existing)
    {
        // Preserve a legacy value when opening an existing doctor record.
        names = options.Append(existing ?? "")
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();
        Items.Clear();
        Items.AddRange(names);
        Text = existing ?? "";
        loaded = true;
    }

    private void RefreshSuggestions()
    {
        if (updating || !loaded || !Enabled) return;
        string typed = Text;
        int caret = SelectionStart;
        updating = true;
        try
        {
            var matches = SpecializationSearch.Find(names, typed);
            BeginUpdate();
            try
            {
                Items.Clear();
                Items.AddRange(matches);
                DroppedDown = matches.Length > 0 && Focused;
                Text = typed;
                SelectionStart = Math.Min(caret, Text.Length);
                SelectionLength = 0;
            }
            finally { EndUpdate(); }
        }
        finally { updating = false; }
    }

    public string ValidatedName()
    {
        // Never silently replace a doctor's specialty with a fuzzy match.
        if (!loaded)
            throw new ValidationException("The specialization directory has not loaded.");
        return names.FirstOrDefault(n => string.Equals(n, Text.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new ValidationException("Select a valid specialization from the suggestions.");
    }
}
