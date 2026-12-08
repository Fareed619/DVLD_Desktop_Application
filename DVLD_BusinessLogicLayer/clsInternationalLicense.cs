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

    public class clsInternationalLicense {


        static private clsInternationalLicense _MapLicenseDTOToLicense(clsInternationalLicenseDTO DTO) {

            return new clsInternationalLicense(

             internationalLicense: DTO.InternationalLicenseID,
             applicationID: DTO.ApplicationID,
             driverID: DTO.DriverID,
             issuedUsingLocalLicenseID: DTO.IssuedUsingLocalLicenseID,
             createdByUserID: DTO.CreatedByUserID,
             issueDate: DTO.IssueDate,
             expirationDate: DTO.ExpirationDate,
             isActive: DTO.IsActive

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
        public int ApplicationID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public int DriverID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDetained { get; set; } = false;


        // Composition
        public clsApplication Application;
        public clsLicense LocalLicense;
        public clsDriver Driver;
        public clsUser CreatedByUser;


        //AddNew Constructor
        public clsInternationalLicense() {

            this.InternationalLicenseID = -1;
            this.ApplicationID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.DriverID = -1;
            this.CreatedByUserID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = false;

            this._Mode = enMode.AddNew;

        }

        //Update Constructor
        private clsInternationalLicense(int internationalLicense, int applicationID, int driverID, int issuedUsingLocalLicenseID, int createdByUserID, DateTime issueDate, DateTime expirationDate, bool isActive) {

            this.InternationalLicenseID = internationalLicense;
            this.ApplicationID = applicationID;
            this.DriverID = driverID;
            this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            this.CreatedByUserID = createdByUserID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IsActive = isActive;

            this.Application = clsApplication.Find(this.ApplicationID);
            this.LocalLicense = clsLicense.Find(this.IssuedUsingLocalLicenseID);
            this.Driver = clsDriver.FindByDriverID(this.DriverID);
            this.CreatedByUser = clsUser.Find(this.CreatedByUserID);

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
            return clsInternationalLicenseData.GetAllLicensesForDriver(DriverID);
        }

        static public clsInternationalLicense Find(int licenseID) {

            clsInternationalLicenseDTO DTO = clsInternationalLicenseData.Find(licenseID);

            if (DTO == null) return null;

            else {
                return _MapLicenseDTOToLicense(DTO);
            }
        }

        static public clsInternationalLicense FindByApplicationID(int applicationID) {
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

        static public clsInternationalLicense IssueLicense(clsLicense _LocalLicense, int CurrentUserID) {

            // 1 - Handle application
            clsApplication InternationalApplication = new clsApplication();

            InternationalApplication.ApplicationTypeID = clsApplication.enApplicationType.NewInternationalLicense;
            InternationalApplication.PaidFees = clsApplicationType.Find((int)InternationalApplication.ApplicationTypeID).ApplicationTypeFees;
            InternationalApplication.ApplicationStatus = clsApplication.enAppStatus.Completed;
            InternationalApplication.ApplicationDate = DateTime.Now;
            InternationalApplication.LastStatusDate = DateTime.Now;

            InternationalApplication.ApplicantPersonID = _LocalLicense.Driver.PersonID;
            InternationalApplication.CreatedByUserID = CurrentUserID;

            if (!InternationalApplication.SaveApplication()) {
                return null;
            }

            // 2 - Handle Licnese
            clsInternationalLicense _InternationalLicense = new clsInternationalLicense();

            _InternationalLicense.ApplicationID = InternationalApplication.ApplicationID;
            _InternationalLicense.IssuedUsingLocalLicenseID = _LocalLicense.LicenseID;
            _InternationalLicense.DriverID = _LocalLicense.DriverID;
            _InternationalLicense.IssueDate = DateTime.Now;
            _InternationalLicense.ExpirationDate = _InternationalLicense.IssueDate.AddYears(clsLicenseClass.Find(_LocalLicense.LicenseClassID).DefaultValidityLength);
            _InternationalLicense.IsActive = true;
            _InternationalLicense.CreatedByUserID = CurrentUserID;


            if (!_InternationalLicense.Save()) {
                return null;
            }

            return _InternationalLicense;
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
