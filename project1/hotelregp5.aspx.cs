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
    public partial class hotelregp5 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string UName, RoomType = string.Empty, Amenities = string.Empty;
            UName = TextBox1.Text;
            double finalcost = 0, amencost = 0, Roomrent = 0;
            UName = TextBox1.Text;
            if (RadioButton1.Checked)
            {
                RoomType = RadioButton1.Text;
                Roomrent = Roomrent + 1000;
            }
            else if (RadioButton2.Checked)
            {
                RoomType = RadioButton2.Text;
                Roomrent = Roomrent + 2000;
            }
            if (CheckBox1.Checked)
            {
                Amenities = Amenities + CheckBox1.Text + " ";
                amencost = amencost + 500;
            }
            if (CheckBox2.Checked)
            {
                Amenities = Amenities + CheckBox2.Text + " ";
                amencost = amencost + 300;
            }
            finalcost = amencost + Roomrent;
            try
            {
                string uname = Session["username"] as string;
                if (uname == UName)
                {
                    if (TextBox1.Text != "" && (RadioButton1.Checked == true || RadioButton2.Checked == true) && (CheckBox1.Checked == true || CheckBox2.Checked == true))
                    {
                        Session["UName"] = TextBox1.Text;
                        Session["RoomType"] = RoomType;
                        Session["Amenities"] = Amenities;
                        SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
                        con.Open();
                        string query = "insert into hotelreg values('" + UName + "','" + RoomType + "','" + Amenities + "','" + finalcost + "')";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        Label5.Text = "Total Room Cost:" + finalcost;
                        Response.Redirect("htldisp6.aspx");
                    }
                    else
                    {
                        Label5.Text = "Hotel Registration Failed!";
                    }
                }
                else
                {
                    Label5.Text = "Hotel Registration Failed!";
                }
            }

            catch (Exception ex)
            {
                Label5.Text = ex.Message;
            }

        }
    }
}