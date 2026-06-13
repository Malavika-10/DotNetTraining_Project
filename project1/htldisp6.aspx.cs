using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project1
{
    public partial class htldisp6 : System.Web.UI.Page
    {
        private void griddis()
        {
            SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
            string query = "select * from hotelreg";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                griddis();
                


            }
        }

       

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");


            con.Open();
            GridViewRow row = GridView1.Rows[e.RowIndex];
            Label lbl = (Label)row.FindControl("Label1");
            string query = "delete from hotelreg where UName='" + lbl.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            griddis();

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
            
            

            var query = "update hotelreg set roomtype='" + t2.Text + "',Amenities='" + t3.Text + "',finalcost='" + t4.Text + "' where UName='" + t1.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            GridView1.EditIndex = -1;
            con.Close();
            griddis();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            griddis();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            griddis();
        }
    }
}