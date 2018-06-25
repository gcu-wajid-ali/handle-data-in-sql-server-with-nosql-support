using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace practice.Models
{
    public class db_manager
    {
        public static List<name> show_record()
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Select * from names", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    List<name> google = new List<name>();
                    while (reader.Read() == true)
                    {
                        name n = new name();
                        n.id = reader.GetInt32(0);
                        n.first_name = reader.GetString(1);
                        n.second_name = reader.GetString(2);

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
        public static void insert_record(name n)
        {

            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {

                    con.Open();
                    string query = String.Format("insert into names values({0},'{1}','{2}')", n.id, n.first_name, n.second_name);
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

        public static int delete_patient(int id)
        {


            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("delete from names where id={0}", id);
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



        public static name edit_product(int id)
        {
            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("select * from names where id ={0}",id);
                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        name n = new name();
                        n.id = reader.GetInt32(0);
                        n.first_name = reader.GetString(1);
                        n.second_name = reader.GetString(2);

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


        public static name save(name n)
        {

            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("update names set  first_name='{0}',second_name='{1}' where id = {2}",n.first_name,n.second_name,n.id);
                    SqlCommand cmd = new SqlCommand(query, con);


                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read() == true)
                    {
                        name m = new name();
                        m.id = reader.GetInt32(0);
                        m.first_name = reader.GetString(1);
                        m.second_name = reader.GetString(2);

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

    }
}
