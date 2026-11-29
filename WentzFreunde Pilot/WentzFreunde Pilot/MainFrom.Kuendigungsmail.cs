using WentzFreunde_Pilot.BussinesLogic;

namespace WentzFreunde_Pilot;

public partial class FrmMain
{
    private bool OeffneKuendigungsmail(Data.Member? mitglied)
    {
        if (mitglied?.KuendigungsbestaetigungGesendetAm.HasValue == true) return true;
        try
        {
            using var form = new BegruessungsmailForm(BegruessungsmailConfigSave.Laden(kuendigung: true), mitglied,
                emailConfig, () => MemberSave.Speichern(members.ToList()), kuendigung: true);
            return form.ShowDialog(this) == DialogResult.OK && mitglied?.KuendigungsbestaetigungGesendetAm.HasValue == true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Die Kündigungsbestätigung konnte nicht geöffnet werden:\n\n" + ex.Message,
                "Kündigungsbestätigung", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        finally
        {
            gridMembers.Refresh();
        }
    }

    private bool PruefeKuendigungsbestaetigungVorLoeschen(Data.Member mitglied)
    {
        if (mitglied.KuendigungsbestaetigungGesendetAm.HasValue) return true;
        var entscheidung = MessageBox.Show(this,
            "Für dieses Mitglied wurde noch keine Kündigungsbestätigung per E-Mail versendet.\n\n" +
            "Ja: Bestätigung jetzt bearbeiten und senden.\n" +
            "Nein: Ohne E-Mail-Bestätigung mit dem Löschen fortfahren (z. B. bereits per Brief bestätigt).\n" +
            "Abbrechen: Mitglied behalten.",
            "Kündigungsbestätigung vor dem Löschen", MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
        return entscheidung == DialogResult.No ||
            (entscheidung == DialogResult.Yes && OeffneKuendigungsmail(mitglied));
    }
}
