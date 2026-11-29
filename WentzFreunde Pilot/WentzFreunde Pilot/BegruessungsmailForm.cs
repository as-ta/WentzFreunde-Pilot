using System.Net.Mail;
using WentzFreunde_Pilot.BussinesLogic;
using WentzFreunde_Pilot.Data;

namespace WentzFreunde_Pilot;

public sealed class BegruessungsmailForm : Form
{
    private static bool Gueltig(string adresse, bool optional = false) =>
        string.IsNullOrWhiteSpace(adresse) ? optional :
        MailAddress.TryCreate(adresse.Trim(), out var mail) && mail.Address.Equals(adresse.Trim(), StringComparison.OrdinalIgnoreCase);

    public BegruessungsmailForm(BegruessungsmailConfig config, Member? mitglied = null,
        EmailConfig? smtp = null, Action? speichern = null, bool kuendigung = false)
    {
        bool einstellungen = mitglied == null;
        bool sendet = false;
        string mailart = kuendigung ? "Kündigungsbestätigung" : "Begrüßungsmail";
        DateTime? Versanddatum() => kuendigung ? mitglied?.KuendigungsbestaetigungGesendetAm : mitglied?.BegruessungsmailGesendetAm;
        Text = einstellungen ? $"{mailart} konfigurieren" : $"{mailart} – {mitglied!.Vorname} {mitglied.Name}";
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 740);
        MinimumSize = new Size(600, 520);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 7 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 7; i++) layout.RowStyles.Add(new RowStyle(i == 4 ? SizeType.Percent : SizeType.AutoSize, i == 4 ? 100 : 0));
        Controls.Add(layout);
        void Zeile(string label, Control control, int row)
        {
            layout.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 7, 10, 7) }, 0, row);
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 4, 3, 4);
            layout.Controls.Add(control, 1, row);
        }
        Zeile("An", new TextBox { ReadOnly = true, Text = einstellungen ? "E-Mail-Adresse des ausgewählten Mitglieds" : mitglied!.Email.Trim(), TabStop = false }, 0);
        var betreff = new TextBox { Text = einstellungen ? config.Betreff : BegruessungsmailVorlage.ErstelleText(mitglied!, config.Betreff) };
        var bcc = new TextBox { Text = config.BccAdresse, ReadOnly = !einstellungen };
        var text = new TextBox { Dock = DockStyle.Fill, Multiline = true, AcceptsReturn = true, ScrollBars = ScrollBars.Vertical,
            Text = einstellungen ? config.Vorlage : BegruessungsmailVorlage.ErstelleText(mitglied!, config.Vorlage) };
        var passwort = new TextBox { UseSystemPasswordChar = true };
        Zeile("Betreff", betreff, 1);
        Zeile("BCC (optional)", bcc, 2);
        var hinweis = new Label { AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 6),
            Text = einstellungen ? "Platzhalter: {Anrede}, {PersoenlicheAnrede} (jeweils inkl. Komma),\n{Mitgliedsnummer}, {Beitrag}, {Vorname}, {Nachname}" : "Anrede und Text können Sie vor dem Senden persönlich anpassen." };
        layout.Controls.Add(hinweis, 0, 3);
        layout.SetColumnSpan(hinweis, 2);
        layout.Controls.Add(text, 0, 4);
        layout.SetColumnSpan(text, 2);
        if (!einstellungen) Zeile("SMTP-Passwort", passwort, 5);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        var abbrechen = new Button { Text = "Abbrechen", AutoSize = true, DialogResult = DialogResult.Cancel };
        var aktion = new Button { Text = einstellungen ? "Speichern" : "Senden", AutoSize = true };
        buttons.Controls.Add(abbrechen);
        buttons.Controls.Add(aktion);
        layout.Controls.Add(buttons, 0, 6);
        layout.SetColumnSpan(buttons, 2);
        CancelButton = abbrechen;
        FormClosing += (_, e) => { if (sendet) e.Cancel = true; };
        void SpeichereVersandstatus()
        {
            try
            {
                speichern!();
                MessageBox.Show(this, $"Die {mailart} wurde erfolgreich versendet und der Versandstatus gespeichert.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                aktion.Text = "Versandstatus speichern";
                aktion.Enabled = true;
                abbrechen.Text = "Schließen";
                MessageBox.Show(this, "Die Mail wurde versendet, aber der Versandstatus konnte nicht gespeichert werden.\nBitte über 'Versandstatus speichern' erneut versuchen. Dabei wird keine weitere Mail versendet.\n\n" + ex.Message,
                    "Versandstatus speichern", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        aktion.Click += async (_, _) =>
        {
            if (!einstellungen && Versanddatum().HasValue)
            { SpeichereVersandstatus(); return; }
            if (string.IsNullOrWhiteSpace(betreff.Text) || string.IsNullOrWhiteSpace(text.Text))
            { MessageBox.Show(this, "Bitte Betreff und Nachricht ausfüllen."); return; }
            if (!Gueltig(bcc.Text, true) || (!einstellungen && !Gueltig(mitglied!.Email)))
            { MessageBox.Show(this, "Bitte Mitgliedsadresse und BCC-Adresse prüfen. Je Feld ist genau eine E-Mail-Adresse erlaubt."); return; }
            if (einstellungen)
            {
                try
                {
                    BegruessungsmailConfigSave.Speichern(new BegruessungsmailConfig { Betreff = betreff.Text.Trim(), Vorlage = text.Text, BccAdresse = bcc.Text.Trim() }, kuendigung);
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { MessageBox.Show(this, "Die Einstellungen konnten nicht gespeichert werden:\n\n" + ex.Message); }
                return;
            }
            if (string.IsNullOrWhiteSpace(passwort.Text))
            { MessageBox.Show(this, "Bitte das SMTP-Passwort eingeben."); passwort.Focus(); return; }
            sendet = true;
            aktion.Enabled = abbrechen.Enabled = false;
            betreff.ReadOnly = text.ReadOnly = passwort.ReadOnly = true;
            UseWaitCursor = true;
            try
            {
                await EmailService.SendeEinzelmailAsync(smtp!, passwort.Text, mitglied!.Email.Trim(), betreff.Text.Trim(), text.Text, bccAdresse: config.BccAdresse);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Der Versand konnte nicht bestätigt werden. Bitte vor einem erneuten Versuch prüfen, ob die Mail angekommen ist.\n\n" + ex.Message, "E-Mail-Versand", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                sendet = false;
                UseWaitCursor = false;
                aktion.Enabled = abbrechen.Enabled = true;
                betreff.ReadOnly = text.ReadOnly = passwort.ReadOnly = false;
            }
            if (kuendigung) mitglied!.KuendigungsbestaetigungGesendetAm = DateTime.Now;
            else mitglied!.BegruessungsmailGesendetAm = DateTime.Now;
            aktion.Enabled = false;
            passwort.Clear();
            SpeichereVersandstatus();
        };
    }
}
