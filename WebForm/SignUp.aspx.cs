using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebForm
{
    public partial class SignUp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            var name = TextBox1.Text;
            var email = TextBox2.Text;
            var password = TextBox3.Text;

            var conStr = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                var query = "INSERT INTO Users (Name, Email, Password) VALUES (@Name, @Email, @Password)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                conn.Open();
                int ok = cmd.ExecuteNonQuery();
                if (ok == 0 )
                {
                    Label4.Text = "Sign Up Failed!";
                }
                Label4.Text = "Sign Up Successful! Welcome, " + name;
                conn.Close();
            }

                
        }
    }
}