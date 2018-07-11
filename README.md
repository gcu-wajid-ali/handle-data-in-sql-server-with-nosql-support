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
### View Doctors Data As Table format From Front-End:

<code><pre>

</code></pre>




