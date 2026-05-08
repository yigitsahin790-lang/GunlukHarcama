using HarcamaTakip.Forms;

namespace HarcamaTakip;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FrmAnaForm());
    }
}
