# Handling Data in SQL Server With NoSQL Support

### (1) Create Database in SQL Server:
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
 actions in HomeController. We are getting data from SQL Server using query that logic is written in MODEL class named "DB_manager_hospital". When we get data
  using query then we store that properties data in model class where we create its properties using get, set method. Then pass that data in VIEW of related action method
   to show data to users.
</p>
<h3>View Doctors Data As Table format From Front-End:</h3>
<p>For Example when user click on doctors show data from front end then it go to its action method called show_doctor and get data as table format and show that data to user using related view.  :</p>
<h4> Action Method Of Doctors to Show Record:</h4>
<code><pre>
 public ActionResult show_doctor()
        {
            var obj = db_manager_hospital.show_doctor_record();
            return View(obj);
        }
</code></pre>
<h4> Model Method Of Doctors to  Show Record </h4>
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
                        doctors n = new doctors();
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
<h4> View Method Of Doctors to Show Record </h4>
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
<code><pre>

</code></pre>