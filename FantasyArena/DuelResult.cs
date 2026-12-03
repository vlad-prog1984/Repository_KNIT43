using System.Collections.Generic;
using System.Text;

namespace FantasyArena;

public class DuelResult
{
    public string WinnerName { get; }
    public string LoserName { get; }
    public int RoundsCount { get; }
    public int RemainingHealth { get; }
    public IReadOnlyList<string> BattleLogs { get; }

    public DuelResult(string winnerName, string loserName, int roundsCount, int remainingHealth, List<string> battleLogs)
    {
        WinnerName = winnerName;
        LoserName = loserName;
        RoundsCount = roundsCount;
        RemainingHealth = remainingHealth;
        BattleLogs = battleLogs.AsReadOnly();
    }

    public string GetSummary()
    {
        var sb = new StringBuilder();
        sb.AppendLine("========================================");
        sb.AppendLine($"ПЕРЕМОЖЕЦЬ ДУЕЛІ: {WinnerName}");
        sb.AppendLine($"Переможений: {LoserName}");
        sb.AppendLine($"Тривалість бою: {RoundsCount} раунд(ів)");
        sb.AppendLine($"Залишок здоров'я переможця: {RemainingHealth} HP");
        sb.AppendLine("========================================");
        return sb.ToString();
    }
}
