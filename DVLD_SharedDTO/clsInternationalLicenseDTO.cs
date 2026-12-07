using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_SharedDTO {
    public class clsInternationalLicenseDTO {



        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int LocalLicenseID { get; set; }
        public int DriverID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }


        public clsInternationalLicenseDTO(int internationalLicenseID, int applicationID, int driverID, int localLicenseID, int createdByUserID, DateTime issueDate, DateTime expirationDate, bool isActive) {

            this.InternationalLicenseID = internationalLicenseID;
            this.ApplicationID = applicationID;
            this.DriverID = driverID;
            this.LocalLicenseID = localLicenseID;
            this.CreatedByUserID = createdByUserID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IsActive = isActive;
        }


    }
}
