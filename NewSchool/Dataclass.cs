using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewSchool
{
    internal class Dataclass
    {
        SqlConnection con = new SqlConnection("TrustServerCertificate=True;" +
                                              "Integrated Security=True;" +
                                              "Persist Security Info=False;" +
                                              "User ID=25300619;" +
                                              "Initial Catalog=Danil42School;" +
                                              "Data Source=KLABSQLW19S1,49172");
        SqlDataAdapter _adapter;
        DataTable dt;
        private void GenerationCommand(string SelectCommand)
        {
            _adapter = new SqlDataAdapter(SelectCommand, con);
            con.Open();
            if (con.State != ConnectionState.Open)
                con.Open();
            SqlCommandBuilder _builder = new SqlCommandBuilder(_adapter);
            _adapter.DeleteCommand = _builder.GetDeleteCommand();
            _adapter.InsertCommand = _builder.GetInsertCommand();
            _adapter.UpdateCommand = _builder.GetUpdateCommand();
        }

        public DataTable GetData(string SelectCommand)
        {
            GenerationCommand(SelectCommand);
            dt = new DataTable();
            _adapter.Fill(dt);
            return dt;
        }
        public int SaveAll()
        {
            var affectedRows = _adapter.Update(dt);
            return affectedRows;
        }
    }
}