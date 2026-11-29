using System.Globalization;
using WentzFreunde_Pilot.Data;

namespace WentzFreunde_Pilot.BussinesLogic
{
    public static class BegruessungsmailVorlage
    {
        public const string Betreff = "Herzlich willkommen bei den Freunden des Wentzinger Gymnasiums";

        public static string ErstelleText(Member mitglied, string? vorlage = null)
        {
            string name = string.Join(" ", new[] { mitglied.Titel, mitglied.Name }
                .Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()));
            string anrede = (mitglied.Anrede ?? "").Trim();
            string anrede2 = (mitglied.Anrede2 ?? "").Trim();
            string beginn;

            if (anrede.Equals("Liebe", StringComparison.OrdinalIgnoreCase) ||
                anrede.Equals("Lieber", StringComparison.OrdinalIgnoreCase))
                beginn = anrede2.Equals("Herr", StringComparison.OrdinalIgnoreCase) ? "Lieber" : "Liebe";
            else if (anrede2.Equals("Herr", StringComparison.OrdinalIgnoreCase))
                beginn = "Sehr geehrter";
            else if (anrede2.Equals("Frau", StringComparison.OrdinalIgnoreCase))
                beginn = "Sehr geehrte";
            else if (anrede2.Equals("Familie", StringComparison.OrdinalIgnoreCase))
                beginn = "Liebe";
            else
                beginn = "Guten Tag";

            string begruessung = string.Join(" ", new[] { beginn, anrede2, name }
                .Where(t => !string.IsNullOrWhiteSpace(t))) + ",";
            string beitrag = mitglied.Mitgliedsbeitrag.ToString("N2", CultureInfo.GetCultureInfo("de-DE"));

            return (vorlage ?? Standardtext)
                .Replace("{Anrede}", begruessung)
                .Replace("{PersoenlicheAnrede}", string.Join(" ", new[]
                {
                    anrede2.Equals("Herr", StringComparison.OrdinalIgnoreCase) ? "Lieber" :
                    anrede2.Equals("Frau", StringComparison.OrdinalIgnoreCase) || anrede2.Equals("Familie", StringComparison.OrdinalIgnoreCase) ? "Liebe" : "Guten Tag",
                    anrede2, name
                }.Where(t => !string.IsNullOrWhiteSpace(t))) + ",")
                .Replace("{Mitgliedsnummer}", mitglied.Mitgliedernummer)
                .Replace("{Beitrag}", beitrag)
                .Replace("{Vorname}", mitglied.Vorname)
                .Replace("{Nachname}", mitglied.Name);
        }

        public static string Standardtext => string.Join(Environment.NewLine, new[]
            {
                "{Anrede}",
                "",
                "herzlich willkommen bei den Freunden des Wentzinger Gymnasiums Freiburg e.V.! Wir freuen uns, Sie als neues Mitglied in unserem Förderverein begrüßen zu dürfen.",
                "Mit Ihrer Mitgliedschaft unterstützen Sie unsere Arbeit und tragen dazu bei, Projekte und Aktivitäten am Wentzinger Gymnasium zu fördern, die den Schülerinnen und Schülern zugutekommen.",
                "",
                "Ihr jährlicher Mitgliedsbeitrag beträgt {Beitrag} €.",
                "Ihre Mitgliedsnummer lautet: {Mitgliedsnummer}",
                "",
                "Der Jahresbeitrag wird entsprechend der von Ihnen erteilten Einzugsermächtigung von Ihrem Konto eingezogen.",
                "",
                "Wir bedanken uns herzlich für Ihre Unterstützung!",
                "",
                "Mit freundlichen Grüßen",
                "",
                "Thorsten Andrich",
                "",
                "-- ",
                "Thorsten Andrich",
                "",
                "Freunde des Wentzinger Gymnasiums Freiburg e.V.",
                "c/o Wentzinger Gymnasium",
                "Falkenberger Straße 21",
                "79110 Freiburg",
                "",
                "https://wentz-freunde.de"
            });
    }
}
