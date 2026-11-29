using WentzFreunde_Pilot.BussinesLogic;

namespace WentzFreunde_Pilot;

public partial class FrmMain
{
    private void InitialisiereBegruessungsmail()
    {
        gridMembers.DataBindingComplete += (_, _) =>
        {
            if (gridMembers.Columns[nameof(Data.Member.BegruessungsmailGesendetAm)] is DataGridViewColumn spalte)
                spalte.DisplayIndex = gridMembers.Columns.Count - 1;
        };
    }

    private void begruessungsmailKonfigurierenToolStripMenuItem_Click(object sender, EventArgs e)
    {
        OeffneBegruessungsmailEinstellungen();
    }

    private void kuendigungsbestaetigungKonfigurierenToolStripMenuItem_Click(object sender, EventArgs e)
    {
        OeffneKuendigungsmail(null);
    }

    private void OeffneBegruessungsmailEinstellungen()
    {
        try
        {
            using var form = new BegruessungsmailForm(BegruessungsmailConfigSave.Laden());
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Die Begrüßungsmail konnte nicht geöffnet werden:\n\n" + ex.Message,
                "Begrüßungsmail", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            gridMembers.Refresh();
        }
    }
}
