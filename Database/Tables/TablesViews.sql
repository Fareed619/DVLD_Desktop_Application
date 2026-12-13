
------ People View --------

CREATE VIEW PeopleView 
AS
SELECT 
	PersonID, 
	NationalNo, 
	FullName = FirstName + ' ' + SecondName + ' ' + ISNULL(ThirdName, '') + ' ' + LastName, 
	CAST(DateOfBirth AS DATE) AS DateOfBirth,
	Gender,
	Address,
	Phone, 
	ISNULL(Email, 'No Email Provided') AS Email, 
	CountryName AS Nationality
FROM People
INNER JOIN Countries
	ON People.NationalityCountryID = Countries.CountryID;

------ DetainedLicenses View --------

CREATE VIEW DetainedLicensesView
AS
SELECT  
	dbo.DetainedLicenses.DetentionID,
	dbo.DetainedLicenses.LicenseID,
	dbo.DetainedLicenses.DetentionDate,
	dbo.DetainedLicenses.IsReleased,
	dbo.DetainedLicenses.FineFees,
	dbo.DetainedLicenses.ReleaseDate,
    dbo.People.NationalNo, dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, ' ') + ' ' + dbo.People.LastName AS FullName,
	dbo.DetainedLicenses.ReleaseApplicationID
	
FROM dbo.People 
INNER JOIN dbo.Drivers 
	ON dbo.People.PersonID = dbo.Drivers.PersonID 
INNER JOIN dbo.Licenses 
	ON dbo.Drivers.DriverID = dbo.Licenses.DriverID 
RIGHT OUTER JOIN dbo.DetainedLicenses 
	ON dbo.Licenses.LicenseID = dbo.DetainedLicenses.LicenseID

GO

------ Drivers View --------


CREATE VIEW DriversView
AS
SELECT 
	dbo.Drivers.DriverID,
	dbo.Drivers.PersonID,
	dbo.People.NationalNo,
	dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') + ' ' + dbo.People.LastName AS FullName, 
    dbo.Drivers.CreatedDate,
    (SELECT  COUNT(LicenseID) AS NumberOfActiveLicenses
    FROM dbo.Licenses
    WHERE (IsActive = 1) AND (DriverID = dbo.Drivers.DriverID)
	) AS NumberOfActiveLicenses

FROM dbo.Drivers 
INNER JOIN dbo.People 
	ON dbo.Drivers.PersonID = dbo.People.PersonID

GO

------ Users View --------

CREATE VIEW UsersView
AS
SELECT 
	U.UserID,
	U.PersonID,
	FullName = P.FirstName + ' ' + P.SecondName + ' ' + ISNULL(P.ThirdName, '') + ' ' + P.LastName,
	U.UserName,
	U.IsActive

FROM Users AS U
INNER JOIN People AS P
	ON U.PersonID = P.PersonID;
GO

------ Local Driving License Application View --------

CREATE VIEW LocalDrivingLicenseApplicationView
AS
SELECT 
	LDLApplication.LocalDrivingLicenseApplicationID,
	DrivingClass = LicenseClasses.ClassName,
	People.NationalNo, 
	FullName = People.FirstName + ' ' + People.SecondName + ' ' + ISNULL(People.ThirdName, '') + ' ' +People.LastName,
	Applications.ApplicationDate,
	PassedTests = ISNULL( (
		SELECT COUNT(*)
		FROM TestAppointments
		INNER JOIN Tests
			ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
		WHERE TestAppointments.LocalDrivingLicenseApplicationID = LDLApplication.LocalDrivingLicenseApplicationID AND Tests.TestResult = 1
		
		), 0), 
	Status =  
		CASE 
			WHEN Applications.ApplicationStatus = 1 THEN 'NEW'
			WHEN Applications.ApplicationStatus = 2 THEN 'CANCELLED'
			WHEN Applications.ApplicationStatus = 3 THEN 'COMPLETED'
		END

FROM LocalDrivingLicenseApplications AS LDLApplication
INNER JOIN Applications 
	ON LDLApplication.ApplicationID = Applications.ApplicationID
INNER JOIN People
	ON Applications.ApplicantPersonID = People.PersonID
INNER JOIN LicenseClasses
	ON LDLApplication.LicenseClassID = LicenseClasses.LicenseClassID;

GO



