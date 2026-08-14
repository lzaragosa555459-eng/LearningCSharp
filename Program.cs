using System.Windows.Forms;

namespace FixFlowERP;

class Program
{
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.Run(new MainForm());
    }
}