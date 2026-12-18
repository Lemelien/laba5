using Shared;
namespace ConsoleView;
public class ConsoleMenu : IView
{
    public event EventHandler? ListRequested;
    public event EventHandler<AgentEventArgs>? ReadRequested;
    public event EventHandler<AgentEventArgs>? AddRequested;
    public event EventHandler<AgentEventArgs>? UpdateRequested;
    public event EventHandler<AgentEventArgs>? DeleteRequested;
    public event EventHandler<AgentEventArgs>? FilterRequested;
    public event EventHandler? GroupRequested;
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\nZZZ / 1 Список | 2 Добавить | 3 Изменить | 4 Удалить | 5 Найти | 6 Фракция | 7 Атрибуты | 0 Выход");
            try
            {
                switch (Console.ReadLine())
                {
                    case "1": ListRequested?.Invoke(this, EventArgs.Empty); break;
                    case "2": AddRequested?.Invoke(this, new AgentEventArgs(Input())); break;
                    case "3": var id = ReadId(); var a = Input(); a.Id = id; UpdateRequested?.Invoke(this, new AgentEventArgs(a)); break;
                    case "4": DeleteRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = ReadId() })); break;
                    case "5": ReadRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = ReadId() })); break;
                    case "6": FilterRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Faction = Ask("Фракция") })); break;
                    case "7": GroupRequested?.Invoke(this, EventArgs.Empty); break;
                    case "0": case null: return;
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }
    private static int ReadId() => int.Parse(Ask("ID"));
    private static string Ask(string title) { Console.Write(title + ": "); return Console.ReadLine() ?? ""; }
    private static AgentDto Input() => new() { Name = Ask("Имя"), Faction = Ask("Фракция"), Attribute = Ask("Атрибут"), Specialty = Ask("Специализация"), Rank = Ask("Ранг A/S"), ImageFile = Ask("Имя картинки") };
    private static void Show(IEnumerable<AgentDto> agents)
    {
        foreach (var a in agents) Console.WriteLine($"{a.Id} | {a.Name} | {a.Faction} | {a.Attribute} | {a.Specialty} | {a.Rank}");
    }
    public void DisplayList(List<AgentDto> agents) => Show(agents);
    public void DisplayAgent(AgentDto? agent) { if (agent != null) Show(new[] { agent }); else Console.WriteLine("Не найден"); }
    public void DisplayMessage(string text) => Console.WriteLine(text);
    public void DisplayError(string text) => Console.WriteLine(text);
    public void DisplayGroups(Dictionary<string, int> groups)
    {
        foreach (var g in groups) Console.WriteLine($"{g.Key}: {g.Value}");
    }
}
