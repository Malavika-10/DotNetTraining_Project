using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project1
{
    public partial class loginp3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username, pwd,uname = string.Empty,password = string.Empty;
            username =TextBox1.Text;
            pwd=TextBox2.Text;
            if(TextBox1.Text!=""&&TextBox2.Text!="")
            {
                try
                {
                    Session["username"] = TextBox1.Text;
                    SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
                    con.Open();
                    string query = "select uname,password from regform where uname=" + "'" + username + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        uname = reader["uname"].ToString();
                        password = reader["password"].ToString();
                    }
                    if ( uname ==username&&  password==pwd)
                    {
                        Response.Redirect("regdetp4.aspx");
                        Label4.Text = "Login Successful";
                    }
                    else
                    {
                        Label4.Text = "Login Failed";
                    }
                }
                catch (Exception ex)
                {
                    Label4.Text = ex.Message;
                }

            }

        }
    }
}


