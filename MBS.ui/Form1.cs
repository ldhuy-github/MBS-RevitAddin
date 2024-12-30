using MBS.Services;

namespace MBS.ui
{
    public partial class Form1 : Form
    {
        
        public Form1(List<AvailableModule> data)
        {
            InitializeComponent();
            LoadDataIntoGrid(data);
        }

        private void LoadDataIntoGrid(List<AvailableModule> data)
        {
            if (data == null) return;
            dataGridView1.DataSource = data;
        }
    }
}
