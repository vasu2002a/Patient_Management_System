
using System.Data.SqlClient;

namespace WebAppmvc1.Models
{
     public class PatientModelManager
    {
           
        
        public List<Patient> GetPatients()
        {
            SqlConnection sqlConnection = new SqlConnection($"data source=LAPTOP-SPVH2GFV\\SQLEXPRESS05; initial catalog=vasu@ande;integrated security=sspi ");

            string SqlQuery = "select * from patient";
            SqlCommand cmd= new  SqlCommand(SqlQuery,sqlConnection);
            sqlConnection.Open();
           SqlDataReader dr=cmd.ExecuteReader();
            List<Patient> Patients = new List<Patient>();
            while (dr.Read()) 
            {
                Patient Patient = new Patient();
                Patient.Pid = Convert.ToInt32(dr["pid"]);
                Patient.Fname = dr["fname"].ToString();
                Patient.Lname = dr["lname"].ToString();
                Patient.Age = Convert.ToInt32(dr["age"]);
                Patient.Bg = dr["bg"].ToString();
                Patients.Add(Patient);

            }
            sqlConnection.Close();
            return Patients;

        }

        public bool CreatePatient( Patient patient )
        {
            SqlConnection sqlConnection = new SqlConnection(@"data source=LAPTOP-SPVH2GFV\SQLEXPRESS05; initial catalog=vasu@ande;integrated security=sspi");

            string SqlQuery=string.Format("insert into patient (pid,fname,lname,age,bg)values ('{0}','{1}','{2}','{3}','{4}')",patient.Pid,patient.Fname,patient.Lname,patient.Age,patient.Bg);

            SqlCommand cmd= new SqlCommand(SqlQuery, sqlConnection);

            sqlConnection.Open();

            int noOfRowsInserted = cmd.ExecuteNonQuery();
            

            if (noOfRowsInserted > 0)
            {
                return true;
            }
            sqlConnection.Close();
            return false;

        }

        public bool EditPatient( Patient patient )
        {
            SqlConnection sqlConnection = new SqlConnection(@"data source=LAPTOP-SPVH2GFV\SQLEXPRESS05; initial catalog=vasu@ande;integrated security=true");
            string SqlQuery= string.Format("Update patient set pid={0},fname='{1}',lname='{2}',age={3},bg='{4}' where pid={5}",patient.Pid,patient.Fname,patient.Lname,patient.Age, patient.Bg,patient.Pid);

            SqlCommand cmd= new SqlCommand(SqlQuery,sqlConnection);

            sqlConnection.Open();

            int noOfRowsInserted= cmd.ExecuteNonQuery();

            if(noOfRowsInserted > 0)
            {
                return true ;
            }
            sqlConnection.Close();
            return false;
        }

        public bool DeletePatient( int id)
        {
            SqlConnection sqlConnection = new SqlConnection(@"data source=LAPTOP-SPVH2GFV\SQLEXPRESS05; initial catalog=vasu@ande;integrated security=true");
            string SqlQuery = string.Format("delete patient where pid={0}",id);

            SqlCommand cmd = new SqlCommand(SqlQuery, sqlConnection);

            sqlConnection.Open();

            int noOfRowsInserted = cmd.ExecuteNonQuery();

            if (noOfRowsInserted > 0)
            {
                return true;
            }
            sqlConnection.Close();
            return false;

        }
        
    }
}
