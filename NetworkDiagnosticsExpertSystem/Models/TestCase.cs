using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkDiagnosticsExpertSystem.Models
{
    public record TestCase(
    string Name,
    HashSet<Fact> Facts,
    string ExpectedRule);
}
