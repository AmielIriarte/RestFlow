using System.Drawing.Printing;
using System.Windows.Forms;
using UI;

public class PantallaBase : UserControl
{
    public PantallaBase()
    {
        Dock = DockStyle.Fill;
        BackColor = RestFlowTheme.FormBackColor;
        Margin = Padding.Empty;
        Padding = new Padding(20);
    }

    public void MsgError(string titulo, string msj)
    {
        MessageBox.Show(msj, titulo,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    public void MsgInfo(string titulo, string msj)
    {
        MessageBox.Show(msj, titulo,
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public static void MsgWarning(string titulo, string msj)
    {
        MessageBox.Show(msj, titulo,
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}