# Handling Data in SQL Server With NoSQL Support

###(1) Create Database in SQL Server:
<p>Firstly we create table (e.g Hospital) with SrNo column in sample_database.
Then we create four different columns in that database that can store data only
in JSON format.
</p>
--------------------------------------------------------------------------------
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
</code></pre>
--------------------------------------------------------------------------------