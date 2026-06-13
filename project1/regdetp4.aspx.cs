using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project1
{
    public partial class regdetp4 : System.Web.UI.Page
    {
        private void griddisplay()
        {
            SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
            string query = "select * from regform";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                griddisplay();
            }
            
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow rows = GridView1.Rows[e.RowIndex];
            SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
            con.Open();
            TextBox t1 = (TextBox)rows.FindControl("TextBox1");
            TextBox t2 = (TextBox)rows.FindControl("TextBox2");
            TextBox t3 = (TextBox)rows.FindControl("TextBox3");
            TextBox t4 = (TextBox)rows.FindControl("TextBox4");
            TextBox t5 = (TextBox)rows.FindControl("TextBox5");
            TextBox t6 = (TextBox)rows.FindControl("TextBox6");

            var query = "update regform set fname='" + t1.Text + "',lname='" + t2.Text + "',password='" + t4.Text + "',cpassword='" + t5.Text + "',email='" + t6.Text + "' where uname='" + t3.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            GridView1.EditIndex = -1;
            con.Close();
            griddisplay();

        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex=e.NewEditIndex;
            griddisplay();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex=-1; 
            griddisplay();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
            
            
            con.Open();
            GridViewRow row = GridView1.Rows[e.RowIndex];
            Label lbl = (Label)row.FindControl("Label1");
            string query = "delete from regform where fname='" + lbl.Text + "'";
            SqlCommand cmd= new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            griddisplay();


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("hotelregp5.aspx");
        }
    }
}