using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace practice.Models
{
    public class db_manager_hospital
    {

        public static List<hospital> show_record()
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();

                    String query = String.Format("Select SrNO,Name, Fname, Gender, Address, Tel from hospital CROSS APPLY OPENJSON(Patients) WITH(Name varchar(20) '$.Name',Fname varchar(20) '$.Fname',Gender varchar(20) '$.Gender', Address varchar(20) '$.Address',Tel varchar(20) '$.Tel')");

                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    List<hospital> google = new List<hospital>();
                    while (reader.Read() == true)
                    {
                        hospital n = new hospital();
                        n.SrNo = reader.GetInt32(0);
                        //    n.Patients = reader.GetString(1);
                        n.Name = reader.GetString(1);
                        n.Fname = reader.GetString(2);
                        n.Gender = reader.GetString(3);
                        n.Address = reader.GetString(4);
                        n.Tel = reader.GetString(5);

                        google.Add(n);
                    }

                    return google;
                }
                catch (Exception ex)
                {
                    return null;
                }


            }



        }


        public static int delete_p(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET Patients = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Patients, '$.Name', NULL), '$.Fname', NULL), '$.Gender ', NULL), '$.Address', NULL), '$.Tel', NULL) WHERE SrNo ={0};", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    int r = cmd.ExecuteNonQuery();
                    return r;
                }
                catch (Exception ex)
                {
                    return 0;
                }

            }
        }

        public static hospital edit_p(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("Select SrNo,Name, Fname, Gender, Address, Tel from hospital CROSS APPLY OPENJSON(Patients) WITH(Name varchar(20) '$.Name',Fname varchar(20) '$.Fname', Gender varchar(20) '$.Gender', Address varchar(20) '$.Address', Tel varchar(20) '$.Tel') Where SrNo = {0}; ", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        hospital n = new hospital();
                        n.SrNo = reader.GetInt32(0);
                        n.Name = reader.GetString(1);
                        n.Fname = reader.GetString(2);
                        n.Gender = reader.GetString(3);
                        n.Address = reader.GetString(4);
                        n.Tel = reader.GetString(5);

                        return n;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }

        public static hospital save(hospital n)
        {

            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET Patients = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Patients, '$.Name','{0}'), '$.Fname','{1}'), '$.Gender ','{2}'), '$.Address','{3}'), '$.Tel','{4}') WHERE SrNo ={5};", n.Name, n.Fname, n.Gender, n.Address, n.Tel, n.SrNo);
                    SqlCommand cmd = new SqlCommand(query, con);

                    //         Response.end("UPDATE Hospital SET Patients = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Patients, '$.Name','{0}'), '$.Fname','{1}'), '$.Gender ','{2}'), '$.Address','{3}'), '$.Tel','{4}') WHERE SrNO ={5}" ,n.Name,n.Fname,n.Gender,n.Address,n.Tel,n.SrNo);
                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        hospital m = new hospital();
                        m.SrNo = reader.GetInt32(0);
                        m.Name = reader.GetString(1);
                        m.Fname = reader.GetString(2);
                        m.Gender = reader.GetString(3);
                        m.Address = reader.GetString(4);
                        m.Tel = reader.GetString(5);

                        return m;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }

        }


        public static void insert_patient_record(hospital n)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {

                    con.Open();
                    string query = String.Format("exec AddPat @SrNo = {0},@Name = '{1}',@Fname = '{2}',@Address = '{3}',@Gender = '{4}',@Tel = '{5}'", n.SrNo, n.Name, n.Fname, n.Address, n.Gender, n.Tel);
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.InsertCommand = new SqlCommand(query, con);
                    adapter.InsertCommand.ExecuteNonQuery();
                    cmd.Dispose();
                    con.Close();
                }
                catch (Exception ex)
                {
                    return;
                }

            }
        }



        public static void insert_doctor_record(doctors n)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {

                    con.Open();
                    string query = String.Format("exec Adddoc @SrNo = {0},@Name = '{1}',@Fname = '{2}',@Address = '{3}',@Gender = '{4}',@Designation = '{5}'", n.SrNo, n.Name, n.Fname, n.Address, n.Gender, n.Designation);
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.InsertCommand = new SqlCommand(query, con);
                    adapter.InsertCommand.ExecuteNonQuery();
                    cmd.Dispose();
                    con.Close();
                }
                catch (Exception ex)
                {
                    return;
                }

            }
        }

        public static List<doctors> show_doctor_record()
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();

                    String query = String.Format("Select SrNo,Name, Fname, Gender, Address, Designation from hospital CROSS APPLY OPENJSON(Doctors) WITH(Name varchar(20) '$.Name',Fname varchar(20) '$.Fname',Gender varchar(20) '$.Gender', Address varchar(20) '$.Address',Designation varchar(20) '$.Designation')");

    SqlCommand cmd = new SqlCommand(query, con);
    SqlDataReader reader = cmd.ExecuteReader();
    List<doctors> google = new List<doctors>();
                    while (reader.Read() == true)
                    {
                        doctors n = new doctors();
                        n.SrNo = reader.GetInt32(0);
                        //    n.Patients = reader.GetString(1);
                        n.Name = reader.GetString(1);
                        n.Fname = reader.GetString(2);
                        n.Gender = reader.GetString(3);
                        n.Address = reader.GetString(4);
                        n.Designation = reader.GetString(5);

                        google.Add(n);
                    }

                    return google;
                }
                catch (Exception ex)
                {
                    return null;
                }


            }
        }


        public static int delete_d(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET Doctors = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Doctors, '$.Name', NULL), '$.Fname', NULL), '$.Gender ', NULL), '$.Address', NULL), '$.Designation', NULL) WHERE SrNo ={0};", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    int r = cmd.ExecuteNonQuery();
                    return r;
                }
                catch (Exception ex)
                {
                    return 0;
                }

            }
        }

        public static doctors edit_d(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("Select SrNo,Name, Fname, Gender, Address, Designation from hospital CROSS APPLY OPENJSON(Doctors) WITH(Name varchar(20) '$.Name',Fname varchar(20) '$.Fname', Gender varchar(20) '$.Gender', Address varchar(20) '$.Address', Designation varchar(20) '$.Designation') Where SrNo = {0}; ", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        doctors n = new doctors();
                        n.SrNo = reader.GetInt32(0);
                        n.Name = reader.GetString(1);
                        n.Fname = reader.GetString(2);
                        n.Gender = reader.GetString(3);
                        n.Address = reader.GetString(4);
                        n.Designation = reader.GetString(5);

                        return n;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }

        public static doctors save_doctor(doctors n)
        {

            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET Doctors = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Doctors, '$.Name','{0}'), '$.Fname','{1}'), '$.Gender ','{2}'), '$.Address','{3}'), '$.Designation','{4}') WHERE SrNo ={5};", n.Name, n.Fname, n.Gender, n.Address, n.Designation, n.SrNo);
                    SqlCommand cmd = new SqlCommand(query, con);

                    //         Response.end("UPDATE Hospital SET Patients = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Patients, '$.Name','{0}'), '$.Fname','{1}'), '$.Gender ','{2}'), '$.Address','{3}'), '$.Tel','{4}') WHERE SrNO ={5}" ,n.Name,n.Fname,n.Gender,n.Address,n.Tel,n.SrNo);
                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        doctors m = new doctors();
                        m.SrNo = reader.GetInt32(0);
                        m.Name = reader.GetString(1);
                        m.Fname = reader.GetString(2);
                        m.Gender = reader.GetString(3);
                        m.Address = reader.GetString(4);
                        m.Designation = reader.GetString(5);

                        return m;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }

        }



        public static void insert_diagnosis_record(diagnosis n)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {

                    con.Open();
                    string query = String.Format("exec Adddiag @SrNo = {0},@Diagdetail = '{1}',@Remark = '{2}',@Diagdate = '{3}'", n.SrNo,n.Diagdetail,n.Remark,n.Diagdate);
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.InsertCommand = new SqlCommand(query, con);
                    adapter.InsertCommand.ExecuteNonQuery();
                    cmd.Dispose();
                    con.Close();
                }
                catch (Exception ex)
                {
                    return;
                }

            }
        }


        public static List<diagnosis> show_diagnosis_record()
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();

                    String query = String.Format("Select SrNo,Diagdetail, Remark,Diagdate  from hospital CROSS APPLY OPENJSON(PatientDiagnosis) WITH(Diagdetail varchar(20) '$.Diagdetail ',Remark varchar(20) '$.Remark',Diagdate varchar(20) '$.Diagdate ')");

                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    List<diagnosis> google = new List<diagnosis>();
                    while (reader.Read() == true)
                    {
                        diagnosis n = new diagnosis();
                        n.SrNo = reader.GetInt32(0);
                        n.Diagdetail = reader.GetString(1);
                        n.Remark = reader.GetString(2);
                        n.Diagdate = reader.GetString(3);
                        

                        google.Add(n);
                    }

                    return google;
                }
                catch (Exception ex)
                {
                    return null;
                }


            }
        }


        public static int delete_diagnosis(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET  PatientDiagnosis= JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(PatientDiagnosis, '$.Diagdetail', NULL), '$.Remark', NULL), '$.Diagdate ', NULL) WHERE SrNo ={0}", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    int r = cmd.ExecuteNonQuery();
                    return r;
                }
                catch (Exception ex)
                {
                    return 0;
                }

            }
        }


        public static diagnosis edit_diagnosis(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("Select SrNo,Diagdetail, Remark,Diagdate  from hospital CROSS APPLY OPENJSON(PatientDiagnosis) WITH(Diagdetail varchar(20) '$.Diagdetail ',Remark varchar(20) '$.Remark',Diagdate varchar(20) '$.Diagdate ') Where SrNo = {0}; ", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        diagnosis n = new diagnosis();
                        n.SrNo = reader.GetInt32(0);
                        n.Diagdetail = reader.GetString(1);
                        n.Remark = reader.GetString(2);
                        n.Diagdate = reader.GetString(3);
                        

                        return n;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }

        public static diagnosis save_diagn(diagnosis n)
        {

            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET  PatientDiagnosis= JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(PatientDiagnosis, '$.Diagdetail', '{0}'), '$.Remark', '{1}'), '$.Diagdate ', '{2}') WHERE SrNo ={3}", n.Diagdetail, n.Remark, n.Diagdate, n.SrNo);
                    SqlCommand cmd = new SqlCommand(query, con);

                    //         Response.end("UPDATE Hospital SET Patients = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Patients, '$.Name','{0}'), '$.Fname','{1}'), '$.Gender ','{2}'), '$.Address','{3}'), '$.Tel','{4}') WHERE SrNO ={5}" ,n.Name,n.Fname,n.Gender,n.Address,n.Tel,n.SrNo);
                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        diagnosis m = new diagnosis();
                        m.SrNo = reader.GetInt32(0);
                        m.Diagdetail = reader.GetString(1);
                        m.Remark = reader.GetString(2);
                        m.Diagdate = reader.GetString(3);
                        
                        return m;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }

        }

        public static List<bill> show_patient_bill()
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();

                    String query = String.Format("Select SrNo,Patname, Drname,Date,Amount  from hospital CROSS APPLY OPENJSON(PatientBill) WITH(Patname varchar(20) '$.Patname  ',Drname varchar(20) '$.Drname',Date varchar(20) '$.Date ',Amount int '$.Amount')");

                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    List<bill> google = new List<bill>();
                    while (reader.Read() == true)
                    {
                        bill n = new bill();
                        n.SrNo = reader.GetInt32(0);
                        n.Patname = reader.GetString(1);
                        n.Drname = reader.GetString(2);
                        n.Date = reader.GetString(3);
                        n.Amount = reader.GetInt32(4);


                        google.Add(n);
                    }

                    return google;
                }
                catch (Exception ex)
                {
                    return null;
                }


            }
        }


        public static int delete_bill(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET  PatientBill= JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(PatientBill, '$.Patname', NULL), '$.Drname', NULL), '$.Date ', NULL), '$.Amount ', NULL) WHERE SrNo ={0}", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    int r = cmd.ExecuteNonQuery();
                    return r;
                }
                catch (Exception ex)
                {
                    return 0;
                }

            }
        }

        public static bill edit_bill(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("Select SrNo,Patname, Drname,Date,Amount  from hospital CROSS APPLY OPENJSON(PatientBill) WITH(Patname varchar(20) '$.Patname  ',Drname varchar(20) '$.Drname',Date varchar(20) '$.Date ',Amount int '$.Amount') WHERE SrNo={0} ", id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        bill n = new bill();
                        n.SrNo = reader.GetInt32(0);
                        n.Patname = reader.GetString(1);
                        n.Drname = reader.GetString(2);
                        n.Date = reader.GetString(3);
                        n.Amount = reader.GetInt32(4);


                        return n;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }


        public static bill save_patient_bill(bill n)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET  PatientBill= JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(PatientBill, '$.Patname','{0}'), '$.Drname','{1}'), '$.Date ','{2}'), '$.Amount ', '{3}') WHERE SrNo ={4}", n.Patname,n.Drname,n.Date,n.Amount,n.SrNo);
                    SqlCommand cmd = new SqlCommand(query, con);

                    //         Response.end("UPDATE Hospital SET Patients = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Patients, '$.Name','{0}'), '$.Fname','{1}'), '$.Gender ','{2}'), '$.Address','{3}'), '$.Tel','{4}') WHERE SrNO ={5}" ,n.Name,n.Fname,n.Gender,n.Address,n.Tel,n.SrNo);
                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        bill m = new bill();
                        m.SrNo = reader.GetInt32(0);
                        m.Patname = reader.GetString(1);
                        m.Drname = reader.GetString(2);
                        m.Date = reader.GetString(3);
                        m.Amount = reader.GetInt32(4);

                        return m;
                    }
                    return null;

                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }


        public static void insert_bill_record(bill n)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {

                    con.Open();
                    string query = String.Format("exec Addbill @SrNo = {0},@Patname = '{1}',@Drname = '{2}',@Date = '{3}',@Amount = '{4}'", n.SrNo,n.Patname,n.Drname,n.Date,n.Amount);
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.InsertCommand = new SqlCommand(query, con);
                    adapter.InsertCommand.ExecuteNonQuery();
                    cmd.Dispose();
                    con.Close();
                }
                catch (Exception ex)
                {
                    return;
                }

            }
        }


    }

}
