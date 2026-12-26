select *from Countries;

select *from People where NationalNo='N1';

Select *from People
select *from Users
Delete from People where PersonID=1

Select *from Countries where CountryID=1

select *from ApplicationTypes
select *from Applications

select *from LicenseClasses

SELECT Applications.* , case  Applications.ApplicationStatus when 1 then 'New' 
when 2 then 'Canseled'
when 3 then 'Complate'
else 'Empty'
End As Ststus
, LicenseClasses.ClassName, People.NationalNo, People.FirstName+' '+ People.SecondName+' '+ People.ThirdName+' '+ People.LastName As FullName
FROM     Applications INNER JOIN
                  People ON Applications.ApplicantPersonID = People.PersonID CROSS JOIN
                  LicenseClasses




select * from LocalDrivingLicenseApplications

select * from TestTypes

SELECT     Users.UserID,  People.FirstName + ' ' + People.SecondName + ' ' + ISNULL(People.ThirdName, '') + ' ' + People.LastName AS FullName , Users.UserName, Users.PersonID,    Users.IsActive     FROM Users    INNER JOIN People ON Users.PersonID = People.PersonID




select found=1 from Applications where ApplicationID=110