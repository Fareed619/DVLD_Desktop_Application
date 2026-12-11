using DVLD_SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer {
    static public class clsDetainedLicenseData {

        static private DateTime? _GetNullableDateTime(SqlDataReader reader, string column) {

            int dateColIndex = reader.GetOrdinal(column);

            if (reader.IsDBNull(dateColIndex)) {
                return null;
            }
            else {
                return reader.GetDateTime(dateColIndex);
            }
                
        }
        static private int _GetNullableInt(SqlDataReader reader, string column) {

            int colOrdinal = reader.GetOrdinal(column);

            return reader.IsDBNull(colOrdinal)
                ? -1
                : reader.GetInt32(colOrdinal);

        }
        private static string _GetNullableString(SqlDataReader reader, string column) {

            return reader[column] == DBNull.Value
                ? string.Empty
                : reader[column].ToString();
        }

        private static void _AddNullableDate(SqlCommand command, string parameterName, DateTime? value) {

            if(value == null) {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else {
                command.Parameters.AddWithValue(parameterName, value);
            }

        }

        private static void _AddNullableInt(SqlCommand command, string parameterName, int value) {

            if(value == -1) {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else {
                command.Parameters.AddWithValue(parameterName, value);
            }
        }

        private static void _AddNullableString(SqlCommand command, string parameterName, object value) {

            if (value == null || (value is string strValue && strValue == "")) {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else {
                command.Parameters.AddWithValue(parameterName, value);
            }
        }



        static private clsDetainedLicenseDTO _MapReaderToDetainedLicenseDTO(SqlDataReader reader) {

            return new clsDetainedLicenseDTO(

               DetentionID: (int)reader["DetainID"],
               LicenseID: (int)reader["LicenseID"],
               ReleaseApplicationID: _GetNullableInt(reader, "ReleaseApplicationID"),// Nullable
               DetentionDate: (DateTime)reader["DetainDate"],
               ReleaseDate: _GetNullableDateTime(reader, "ReleaseDate"),// Nullable
               FineFees: Convert.ToSingle(reader["FineFees"]),
               IsReleased: (bool)reader["IsReleased"],
               CreatedByUserID: (int)reader["CreatedByUserID"],
               ReleasedByUserID: _GetNullableInt(reader, "ReleasedByUserID")// Nullable

            ); 



        }




        static public DataTable ListDetainedLicenses() {

            DataTable DetainedLicenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT 
	                            DL.DetainID,
	                            DL.LicenseID,
	                            CAST(DL.DetainDate AS DATE) AS DetainDate,
	                            DL.IsReleased,
	                            DL.FineFees,
	                            CAST(DL.ReleaseDate AS DATE) AS ReleaseDate,
	                            P.NationalNo,
	                            FullName = P.FirstName + ' ' + P.SecondName + ' ' + ISNULL(P.ThirdName, '') + P.LastName,
	                            DL.ReleaseApplicationID
                            FROM DetainedLicenses AS DL

                            INNER JOIN Licenses  AS L
	                            ON DL.LicenseID = L.LicenseID

                            INNER JOIN Drivers AS D
	                            ON L.DriverID = D.DriverID

                            INNER JOIN People AS P
	                            ON D.PersonID = P.PersonID;  ";

            SqlCommand Command = new SqlCommand(query, Connection);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows) {
                    DetainedLicenses.Load(reader);
                }
                else {
                    DetainedLicenses = null;
                }

            }
            catch (Exception Ex) {

                DetainedLicenses = null;

            }
            finally {
                Connection.Close();
            }

            return DetainedLicenses;
        }

        static public clsDetainedLicenseDTO Find(int DetentionID) {

            clsDetainedLicenseDTO DetainedLicense;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "SELECT * FROM DetainedLicenses WHERE DetainID = @DetentionID ; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@DetentionID", DetentionID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read()) {

                    DetainedLicense = _MapReaderToDetainedLicenseDTO(reader);
                }
                else {
                    DetainedLicense = null;
                }

            }
            catch (Exception Ex) {

                DetainedLicense = null;

            }
            finally {
                Connection.Close();
            }

            return DetainedLicense;
        }

        static public clsDetainedLicenseDTO FindDetaindLicenseByLicenseID(int LicenseID) {

            clsDetainedLicenseDTO DetainedLicense;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = "SELECT * FROM DetainedLicenses WHERE LicenseID = @LicenseID AND IsReleased = 0 ;";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read()) {

                    DetainedLicense = _MapReaderToDetainedLicenseDTO(reader);
                }
                else {
                    DetainedLicense = null;
                }

            }
            catch (Exception Ex) {

                DetainedLicense = null;

            }
            finally {
                Connection.Close();
            }

            return DetainedLicense;
        }

        static public int Insert(clsDetainedLicenseDTO DetainedLicense) {

            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"INSERT INTO DetainedLicenses(LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased)
                             VALUES(@LicenseID, @DetentionDate, @FineFees, @CreatedByUserID, @IsReleased);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", DetainedLicense.LicenseID);
            Command.Parameters.AddWithValue("@DetentionDate", DetainedLicense.DetentionDate);
            Command.Parameters.AddWithValue("@FineFees", DetainedLicense.FineFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", DetainedLicense.CreatedByUserID);
            Command.Parameters.AddWithValue("@IsReleased", DetainedLicense.IsReleased);

            //_AddNullableDate(Command, "@ReleaseDate", DetainedLicense.ReleaseDate);
            //_AddNullableInt(Command, "@ReleasedByUserID", DetainedLicense.ReleasedByUserID);
            //_AddNullableInt(Command, "@ReleaseApplicationID", DetainedLicense.ReleaseApplicationID);


            try {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int intertedID)) {

                    ID = intertedID;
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

        static public bool Update(clsDetainedLicenseDTO DetainedLicense) {

            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE DetainedLicenses
                             SET LicenseID = @LicenseID, DetainDate = @DetentionDate, FineFees = @FineFees,
                             CreatedByUserID = @CreatedByUserID,
                             IsReleased = @IsReleased, ReleaseDate = @ReleaseDate, ReleasedByUserID = @ReleasedByUserID,
                             ReleaseApplicationID = @ReleaseApplicationID
                             WHERE DetainID = @DetentionID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@DetentionID", DetainedLicense.DetentionID);
            Command.Parameters.AddWithValue("@LicenseID", DetainedLicense.LicenseID);
            Command.Parameters.AddWithValue("@DetentionDate", DetainedLicense.DetentionDate);
            Command.Parameters.AddWithValue("@FineFees", DetainedLicense.FineFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", DetainedLicense.CreatedByUserID);
            Command.Parameters.AddWithValue("@IsReleased", DetainedLicense.IsReleased);

            _AddNullableDate(Command, "@ReleaseDate", DetainedLicense.ReleaseDate);
            _AddNullableInt(Command, "@ReleasedByUserID", DetainedLicense.ReleasedByUserID);
            _AddNullableInt(Command, "@ReleaseApplicationID", DetainedLicense.ReleaseApplicationID);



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

        static public bool ReleaseDetainedLicense(clsDetainedLicenseDTO DetainedLicense) {

            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE DetainedLicenses
                             SET IsReleased = 1, ReleaseDate = @ReleaseDate,
                             ReleasedByUserID = @ReleasedByUserID,
                             ReleaseApplicationID = @ReleaseApplicationID
                             WHERE DetainID = @DetentionID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@DetentionID", DetainedLicense.DetentionID);

            _AddNullableDate(Command, "@ReleaseDate", DetainedLicense.ReleaseDate);
            _AddNullableInt(Command, "@ReleasedByUserID", DetainedLicense.ReleasedByUserID);
            _AddNullableInt(Command, "@ReleaseApplicationID", DetainedLicense.ReleaseApplicationID);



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

        // Delete
        static public bool Delete(int DetentionID) {
            int rowAffacted = 0;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"DELETE FROM DetainedLicenses
                             WHERE DetainLicense = @DetentionID; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@DetentionID", DetentionID);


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

        static public bool IsLicenseDetained(int LicenseID) {

            bool IsDetained = false;

            SqlConnection Connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT Found = 1 FROM DetainedLicenses 
                             WHERE LicenseID = @LicenseID AND IsReleased = 0 ; ";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try {
                Connection.Open();

                object res = Command.ExecuteScalar();

                if(res == null) {
                    IsDetained = false;
                }
                else {
                    IsDetained = true;
                }
            }
            catch (Exception Ex) {

                IsDetained = false;


            }
            finally {
                Connection.Close();
            }

            return IsDetained;
        }


    }
}
