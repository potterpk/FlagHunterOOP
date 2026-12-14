using FlagHunter;

ConsoleUi.PrintTitle();

string name = "";
while (string.IsNullOrWhiteSpace(name))
    name = ConsoleUi.Prompt("Enter your hacker name: ").Trim();

var game = new Game(ChallengeFactory.CreateAll(), new Player(name));
game.Run();
