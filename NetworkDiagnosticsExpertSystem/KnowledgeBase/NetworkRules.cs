using NetworkDiagnosticsExpertSystem.Models;

namespace NetworkDiagnosticsExpertSystem.KnowledgeBase
{
    public static class NetworkRules
    {
        public static List<Rule> GetRules()
        {
            return
            [
                new Rule(
                "R1",
                [
                    new Fact("link", false)
                ],
                "Провери кабела или Wi-Fi връзката."
            ),

            new Rule(
                "R2",
                [
                    new Fact("link", true),
                    new Fact("apipa", true)
                ],
                "Провери получаването на IP адрес чрез DHCP."
            ),

            new Rule(
                "R3",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", false)
                ],
                "Провери връзката до локалния шлюз."
            ),

            new Rule(
                "R4",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", true),
                    new Fact("external_ip", true),
                    new Fact("dns", false)
                ],
                "Провери DNS сървъра и разрешаването на имена."
            ),

            new Rule(
                "R5",
                [
                    new Fact("link", true),
                    new Fact("apipa", false),
                    new Fact("gateway", true),
                    new Fact("external_ip", true),
                    new Fact("dns", true),
                    new Fact("app", false)
                ],
                "Провери приложението или услугата."
            )
            ];
        }
    }
}