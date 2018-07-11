# Handling Data in SQL Server With NoSQL Support
 We created only single table in SQL Server and create columns in it where we are storing data in JSON format.We connect SQL Server  to MVC ASP.Net 
 and update , modify, delete, show that table's columns data by hard code queries in SQL Connection. On Front-End JSON data is showing in form of tables which is stored in
 form of JSON data in columns.
##  Create Database in SQL Server:
<p>Firstly we create table (e.g Hospital) with SrNo column in sample_database.
Then we create four different columns(Doctors, Patients, PatientDiagnosis, PatientBill) in that database that can store data only
in JSON format.
</p>

<pre><code>
CREATE TABLE [dbo].[Hospital](
	[SrNo] [int] NOT NULL,
	[Doctors] [nvarchar](max) NULL,
	[Patients] [nvarchar](max) NULL,
	[PatientDiagnosis] [nvarchar](max) NULL,
	[PatientBill] [nvarchar](max) NULL,
 CONSTRAINT [PK_Hospital] PRIMARY KEY CLUSTERED 
(
	[SrNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[Hospital]  WITH CHECK ADD  CONSTRAINT [Doctors are formatted as JSON] CHECK  ((isjson([Doctors])>(0)))
GO
ALTER TABLE [dbo].[Hospital] CHECK CONSTRAINT [Doctors are formatted as JSON]
GO
ALTER TABLE [dbo].[Hospital]  WITH CHECK ADD  CONSTRAINT [PatientBill  are formatted as JSON] CHECK  ((isjson([PatientBill])>(0)))
GO
ALTER TABLE [dbo].[Hospital] CHECK CONSTRAINT [PatientBill  are formatted as JSON]
GO
ALTER TABLE [dbo].[Hospital]  WITH CHECK ADD  CONSTRAINT [PatientDiagnosis  are formatted as JSON] CHECK  ((isjson([PatientDiagnosis])>(0)))
GO
ALTER TABLE [dbo].[Hospital] CHECK CONSTRAINT [PatientDiagnosis  are formatted as JSON]
GO
ALTER TABLE [dbo].[Hospital]  WITH CHECK ADD  CONSTRAINT [Patients  are formatted as JSON] CHECK  ((isjson([Patients])>(0)))
GO
ALTER TABLE [dbo].[Hospital] CHECK CONSTRAINT [Patients  are formatted as JSON]
GO
/****** Object:  StoredProcedure [dbo].[Addbill]    Script Date: 7/11/2018 8:40:28 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
</code></pre>
<p>Then we insert data in that columns in JSON format.</p>
<p>We made a Front-End-Application on MVC ASP.NET where a user can view, update ,delete ,insert that JSON documents Data in form
of tables.In Front-End application we made four buttons for four columns that we created above(e.g doctors, patients etc) and then we create button related
 actions in HomeController. We are getting data from SQL Server using query that logic is written in MODEL class named "DB_manager_hospital".
</p>
<h2>View Doctors Data As Table format From Front-End:</h2>
<p>For Example when user click on doctors show data from front end then it go to its action method called show_doctor and get data as table format and show that data to user using related view.When we get data
  using query then we store that properties data in model class where we create its properties using get, set method. Then pass that data in VIEW of related action method
   to show data to users.</p>
<h4> Action Method Of Doctors to Show Record:</h4>
<code><pre>
 public ActionResult show_doctor()
        {
            var obj = db_manager_hospital.show_doctor_record();
            return View(obj);
        }
</code></pre>
<p>When user click on show data then this action will be call and inside that a model class method will be call to get data from SQL Server.Then pass that model data object to 
 relevent view to show data.</p>
<h4> Model class Method Of Doctors to get data from SQL Server </h4>
<code><pre>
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
                        doctors n = new doctors();    //doctors class in model get and set properties values.
                        n.SrNo = reader.GetInt32(0);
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
</code></pre>
<h4> View Method Of Doctors to Show Record to user </h4>
<code><pre>
@model List<practice.Models.doctors>
@{
    ViewBag.Title = "show_doctor";
}


<h1>Doctor Table</h1>



<table style="width:100%">
    <tr>
        <th>Sr</th>
        <th>Name</th>
        <th>fname</th>
        <th>Gender</th>
        <th>Address</th>
        <th>Designation</th>

    </tr>
    @{
        foreach (var item in Model)
        {
            <tr>
                <td>@item.SrNo</td>
                <td>@item.Name</td>
                <td>@item.Fname</td>
                <td>@item.Gender</td>
                <td>@item.Address</td>
                <td>@item.Designation</td>


            </tr>


        }
    }
</table>

</code></pre>
<h2>Delete Doctors Data: </h2>
<h4>Action Method:</h4>
<code><pre>
public ActionResult delete_doctor(int id)
        {
            db_manager_hospital.delete_d(id);
            return Redirect("~/home/delete_doctors");
        }
</code></pre>
<p>On front end when user want to delete some JSON data then it displays  delete option with its instances and when click on it then uper action will be call
 based on its SrNo , then pass thay SrNo to model class method to delete that instance.</p>
<h4>Model Method:</h4>
<code><pre>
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

</code></pre>
<h4>View Method:</h4>
<code><pre>
@model List<practice.Models.doctors>
@{
    ViewBag.Title = "show_doctor";
}

<

<h1>Delete Record From Doctor Table</h1>



<table style="width:100%">
    <tr>
        <th>Sr</th>
        <th>Name</th>
        <th>fname</th>
        <th>Gender</th>
        <th>Address</th>
        <th>Designation</th>

    </tr>
    @{
        foreach (var item in Model)
        {
            <tr>
                <td>@item.SrNo</td>
                <td>@item.Name</td>
                <td>@item.Fname</td>
                <td>@item.Gender</td>
                <td>@item.Address</td>
                <td>@item.Designation</td>


                <td>
                    <a href="/home/delete_doctor/@item.SrNo">Delete</a>
                       
                </td>
            </tr>


        }
    }
</table>

</code></pre>
<h2>Insert Doctors Data: </h2>
<h4>Action Method:</h4>
<code><pre>
 public ActionResult show_doctor_form()
        {
            return View();
        }
</code></pre>
<p>When user want to insert data in columns as JSON format then it will call above mention action and , we shows it to form ,then get data
 through form and pass it to doctor_form_process action and then it will call model class method where it pass users parameters data. </p>
<h4>View Form</h4>
<code><pre>
       
@{
    ViewBag.Title = "show_doctor_form";
}


<h2 style="margin-left:390px;">Doctor Form</h2>
<form action="/home/doctor_form_process" method="post">
    <table style="margin-left:330px;">



        <tr>

            <td align="right"><label>ID:</label></td>
            <td><input type="number" align="right" name="SrNo" id="SrNo" /></td>
            <br />
        </tr>

        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>Name:</label></td>
            <td><input type="text" name="Name" id="Name" /></td>

        </tr>

        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>fName:</label></td>
            <td><input type="text" name="Fname" id="Fname" /></td>
        </tr>

        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>Gender:</label></td>
            <td><input type="text" name="Gender" id="Gender" /></td>
        </tr>

        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>Address:</label></td>
            <td><input type="text" name="Address" id="Address" /></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>Designation:</label></td>
            <td><input type="text" name="Designation" id="Designation" /></td>
        </tr>

    </table>
    <br />
    <input type="submit" style="margin-left:450px;" name="submit" />
</form>




</code></pre>
<h4>Action doctor_form_process</h4>
<code><pre>
 public ActionResult doctor_form_process(doctors n)
        {
            db_manager_hospital.insert_doctor_record(n);

            return Redirect("~/home/show_doctor");
        }
</code></pre>
<h4>Model method to insert data in SQL Server Table</h4>
<code><pre>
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
</code></pre>
<p>To insert data we are calling stored procedure in SQL Server.</p>
<h2>Update Doctors Data: </h2>
<h4>Action Method:</h4>
<code><pre>
public ActionResult edit_doctor(int id)
        {
            doctors n = db_manager_hospital.edit_d(id);
            return View(n);
        }
</code></pre>
<h4>Model Method:</h4>
<code><pre>
        public static doctors edit_p(doctors n)
        {

            string s = "data source=.; database = sample_database; integrated security=SSPI";
            using (SqlConnection con = new SqlConnection(s))
            {
                try
                {
                    con.Open();
                    string query = String.Format("UPDATE Hospital SET Doctors = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(Doctors, '$.Name','{0}'), '$.Fname','{1}'), '$.Gender ','{2}'), '$.Address','{3}'), '$.Designation','{4}') WHERE SrNo ={5};", n.Name, n.Fname, n.Gender, n.Address, n.Designation, n.SrNo);
                    SqlCommand cmd = new SqlCommand(query, con);

                  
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
</code></pre>
<h4>View Method:</h4>
<code><pre>
@model practice.Models.doctors
@{
    ViewBag.Title = "edit_doctor";
}
<h2 style="margin-left:390px;"> Edit Doctor Form</h2>
<form action="/home/save_doctor" method="post">
    <td><input type="hidden"  name="SrNo" value="@Model.SrNo" id="SrNo" /></td>
    <table style="margin-left:330px;">

        <tr>
            <td align="right"><label>Name:</label></td>
            <td><input type="text" name="Name" value="@Model.Name" id="Name" /></td>

        </tr>

        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>fName:</label></td>
            <td><input type="text" name="Fname" value="@Model.Fname" id="Fname" /></td>
        </tr>

        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>Gender:</label></td>
            <td><input type="text" name="Gender" value="@Model.Gender" id="Gender" /></td>
        </tr>

        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>Address:</label></td>
            <td><input type="text" name="Address" id="Address" value="@Model.Address" /></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="right"><label>Designation:</label></td>
            <td><input type="text" name="Designation" id="Designation" value="@Model.Designation" /></td>
        </tr>

    </table>
    <br />
    <input type="submit" style="margin-left:450px;" name="submit" />
</form>
</code></pre>
<p>The above mention Methods are using to insert, update, show, delete JSON data in Doctors column. This methods are repeating for all other columns(e.g Patients, PatientDiagnosis etc) to change their JSON data.</p>