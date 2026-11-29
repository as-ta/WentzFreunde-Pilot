using WentzFreunde_Pilot.BussinesLogic;
using WentzFreunde_Pilot.Data;

namespace WentzFreunde_Pilot;

public partial class FrmMain
{
    private void SpeichereMitglied(Member bisherigesMitglied, Member entwurf)
    {
        int index = members.IndexOf(bisherigesMitglied);
        var vollstaendigerBestand = members.ToList();
        if (index >= 0)
            vollstaendigerBestand[index] = entwurf;
        else
        {
            entwurf.ErstelltAm ??= DateTime.Now;
            vollstaendigerBestand.Add(entwurf);
        }
        MemberSave.Speichern(vollstaendigerBestand);
        if (index >= 0) members[index] = entwurf;
        else members.Add(entwurf);
    }
}
