Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

Console.WriteLine($"До вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(25);
anastasia.TakeDamage(30);

Console.WriteLine($"После вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(-20);
Console.WriteLine($"После неверного урона: {yaroslav.Health}");

artem.TakeDamage(200);
Console.WriteLine($"После сильного урона, Артём: {artem.Health}");

yaroslav.Heal(10);
yaroslav.GainExperience(40);
yaroslav.GainExperience(25);

Console.WriteLine($"После лечения, Ярослав: {yaroslav.Health}");
Console.WriteLine($"Опыт Ярослава: {yaroslav.Experience}");

bool yaroslavAlive = yaroslav.IsAlive();
Console.WriteLine($"Ярослав жив: {yaroslavAlive}");
Console.WriteLine($"Артём жив: {artem.IsAlive()}");

if (yaroslavAlive) {
    Console.WriteLine("Ярослав может продолжать приключение.");
} else {
    Console.WriteLine("Ярослав больше не может сражаться.");
}

string info = yaroslav.GetInfo();
Console.WriteLine("Строка получена. Сейчас выведем её:");
Console.WriteLine(info);

Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());


Console.WriteLine("\n--- МОИ ИГРЫ ---");
Game game1 = new Game("Ведьмак 3: Дикая Охота", "RPG", 2015);
Game game2 = new Game("Minecraft", "Песочница", 2011);
Game game3 = new Game("Doom", "Шутер", 1993);

Console.WriteLine($"{game1.Title}, Рейтинг: {game1.Rating}");
Console.WriteLine($"{game2.Title}, Рейтинг: {game2.Rating}");
Console.WriteLine($"{game3.Title}, Рейтинг: {game3.Rating}");

Console.WriteLine($"Рейтинг Игры 1 до вызова: {game1.Rating}");
game1.ChangeRating(5);
Console.WriteLine($"Рейтинг Игры 1 после допустимого вызова: {game1.Rating}");
game1.ChangeRating(0);
Console.WriteLine($"Рейтинг Игры 1 после недопустимого вызова: {game1.Rating}");
