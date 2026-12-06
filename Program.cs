Game game1 = new Game("Ведьмак 3: Дикая Охота", "RPG", 2015);
Game game2 = new Game("Minecraft", "Песочница", 2011);
Game game3 = new Game("Doom", "Шутер", 1993);

Console.WriteLine(">>> Игра 1 <<<");
Console.WriteLine($"Название: {game1.Title}");
Console.WriteLine($"Жанр: {game1.Genre}");
Console.WriteLine($"Год выхода: {game1.ReleaseYear}");
Console.WriteLine($"Рейтинг: {game1.Rating}");

Console.WriteLine();

Console.WriteLine(">>> Игра 2 <<<");
Console.WriteLine($"Название: {game2.Title}");
Console.WriteLine($"Жанр: {game2.Genre}");
Console.WriteLine($"Год выхода: {game2.ReleaseYear}");
Console.WriteLine($"Рейтинг: {game2.Rating}");

Console.WriteLine();

Console.WriteLine(">>> Игра 3 <<<");
Console.WriteLine($"Название: {game3.Title}");
Console.WriteLine($"Жанр: {game3.Genre}");
Console.WriteLine($"Год выхода: {game3.ReleaseYear}");
Console.WriteLine($"Рейтинг: {game3.Rating}");