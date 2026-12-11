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
        public bool IsDetained {
            get {
                return this.IsLicenseDetained();
            }
        }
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
        //public clsDetainedLicense DetainedInfo;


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

            // Bug:Stack Overflow to be studied later
            //this.DetainedInfo = clsDetainedLicense.FindDetaindLicenseByLicenseID(this.LicenseID);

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

        private bool IsLicenseDetained() {
            return clsDetainedLicenseData.IsLicenseDetained(this.LicenseID);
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

        public clsDetainedLicense GetDetainedLicenseInfo() {
            return clsDetainedLicense.FindDetaindLicenseByLicenseID(this.LicenseID);

        }



        //TODO:
        // Detain License
        // Release Detained License
        // Renew License
        // Replace

        public int DetainLicense(int UserID, float FineFees) {

            clsDetainedLicense DetainedLicense = new clsDetainedLicense();

            DetainedLicense.LicenseID = this.LicenseID;
            DetainedLicense.CreatedByUserID = UserID;
            DetainedLicense.FineFees = FineFees;


            if (!DetainedLicense.Save()) {
                return -1;
            }
            else {
                return DetainedLicense.DetentionID;
            }

        }

        public clsDetainedLicense ReleaseDetainedLicense(int CurrentUserID) {

            if (!this.IsDetained) {
                return null;
            }


            // 1 - Handle Release application
            clsApplication ReleaseApplication = new clsApplication();

            ReleaseApplication.ApplicationTypeID = clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            ReleaseApplication.PaidFees = clsApplicationType.Find((int)ReleaseApplication.ApplicationTypeID).ApplicationTypeFees;
            ReleaseApplication.ApplicationStatus = clsApplication.enAppStatus.Completed;
            ReleaseApplication.ApplicationDate = DateTime.Now;
            ReleaseApplication.LastStatusDate = DateTime.Now;
            ReleaseApplication.ApplicantPersonID = this.Application.ApplicantPersonID;
            ReleaseApplication.CreatedByUserID = CurrentUserID;

            if (!ReleaseApplication.SaveApplication())  return null;
         

            // 2 - Handle Release Detained License
            clsDetainedLicense DetainedLicense = this.GetDetainedLicenseInfo();

            if (DetainedLicense == null) return null;

            DetainedLicense.ReleaseApplicationID = ReleaseApplication.ApplicationID;
            DetainedLicense.ReleaseDate = DateTime.Now;
            DetainedLicense.ReleasedByUserID = CurrentUserID;
            DetainedLicense.IsReleased = true;

            if (!DetainedLicense.ReleaseDetainedLicense()) {
                return null;
            }

            return DetainedLicense;

        }
            




        public clsLicense RenewLicense(string Notes, int CurrentUserID) {


            // 1 - Handel Renew application
            clsApplication RenewApplication = new clsApplication();

            RenewApplication.ApplicationTypeID = clsApplication.enApplicationType.RenewDrivingLicense;
            RenewApplication.PaidFees = clsApplicationType.Find((int)RenewApplication.ApplicationTypeID).ApplicationTypeFees;
            RenewApplication.ApplicationStatus = clsApplication.enAppStatus.Completed;
            RenewApplication.ApplicationDate = DateTime.Now;
            RenewApplication.LastStatusDate = DateTime.Now;
            RenewApplication.ApplicantPersonID = this.Application.ApplicantPersonID;
            RenewApplication.CreatedByUserID = CurrentUserID;

            if (!RenewApplication.SaveApplication()) {

                return null;
            }

            // 2 - Handle New License
            clsLicense NewLicense = new clsLicense();


            NewLicense.Application = RenewApplication;
            NewLicense.ApplicationID = RenewApplication.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClassID = this.LicenseClassID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.CreatedByUserID = CurrentUserID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = NewLicense.IssueDate.AddYears(this.LicenseClass.DefaultValidityLength);
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.IsActive = true;
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = this.LicenseClass.ClassFees;

            if (NewLicense.Save()) {
                // Deactivate old licnese
                this.DeactivateLicense();

                return NewLicense;
            }
            else {
                return null;
            }

        }

        public clsLicense ReplaceLicense(int CurrentUserID, clsApplication.enApplicationType ApplicationTypeID) {

            // 1 - Create a new replacement application 
            clsApplication ReplaceApplication = new clsApplication();

            ReplaceApplication.ApplicationTypeID = ApplicationTypeID;
            ReplaceApplication.PaidFees = clsApplicationType.Find((int)ApplicationTypeID).ApplicationTypeFees;
            ReplaceApplication.ApplicationStatus = clsApplication.enAppStatus.Completed;
            ReplaceApplication.ApplicationDate = DateTime.Now;
            ReplaceApplication.LastStatusDate = DateTime.Now;
            ReplaceApplication.ApplicantPersonID = this.Application.ApplicantPersonID;
            ReplaceApplication.CreatedByUserID = CurrentUserID;

            if (!ReplaceApplication.SaveApplication()) {

                return null;
            }

            // 2 - create a new license for lost or damage
            clsLicense NewLicense = new clsLicense();


            NewLicense.Application = ReplaceApplication;
            NewLicense.ApplicationID = ReplaceApplication.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClassID = this.LicenseClassID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.CreatedByUserID = CurrentUserID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = this.ExpirationDate;
            if(ApplicationTypeID == clsApplication.enApplicationType.ReplaceDamagedDrivingLicense) {

                NewLicense.IssueReason = clsLicense.enIssueReason.ReplacementForDamage;
            }
            else {
                NewLicense.IssueReason = clsLicense.enIssueReason.ReplacementForLost;

            }

            NewLicense.IsActive = true;
            NewLicense.Notes = this.Notes;
            NewLicense.PaidFees = 0;

            if (NewLicense.Save()) {
                // Deactivate old licnese
                this.DeactivateLicense();

                return NewLicense;
            }
            else {
                return null;
            }
        }
    }
}
