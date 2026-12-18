using Shared;
using System.Drawing;
namespace WinFormsView;
public partial class MainForm : Form, IView
{
    public event EventHandler? ListRequested;
    public event EventHandler<AgentEventArgs>? ReadRequested;
    public event EventHandler<AgentEventArgs>? AddRequested;
    public event EventHandler<AgentEventArgs>? UpdateRequested;
    public event EventHandler<AgentEventArgs>? DeleteRequested;
    public event EventHandler<AgentEventArgs>? FilterRequested;
    public event EventHandler? GroupRequested;
    private int selectedId;
    public MainForm()
    {
        InitializeComponent();
        LoadPictures();
    }
    public void DisplayList(List<AgentDto> items)
    {
        grid.DataSource = items;
        if (items.Count > 0) { grid.Rows[0].Selected = true; ReadRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = items[0].Id })); } else ClearEditor();
        status.Text = $"Агентов: {items.Count}";
    }
    public void DisplayAgent(AgentDto? a)
    {
        if (a == null) { ClearEditor(); return; }
        selectedId = a.Id; name.Text = a.Name; faction.Text = a.Faction; attribute.Text = a.Attribute;
        specialty.Text = a.Specialty; rank.Text = a.Rank; image.Text = a.ImageFile; ShowPicture(a.ImageFile);
    }
    public void DisplayMessage(string text) => status.Text = text;
    public void DisplayError(string text) => MessageBox.Show(text, "Ошибка");
    public void DisplayGroups(Dictionary<string, int> groups) => ShowGroups(groups);
    private void ShowGroups(Dictionary<string, int> groups)
    {
        using var form = new GroupsForm(groups);
        form.ShowDialog(this);
    }
    private void ShowPicture(string file)
    {
        picture.Image?.Dispose(); picture.Image = null;
        if (string.IsNullOrWhiteSpace(file)) return;
        var path = Path.IsPathRooted(file) ? file : Path.Combine(AppContext.BaseDirectory, "Assets", file);
        if (File.Exists(path)) { try { using var source = Image.FromFile(path); picture.Image = new Bitmap(source); } catch (ArgumentException) { } }
    }
    private AgentDto GetAgent() => new() { Id = selectedId, Name = name.Text.Trim(), Faction = faction.Text.Trim(), Attribute = attribute.Text.Trim(), Specialty = specialty.Text.Trim(), Rank = rank.Text, ImageFile = image.Text.Trim() };
    private void ClearEditor()
    {
        selectedId = 0; grid.ClearSelection(); name.Clear(); faction.Clear(); attribute.Clear(); specialty.Clear(); rank.SelectedIndex = 0; image.Text = ""; ShowPicture("");
    }
    private void RequireSelection() { if (selectedId == 0) throw new InvalidOperationException("Выберите агента."); }


    private void Filter_Click(object? sender, EventArgs e)
    {
        try
        {
            FilterRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Faction = filter.Text }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void All_Click(object? sender, EventArgs e)
    {
        filter.Clear();
        try
        {
            ListRequested?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void Groups_Click(object? sender, EventArgs e)
    {
        try
        {
            GroupRequested?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is AgentDto agent && grid.SelectedRows.Count > 0)
        {
            try
            {
                ReadRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = agent.Id }));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }

    private void Image_TextChanged(object? sender, EventArgs e)
    {
        ShowPicture(image.Text);
    }

    private void ChooseImage_Click(object? sender, EventArgs e)
    {
        using (OpenFileDialog dialog = new OpenFileDialog())
        {
            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
                image.Text = dialog.FileName;
        }
    }

    private void New_Click(object? sender, EventArgs e)
    {
        ClearEditor();
    }

    private void Add_Click(object? sender, EventArgs e)
    {
        try
        {
            AddRequested?.Invoke(this, new AgentEventArgs(GetAgent()));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void Update_Click(object? sender, EventArgs e)
    {
        try
        {
            RequireSelection();
            UpdateRequested?.Invoke(this, new AgentEventArgs(GetAgent()));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void Delete_Click(object? sender, EventArgs e)
    {
        try
        {
            RequireSelection();
            DeleteRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = selectedId }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }


    private void MainForm_Shown(object? sender, EventArgs e)
    {
        ListRequested?.Invoke(this, EventArgs.Empty);
    }

    private void LoadPictures()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Assets");
        if (Directory.Exists(folder))
        {
            foreach (string file in Directory.GetFiles(folder, "*.png"))
                image.Items.Add(Path.GetFileName(file));
        }
    }
}
