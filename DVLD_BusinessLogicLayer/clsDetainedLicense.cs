using DVLD_DataAccessLayer;
using DVLD_SharedDTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using static DVLD_BusinessLogicLayer.clsApplication;

namespace DVLD_BusinessLogicLayer {
    public class clsDetainedLicense {

        static private clsDetainedLicense _MapDTOToDetainedLicense(clsDetainedLicenseDTO DTO) {

            return new clsDetainedLicense(

              DetentionID: DTO.DetentionID,
              LicenseID: DTO.LicenseID,
              ReleaseApplicationID: DTO.ReleaseApplicationID,
              DetentionDate: DTO.DetentionDate,
              ReleaseDate: DTO.ReleaseDate,
              FineFees: DTO.FineFees,
              IsReleased: DTO.IsReleased,
              CreatedByUserID: DTO.CreatedByUserID,
              ReleasedByUserID: DTO.ReleasedByUserID

           );
        }
        static private clsDetainedLicenseDTO _MapDetainedLicenseToDTO(clsDetainedLicense DetainedLicense) {

            return new clsDetainedLicenseDTO(

              DetentionID: DetainedLicense.DetentionID,
              LicenseID: DetainedLicense.LicenseID,
              ReleaseApplicationID: DetainedLicense.ReleaseApplicationID,
              DetentionDate: DetainedLicense.DetentionDate,
              ReleaseDate: DetainedLicense.ReleaseDate,
              FineFees: DetainedLicense.FineFees,
              IsReleased: DetainedLicense.IsReleased,
              CreatedByUserID: DetainedLicense.CreatedByUserID,
              ReleasedByUserID: DetainedLicense.ReleasedByUserID

           );

        }




        enum enMode { AddNew = 1, Update = 2}
        enMode _Mode = enMode.AddNew;


        public int DetentionID { get; set; }
        public int LicenseID { get; set; }
        public int ReleaseApplicationID { get; set; }
        public DateTime DetentionDate { get; set; }
        public DateTime? ReleaseDate { get; set; }     
        public float FineFees { get; set; }
        public bool IsReleased { get; set; }
        public int CreatedByUserID { get; set; }
        public int ReleasedByUserID { get; set; }

        // Composition
        clsLicense LicenseInfo;
        clsApplication ReleaseApplication;
        clsUser CreatedByUser;
        clsUser ReleasedByUser;


        // Add New Mode
        public clsDetainedLicense () {

            this.DetentionID = -1;
            this.LicenseID = -1;
            this.ReleaseApplicationID = -1;
            this.DetentionDate = DateTime.Now;
            this.ReleaseDate = null;
            this.FineFees = 0;
            this.IsReleased = false;
            this.CreatedByUserID = -1;
            this.ReleasedByUserID = -1;

            this._Mode = enMode.AddNew;
        }

        // Update Mode
        private clsDetainedLicense (int DetentionID, int LicenseID, int ReleaseApplicationID, DateTime DetentionDate, DateTime? ReleaseDate, float FineFees, 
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

            this.LicenseInfo = clsLicense.Find(this.LicenseID);
            this.ReleaseApplication = clsApplication.Find(this.ReleaseApplicationID);

            this._Mode = enMode.Update;
        }



        static public clsDetainedLicense Find(int DetentionID) {

            clsDetainedLicenseDTO DTO = clsDetainedLicenseData.Find(DetentionID);

            if (DTO != null) {

                return _MapDTOToDetainedLicense(DTO);
            }
            else {
                return null;
            }
        }

        static public clsDetainedLicense FindDetaindLicenseByLicenseID(int LicneseID) {

            clsDetainedLicenseDTO DTO = clsDetainedLicenseData.FindDetaindLicenseByLicenseID(LicneseID);

            if (DTO != null) {

                return _MapDTOToDetainedLicense(DTO);
            }
            else {
                return null;
            }
        }

        static public DataTable ListDetainedLicenses() {

            return clsDetainedLicenseData.ListDetainedLicenses();
        }


        private bool _AddNew() {

            this.DetentionID = clsDetainedLicenseData.Insert(_MapDetainedLicenseToDTO(this));

            if (this.DetentionID != -1) {

                this._Mode = enMode.Update;
                return true;
            }
            else {
                return false;
            }

        }
        private bool _Update() {

            return clsDetainedLicenseData.Update(_MapDetainedLicenseToDTO(this));
        }


        public bool Save() {

            switch (this._Mode) {

                case enMode.AddNew:
                    return _AddNew();

                case enMode.Update:
                    return _Update();

                default:
                    return false;
            }
        }



        public bool ReleaseDetainedLicense() {
            return clsDetainedLicenseData.ReleaseDetainedLicense(_MapDetainedLicenseToDTO(this));
        }
    }
}
