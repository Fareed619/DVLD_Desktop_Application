using DVLD_SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer {
    static public class clsLicenseData {

        private static string _GetNullableString(SqlDataReader reader, string column) {

            return reader[column] == DBNull.Value
                ? string.Empty
                : reader[column].ToString();
        }

        private static void _AddNullableParameter(SqlCommand command, string parameterName, object value) {

            if (value == null || (value is string strValue && strValue == "")) {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else {
                command.Parameters.AddWithValue(parameterName, value);
            }
        }


        static private clsLicenseDTO _MapReaderLicenseDTO(SqlDataReader reader) {

            return new clsLicenseDTO(

              licenseID: (int)reader["LicenseID"],
              applicationID: (int)reader["ApplicationID"],
              driverID: (int)reader["DriverID"],
              licenseClassID: (int)reader["LicenseClass"],
              createdByUserID: (int)reader["CreatedByUserID"],
              issueDate: (DateTime)reader["IssueDate"],
              expirationDate: (DateTime)reader["ExpirationDate"],
              issueReason: (byte)reader["IssueReason"],
              notes: _GetNullableString(reader, "Notes"),
              isActive: (bool)reader["IsActive"],
              paidFees: Convert.ToSingle(reader["PaidFees"])
            );
        }



        static public DataTable ListLicenses() {

            DataTable Licenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "SELECT * FROM Licenses; ";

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
	                            LicenseID,
	                            Applications.ApplicationID,
	                            LicenseClasses.ClassName,
	                            IssueDate,
	                            ExpirationDate,
	                            IsActive
	
                            FROM Licenses
                            INNER JOIN Applications
	                            ON Licenses.ApplicationID = Applications.ApplicationID
                            INNER JOIN People
	                            ON Applications.ApplicantPersonID = People.PersonID
                            INNER JOIN LicenseClasses
	                            ON Licenses.LicenseClass = LicenseClasses.LicenseClassID

                            WHERE People.NationalNo = @NationalNo;  ";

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
	                            LicenseID,
	                            Applications.ApplicationID,
	                            LicenseClasses.ClassName,
	                            IssueDate,
	                            ExpirationDate,
	                            IsActive
	
                            FROM Licenses
                            INNER JOIN Applications
	                            ON Licenses.ApplicationID = Applications.ApplicationID
                            INNER JOIN People
	                            ON Applications.ApplicantPersonID = People.PersonID
                            INNER JOIN LicenseClasses
	                            ON Licenses.LicenseClass = LicenseClasses.LicenseClassID

                            WHERE People.PersonID = @PersonID;  ";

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
        static public DataTable GetAllLicensesForDriver(int DriverID) {
            DataTable Licenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT
	                            LicenseID,
	                            Applications.ApplicationID,
	                            LicenseClasses.ClassName,
	                            IssueDate,
	                            ExpirationDate,
	                            IsActive
	
                            FROM Licenses
                            INNER JOIN Applications
	                            ON Licenses.ApplicationID = Applications.ApplicationID
                            INNER JOIN People
	                            ON Applications.ApplicantPersonID = People.PersonID
                            INNER JOIN LicenseClasses
	                            ON Licenses.LicenseClass = LicenseClasses.LicenseClassID

                            WHERE Licenses.DriverID = @DriverID  ";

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


        static public clsLicenseDTO Find(int LicenseID) {

            clsLicenseDTO License;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "SELECT * FROM Licenses  WHERE LicenseID = @LicenseID ; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read()) {

                    License = _MapReaderLicenseDTO(reader);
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

        static public clsLicenseDTO FindByApplicationID(int ApplicationID) {

            clsLicenseDTO License;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "SELECT * FROM Licenses  WHERE ApplicationID = @ApplicationID ; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read()) {

                    License = _MapReaderLicenseDTO(reader);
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

        static public int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID) {

            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT 
	                            L.LicenseID
                            FROM Licenses AS L
                            INNER JOIN Applications AS App
	                            ON L.ApplicationID = App.ApplicationID
                            WHERE App.ApplicantPersonID = @PersonID AND L.LicenseClass = @LicenseClassID AND L.IsActive = 1;   ";



            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);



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


        static public int AddNewLicense(clsLicenseDTO License) {

            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"INSERT INTO Licenses(ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                             VALUES(@ApplicationID, @DriverID, @LicenseClassID, @IssueDate, @ExpirationDate, @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", License.ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", License.DriverID);
            Command.Parameters.AddWithValue("@LicenseClassID", License.LicenseClassID);
            Command.Parameters.AddWithValue("@IssueDate", License.IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", License.ExpirationDate);
            _AddNullableParameter(Command, "@Notes", License.Notes);
            Command.Parameters.AddWithValue("@PaidFees", License.PaidFees);
            Command.Parameters.AddWithValue("@IsActive", License.IsActive);
            Command.Parameters.AddWithValue("@IssueReason", License.IssueReason);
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

        static public bool Update(clsLicenseDTO License) {

            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE Licenses
                             SET ApplicationID = @ApplicationID, DriverID = @DriverID, LicenseClass = @LicenseClassID, IssueDate = @IssueDate,
                             ExpirationDate = @ExpirationDate, Notes = @Notes, PaidFees = @PaidFees, IsActive = @IsActive, IssueReason = @IssueReason, 
                             CreatedByUserID = @CreatedByUserID
                             WHERE ApplicationID = @ApplicationID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", License.ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", License.DriverID);
            Command.Parameters.AddWithValue("@LicenseClassID", License.LicenseClassID);
            Command.Parameters.AddWithValue("@IssueDate", License.IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", License.ExpirationDate);

            _AddNullableParameter(Command, "@Notes", License.Notes);

            Command.Parameters.AddWithValue("@PaidFees", License.PaidFees);
            Command.Parameters.AddWithValue("@IsActive", License.IsActive);
            Command.Parameters.AddWithValue("@IssueReason", License.IssueReason);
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

        static public bool Delete(int LicenseID) {
            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"DELETE FROM Licenses
                             WHERE LicenseID = @LicenseID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);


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

        static public bool DeactivateLicense(int LicenseID) {

            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE Licenses
                             SET IsActive = 0
                             WHERE LicenseID = @LicenseID; ";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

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
