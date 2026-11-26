using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkDiagnosticsExpertSystem.Models
{
    public sealed record Fact(
        string Name,
        bool? Value
    );
}