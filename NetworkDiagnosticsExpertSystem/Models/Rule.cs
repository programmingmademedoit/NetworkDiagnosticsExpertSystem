using NetworkDiagnosticsExpertSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkDiagnosticsExpertSystem.Models
{


    public sealed record Rule(
        string Id,
        List<Fact> Conditions,
        string Recommendation
    );
}
