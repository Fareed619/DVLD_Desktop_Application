-- DVLD DDL SCRIPT

CREATE DATABASE DVLD;

USE DVLD;

-- TABLES
----- Countries -----

CREATE TABLE Countries(
	CountryID INT IDENTITY(1,1) NOT NULL,
	CountryName NVARCHAR(50) NOT NULL,

	CONSTRAINT PK_Countries
		PRIMARY KEY CLUSTERED (CountryID),

	CONSTRAINT UQ_Countries_CountryName
		UNIQUE (CountryName)
)

----- People -----

CREATE TABLE People(
	PersonID INT IDENTITY(1,1) NOT NULL,

	FirstName NVARCHAR(50) NOT NULL,
	SecondName NVARCHAR(50) NOT NULL,
	ThirdName NVARCHAR(50),
	LastName NVARCHAR(50) NOT NULL,

	NationalityCountryID INT NOT NULL,
	NationalNo NVARCHAR(30) NOT NULL,
	Email NVARCHAR(250) NOT NULL,

	Address NVARCHAR(250) NOT NULL,
	DateOfBirth DATE NOT NULL,

	Phone NVARCHAR(30) NOT NULL,
	ImagePath NVARCHAR(500),

	Gender TINYINT NOT NULL
		CONSTRAINT DF_People_Gender DEFAULT (1),  -- (0 -> M), (1-> F)


	CONSTRAINT PK_People 
		PRIMARY KEY CLUSTERED (PersonID),

	CONSTRAINT UQ_People_NationalNo
		UNIQUE(NationalNo),


	CONSTRAINT CK_People_Gender
		CHECK(Gender IN (0, 1)),

	CONSTRAINT FK_People_Countries 
		FOREIGN KEY (NationalityCountryID)
		REFERENCES Countries(CountryID)

)



---- Users -----

CREATE TABLE Users(
	UserID INT IDENTITY(1,1) NOT NULL,
	PersonID INT NOT NULL,
	UserName NVARCHAR(70) NOT NULL,
	PasswordHash NVARCHAR(256) NOT NULL,
	IsActive BIT NOT NULL,

	CONSTRAINT PK_Users 
		PRIMARY KEY CLUSTERED (UserID),

	CONSTRAINT UQ_Users_UserName
		UNIQUE(UserName),

	CONSTRAINT UQ_Users_PersonID
		UNIQUE(PersonID),

	CONSTRAINT FK_Users_People
		FOREIGN KEY (PersonID)
		REFERENCES People(PersonID)
)



----- Drivers -----

CREATE TABLE Drivers(
	DriverID INT IDENTITY(1,1) NOT NULL,
	PersonID INT NOT NULL,
	CreatedByUserID INT NOT NULL,
	CreatedDate DateTime NOT NULL,

	CONSTRAINT PK_Drivers 
		PRIMARY KEY CLUSTERED (DriverID),

	CONSTRAINT FK_Drivers_People
		FOREIGN KEY (PersonID)
		REFERENCES People(PersonID),

	CONSTRAINT UQ_Drivers_PersonID
		UNIQUE (PersonID),

	CONSTRAINT FK_Drivers_Users
		FOREIGN KEY (CreatedByUserID)
		REFERENCES Users(UserID)


)


	
----- Application Types -----

CREATE TABLE ApplicationTypes(
	ApplicationTypeID INT IDENTITY(1,1) NOT NULL,
	ApplicationTypeTitle NVARCHAR(100) NOT NULL,
	ApplicationFees SMALLMONEY NOT NULL,

	CONSTRAINT PK_ApplicationTypes 
		PRIMARY KEY CLUSTERED (ApplicationTypeID),

	CONSTRAINT UQ_ApplicationTypes_ApplicationTypeTitle
     UNIQUE (ApplicationTypeTitle),

	CONSTRAINT PK_ApplicationTypes_ApplicationFees
		CHECK (ApplicationFees >= 0)
)

----- Applications -----

CREATE TABLE Applications(
	ApplicationID INT IDENTITY(1,1) NOT NULL,
	ApplicationTypeID INT NOT NULL,
	ApplicantPersonID INT NOT NULL,
	CreatedByUserID INT NOT NULL,
	ApplicationDate DATETIME NOT NULL,
	PaidFees SMALLMONEY NOT NULL,
	ApplicationStatus TINYINT NOT NULL
		CONSTRAINT DF_Applications_ApplicationStatus DEFAULT (1),-- 1:New, 2:Cancelled, 3:Completed

	LastStatusDate DATETIME NOT NULL,


	CONSTRAINT PK_Applications
		PRIMARY KEY CLUSTERED (ApplicationID),

	CONSTRAINT FK_Applications_ApplicationTypes
		FOREIGN KEY (ApplicationTypeID)
		REFERENCES ApplicationTypes(ApplicationTypeID),

	CONSTRAINT FK_Applications_People
		FOREIGN KEY (ApplicantPersonID)
		REFERENCES People(PersonID),

	CONSTRAINT FK_Applications_Users
		FOREIGN KEY (CreatedByUserID)
		REFERENCES Users(UserID),

	CONSTRAINT CK_Applications_ApplicationStatus
		CHECK (ApplicationStatus IN (1, 2, 2)),

	CONSTRAINT CK_Applications_PaidFees
		CHECK (PaidFees >= 0)
)

----- License Classes -----

CREATE TABLE LicenseClasses(
	LicenseClassID INT IDENTITY(1,1) NOT NULL,
	ClassName NVARCHAR(100) NOT NULL,
	Description NVARCHAR(200),
	ClassFees SMALLMONEY NOT NULL,
	MinAgeAllowed TINYINT NOT NULL
		CONSTRAINT DF_LicenseClasses_MinAgeAllowed DEFAULT (18),

	ValidityLength TINYINT NOT NULL
		CONSTRAINT DF_LicenseClasses_ValidityLength DEFAULT (7),

	CONSTRAINT PK_LicenseClasses 
		PRIMARY KEY CLUSTERED (LicenseClassID),

	CONSTRAINT CK_LicenseClasses_MinAgeAllowed
		CHECK (MinAgeAllowed BETWEEN 18 AND 100),

	CONSTRAINT CK_LicenseClasses_ValidityLength
		CHECK (ValidityLength > 0),

	CONSTRAINT CK_LicenseClasses_ClassFees
		CHECK (ClassFees >= 0)

)

----- Local Driving License Application -----

CREATE TABLE LocalDrivingLicenseApplications(
	LocalDrivingLicenseApplicationID INT IDENTITY(1,1) NOT NULL,
	ApplicationID INT NOT NULL,
	LicenseClassID INT NOT NULL,

	CONSTRAINT PK_LocalDrivingLicenseApplications
		PRIMARY KEY CLUSTERED (LocalDrivingLicenseApplicationID),

	CONSTRAINT FK_LocalDrivingLicenseApplications_Applications
		FOREIGN KEY (ApplicationID)
		REFERENCES Applications(ApplicationID),
		
	CONSTRAINT FK_LocalDrivingLicenseApplications_LicenseClasses
		FOREIGN KEY (LicenseClassID)
		REFERENCES LicenseClasses(LicenseClassID),

	CONSTRAINT UQ_LocalDrivingLicenseApplications_ApplicationID
		UNIQUE (ApplicationID)

)

----- Test Types -----

CREATE TABLE TestTypes(
	TestTypeID INT IDENTITY(1,1) NOT NULL,
	TestTypeTitle NVARCHAR(75) NOT NULL,
	Description NVARCHAR(200),
	TestTypeFees SMALLMONEY NOT NULL,

	CONSTRAINT PK_TestTypes
		PRIMARY KEY CLUSTERED (TestTypeID),

	CONSTRAINT CK_TestTypes_TestTypeFees
		CHECK(TestTypeFees >= 0),

	CONSTRAINT UQ_TestTypes_TestTypeTitle
		UNIQUE (TestTypeTitle)

)

----- Test Appointments -----

CREATE TABLE TestAppointments(
	TestAppointmentID INT IDENTITY(1,1) NOT NULL,
	TestTypeID INT NOT NULL,
	LocalDrivingLicenseApplicationID INT NOT NULL,
	AppointmentDate DATETIME NOT NULL,
	PaidFees SMALLMONEY NOT NULL,
	IsLocked BIT NOT NULL 
		CONSTRAINT DF_TestAppointments_IsLocked DEFAULT (0),

	CreatedByUserID INT NOT NULL,
	RetakeTestApplicationID INT NULL,


	CONSTRAINT PK_TestAppointments
		PRIMARY KEY CLUSTERED (TestAppointmentID),

	CONSTRAINT FK_TestAppointments_TestTypes
		FOREIGN KEY (TestTypeID)
		REFERENCES TestTypes(TestTypeID),

	CONSTRAINT FK_TestAppointments_LocalDrivingLicenseApplications
		FOREIGN KEY (LocalDrivingLicenseApplicationID)
		REFERENCES LocalDrivingLicenseApplications(LocalDrivingLicenseApplicationID),

	CONSTRAINT FK_TestAppointments_Users
		FOREIGN KEY (CreatedByUserID)
		REFERENCES Users(UserID),

	CONSTRAINT FK_TestAppointments_Applications
		FOREIGN KEY (RetakeTestApplicationID)
		REFERENCES Applications(ApplicationID),

	CONSTRAINT CK_TestAppointments_PaidFees
		CHECK (PaidFees >= 0)

)

CREATE NONCLUSTERED INDEX
    IX_TestAppointments_LocalDrivingLicenseApplicationID
ON TestAppointments(LocalDrivingLicenseApplicationID);


----- Tests -----

CREATE TABLE Tests(
	TestID INT IDENTITY(1,1) NOT NULL,
	TestAppointmentID INT NOT NULL,
	CreatedByUserID INT NOT NULL,
	TestResult BIT NOT NULL, -- 1: PASS, 0: FAIL
	Notes NVARCHAR(200) NULL,

	
	CONSTRAINT PK_Tests
		PRIMARY KEY CLUSTERED (TestID),

	CONSTRAINT FK_Tests_TestAppointments
		FOREIGN KEY (TestAppointmentID)
		REFERENCES TestAppointments(TestAppointmentID),

	CONSTRAINT FK_Tests_Users
		FOREIGN KEY (CreatedByUserID)
		REFERENCES Users(UserID),

	CONSTRAINT UQ_Tests_TestAppointmentID
		UNIQUE (TestAppointmentID)
)


----- Licenses -----

CREATE TABLE Licenses(
	LicenseID INT IDENTITY(1,1) NOT NULL,
	ApplicationID INT NOT NULL,
	LicenseClassID INT NOT NULL,
	DriverID INT NOT NULL,
	CreatedByUserID INT NOT NULL,
	PaidFees SMALLMONEY NOT NULL,
	IssueDate DATETIME NOT NULL,
	ExpirationDate DATETIME NOT NULL,
	IsActive BIT NOT NULL,
	IssueReason TINYINT NOT NULL, -- 1: FirstTime, 2: Renew, 3: Replacement for Damaged, 4: Replacement for Lost
	Notes NVARCHAR(200) NULL,

	
	CONSTRAINT PK_Licenses
		PRIMARY KEY CLUSTERED (LicenseID),

	CONSTRAINT FK_Licenses_Applications
		FOREIGN KEY (ApplicationID)
		REFERENCES Applications(ApplicationID),

	CONSTRAINT FK_Licenses_LicenseClasses
		FOREIGN KEY (LicenseClassID)
		REFERENCES LicenseClasses(LicenseClassID),

	CONSTRAINT FK_Licenses_Drivers
		FOREIGN KEY (DriverID)
		REFERENCES Drivers(DriverID),

	CONSTRAINT FK_Licenses_Users
		FOREIGN KEY (CreatedByUserID)
		REFERENCES Users(UserID),

	CONSTRAINT UQ_Licenses_ApplicationID
		UNIQUE (ApplicationID),

	CONSTRAINT CK_Licenses_PaidFees
		CHECK (PaidFees >= 0),

	CONSTRAINT CK_Licenses_IssueReason
		CHECK (IssueReason IN (1, 2, 3, 4)),

	CONSTRAINT CK_Licenses_ExpirationDate
		CHECK (ExpirationDate > IssueDate)

)

CREATE NONCLUSTERED INDEX IX_Licenses_DriverID
ON Licenses(DriverID);


----- International Licenses -----


CREATE TABLE InternationalLicenses(
	InternationalLicenseID INT IDENTITY(1,1) NOT NULL,
	ApplicationID INT NOT NULL,
	IssuedUsingLocalLicenseID INT NOT NULL,
	DriverID INT NOT NULL,
	CreatedByUserID INT NOT NULL,
	IssueDate DATETIME NOT NULL,
	ExpirationDate DATETIME NOT NULL,
	IsActive BIT NOT NULL,

	
	CONSTRAINT PK_InternationalLicenses
		PRIMARY KEY CLUSTERED (InternationalLicenseID),

	CONSTRAINT FK_InternationalLicenses_Applications
		FOREIGN KEY (ApplicationID)
		REFERENCES Applications(ApplicationID),

	CONSTRAINT FK_InternationalLicenses_Licenses
		FOREIGN KEY (IssuedUsingLocalLicenseID)
		REFERENCES Licenses(LicenseID),

    CONSTRAINT FK_InternationalLicenses_Drivers
		FOREIGN KEY (DriverID)
		REFERENCES Drivers(DriverID),

	CONSTRAINT FK_InternationalLicenses_Users
		FOREIGN KEY (CreatedByUserID)
		REFERENCES Users(UserID),

	CONSTRAINT UQ_InternationalLicenses_ApplicationID
		UNIQUE (ApplicationID),

	CONSTRAINT CK_InternationalLicenses_ExpirationDate
		CHECK (ExpirationDate > IssueDate)
)

CREATE NONCLUSTERED INDEX IX_InternationalLicenses_DriverID
ON InternationalLicenses(DriverID);

----- Detained Licenses -----

CREATE TABLE DetainedLicenses(
	DetentionID INT IDENTITY(1,1) NOT NULL,
	LicenseID INT NOT NULL,
	CreatedByUserID INT NOT NULL,
	ReleasedByUserID INT,
	ReleaseApplicationID INT,
	DetentionDate DATETIME NOT NULL,
	ReleaseDate DATETIME,
	IsReleased BIT NOT NULL
		CONSTRAINT DF_DetainedLicenses_IsReleased DEFAULT (0),

	FineFees SMALLMONEY NOT NULL,

	
	CONSTRAINT PK_DetainedLicenses
		PRIMARY KEY CLUSTERED (DetentionID),

	CONSTRAINT FK_DetainedLicenses_Licenses
		FOREIGN KEY (LicenseID)
		REFERENCES Licenses(LicenseID),

	CONSTRAINT FK_DetainedLicenses_CreatedByUser
		FOREIGN KEY (CreatedByUserID)
		REFERENCES Users(UserID),

	CONSTRAINT FK_DetainedLicenses_ReleasedByUser
		FOREIGN KEY (ReleasedByUserID)
		REFERENCES Users(UserID),

	CONSTRAINT FK_DetainedLicenses_Applications
		FOREIGN KEY (ReleaseApplicationID)
		REFERENCES Applications(ApplicationID),


	CONSTRAINT CK_DetainedLicenses_FineFees
		CHECK (FineFees >= 0),

	CONSTRAINT CK_DetainedLicenses_ReleaseStatus
		CHECK (
			(IsReleased = 0 AND ReleaseDate IS NULL)
			OR
			(IsReleased = 1 AND ReleaseDate IS NOT NULL) 
		)
		
);


CREATE NONCLUSTERED INDEX IX_DetainedLicenses_LicenseID
ON DetainedLicenses(LicenseID);

