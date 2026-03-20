using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace UnitPro_DataDrivenDB_Vol_1
{
    public class DBDataSource
    {
        public static List<(string Username, string Password)> GetDBData()
        {
            List<(string,string)> data = new List<(string,string)>();
            string connstring= "Data Source=LAKSHMINARAYANA;Initial Catalog=DataDrivenSets;Integrated Security=True";
            using(SqlConnection con=new SqlConnection(connstring))
            {
                con.Open();
                string query = "select Username,Password from Login_Details";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    data.Add((reader[0].ToString(), 
                   (reader[1].ToString())));
                }
            }
            return data;
        }
    }
}
