using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NewSchool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            var _con = new SqlConnection("TrustServerCertificate=True;" +
                "Integrated Security=SSPI;" +
                "Persist Security Info=False;" +
                "Initial Catalog=Danil42School;" +
                "Data Source=klabsqlw19s1,49172");
            var _adapter = new SqlDataAdapter("SELECT * FROM Students", _con);
            var _dt = new DataTable();
            _con.Open();
            _adapter.Fill(_dt);
            dataGridView1.DataSource = _dt;
        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            saveFileDialog1.ShowDialog(this);
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            openFileDialog1.ShowDialog(this);
        }
    }
}
