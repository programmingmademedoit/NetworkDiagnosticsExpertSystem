using NetworkDiagnosticsExpertSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkDiagnosticsExpertSystem.Testing
{
    public static class DiagnosticTestCases
    {
        public static List<TestCase> GetTests()
        {
            return
            [
                new TestCase(
                "T1",
                [
                    new Fact("link", false),
                    new Fact("apipa", null),
                    new Fact("gateway", null),
                    new Fact("external_ip", null),
                    new Fact("dns", null),
                    new Fact("app", null)
                ],
                "R1"
            ),

            new TestCase(
                "T2",
                [
                    new Fact("link", true),
                    new Fact("apipa", true),
                    new Fact("gateway", null),
                    new Fact("external_ip", null),
                    new Fact("dns", null),
                    new Fact("app", null)
                ],
                "R2"
            ),

            new TestCase(
                "T3",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", false),
                    new Fact("external_ip", null),
                    new Fact("dns", null),
                    new Fact("app", null)
                ],
                "R3"
            ),

            new TestCase(
                "T4",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", true),
                    new Fact("external_ip", true),
                    new Fact("dns", false),
                    new Fact("app", null)
                ],
                "R4"
            ),

            new TestCase(
                "T5",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", true),
                    new Fact("external_ip", true),
                    new Fact("dns", true),
                    new Fact("app", false)
                ],
                "R5"
            ),

            new TestCase(
                "T6",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", true),
                    new Fact("external_ip", true),
                    new Fact("dns", true),
                    new Fact("app", true)
                ],
                "R6"
            ),

            new TestCase(
                "T7",
                [
                    new Fact("link", true),
                    new Fact("apipa", null),
                    new Fact("gateway", null),
                    new Fact("external_ip", null),
                    new Fact("dns", null),
                    new Fact("app", null)
                ],
                "R6"
            ),

            new TestCase(
                "T8",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", true),
                    new Fact("external_ip", false),
                    new Fact("dns", null),
                    new Fact("app", null)
                ],
                "R6"
            )
            ];
        }
    }
}
