using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkDiagnosticsExpertSystem.Models
{
    public sealed record Diagnosis(
    string RuleId,
    string Recommendation,
    string Explanation
);
}
