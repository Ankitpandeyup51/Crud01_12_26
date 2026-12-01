using Crud01_12_26.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Crud01_12_26.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Constr"].ConnectionString);
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [HttpGet]
        public ActionResult Registeration ()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registeration (StudentModel model)
        {
            ViewBag.Message = "Your contact page.";
            SqlCommand cmd = new SqlCommand("Insert Into Clg values (@id,@name,@email,@dob,@gender,@password)", con);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@name", model.name);
            cmd.Parameters.AddWithValue("@email", model.email);
            cmd.Parameters.AddWithValue("@dob", model.dob);
            cmd.Parameters.AddWithValue("@gender", model.gender);
            cmd.Parameters.AddWithValue("@password", model.password);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                return Content("<script>alert('Data Inserted Successfully');location.href='/Home/Registeration';</script>");
            }
            else
            {
                return Content("<script>alert('Registration Failed');location.href='/Home/Registeration';</script>");
            }
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Student model)
        {
            SqlCommand cmd = new SqlCommand("Select * from Clg where email=@email and password=@password", con);
            cmd.Parameters.AddWithValue("@email", model.email);
            cmd.Parameters.AddWithValue("@password", model.password);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {

                reader.Close();
                con.Close();
                return Content("<script>alert('Login Successful');location.href='/Home/Index';</script>");
            }
            else
            {
                reader.Close();
                con.Close();
                return Content("<script>alert('Invalid Email or Password');location.href='/Home/Login';</script>");
            }
        }

        public ActionResult StudentList()
        {

            SqlCommand cmd = new SqlCommand("Select * from Clg", con);

            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            ad.Fill(dt);


            return View(dt);
        }
        public ActionResult Delete(int id)
        {

            SqlCommand cmd = new SqlCommand("delete from Clg where id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {

                return Content("<script>alert('Student Deleted Successful');location.href='/Home/StudentList';</script>");
            }
            else
            {

                return Content("<script>alert('No record Found');location.href='/Home/StudentList';</script>");
            }
        }

        public ActionResult Update(int id)
        {

            SqlCommand cmd = new SqlCommand("select * from Clg where id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            DataTable dt = new DataTable();
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            ad.Fill(dt);

            return View(dt);
        }
        [HttpPost]
        public ActionResult Update(StudentModel model)
        {
            ViewBag.Message = "Your contact page.";
            SqlCommand cmd = new SqlCommand("Update Clg set name=@name,email=@email,dob=@dob,gender=@gender,password=@password where id=@id", con);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@name", model.name);
            cmd.Parameters.AddWithValue("@email", model.email);
          
            cmd.Parameters.AddWithValue("@dob", model.dob);
            cmd.Parameters.AddWithValue("@gender", model.gender);
            cmd.Parameters.AddWithValue("@password", model.password);
    
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                return Content("<script>alert('Data Inserted Successfully');location.href='/Home/Registeration';</script>");
            }
            else
            {
                return Content("<script>alert('Registration Failed');location.href='/Home/Registeration';</script>");
            }
        }


    }
}


    
