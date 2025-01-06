using System.Threading.Tasks;
using System.Windows.Forms;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;

namespace MBS.ui
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        Document _doc;
        public Form1(Document doc)
        {
            InitializeComponent();
            _doc = doc;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
