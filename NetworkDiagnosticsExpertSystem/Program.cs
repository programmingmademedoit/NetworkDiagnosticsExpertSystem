using NetworkDiagnosticsExpertSystem.Engine;
using NetworkDiagnosticsExpertSystem.KnowledgeBase;
using NetworkDiagnosticsExpertSystem.Testing;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var rules = NetworkRules.GetRules();

var tests = DiagnosticTestCases.GetTests();

var engine = new InferenceEngine();

int passed = 0;

foreach (var test in tests)
{
    var result = engine.Diagnose(test.Facts, rules);

    bool success = result.RuleId == test.ExpectedRule;

    if (success)
    {
        passed++;
    }

    Console.WriteLine(
        $"{test.Name}: expected={test.ExpectedRule}, " +
        $"actual={result.RuleId}, " +
        $"{(success ? "PASS" : "FAIL")}"
    );

    Console.WriteLine(result.Recommendation);
    Console.WriteLine(result.Explanation);
    Console.WriteLine();
}

Console.WriteLine($"Passed: {passed}/{tests.Count}");