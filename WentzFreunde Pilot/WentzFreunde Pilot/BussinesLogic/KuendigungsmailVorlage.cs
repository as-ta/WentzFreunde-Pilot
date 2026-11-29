using WentzFreunde_Pilot.Data;

namespace WentzFreunde_Pilot.BussinesLogic;

public static class KuendigungsmailVorlage
{
    public static BegruessungsmailConfig StandardConfig() => new()
    {
        Betreff = "Bestätigung Ihrer Kündigung bei den Freunden des Wentzinger Gymnasiums",
        Vorlage = string.Join(Environment.NewLine, new[]
        {
            "{PersoenlicheAnrede}", "",
            "hiermit bestätige ich Ihre Kündigung und danke ganz herzlich für Ihre Unterstützung.",
            "", "Viele Grüße", "", "Thorsten Andrich", "", "-- ",
            "Thorsten Andrich", "", "Freunde des Wentzinger Gymnasiums Freiburg e.V.",
            "c/o Wentzinger Gymnasium", "Falkenberger Straße 21", "79110 Freiburg", "", "https://wentz-freunde.de"
        })
    };
}
