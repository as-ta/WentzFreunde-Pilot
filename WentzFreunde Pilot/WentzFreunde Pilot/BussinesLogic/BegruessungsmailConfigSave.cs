using System.Xml.Serialization;
using WentzFreunde_Pilot.Data;

namespace WentzFreunde_Pilot.BussinesLogic
{
    public static class BegruessungsmailConfigSave
    {
        public static string GetDateiPfad(bool kuendigung = false) => Path.Combine(
            Path.GetDirectoryName(MemberSave.GetDateiPfad())!, kuendigung ? "kuendigungsmail_config.xml" : "begruessungsmail_config.xml");

        public static BegruessungsmailConfig Laden(bool kuendigung = false)
        {
            if (!File.Exists(GetDateiPfad(kuendigung))) return kuendigung ? KuendigungsmailVorlage.StandardConfig() : new BegruessungsmailConfig();
            using var stream = File.OpenRead(GetDateiPfad(kuendigung));
            return (BegruessungsmailConfig)new XmlSerializer(typeof(BegruessungsmailConfig)).Deserialize(stream)!;
        }

        public static void Speichern(BegruessungsmailConfig config, bool kuendigung = false)
        {
            string pfad = GetDateiPfad(kuendigung);
            Directory.CreateDirectory(Path.GetDirectoryName(pfad)!);
            string temp = pfad + ".tmp";
            try
            {
                using (var stream = File.Create(temp))
                    new XmlSerializer(typeof(BegruessungsmailConfig)).Serialize(stream, config);
                File.Move(temp, pfad, true);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }
    }
}
