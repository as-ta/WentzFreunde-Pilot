using WentzFreunde_Pilot.BussinesLogic;
using WentzFreunde_Pilot.Data;

namespace WentzFreunde_Pilot;

public partial class formMember
{
    private EmailConfig? mailConfig;
    private Action<Member>? speichereMitglied;
    private bool istNeuesMitglied;

    public void KonfiguriereMailversand(EmailConfig config, Action<Member> speichern, bool neuesMitglied = false)
    {
        mailConfig = config;
        speichereMitglied = speichern;
        lblMailSpeichern.Visible = true;
        istNeuesMitglied = neuesMitglied;
        btnBegruessungsmail.Click += (_, _) => OeffneMitgliedsmail(false);
        btnKuendigungsmail.Click += (_, _) => OeffneMitgliedsmail(true);
        txtEmail.TextChanged += (_, _) => AktualisiereMailbuttons();
        AktualisiereMailbuttons();
    }

    private void AktualisiereMailbuttons()
    {
        btnBegruessungsmail.Visible = speichereMitglied != null &&
            (istNeuesMitglied || Mitglied.ErstelltAm.HasValue) && !Mitglied.BegruessungsmailGesendetAm.HasValue;
        btnKuendigungsmail.Visible = speichereMitglied != null && !Mitglied.KuendigungsbestaetigungGesendetAm.HasValue;
        btnBegruessungsmail.Enabled = btnKuendigungsmail.Enabled = !string.IsNullOrWhiteSpace(txtEmail.Text);
    }

    private void OeffneMitgliedsmail(bool kuendigung)
    {
        if (speichereMitglied == null || mailConfig == null) return;
        if (kuendigung ? Mitglied.KuendigungsbestaetigungGesendetAm.HasValue :
            Mitglied.BegruessungsmailGesendetAm.HasValue || (!istNeuesMitglied && !Mitglied.ErstelltAm.HasValue)) return;
        if (!decimal.TryParse(txtMitgliedsbeitrag.Text.Trim(), out _))
        {
            MessageBox.Show(this, "Bitte einen gültigen Mitgliedsbeitrag eingeben.");
            txtMitgliedsbeitrag.Focus();
            return;
        }
        if (!System.Net.Mail.MailAddress.TryCreate(txtEmail.Text.Trim(), out var adresse) ||
            !adresse.Address.Equals(txtEmail.Text.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Bitte eine gültige E-Mail-Adresse für das Mitglied eingeben.");
            txtEmail.Focus();
            return;
        }

        try
        {
            var vorlage = BegruessungsmailConfigSave.Laden(kuendigung);
            SpeichereMaildaten();
            using var mail = new BegruessungsmailForm(vorlage, Mitglied, mailConfig,
                () => speichereMitglied(Mitglied), kuendigung);
            mail.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Die Mitgliedsdaten oder der Mailentwurf konnten nicht gespeichert bzw. geöffnet werden:\n\n" + ex.Message,
                "Mitgliedsmail", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            AktualisiereMailbuttons();
        }
    }

    private void SpeichereMaildaten()
    {
        var entwurf = ErstelleMailentwurf();
        speichereMitglied!(entwurf);
        Mitglied = entwurf;
        istNeuesMitglied = false;
        // Speichern vor dem Mailentwurf ist eine abgeschlossene Aktion.
        btnAbbrechen.Text = "Schließen";
    }

    private Member ErstelleMailentwurf()
    {
        // Schlägt das Speichern fehl, bleibt das bisherige Mitglied unverändert.
        var bisherigesMitglied = Mitglied;
        var entwurf = new Member
        {
            ErstelltAm = Mitglied.ErstelltAm,
            BegruessungsmailGesendetAm = Mitglied.BegruessungsmailGesendetAm,
            KuendigungsbestaetigungGesendetAm = Mitglied.KuendigungsbestaetigungGesendetAm
        };
        try
        {
            Mitglied = entwurf;
            DatenAusFormularUebernehmen();
            return entwurf;
        }
        finally
        {
            Mitglied = bisherigesMitglied;
        }
    }
}
