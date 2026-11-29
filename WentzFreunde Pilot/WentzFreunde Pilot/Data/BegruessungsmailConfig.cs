namespace WentzFreunde_Pilot.Data
{
    public class BegruessungsmailConfig
    {
        public string Betreff { get; set; } = BussinesLogic.BegruessungsmailVorlage.Betreff;
        private string vorlage = BussinesLogic.BegruessungsmailVorlage.Standardtext;

        public string Vorlage
        {
            get => vorlage;
            // XML normalisiert Zeilenumbrüche auf LF. Das WinForms-Textfeld
            // benötigt CRLF, damit Absätze auch nach dem Laden sichtbar bleiben.
            set => vorlage = (value ?? "").ReplaceLineEndings("\r\n");
        }
        public string BccAdresse { get; set; } = "";
    }
}
