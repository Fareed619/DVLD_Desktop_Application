using DVLD_DataAccessLayer;
using DVLD_SharedDTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DVLD_BusinessLogicLayer.clsLicense;

namespace DVLD_BusinessLogicLayer {

    public class clsInternationalLicense : clsApplication {


        static private clsInternationalLicense _MapLicenseDTOToLicense(clsInternationalLicenseDTO DTO) {

            clsApplication BaseApplication = clsApplication.Find(DTO.ApplicationID);
            if (BaseApplication == null) return null;


            return new clsInternationalLicense(

             internationalLicense: DTO.InternationalLicenseID,
             driverID: DTO.DriverID,
             issuedUsingLocalLicenseID: DTO.IssuedUsingLocalLicenseID,
             issueDate: DTO.IssueDate,
             expirationDate: DTO.ExpirationDate,
             isActive: DTO.IsActive,
             applicationID: BaseApplication.ApplicationID,
             applicationDate: BaseApplication.ApplicationDate,
             lastStatusDate: BaseApplication.LastStatusDate,
             applicationStatus: BaseApplication.ApplicationStatus,
             applicationFees: BaseApplication.PaidFees,
             applicationTypeID: BaseApplication.ApplicationTypeID,
             applicantPersonID: BaseApplication.ApplicantPersonID,
             createdByUserID: BaseApplication.CreatedByUserID

           );
        }

        static private clsInternationalLicenseDTO _MapLicenseToLicenseDTO(clsInternationalLicense License) {

            return new clsInternationalLicenseDTO(

             internationalLicenseID: License.InternationalLicenseID,
             applicationID: License.ApplicationID,
             driverID: License.DriverID,
             issuedUsingLocalLicenseID: License.IssuedUsingLocalLicenseID,
             createdByUserID: License.CreatedByUserID,
             issueDate: License.IssueDate,
             expirationDate: License.ExpirationDate,
             isActive: License.IsActive
           );
        }




        enum enMode { AddNew = 1, Update = 2 }
        enMode _Mode = enMode.AddNew;

        
        public int InternationalLicenseID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public int DriverID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDetained { get; set; } = false;


        // Composition
        public clsLicense LocalLicense;
        public clsDriver Driver;



        //AddNew Constructor
        public clsInternationalLicense() {

            base.ApplicationTypeID = clsApplication.enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.DriverID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;

            this._Mode = enMode.AddNew;

        }

        //Update Constructor
        private clsInternationalLicense(int internationalLicense, int driverID, int issuedUsingLocalLicenseID, 
            DateTime issueDate, DateTime expirationDate, bool isActive, int applicationID, DateTime applicationDate,
            DateTime lastStatusDate, clsApplication.enAppStatus applicationStatus, float applicationFees, 
            clsApplication.enApplicationType applicationTypeID, int applicantPersonID, int createdByUserID)

            :base(applicationID, applicationDate, lastStatusDate, applicationStatus, applicationFees, applicationTypeID, applicantPersonID, createdByUserID) {


            this.InternationalLicenseID = internationalLicense;
            this.DriverID = driverID;
            this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IsActive = isActive;

            this.LocalLicense = clsLicense.Find(this.IssuedUsingLocalLicenseID);
            this.Driver = clsDriver.FindByDriverID(this.DriverID);

            this._Mode = enMode.Update;

        }






        static public DataTable ListLicenses() {

            return clsInternationalLicenseData.ListLicenses();
        }

        static public DataTable GetAllInternationalLicensesForPerson(int PersonID) {
            return clsInternationalLicenseData.GetAllLicensesForPerson(PersonID);
        }

        static public DataTable GetAllInternationalLicensesForPerson(string NatinoalNo) {
            return clsInternationalLicenseData.GetAllLicensesForPerson(NatinoalNo);
        }

        static public DataTable GetAllInternationalLicensesForDriver(int DriverID) {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
        }

        static public clsInternationalLicense FindInternationalLicense(int licenseID) {

            clsInternationalLicenseDTO DTO = clsInternationalLicenseData.Find(licenseID);

            if (DTO == null) return null;

            else {
                return _MapLicenseDTOToLicense(DTO);
            }
        }

        static public clsInternationalLicense FindInternationalLicenseByApplicationID(int applicationID) {
            clsInternationalLicenseDTO DTO = clsInternationalLicenseData.FindByApplicationID(applicationID);

            if (DTO == null) return null;

            else {
                return _MapLicenseDTOToLicense(DTO);
            }
        }

        static public bool DoesPersonHaveActiveLicense(int PersonID) {

            return GetActiveLicenseIDByPersonID(PersonID) != -1;
        }

        static public int GetActiveLicenseIDByPersonID(int PersonID) {

            return clsInternationalLicenseData.GetActiveLicenseIDByPersonID(PersonID);
        }



        static public bool Delete(int licenseID) {

            return clsInternationalLicenseData.Delete(licenseID);
        }

        // Add
        private bool _AddNewLicense() {

            this.InternationalLicenseID = clsInternationalLicenseData.AddNewLicense(_MapLicenseToLicenseDTO(this));

            if (this.InternationalLicenseID != -1) {
                this._Mode = enMode.Update;
                return true;
            }
            else {
                return false;
            }
        }

        // Update
        private bool _UpdateLicense() {

            return clsInternationalLicenseData.Update(_MapLicenseToLicenseDTO(this));
        }


        public bool Save() {

            if (!base.SaveApplication()) {
                return false;
            }

            switch (this._Mode) {
                case enMode.AddNew:
                    return _AddNewLicense();

                case enMode.Update:
                    return _UpdateLicense();

                default:
                    return false;
            }
        }

        public bool IsLicenseExpired() {
            return (DateTime.Now > this.ExpirationDate);
        }

        public bool DeactivateLicense() {

            return clsInternationalLicenseData.DeactivateLicense(this.InternationalLicenseID);
        }


    }
}
