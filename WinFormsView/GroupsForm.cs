using System.Drawing;
namespace WinFormsView;
public class GroupsForm : Form
{
    public GroupsForm(Dictionary<string, int> groups)
    {
        Text = "ZZZ | Статистика агентов";
        ClientSize = new Size(420, 330);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(22, 23, 27);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 11);
        var title = new Label { Text = "// АТРИБУТЫ", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.FromArgb(220, 245, 50), Dock = DockStyle.Top, Height = 48, TextAlign = ContentAlignment.MiddleCenter };
        var list = new ListBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(35, 37, 43), ForeColor = Color.White, BorderStyle = BorderStyle.None, IntegralHeight = false };
        foreach (var group in groups) list.Items.Add($"{group.Key} — {group.Value}");
        var close = new Button { Text = "Закрыть", Dock = DockStyle.Bottom, Height = 38, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(220, 245, 50), ForeColor = Color.Black };
        close.Click += Close_Click;
        Padding = new Padding(12);
        Controls.Add(list); Controls.Add(close); Controls.Add(title);
    }
    private void Close_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
