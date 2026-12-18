namespace Model;
public static class Seed
{
    public static List<Agent> Create() => new()
    {
        new() { Id = 1, Name = "Бен Биггер", Faction = "Белобог", Attribute = "Огонь", Specialty = "Оборона", Rank = "A", ImageFile = "ben.png" },
        new() { Id = 2, Name = "Билли Кид", Faction = "Хитрые зайцы", Attribute = "Физический", Specialty = "Нападение", Rank = "A", ImageFile = "billy.png" },
        new() { Id = 3, Name = "Николь Демара", Faction = "Хитрые зайцы", Attribute = "Эфир", Specialty = "Поддержка", Rank = "A", ImageFile = "nicole.png" },
        new() { Id = 4, Name = "Энби Демара", Faction = "Хитрые зайцы", Attribute = "Электро", Specialty = "Устрашение", Rank = "A", ImageFile = "anby.png" },
        new() { Id = 5, Name = "Нэкомата", Faction = "Хитрые зайцы", Attribute = "Физический", Specialty = "Нападение", Rank = "S", ImageFile = "nekomata.png" },
        new() { Id = 6, Name = "Коляда Белобог", Faction = "Белобог", Attribute = "Огонь", Specialty = "Устрашение", Rank = "S", ImageFile = "koleda.png" }
    };
}
