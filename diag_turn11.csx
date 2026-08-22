// Diagnostic: replicate game 2 turn 11 of match e54ed048-... to see what
// gnubgapi actually returns at the native boundary, before our C# Sanitize
// silently clamps NaN/Inf to 0.
#r "src/GammonBase.GnuBgApi/bin/Debug/net10.0/GammonBase.GnuBgApi.dll"
using GammonBase.Gnubg;

var dataDir = @"C:\git\github\customation\gnubgapi\data";
var ctx = GnubgApiContext.Create();
ctx.Init(
    System.IO.Path.Combine(dataDir, "gnubg.weights"),
    System.IO.Path.Combine(dataDir, "gnubg.wd"),
    dataDir,
    false);

const string PositionId = "mNsFMBExZ+iAMA";
const string MatchId    = "cAmvAAAAEAAA";   // 5pt match, 0-2, top on roll, dice 6/3
const int Die1 = 3, Die2 = 6;  // canonical order min<=max

Console.WriteLine("=== Per-move evaluation @ 2-ply (match) ===");
var moves = ctx.GenerateMovesWithEval(PositionId, MatchId, Die1, Die2, 2);
Console.WriteLine($"Got {moves.Length} moves");
int nan = 0, inf = 0, finiteNonZero = 0, zero = 0, atFloor = 0;
for (int i = 0; i < moves.Length; i++)
{
    var e = moves[i].Equity;
    if (double.IsNaN(e)) nan++;
    else if (double.IsInfinity(e)) inf++;
    else if (e == 0.0) zero++;
    else if (e == -1.0 || e == 1.0) atFloor++;
    else finiteNonZero++;
    if (i < 10)
        Console.WriteLine($"  {i+1,3}: eq={e,16:F12}  win={moves[i].WinProbability:F4}  {moves[i].Move.ToNotation()}");
}
Console.WriteLine();
Console.WriteLine($"Equity buckets: NaN={nan}  ±Inf={inf}  exact±1={atFloor}  zero={zero}  finiteOther={finiteNonZero}");

ctx.Shutdown();
