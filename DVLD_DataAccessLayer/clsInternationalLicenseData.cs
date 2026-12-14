using DVLD_SharedDTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer {
    static public class clsInternationalLicenseData {


        static private clsInternationalLicenseDTO _MapReaderToInternationalLicenseDTO(SqlDataReader reader) {

            return new clsInternationalLicenseDTO(

              internationalLicenseID: (int)reader["InternationalLicenseID"],
              applicationID: (int)reader["ApplicationID"],
              driverID: (int)reader["DriverID"],
              issuedUsingLocalLicenseID: (int)reader["IssuedUsingLocalLicenseID"],
              createdByUserID: (int)reader["CreatedByUserID"],
              issueDate: (DateTime)reader["IssueDate"],
              expirationDate: (DateTime)reader["ExpirationDate"],
              isActive: (bool)reader["IsActive"]
            );
        }



        static public DataTable ListLicenses() {

            DataTable Licenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT 
	                            InternationalLicenseID,
	                            ApplicationID,
	                            DriverID,
	                            IssuedUsingLocalLicenseID,
	                            IssueDate,
	                            ExpirationDate,
	                            IsActive
                            FROM InternationalLicenses
                            ORDER BY InternationalLicenseID DESC ; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows) {
                    Licenses.Load(reader);
                }
                else {
                    Licenses = null;
                }

            }
            catch (Exception Ex) {

                Licenses = null;

            }
            finally {
                Connection.Close();
            }

            return Licenses;
        }


        static public DataTable GetAllLicensesForPerson(string NationalNo) {
            DataTable Licenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT
	                            IntL.InternationalLicenseID,
	                            Applications.ApplicationID,
	                            IntL.IssuedUsingLocalLicenseID,
	                            IssueDate,
	                            ExpirationDate,
	                            IsActive
	
                            FROM InternationalLicenses AS IntL
                            INNER JOIN Applications
	                            ON IntL.ApplicationID = Applications.ApplicationID
                            INNER JOIN People
	                            ON Applications.ApplicantPersonID = People.PersonID

                            WHERE People.NationalNo = @NationalNo; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows) {
                    Licenses.Load(reader);
                }
                else {
                    Licenses = null;
                }

            }
            catch (Exception Ex) {

                Licenses = null;

            }
            finally {
                Connection.Close();
            }

            return Licenses;
        }
        static public DataTable GetAllLicensesForPerson(int PersonID) {
            DataTable Licenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT
	                            IntL.InternationalLicenseID,
	                            Applications.ApplicationID,
	                            IntL.IssuedUsingLocalLicenseID,
	                            IssueDate,
	                            ExpirationDate,
	                            IsActive
	
                            FROM InternationalLicenses AS IntL
                            INNER JOIN Applications
	                            ON IntL.ApplicationID = Applications.ApplicationID
                            INNER JOIN People
	                            ON Applications.ApplicantPersonID = People.PersonID

                            WHERE People.PersonID = @PersonID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows) {
                    Licenses.Load(reader);
                }
                else {
                    Licenses = null;
                }

            }
            catch (Exception Ex) {

                Licenses = null;

            }
            finally {
                Connection.Close();
            }

            return Licenses;
        }
        static public DataTable GetDriverInternationalLicenses(int DriverID) {
            DataTable Licenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT
	                            InternationalLicenseID,
	                            ApplicationID,
	                            IssuedUsingLocalLicenseID,
	                            IssueDate,
	                            ExpirationDate,
	                            IsActive
	
                            FROM InternationalLicenses AS IntL
                            WHERE IntL = @DriverID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows) {
                    Licenses.Load(reader);
                }
                else {
                    Licenses = null;
                }

            }
            catch (Exception Ex) {

                Licenses = null;

            }
            finally {
                Connection.Close();
            }

            return Licenses;
        }


        static public clsInternationalLicenseDTO Find(int InternationalLicenseID) {

            clsInternationalLicenseDTO License;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "SELECT * FROM InternationalLicenses  WHERE InternationalLicenseID = @InternationalLicenseID ; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read()) {

                    License = _MapReaderToInternationalLicenseDTO(reader);
                }
                else {
                    License = null;
                }

            }
            catch (Exception Ex) {

                License = null;

            }
            finally {
                Connection.Close();
            }

            return License;
        }

        static public clsInternationalLicenseDTO FindByApplicationID(int ApplicationID) {

            clsInternationalLicenseDTO License;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "SELECT * FROM InternationalLicenses  WHERE ApplicationID = @ApplicationID ; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read()) {

                    License = _MapReaderToInternationalLicenseDTO(reader);
                }
                else {
                    License = null;
                }

            }
            catch (Exception Ex) {

                License = null;

            }
            finally {
                Connection.Close();
            }

            return License;
        }

        static public int GetActiveLicenseIDByPersonID(int PersonID) {

            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT TOP 1 
	                            IntL.InternationalLicenseID

                            FROM InternationalLicenses AS IntL
                            INNER JOIN Applications AS App
	                            ON IntL.ApplicationID = App.ApplicationID

                            WHERE App.ApplicantPersonID = @PersonID AND
                            IntL.IsActive = 1 AND
                            GETDATE() BETWEEN IssueDate AND ExpirationDate
                             ORDER BY ExpirationDate DESC ;";



            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);



            try {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedLicense)) {

                    ID = insertedLicense;
                }
                else {
                    ID = -1;
                }


            }
            catch (Exception ex) {
                //throw new Exception("Error in clsManagePeopleData.Find: " + ex.Message);
                ID = -1;

            }
            finally {
                Connection.Close();
            }


            return ID;

        }

        static public int GetActiveLicenseIDByDriverID(int DriverID) {

            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT TOP 1
	                            InternationalLicenseID
                            FROM InternationalLicenses
                            WHERE DriverID = @DriverID AND IsActive = 1 AND 
                            GETDATE() BETWEEN IssueDate AND ExpirationDate 
                            ORDER BY ExpirationDate DESC; ";



            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);



            try {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedLicense)) {

                    ID = insertedLicense;
                }
                else {
                    ID = -1;
                }


            }
            catch (Exception ex) {
                //throw new Exception("Error in clsManagePeopleData.Find: " + ex.Message);
                ID = -1;

            }
            finally {
                Connection.Close();
            }


            return ID;

        }

        static public int AddNewLicense(clsInternationalLicenseDTO License) {

            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE InternationalLicenses
                             SET IsActive = 0
                             WHERE DriverID = @DriverID;

                             INSERT INTO InternationalLicenses(ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID)
                             VALUES(@ApplicationID, @DriverID, @IssuedUsingLocalLicenseID, @IssueDate, @ExpirationDate, @IsActive,  @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", License.ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", License.DriverID);
            Command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", License.IssuedUsingLocalLicenseID);
            Command.Parameters.AddWithValue("@IssueDate", License.IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", License.ExpirationDate);
            Command.Parameters.AddWithValue("@IsActive", License.IsActive);
            Command.Parameters.AddWithValue("@CreatedByUserID", License.CreatedByUserID);



            try {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedLicense)) {

                    ID = insertedLicense;
                }
                else {
                    ID = -1;
                }


            }
            catch (Exception ex) {
                //throw new Exception("Error in clsManagePeopleData.Find: " + ex.Message);
                ID = -1;

            }
            finally {
                Connection.Close();
            }


            return ID;
        }

        static public bool Update(clsInternationalLicenseDTO License) {

            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE InternationalLicenses
                             SET ApplicationID = @ApplicationID, DriverID = @DriverID, IssueUsingLocalLicenseID = @IssueUsingLocalLicenseID, IssueDate = @IssueDate,
                             ExpirationDate = @ExpirationDate, IsActive = @IsActive,
                             CreatedByUserID = @CreatedByUserID
                             WHERE InternationalLicenseID = @InternationalLicenseID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", License.ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", License.DriverID);
            Command.Parameters.AddWithValue("@IssueUsingLocalLicenseID", License.IssuedUsingLocalLicenseID);
            Command.Parameters.AddWithValue("@IssueDate", License.IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", License.ExpirationDate);
            Command.Parameters.AddWithValue("@IsActive", License.IsActive);
            Command.Parameters.AddWithValue("@CreatedByUserID", License.CreatedByUserID);



            try {
                Connection.Open();

                rowAffacted = Command.ExecuteNonQuery();


            }
            catch (Exception ex) {
                //throw new Exception("Error in clsManagePeopleData.Find: " + ex.Message);
                rowAffacted = 0;

            }
            finally {
                Connection.Close();
            }


            return (rowAffacted > 0);
        }

        static public bool Delete(int InternationalLicenseID) {
            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"DELETE FROM InternationalLicenses
                             WHERE InternationalLicenseID = @InternationalLicenseID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);


            try {
                Connection.Open();

                rowAffacted = Command.ExecuteNonQuery();


            }
            catch (Exception ex) {
                //throw new Exception("Error in clsManagePeopleData.Find: " + ex.Message);
                rowAffacted = 0;

            }
            finally {
                Connection.Close();
            }


            return (rowAffacted > 0);
        }

        static public bool DeactivateLicense(int InternationalLicenseID) {

            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE InternationalLicenses
                             SET IsActive = 0
                             WHERE InternationalLicenseID = @InternationalLicenseID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try {
                Connection.Open();

                rowAffacted = Command.ExecuteNonQuery();


            }
            catch (Exception ex) {
                //throw new Exception("Error in clsManagePeopleData.Find: " + ex.Message);
                rowAffacted = 0;

            }
            finally {
                Connection.Close();
            }


            return (rowAffacted > 0);

        }




    }
}
