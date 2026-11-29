using System.ComponentModel;

namespace WentzFreunde_Pilot;

public partial class FrmMain
{
    // Die Ansicht enthält dieselben Member-Objekte, aber eine eigene Reihenfolge
    // und Auswahl. Speichern und Exportieren verwenden weiterhin ausschließlich members.
    private readonly SortableBindingList<Data.Member> mitgliederansicht = new(Array.Empty<Data.Member>());
    private System.Windows.Forms.Timer? sucheTimer;

    private void InitialisiereMitgliederansicht()
    {
        sucheTimer = new System.Windows.Forms.Timer(components ??= new Container()) { Interval = 250 };
        sucheTimer.Tick += (_, _) =>
        {
            sucheTimer.Stop();
            AktualisiereMitgliederansicht();
        };
    }

    private void PlaneMitgliedersuche()
    {
        if (sucheTimer == null) return;
        sucheTimer.Stop();
        if (string.IsNullOrWhiteSpace(txtSearch.Text))
            AktualisiereMitgliederansicht();
        else
            sucheTimer.Start();
    }

    private void AktualisiereMitgliederansicht()
    {
        if (members == null) return;
        var ausgewaehlt = memberBindingSource.Current as Data.Member;
        int ersteZeile = gridMembers.FirstDisplayedScrollingRowIndex;
        string suche = txtSearch.Text.Trim();
        bool Passt(string? wert) => wert?.Contains(suche, StringComparison.CurrentCultureIgnoreCase) == true;
        var treffer = string.IsNullOrEmpty(suche) ? members.ToList() : members.Where(m =>
            Passt(m.Mitgliedernummer) || Passt(m.Name) || Passt(m.Vorname) ||
            Passt(m.Wohnort) || Passt(m.Email) || Passt(m.IBAN)).ToList();

        mitgliederansicht.ErsetzeInhalt(treffer);
        if (ausgewaehlt != null)
        {
            int position = mitgliederansicht.IndexOf(ausgewaehlt);
            if (position >= 0) memberBindingSource.Position = position;
        }
        if (ersteZeile >= 0 && gridMembers.Rows.Count > 0)
            gridMembers.FirstDisplayedScrollingRowIndex = Math.Min(ersteZeile, gridMembers.Rows.Count - 1);
    }
}
