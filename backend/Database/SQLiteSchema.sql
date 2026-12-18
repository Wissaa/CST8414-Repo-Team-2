CREATE TABLE IF NOT EXISTS ActivityBase(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER  	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER	NOT NULL,
updatedon	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
`status`	INTEGER	NOT NULL,
activitystatus	TEXT	NOT NULL,
duedate	TEXT	NOT NULL,
comments	text	NOT NULL
);

CREATE TABLE IF NOT EXISTS ActivityHouseKeeping(
activityid	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
housekeepingtype	INTEGER	NOT NULL,
suiteid	INTEGER 	NOT NULL,
reservationid	INTEGER  	NULL,
housekeeperid	INTEGER 	NULL

);

CREATE TABLE IF NOT EXISTS Reservation(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER	NOT NULL,
createdid	INTEGER	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER	NOT NULL,
updatedon	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
`status`	INTEGER	NOT NULL,
bookedbyid	INTEGER	NOT NULL,
salespersonid	INTEGER	NOT NULL,
reservationstatus	INTEGER	NOT NULL,
groupbookingid	INTEGER	NOT NULL,
cityid	INTEGER	NOT NULL,
regionid	INTEGER	NOT NULL,
alliance	INTEGER	NOT NULL,
b2b	INTEGER	NOT NULL,
confirmedarrival	INTEGER	NOT NULL,
confirmeddeparture	INTEGER	NOT NULL,
fixedlength	INTEGER	NOT NULL,
arrival	TEXT	NOT NULL,
departure	TEXT	NOT NULL,
adults	INTEGER	NOT NULL,
children	INTEGER	NOT NULL,
industryid	INTEGER	NOT NULL,
leadsourceid	INTEGER	NOT NULL,
languageid	INTEGER	NOT NULL,
staytypeid	INTEGER	NOT NULL,
reservedby	INTEGER	NOT NULL,
communicationsto	INTEGER	NOT NULL,
referringaccount	INTEGER	NOT NULL,
pets	INTEGER	NOT NULL,
petnotes	TEXT	NOT NULL,
creditcard	INTEGER	NOT NULL,
opportunityid	INTEGER	NOT NULL,
customercode	TEXT	NOT NULL,
reservationtype	INTEGER	NOT NULL,
arrivalsent	INTEGER	NOT NULL,
departuresent	INTEGER	NOT NULL,
customerid	INTEGER	NOT NULL,
customertype	INTEGER	NOT NULL,
billparkingto	INTEGER	NOT NULL,
billamenitiesto	INTEGER	NOT NULL,
managing	INTEGER	NOT NULL,
discounthandling	INTEGER	NOT NULL,
interoffice	INTEGER	NOT NULL,
contractrates	INTEGER	NOT NULL,
trackingcustomerid	INTEGER	NULL,
trackingcustomertype	INTEGER	NOT NULL,
numberofpets	INTEGER	NOT NULL,
pettype	TEXT	NOT NULL,
petweight	TEXT	NOT NULL,
internalarrival	text	NOT NULL,
internaldeparture	text	NOT NULL,
paperworknotes	text	NOT NULL,
guestregistrationform	TEXT	NULL,
ContractStatus	INTEGER	NOT NULL,
PetAgreementStatus	INTEGER	NOT NULL,
GuestRegistrationStatus	INTEGER	NOT NULL,
CorporateStatus	INTEGER	NOT NULL,
CreditCardAuthorizationStatus	INTEGER	NOT NULL,
DepositStatus	INTEGER	NOT NULL,
billingprofileid	INTEGER	NULL,
extensionnotes	text	NULL,
housekeepingscheduled	INTEGER	NOT NULL,
welcomesent	INTEGER	NOT NULL,
suitestatus	INTEGER	NOT NULL,
legacycard	INTEGER	NULL,
bookingbonus	INTEGER	NOT NULL,
bdcomm	INTEGER	NULL,
accountingnotes	text	NULL,
hknotes	text	NULL,
paymenttermsid	INTEGER	NOT NULL,
paymentmethodid	INTEGER	NOT NULL,
billrentto	INTEGER	NOT NULL,
billpetsto	INTEGER	NOT NULL,
billdepositto	INTEGER	NOT NULL,
guestservicenotes	text	NULL,
alliancenotes	text	NULL,
assignedarid	INTEGER	NULL,
parkingregistration	text	NULL,
rentalcar	INTEGER	NULL,
reservationreadyid	INTEGER	NULL,
alliancepartnerid	INTEGER	NULL,
allianceaccountingnotes	text	NULL,
newalliancenotes	text	NULL,
partnernotes	text	NULL,
alliancepartnercontractid	INTEGER	NULL,
alliancearrivalid	INTEGER	NULL,
alliancepartnerpaymentconfirmsid	INTEGER	NULL,
alliancepaymentconfirmsid	INTEGER	NULL,
latearrival	TEXT	NULL,
earlydeparture	TEXT	NULL,
promotion	INTEGER	NULL,
billedarrival	TEXT	NULL,
billeddeparture	TEXT	NULL
);

CREATE TABLE IF NOT EXISTS Property(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
regionid	INTEGER	NOT NULL,
cityid	INTEGER	NOT NULL,
street	TEXT	NOT NULL,
postalcode	TEXT	NOT NULL,
glat	NUMERIC	NOT NULL,
glong	NUMERIC	NOT NULL,
propertycode	TEXT	NOT NULL,
webpublished	INTEGER	NOT NULL,
webindexed	INTEGER	NOT NULL,
weburl	TEXT	NOT NULL,
assignedgsm	INTEGER 	NOT NULL,
assignedhousekeeper	INTEGER 	NOT NULL,
propertymanager	INTEGER 	NOT NULL,
assignedgem	INTEGER 	NOT NULL,
has0bed	INTEGER	NOT NULL,
has1bed	INTEGER	NOT NULL,
has2bed	INTEGER	NOT NULL,
has3bed	INTEGER	NOT NULL,
has4bed	INTEGER	NOT NULL,
has5bed	INTEGER	NOT NULL,
has6bed	INTEGER	NOT NULL,
rate0bed	NUMERIC	NOT NULL,
rate1bed	NUMERIC	NOT NULL,
rate2bed	NUMERIC	NOT NULL,
rate3bed	NUMERIC	NOT NULL,
rate4bed	NUMERIC	NOT NULL,
rate5bed	NUMERIC	NOT NULL,
rate6bed	NUMERIC	NOT NULL,
bathcount	NUMERIC	NOT NULL,
oldwebid	INTEGER	NULL,
minstaylength	INTEGER	NOT NULL,
alliance	INTEGER	NOT NULL,
contractrateexclude	INTEGER	NOT NULL,
concierge	text	NULL,
propertymanagername	text	NULL,
superintendent	text	NULL,
parkinginformation	text	NULL,
mailroom	text	NULL,
garbage	text	NULL,
fitnesscenter	text	NULL,
additionalamenities	text	NULL,
buildingportalurl	TEXT	NULL,
buildingportalcredentials	text	NULL,
managementofficelocation	text	NULL,
locksmith	text	NULL,
elevatorbooking	text	NULL,
paymentmethods	text	NULL,
keyfobcosts	text	NULL,
additionalinformation	text	NULL,
nallowpets	INTEGER	NULL,
petrestrictions	text	NULL,
audited	INTEGER	NULL,
auditedby	INTEGER 	NULL,
auditedon	TEXT	NULL,
parkingregistration	INTEGER	NULL
);

CREATE TABLE IF NOT EXISTS Suite(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER	NOT NULL,
createdid	INTEGER	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
bedrooms	NUMERIC	NOT NULL,
bathrooms	NUMERIC	NOT NULL,
sqft	INTEGER	NOT NULL,
propertyid	INTEGER NULL,
superintendentid	INTEGER	NOT NULL,
phone	TEXT	NOT NULL,
wifi	TEXT	NOT NULL,
accesscode	TEXT	NOT NULL,
mailbox	TEXT	NOT NULL,
parkingnotes	text	NOT NULL,
storagenotes	text	NOT NULL,
guestregistration	INTEGER	NOT NULL,
guestlink	text	NOT NULL,
code	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
statusid	INTEGER	NOT NULL,
accountingnotes	text	NOT NULL,
alliance	INTEGER	NOT NULL,
allowspets	INTEGER	NULL,
maxpersons	INTEGER	NULL,
accountnumbers	text	NULL,
petrestrictions	TEXT	NULL,
suitetypeid	INTEGER	NULL,
additionalinformation	text	NULL,
audited	INTEGER	NULL,
auditedby	INTEGER	NULL,
auditedon	TEXT	NULL,
lookupstatusid	INTEGER	NULL,
alliancepartnerid	INTEGER 	NULL
);

CREATE TABLE IF NOT EXISTS ServiceCase(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
regionid	INTEGER	NOT NULL,
verifier	INTEGER	NOT NULL,
casestatusid	INTEGER	NOT NULL,
casepriorityid	INTEGER	NOT NULL,
subjectid	INTEGER	NOT NULL,
casedescription	text	NOT NULL,
blocking	INTEGER	NOT NULL,
startblock	TEXT	NOT NULL,
endblock	TEXT	NOT NULL,
propertyid	INTEGER	NOT NULL,
suiteid	INTEGER	NOT NULL,
casesourceid	INTEGER	NOT NULL,
contactid	INTEGER	NULL,
accountid	INTEGER	NULL,
reservationid	INTEGER	NULL,
parkingid	INTEGER	NULL
);

CREATE TABLE IF NOT EXISTS InventoryProduct(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER	NOT NULL,
createdid	INTEGER		NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
baseprice	NUMERIC	NOT NULL,
qboitemid	INTEGER		NOT NULL,
producttype	INTEGER	NOT NULL,
regionid	INTEGER		NOT NULL,
propertyid	INTEGER	NOT NULL,
suiteid	INTEGER		NOT NULL,
startdate	TEXT	NOT NULL,
enddate	TEXT	NOT NULL,
taxable	INTEGER	NOT NULL,
`description`	text	NOT NULL,
cityid	INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS SuiteBooking(
suiteid	INTEGER primary key	NOT NULL,
blockstart	TEXT	NOT NULL,
blockend	TEXT	NOT NULL,
relatedid	INTEGER	NOT NULL
);

CREATE TABLE IF NOT EXISTS Contact(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER  	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
email	TEXT	NOT NULL,
phone	TEXT	NOT NULL,
tollfree	TEXT	NOT NULL,
fax	TEXT	NOT NULL,
mobile	TEXT	NOT NULL,
languageid	INTEGER	NOT NULL,
leadsourceid	INTEGER	NOT NULL,
paymenttermsid	INTEGER	NOT NULL,
paymentmethodid	INTEGER	NOT NULL,
firstname	TEXT	NOT NULL,
lastname	TEXT	NOT NULL,
accountid	INTEGER 	NULL,
donotrent	INTEGER	NOT NULL,
donotmail	INTEGER	NOT NULL,
donotemail	INTEGER	NOT NULL,
donotbulk	INTEGER	NOT NULL,
donotphone	INTEGER	NOT NULL,
jobtitle	TEXT	NOT NULL,
department	TEXT	NOT NULL,
salesforceid	TEXT	NULL
);

CREATE TABLE IF NOT EXISTS LookupValue(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
`type`	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
sortorder	INTEGER	NOT NULL,
`active`	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS SuiteReadyHistory(
suiteid	INTEGER PRIMARY KEY	NOT NULL,
statusdate	TEXT	NOT NULL,
readystatus	INTEGER	NOT NULL
);

CREATE TABLE IF NOT EXISTS `Account`(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
email	TEXT	NOT NULL,
phone	TEXT	NOT NULL,
tollfree	TEXT	NOT NULL,
fax	TEXT	NOT NULL,
mobile	TEXT	NOT NULL,
languageid	INTEGER	NOT NULL,
leadsourceid	INTEGER	NOT NULL,
paymenttermsid	INTEGER	NOT NULL,
paymentmethodid	INTEGER	NOT NULL,
industryid	INTEGER	NOT NULL,
staytypeid	INTEGER	NOT NULL,
commissionable	INTEGER	NOT NULL,
parentid	INTEGER 	NULL,
assignedbd	INTEGER 	NOT NULL,
assignedsam	INTEGER 	NOT NULL,
houseaccount	INTEGER	NOT NULL,
arcontact	INTEGER 	NOT NULL,
donotemail	INTEGER	NOT NULL,
donotbulk	INTEGER	NOT NULL,
donotmail	INTEGER	NOT NULL,
donotphone	INTEGER	NOT NULL,
donotrent	INTEGER	NOT NULL,
invoicesto	TEXT	NOT NULL,
dormant	INTEGER	NOT NULL,
reactivation	TEXT	NULL,
madebooking	INTEGER	NOT NULL,
creditcardid	INTEGER 	NULL,
subindustry	INTEGER	NOT NULL,
accounttypeid	INTEGER	NOT NULL,
assignedkamid	INTEGER 	NULL,
salesforceid	TEXT	NULL,
masteragreement	INTEGER	NOT NULL,
escalationcontact	INTEGER 	NULL,
displayrates	INTEGER	NOT NULL,
displaydiscounts	INTEGER	NOT NULL,
billrentto	INTEGER	NOT NULL,
billparkingto	INTEGER	NOT NULL,
billpetsto	INTEGER	NOT NULL,
billdamagesto	INTEGER	NOT NULL,
billamenitiesto	INTEGER	NOT NULL,
billdepositto	INTEGER	NOT NULL,
arrivalnotes	text	NULL,
departurenotes	text	NULL,
accountingnotes	text	NULL,
extensionnotes	text	NULL,
contractnotes	text	NULL,
salesnotes	text	NULL,
marketingleadsourceid	INTEGER	NOT NULL,
assignedar	INTEGER 	NULL
);

CREATE TABLE IF NOT EXISTS ReservationGuest(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
reservationid	INTEGER	NOT NULL,
contactid	INTEGER	NOT NULL,
startdate	TEXT	NOT NULL,
enddate	TEXT	NOT NULL,
isprimary	INTEGER	NOT NULL,
guestnotes	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS Product(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
`status`	INTEGER	NOT NULL,
baseprice	NUMERIC	NOT NULL,
qboitemid	INTEGER 	NOT NULL,
producttype	INTEGER	NOT NULL,
regionid	INTEGER 	NOT NULL,
propertyid	INTEGER 	NOT NULL,
suiteid	INTEGER 	NOT NULL
);

CREATE TABLE IF NOT EXISTS PropertyAmenity(
propertyid	INTEGER primary key	NOT NULL,
propertytype	TEXT	NOT NULL,
amenityid	INTEGER	NOT NULL,
additionaltext	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS Amenity(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
`status`	INTEGER	NOT NULL,
`type`	INTEGER	NOT NULL,
`level`	INTEGER	NOT NULL,
agroup	TEXT	NOT NULL,
sortorder	INTEGER	NOT NULL,
icon	TEXT	NOT NULL,
frname	TEXT	NOT NULL,
website	INTEGER	NOT NULL,
sellsheet	INTEGER	NOT NULL,
email	INTEGER	NOT NULL,
filterable	INTEGER	NOT NULL,
editorder	INTEGER	NOT NULL,
deprecated	INTEGER	NOT NULL,
`options`	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS SuiteContract(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
startdate	TEXT	NOT NULL,
enddate	TEXT	NOT NULL,
ownershiptypeid	INTEGER	NOT NULL,
taxtype	INTEGER	NOT NULL,
minstay	INTEGER	NOT NULL,
rent	NUMERIC	NOT NULL,
revenueshare	NUMERIC	NOT NULL,
internetexpense	INTEGER	NOT NULL,
specialexpense	INTEGER	NOT NULL,
otherexpense	INTEGER	NOT NULL,
alliancepartner	INTEGER	NULL,
landlord	INTEGER	NULL,
suiteid	INTEGER	NOT NULL,
keydeposit	NUMERIC	NOT NULL,
securitydeposit	NUMERIC	NOT NULL,
lastmonthrent	NUMERIC	NOT NULL,
noticeperiod	INTEGER	NOT NULL,
releaseasap	INTEGER	NOT NULL,
tobereleased	INTEGER	NOT NULL,
tobeconfirmed	INTEGER	NOT NULL
);

CREATE TABLE IF NOT EXISTS SuiteHold(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
opportunityid	INTEGER 	NOT NULL,
itemid	INTEGER NOT NULL,
suiteid	INTEGER	NOT NULL,
createdby	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
expireson	TEXT	NOT NULL,
startdate	TEXT	NOT NULL,
enddate	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS ParkingSpace(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
regionid	INTEGER 	NOT NULL,
cityid	INTEGER 	NOT NULL,
propertyid	INTEGER 	NOT NULL,
suiteid	INTEGER 	NOT NULL,
size	TEXT	NOT NULL,
rate	NUMERIC	NOT NULL,
startdate	TEXT	NOT NULL,
enddate	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS StorageUnit(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
regionid	INTEGER 	NOT NULL,
cityid	INTEGER 	NOT NULL,
propertyid	INTEGER 	NOT NULL,
suiteid	INTEGER	NOT NULL,
size	TEXT	NOT NULL,
rate	NUMERIC	NOT NULL
);

CREATE TABLE IF NOT EXISTS City(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
`status`	INTEGER	NOT NULL,
glat	NUMERIC	NOT NULL,
glong	NUMERIC	NOT NULL,
provinceid	INTEGER 	NOT NULL,
regionid	INTEGER 	NOT NULL,
accountingcode	TEXT	NOT NULL,
oldregion	TEXT	NULL
);

CREATE TABLE IF NOT EXISTS Province(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
`status`	INTEGER	NOT NULL,
glat	NUMERIC	NOT NULL,
glong	NUMERIC	NOT NULL
);

CREATE TABLE IF NOT EXISTS StreetAddress(
remoteid	INTEGER primary key	NOT NULL,
typename	TEXT	NOT NULL,
street1	TEXT	NOT NULL,
street2	TEXT	NOT NULL,
street3	TEXT	NOT NULL,
city	TEXT	NOT NULL,
province	TEXT	NOT NULL,
postalcode	TEXT	NOT NULL,
country	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS ActivityTask(
activityid	INTEGER	NOT NULL,
reservationid INTEGER 	NOT NULL,
propertyid	INTEGER 	NOT NULL,
suiteid	INTEGER 	NOT NULL,
caseid	INTEGER 	NOT NULL,
assigneduser	INTEGER 	NOT NULL,
assignedcontact	INTEGER 	NOT NULL,
contactid	INTEGER 	NOT NULL,
accountid	INTEGER 	NOT NULL,
tasktypeid	INTEGER	NOT NULL
);

CREATE TABLE IF NOT EXISTS AttatchedFile(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
updatedid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedon	TEXT	NOT NULL,
name	TEXT	NOT NULL,
filename	TEXT	NOT NULL,
status	INTEGER	NOT NULL,
relatedid	INTEGER	NOT NULL,
size	INTEGER	NOT NULL
);

CREATE TABLE IF NOT EXISTS RelatedRecords(
primaryrecordid	INTEGER 	NOT NULL,
relatedrecordid	INTEGER 	NOT NULL
);

CREATE TABLE IF NOT EXISTS EntityTag(
tagid	INTEGER primary key	NOT NULL,
relatedid	INTEGER 	NOT NULL,
numericvalue	INTEGER	NOT NULL,
textvalue	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS Tag(
id	INTEGER PRIMARY KEY AUTOINCREMENT	NOT NULL,
ownerid	INTEGER 	NOT NULL,
createdid	INTEGER 	NOT NULL,
createdon	TEXT	NOT NULL,
updatedid	INTEGER 	NOT NULL,
updatedon	TEXT	NOT NULL,
`name`	TEXT	NOT NULL,
`status`	INTEGER	NOT NULL,
tagtype	INTEGER	NOT NULL,
options	TEXT	NOT NULL
);

CREATE TABLE IF NOT EXISTS TagCategory(
tagid	INTEGER Primary key	NOT NULL,
category	INTEGER	NOT NULL
);

CREATE TABLE IF NOT EXISTS LanguageLookup(
dkey	TEXT	NOT NULL,
english	text	NOT NULL,
french	text	NOT NULL
);


CREATE TABLE IF NOT EXISTS AppUsers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Email TEXT NOT NULL COLLATE NOCASE UNIQUE,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL CHECK (
        Role IN (
            'Housekeeper',
            'Guest Service Manager',
            'Guest Experience Manager',
            'Operations Manager',
            'Leadership',
            'Administrator'
        )
    ),
    IsActive INTEGER NOT NULL DEFAULT 1,
    Region TEXT NOT NULL DEFAULT 'All',
    AccountStatus TEXT NOT NULL DEFAULT 'Active',
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);


-- SuiteFlow Administrator / Leadership console read models.
-- These tables deliberately use the console's display model; the operational
-- normalized tables above remain available to the field application APIs.
CREATE TABLE IF NOT EXISTS ConsoleSuites (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Suite TEXT NOT NULL,
    Region TEXT NOT NULL DEFAULT '',
    City TEXT NOT NULL DEFAULT '',
    Building TEXT NOT NULL DEFAULT '',
    Owner TEXT NOT NULL DEFAULT '',
    Team TEXT NOT NULL DEFAULT '',
    Type TEXT NOT NULL DEFAULT '',
    Status TEXT NOT NULL DEFAULT 'In progress',
    Priority TEXT NOT NULL DEFAULT 'Normal',
    Due TEXT NULL,
    Completed TEXT NULL,
    Grade INTEGER NULL,
    Version TEXT NOT NULL DEFAULT 'v1',
    Reinspection INTEGER NOT NULL DEFAULT 0,
    Archived INTEGER NOT NULL DEFAULT 0,
    ConfirmedReady INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS ConsoleCases (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SuiteId INTEGER NOT NULL,
    Category TEXT NOT NULL,
    Severity TEXT NOT NULL DEFAULT 'Medium',
    Owner TEXT NOT NULL DEFAULT '',
    Status TEXT NOT NULL DEFAULT 'Open',
    Created TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Description TEXT NOT NULL DEFAULT '',
    Blocking INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS ConsoleInventory (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SuiteId INTEGER NOT NULL,
    Item TEXT NOT NULL,
    Requested INTEGER NOT NULL DEFAULT 0,
    Delivered INTEGER NOT NULL DEFAULT 0,
    Owner TEXT NOT NULL DEFAULT '',
    Status TEXT NOT NULL DEFAULT 'Pending'
);

CREATE TABLE IF NOT EXISTS ConsoleTemplates (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Version INTEGER NOT NULL DEFAULT 1,
    Status TEXT NOT NULL DEFAULT 'Draft',
    Items TEXT NOT NULL DEFAULT '',
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS ConsoleAudit (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Time TEXT NOT NULL,
    Actor TEXT NOT NULL,
    Action TEXT NOT NULL,
    Target TEXT NOT NULL,
    Detail TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS ConsoleSync (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SuiteId INTEGER NOT NULL,
    Status TEXT NOT NULL,
    Message TEXT NOT NULL DEFAULT ''
);
