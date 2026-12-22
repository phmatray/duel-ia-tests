#:package Isotope
#:package Isotope.DotNet
// The build: `dotnet run build.cs` lists the targets, `dotnet run build.cs -- ci` runs what CI runs.
using System.Security.Cryptography;
using Isotope;

return await new DuelBuild(args).Run();

internal partial class DuelBuild(string[] args) : IsotopeBuild(args)
{
    private const string Solution = "DuelIaTests.slnx";
    private const string Report = "campagne/rapport.md";

    // Published in README.md and frozen by the protocol (§15).
    private const string ArbiterFingerprint = "ba6e046b83935b7f";

    private string Configuration => Option("Release"); // --configuration

    [Target]
    private Cmd Restore() => DotNet.Restore(Solution);

    [Target, After(nameof(Restore))]
    private Cmd Compile() => DotNet.Build(Solution, Configuration, noRestore: true);

    [Target, After(nameof(Compile))]
    private Cmd Test() => DotNet.Test(Solution, Configuration, noBuild: true);

    // The bench end to end, without an agent: known patches on the reference, judged by the test suite and by the arbiter.
    // It rebuilds the arbiter in Release, so it runs after Test, never beside it.
    [Target, After(nameof(Test))]
    private Cmd Probes() => new("python3", "harness/sondes.py", "--journal", "journal/journal.jsonl");

    // The arbiter is the one that judged the campaign.
    [Target]
    private Step Fingerprint()
    {
        string[] files =
        [
            "arbitre/Atm.Reference/CashMachine.cs",
            "arbitre/Arbiter/Program.cs",
            .. Directory.GetFiles("fourni/Atm.Contract", "*.cs").Order(StringComparer.Ordinal),
        ];
        var hash = Convert.ToHexStringLower(SHA256.HashData([.. files.SelectMany(File.ReadAllBytes)]))[..16];
        return hash == ArbiterFingerprint ? new Ok() : new CheckFailed($"arbiter fingerprint is {hash}, expected {ArbiterFingerprint}");
    }

    // The published report is what the analysis script computes from the published journal.
    [Target]
    private async Task<Step> Analysis(CancellationToken ct)
    {
        var published = await File.ReadAllTextAsync(Report, ct);
        var run = await Sh.Run("python3", ["harness/analyse_campagne.py", "campagne"], ct);
        if (run is not Ok)
        {
            return run;
        }

        return await File.ReadAllTextAsync(Report, ct) == published ? new Ok() : new CheckFailed($"{Report} differs from the recomputed report");
    }

    [Target, After(nameof(Probes), nameof(Fingerprint), nameof(Analysis))]
    private Step Ci() => new Ok();
}
