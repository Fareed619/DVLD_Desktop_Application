using DVLD_DataAccessLayer;
using DVLD_SharedDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLogicLayer {
    public class clsLicense {

        static private clsLicense _MapLicenseDTOToLicense(clsLicenseDTO DTO) {

            return new clsLicense(

             licenseID: DTO.LicenseID,
             applicationID: DTO.ApplicationID,
             driverID: DTO.DriverID,
             licenseClassID: DTO.LicenseClassID,
             createdByUserID: DTO.CreatedByUserID,
             issueDate: DTO.IssueDate,
             expirationDate: DTO.ExpirationDate,
             issueReason: (enIssueReason)DTO.IssueReason,
             notes: DTO.Notes,
             isActive: DTO.IsActive,
             paidFees: DTO.PaidFees
           );
        }

        static private clsLicenseDTO _MapLicenseToLicenseDTO(clsLicense License) {

            return new clsLicenseDTO(

             licenseID: License.LicenseID,
             applicationID: License.ApplicationID,
             driverID: License.DriverID,
             licenseClassID: License.LicenseClassID,
             createdByUserID: License.CreatedByUserID,
             issueDate: License.IssueDate,
             expirationDate: License.ExpirationDate,
             issueReason: (byte)License.IssueReason,
             notes: License.Notes,
             isActive: License.IsActive,
             paidFees: License.PaidFees
           );
        }




        enum enMode { AddNew = 1, Update = 2 }
        enMode _Mode = enMode.AddNew;

        public enum enIssueReason  { FirstTime = 1, Renew = 2, ReplacementForDamage = 3, ReplacementForLost = 4 }



        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public int DriverID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public bool IsDetained { get; set; } = false;
        public float PaidFees { get; set; }
        public string IssueReasonText {
            get {
                return _GetIssueReasonText();
            }
        }


        // Composition
        public clsApplication Application;
        public clsLicenseClass LicenseClass;
        public clsDriver Driver;
        public clsUser CreatedByUser;


        //AddNew Constructor
        public clsLicense() {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.CreatedByUserID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IssueReason = enIssueReason.FirstTime;
            this.Notes = "";
            this.IsActive = false;
            this.PaidFees = 0;

            this._Mode = enMode.AddNew;

        }

        //Update Constructor
        private clsLicense(int licenseID, int applicationID, int driverID, int licenseClassID,  int createdByUserID, DateTime issueDate, DateTime expirationDate, enIssueReason issueReason, string notes, bool isActive, float paidFees) {

            this.LicenseID = licenseID;
            this.ApplicationID = applicationID;
            this.DriverID = driverID;
            this.LicenseClassID = licenseClassID;
            this.CreatedByUserID = createdByUserID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IssueReason = issueReason;
            this.Notes = notes;
            this.IsActive = isActive;
            this.PaidFees = paidFees;

            this.Application = clsApplication.Find(this.ApplicationID);
            this.LicenseClass = clsLicenseClass.Find(this.LicenseClassID);
            this.Driver = clsDriver.FindByDriverID(this.DriverID);
            this.CreatedByUser = clsUser.Find(this.CreatedByUserID);

            this._Mode = enMode.Update;

        }






        static public DataTable ListLicenses() {

            return clsLicenseData.ListLicenses();
        }

        static public DataTable GetAllLocalLicensesForPerson(int PersonID) {
            return clsLicenseData.GetAllLicensesForPerson(PersonID);
        }

        static public DataTable GetAllLocalLicensesForPerson(string NatinoalNo) {
            return clsLicenseData.GetAllLicensesForPerson(NatinoalNo);
        }

        static public DataTable GetAllLocalLicensesForDriver(int DriverID) {
            return clsLicenseData.GetAllLicensesForDriver(DriverID);
        }

        static public clsLicense Find(int licenseID) {

            clsLicenseDTO DTO = clsLicenseData.Find(licenseID);

            if (DTO == null) return null;

            else {
                return _MapLicenseDTOToLicense(DTO);
            }
        }

        static public clsLicense FindByApplicationID(int applicationID) {
            clsLicenseDTO DTO = clsLicenseData.FindByApplicationID(applicationID);

            if (DTO == null) return null;

            else {
                return _MapLicenseDTOToLicense(DTO);
            }
        }

        static public bool DoesPersonHaveActiveLicense(int PersonID, int LicenseClass) {

            return GetActiveLicenseIDByPersonID(PersonID, LicenseClass) != - 1;
        }


        static public int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID) {

            return clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }


        static public bool Delete(int licenseID) {

            return clsLicenseData.Delete(licenseID);
        }


        // Add
        private bool _AddNewLicense() {

            this.LicenseID = clsLicenseData.AddNewLicense(_MapLicenseToLicenseDTO(this));

            if (this.LicenseID != -1) {
                this._Mode = enMode.Update;
                return true;
            }
            else {
                return false;
            }
        }


        // Update
        private bool _UpdateLicense() {

            return clsLicenseData.Update(_MapLicenseToLicenseDTO(this));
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

            return clsLicenseData.DeactivateLicense(this.LicenseID);
        }

        private string _GetIssueReasonText() {

            switch (this.IssueReason) {
                case enIssueReason.FirstTime:
                    return "First Time";

                case enIssueReason.Renew:
                    return "ReNew";

                case enIssueReason.ReplacementForDamage:
                    return "Replacment For Damage";

                case enIssueReason.ReplacementForLost:
                    return "Replacment For Lost";

                default:
                    return "First Time";
            }
        }


        //TODO:
        // Detain License
        // Release Detained License
        // Renew License
        // Replace
        public bool RenewLicense(int OldLicenseID, string Notes) {

            clsLicense _OldLicenseInfo = clsLicense.Find(OldLicenseID);


            // 1 - Handel Renew application
            clsApplication RenewApplication = new clsApplication();

            RenewApplication.ApplicationTypeID = clsApplication.enApplicationType.RenewDrivingLicense;
            RenewApplication.PaidFees = clsApplicationType.Find((int)RenewApplication.ApplicationTypeID).ApplicationTypeFees;
            RenewApplication.ApplicationStatus = clsApplication.enAppStatus.New;
            RenewApplication.ApplicationDate = DateTime.Now;
            RenewApplication.LastStatusDate = DateTime.Now;
            RenewApplication.ApplicantPersonID = _OldLicenseInfo.Application.ApplicantPersonID;
            RenewApplication.CreatedByUserID = _OldLicenseInfo.CreatedByUserID;

            if (!RenewApplication.SaveApplication()) {

                return false;
            }

            // 2 - Handel New License

            this.Application = RenewApplication;
            this.ApplicationID = RenewApplication.ApplicationID;
            this.DriverID = _OldLicenseInfo.DriverID;
            this.LicenseClassID = _OldLicenseInfo.LicenseClassID;
            this.LicenseClass = clsLicenseClass.Find(this.LicenseClassID);
            this.CreatedByUserID = _OldLicenseInfo.CreatedByUserID;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = this.IssueDate.AddYears(this.LicenseClass.DefaultValidityLength);
            this.IssueReason = clsLicense.enIssueReason.Renew;
            this.IsActive = true;
            this.Notes = Notes;
            this.PaidFees = this.LicenseClass.ClassFees;

            if (this.Save()) {
                // Deactivate old licnese
                _OldLicenseInfo.DeactivateLicense();

                return true;
            }
            else {
                return false;
            }

        }

    }
}
