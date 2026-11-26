using NetworkDiagnosticsExpertSystem.Models;

namespace NetworkDiagnosticsExpertSystem.Engine
{

    public class InferenceEngine
    {
        public Diagnosis Diagnose(
            HashSet<Fact> facts,
            List<Rule> rules)
        {
            foreach (var rule in rules)
            {
                bool conditionsMet = rule.Conditions.All(
                    facts.Contains
                );

                if (conditionsMet)
                {
                    string evidence = string.Join(
                        ", ",
                        rule.Conditions.Select(
                            fact => $"{fact.Name}={fact.Value}"
                        )
                    );

                    return new Diagnosis(
                        rule.Id,
                        rule.Recommendation,
                        $"Приложено правило {rule.Id}: {evidence}"
                    );
                }
            }

            return new Diagnosis(
                "R6",
                "Събери допълнителни данни.",
                "Нито едно от правилата R1–R5 не е изпълнено."
            );
        }
    }
}