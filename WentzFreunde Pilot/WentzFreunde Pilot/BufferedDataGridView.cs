namespace WentzFreunde_Pilot;

/// <summary>Zeichnet die Tabelle gepuffert, um Ruckeln beim Scrollen zu reduzieren.</summary>
public sealed class BufferedDataGridView : DataGridView
{
    public BufferedDataGridView()
    {
        DoubleBuffered = true;
    }
}
