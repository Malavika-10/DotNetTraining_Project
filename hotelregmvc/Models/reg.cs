using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Drawing;

namespace hotelregmvc.Models
{
    public class reg
    {
        [Required(ErrorMessage ="please fill the name"),MaxLength(40)]
        public string fname {  get; set; }
        [Required(ErrorMessage = "please fill the name"), MaxLength(40)]
        public string lname { get; set; }
        [Required(ErrorMessage = "please fill the name"), MaxLength(40)]
        public string uname { get; set; }
        [Required(ErrorMessage = "please select the gender"), MaxLength(20)]
        public string gender { get; set; }
        [Required(ErrorMessage = "please fill the password"), MinLength(8)]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must be at least 8 characters long, include an uppercase letter, a lowercase letter, a number, and a special character.")]
        public string password { get; set; }
        [Required(ErrorMessage = "please fill the password"), MinLength(8)]
        [Compare("password", ErrorMessage = "The password and confirmation password do not match ")]
        [DataType(DataType.Password)]
        public string cpassword { get; set; }
        [Required(ErrorMessage = "please fill the email")]

        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        ErrorMessage = "Invalid email format")]
        [Display(Name ="email address")]
        public string email { get; set; }
        [Required(ErrorMessage = "please fill the phone number"), MinLength(10)]
        [DataType(DataType.PhoneNumber)]
        [Display(Name ="Phone Number")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid Indian phone number")]
        public string phnno { get; set; }
        [Required(ErrorMessage = "please fill the address"), MaxLength(40)]
        public string address { get; set; }
        
        public int age { get; set; }
        [Required(ErrorMessage = "please select the atlest one lang")]
        public string lang { get; set; }
        [Required(ErrorMessage = "please select the country")]
        public string  country{ get; set; }

        //public string usern { get; set; }

        //public string pass { get; set; }


        public SqlConnection connection()
        {
            SqlConnection conn = new SqlConnection("data source=MALAVIKA;database=malavika sql;user id=sa;password=123");
            return conn;
        }
        
        //public List<reg>regdet()
        //{
        //    var con=connection();
        //    con.Open();
        //    var register=new List<reg>();
        //    SqlCommand cmd = new SqlCommand("hotel_det", con);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    SqlDataAdapter da= new SqlDataAdapter(cmd);
        //    DataTable dt = new DataTable();
        //    da.Fill(dt);
        //    con.Close();
        //    foreach(DataRow dr in dt.Rows)
        //    {
        //        register.Add(
        //            new reg
        //            {
        //                fname = Convert.ToString(dr["fname"]),
        //                lname = Convert.ToString(dr["lname"]),
        //                uname = Convert.ToString(dr["uname"]),
        //                gender = Convert.ToString(dr["gender"]),
        //                password = Convert.ToString(dr["password"]),
        //                cpassword = Convert.ToString(dr["cpassword"]),
        //                email = Convert.ToString(dr["email"]),
        //                phnno = Convert.ToString(dr["phnno"]),
        //                address = Convert.ToString(dr["address"]),
        //                age = Convert.ToInt32(dr["age"]),
        //                lang = Convert.ToString(dr["lang"]),
        //                country = Convert.ToString(dr["country"]),
        //            });
        //    }
        //    return register;
        //}
        public List<reg> getlang()
        {
            var langlist= new List<reg>();
            var con = connection();
            SqlCommand cmd=new SqlCommand("lang_che",con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da= new SqlDataAdapter(cmd);
            DataTable dt = new DataTable(); 
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                langlist.Add(
                    new reg
                    {
                        lang = Convert.ToString(dr["langnames"])

                    });
            }
            return langlist;
        }
        public List<reg>getcountry()
        {
            var countrylist = new List<reg>();
            var con = connection();
            SqlCommand cmd = new SqlCommand("country_drop", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                countrylist.Add(
                    new reg
                    {
                        country = Convert.ToString(dr["countrynames"])

                    });
            }
            return countrylist;

        }
        public void insert(reg ins)
        {
            var con=connection();
            con.Open();
            SqlCommand cmd = new SqlCommand("hotel_ins",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("fname",ins.fname);
            cmd.Parameters.AddWithValue("lname", ins.lname);
            cmd.Parameters.AddWithValue("uname", ins.uname);
            cmd.Parameters.AddWithValue("gender", ins.gender);
            cmd.Parameters.AddWithValue("password", ins.password);
            cmd.Parameters.AddWithValue("cpassword", ins.cpassword);
            cmd.Parameters.AddWithValue("email", ins.email);
            cmd.Parameters.AddWithValue("phnno", ins.phnno);
            cmd.Parameters.AddWithValue("address", ins.address);
            cmd.Parameters.AddWithValue("age", ins.age);
            cmd.Parameters.AddWithValue("lang", ins.lang);
            cmd.Parameters.AddWithValue("country", ins.country);
            cmd.ExecuteNonQuery();
            con.Close();


        }
        //public Boolean Login(string uname, string password,  reg r)
        //{
        //    var con= connection();
        //    con.Open();
        //    string query = "select uname,password from hotelmvc ";
        //    SqlCommand cmd = new SqlCommand(query, con);
        //    SqlDataReader read = cmd.ExecuteReader();
        //    if (read.Read())
        //    {
        //        r.usern = read["UserName"].ToString();
        //        r.pass = read["Password"].ToString();
        //        con.Close();
        //    }
        //    if (usern == uname && pass == password)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
    }
}