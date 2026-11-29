using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD_SharedDTO {
    public class clsLicenseDTO {

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public int DriverID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public byte IssueReason { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public float PaidFees { get; set; }

        
        public clsLicenseDTO(int licenseID, int applicationID, int driverID, int licenseClassID, int createdByUserID, DateTime issueDate, DateTime expirationDate, byte issueReason, string notes, bool isActive, float paidFees) {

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
        }

    }





}
