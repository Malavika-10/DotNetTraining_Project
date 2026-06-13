using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int age;
            string fname, lname, uname, gender=string.Empty, password, cpassword, email, phnno, address, langknows = string.Empty, country;
            age = int.Parse(TextBox9.Text);
            fname = TextBox1.Text;
            lname = TextBox2.Text;
            uname = TextBox3.Text;
            
            password = TextBox4.Text;
            cpassword = TextBox5.Text;
            email = TextBox6.Text;
            phnno = TextBox7.Text;
            address = TextBox8.Text;

            if (RadioButton1.Checked)
            {
                gender = RadioButton1.Text;
            }
            else if (RadioButton2.Checked)
            {
                gender = RadioButton2.Text;
            }
           
            if (CheckBox1.Checked==true)
            {
                langknows = langknows + CheckBox1.Text + ",";


                if (CheckBox2.Checked==true)
                {
                    langknows = langknows + CheckBox2.Text+",";
                }
                if (CheckBox3.Checked == true)
                {
                    langknows = langknows + CheckBox3.Text;
                }
            }
            country = DropDownList1.Text;
            if (CheckBox1.Checked == true || CheckBox2.Checked == true || CheckBox3.Checked == true)
            {
                try
                {

                   

                    SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
                    con.Open();
                    string query = "insert into regform values('" + fname + "','" + lname + "','" + uname + "','" + gender + "','" + password + "','" + cpassword + "','" + email + "','" + phnno + "','" + address + "','" + age + "','" + langknows + "','" + country + "')";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                   Label13.Text=("data inserted!!");
                    Response.Redirect("page2.aspx");
                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                }
               

            }
        }
    }
}