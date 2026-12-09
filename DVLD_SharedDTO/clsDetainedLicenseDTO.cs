using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD_SharedDTO {
    public class clsDetainedLicenseDTO {

        public int DetentionID { get; set; }
        public int LicenseID { get; set; }
        public int ReleaseApplicationID { get; set; }
        public DateTime DetentionDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public float FineFees { get; set; }
        public bool IsReleased { get; set; }
        public int CreatedByUserID { get; set; }
        public int ReleasedByUserID { get; set; }

        public clsDetainedLicenseDTO(int DetentionID, int LicenseID, int ReleaseApplicationID, DateTime DetentionDate, DateTime? ReleaseDate, float FineFees,
            bool IsReleased, int CreatedByUserID, int ReleasedByUserID) {

            this.DetentionID = DetentionID;
            this.LicenseID = LicenseID;
            this.ReleaseApplicationID = ReleaseApplicationID;
            this.DetentionDate = DetentionDate;
            this.ReleaseDate = ReleaseDate;
            this.FineFees = FineFees;
            this.IsReleased = IsReleased;
            this.CreatedByUserID = CreatedByUserID;
            this.ReleasedByUserID = ReleasedByUserID;
        }


    }
}
