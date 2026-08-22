// Test a generic mid-game position at 0-0 in 5pt match to verify the
// no-truncate filter delivers real cubeful equities for every move.
#r "src/GammonBase.GnuBgApi/bin/Debug/net10.0/GammonBase.GnuBgApi.dll"
using GammonBase.Gnubg;

var dataDir = @"C:\git\github\customation\gnubgapi\data";
var ctx = GnubgApiContext.Create();
ctx.Init(
    System.IO.Path.Combine(dataDir, "gnubg.weights"),
    System.IO.Path.Combine(dataDir, "gnubg.wd"),
    dataDir,
    false);

// Opening position at 5-pt match 0-0 with various dice.
const string Opening = "4HPwATDgc/ABMA";
const string MatchId00of5 = "cAmgAAAAAAAA";  // 5pt match, 0-0, top on roll

// First: position-level eval (does NOT go through FindnSaveBestMoves).
foreach (var plies in new uint[] { 0, 1, 2 })
{
    var p = ctx.EvaluatePositionFullPlied(Opening, plies, MatchId00of5);
    Console.WriteLine($"Position @ {plies}-ply (5pt 0-0): cubeless={p.CubelessEquity:F4}, cubeful={p.CubefulEquity:F4}, win={p.WinProbability:F4}");
}
Console.WriteLine();

foreach (var plies in new uint[] { 0, 1, 2 })
{
    Console.WriteLine($"=== Opening + 31 @ {plies}-ply (5pt 0-0) ===");
    var moves = ctx.GenerateMovesWithEval(Opening, MatchId00of5, 3, 1, plies);
    int nan = 0, atBoundary = 0, real = 0;
    foreach (var m in moves)
    {
        var e = m.Equity;
        if (double.IsNaN(e) || double.IsInfinity(e)) nan++;
        else if (e == -1.0 || e == 1.0) atBoundary++;
        else real++;
    }
    Console.WriteLine($"  total={moves.Length}, NaN/Inf={nan}, exact±1={atBoundary}, real={real}");
    for (int i = 0; i < Math.Min(3, moves.Length); i++)
        Console.WriteLine($"    {i+1,2}: eq={moves[i].Equity,9:F4}  {moves[i].Move.ToNotation()}");
    Console.WriteLine();
}

ctx.Shutdown();
