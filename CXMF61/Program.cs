using System.Text;
using CXMF61.Interfaces;
using CXMF61.Services;
using CXMF61.UI;

const string ScoreFilePath = "scores.json";

// A magyar ékezetes betűk helyes megjelenítéséhez.
Console.OutputEncoding = Encoding.UTF8;

IUserInterface userInterface = new ConsoleUserInterface();
IScoreRepository scoreRepository = new JsonScoreRepository(ScoreFilePath, userInterface);
IScoreboardService scoreboardService = new ScoreboardService(scoreRepository);

new ScoreboardMenu(scoreboardService, userInterface).Run();
