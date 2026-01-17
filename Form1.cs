using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem2
{
    public partial class Form1 : Form
    {
        string connectionString =
@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=StudentDB;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }
       
        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDatabaseAndTables();
            LoadGroups();

        }
        void LoadGroups()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Groups", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbGroups.DataSource = dt;
                cmbGroups.DisplayMember = "GroupName";
                cmbGroups.ValueMember = "GroupId";
            }
        }

        void CreateDatabaseAndTables()
        {
            using (SqlConnection conn = new SqlConnection(
                @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;"))
            {
                conn.Open();

                string createDb = @"
        IF DB_ID('StudentDB') IS NULL
        CREATE DATABASE StudentDB";
                SqlCommand cmd = new SqlCommand(createDb, conn);
                cmd.ExecuteNonQuery();
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string createTables = @"
        IF OBJECT_ID('Groups') IS NULL
        CREATE TABLE Groups (
            GroupId INT IDENTITY(1,1) PRIMARY KEY,
            GroupName NVARCHAR(50),
            Description NVARCHAR(100)
        );

        IF OBJECT_ID('Students') IS NULL
        CREATE TABLE Students (
            StudentId INT IDENTITY(1,1) PRIMARY KEY,
            FirstName NVARCHAR(50),
            LastName NVARCHAR(50),
            GroupId INT,
            FOREIGN KEY (GroupId) REFERENCES Groups(GroupId)
        );

        IF NOT EXISTS (SELECT * FROM Groups)
        INSERT INTO Groups (GroupName, Description)
        VALUES ('IT-101','Programming'), ('IT-102','Databases');
        ";

                SqlCommand cmd = new SqlCommand(createTables, conn);
                cmd.ExecuteNonQuery();
            }
        }

       

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(
        dataGridView1.CurrentRow.Cells["StudentId"].Value);

            Student student = new Student(
                txtFirstName.Text,
                txtLastName.Text,
                Convert.ToInt32(cmbGroups.SelectedValue)
            );

            DatabaseHelper db = new DatabaseHelper(connectionString);
            db.UpdateStudent(id, student);

            MessageBox.Show("Student updated successfully!");
        }
    }
}
