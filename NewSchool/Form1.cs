using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NewSchool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Dataclass _clsdata = new Dataclass();
        private void frmstudents_Load(object sender, EventArgs e)
        {
            GetData("");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _clsdata.SaveAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            GetData("");
        }

        private void BtnFind_Click(object sender, EventArgs e)
        { 
            GetData(" where name like '% + txtFind.Text + %'");
        }

        void GetData(string Condetion)
        {
            dgvStudents.DataSource = _clsdata.GetData("select * from students" + Condetion);
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}