
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

namespace Clinic_DataAccess
{
    public static partial class ClinicDatabase
    {
        private class DatabaseMigration
        {
            public string Version { get; set; }
            public string Description { get; set; }
            public string Sql { get; set; }
        }

        public static void ApplyMigrations()
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                Debug.WriteLine(
                    "Migration connected to: " +
                    connection.DataSource + " / " +
                    connection.Database);

                // STEP 1: Create migration tracking table
                string createMigrationTable = @"
                    CREATE TABLE IF NOT EXISTS schema_migrations
                    (
                        version VARCHAR(100) NOT NULL PRIMARY KEY,
                        description VARCHAR(255),
                        applied_at DATETIME NOT NULL
                            DEFAULT CURRENT_TIMESTAMP
                    ) ENGINE=InnoDB;";

                using (MySqlCommand command =
                    new MySqlCommand(createMigrationTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                // STEP 2: Verify tracking table was created
                using (MySqlCommand command = new MySqlCommand(@"
                        SELECT COUNT(*)
                        FROM information_schema.tables
                        WHERE table_schema = DATABASE()
                          AND table_name = 'schema_migrations';",
                    connection))
                {
                    long count = Convert.ToInt64(
                        command.ExecuteScalar());

                    if (count == 0)
                    {
                        throw new Exception(
                            "schema_migrations table was not created.");
                    }

                    Debug.WriteLine(
                        "schema_migrations exists: True");
                }

                // STEP 3: Define database migrations
                // Add new migrations to this list.
                List<DatabaseMigration> migrations =
                  new List<DatabaseMigration>
                  {
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_001",
                            Description = "Initial schema: countries",
                            Sql = @"CREATE TABLE IF NOT EXISTS `countries` (
                                      `CountryID` int NOT NULL AUTO_INCREMENT,
                                      `CountryName` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
                                      PRIMARY KEY (`CountryID`),
                                      UNIQUE KEY `CountryName` (`CountryName`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_002",
                            Description = "Initial schema: tbl_country",
                            Sql = @"CREATE TABLE IF NOT EXISTS `tbl_country` (
                                      `CountryID` int NOT NULL AUTO_INCREMENT,
                                      `CountryName` varchar(120) NOT NULL,
                                      PRIMARY KEY (`CountryID`),
                                      UNIQUE KEY `CountryName` (`CountryName`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_003",
                            Description = "Initial schema: bloodtypes",
                            Sql = @"CREATE TABLE IF NOT EXISTS `bloodtypes` (
                                      `BloodTypeID` int NOT NULL AUTO_INCREMENT,
                                      `BloodTypeName` varchar(20) NOT NULL,
                                      PRIMARY KEY (`BloodTypeID`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_004",
                            Description = "Initial schema: days",
                            Sql = @"CREATE TABLE IF NOT EXISTS `days` (
                                      `DayID` int NOT NULL,
                                      `DayName` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
                                      PRIMARY KEY (`DayID`)
                                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_005",
                            Description = "Initial schema: roles",
                            Sql = @"CREATE TABLE IF NOT EXISTS `roles` (
                                      `RoleID` int NOT NULL AUTO_INCREMENT,
                                      `RoleName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
                                      PRIMARY KEY (`RoleID`),
                                      UNIQUE KEY `RoleName` (`RoleName`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_006",
                            Description = "Initial schema: specializations",
                            Sql = @"CREATE TABLE IF NOT EXISTS `specializations` (
                                      `SpecializationID` int NOT NULL AUTO_INCREMENT,
                                      `SpecializationName` varchar(150) NOT NULL,
                                      PRIMARY KEY (`SpecializationID`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_007",
                            Description = "Initial schema: appointmenttypes",
                            Sql = @"CREATE TABLE IF NOT EXISTS `appointmenttypes` (
                                      `AppointmentTypeID` int NOT NULL AUTO_INCREMENT,
                                      `AppointmentTypeName` varchar(150) NOT NULL,
                                      `Description` varchar(500) DEFAULT NULL,
                                      PRIMARY KEY (`AppointmentTypeID`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_008",
                            Description = "Initial schema: discounts",
                            Sql = @"CREATE TABLE IF NOT EXISTS `discounts` (
                                      `DiscountID` int NOT NULL AUTO_INCREMENT,
                                      `DiscountName` varchar(150) NOT NULL,
                                      `DiscountPercentage` decimal(5,2) NOT NULL DEFAULT '0.00',
                                      `IsActive` tinyint(1) NOT NULL DEFAULT '1',
                                      PRIMARY KEY (`DiscountID`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_009",
                            Description = "Initial schema: services",
                            Sql = @"CREATE TABLE IF NOT EXISTS `services` (
                                      `ServiceID` int NOT NULL AUTO_INCREMENT,
                                      `ServiceName` varchar(200) NOT NULL,
                                      `ServicePrice` decimal(12,2) NOT NULL DEFAULT '0.00',
                                      `IsActive` tinyint(1) NOT NULL DEFAULT '1',
                                      PRIMARY KEY (`ServiceID`)
                                    ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_010",
                            Description = "Initial schema: medicines",
                            Sql = @"CREATE TABLE IF NOT EXISTS `medicines` (
                                  `MedicineID` int NOT NULL AUTO_INCREMENT,
                                  `MedicineName` varchar(200) NOT NULL,
                                  `MedicinePrice` decimal(12,2) NOT NULL DEFAULT '0.00',
                                  `CurrentStock` decimal(14,3) NOT NULL DEFAULT '0.000',
                                  `ReorderLevel` decimal(14,3) NOT NULL DEFAULT '0.000',
                                  `TaxRate` decimal(6,3) NOT NULL DEFAULT '0.000',
                                  PRIMARY KEY (`MedicineID`)
                                ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_011",
                            Description = "Initial schema: persons",
                            Sql = @"CREATE TABLE IF NOT EXISTS `persons` (
                              `PersonID` int NOT NULL AUTO_INCREMENT,
                              `FullName` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
                              `DateOfBirth` date NOT NULL,
                              `Gender` smallint NOT NULL,
                              `PhoneNumber` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
                              `Email` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
                              `Address` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
                              `ImagePath` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
                              `NationalityCountryID` int DEFAULT NULL,
                              `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
                              PRIMARY KEY (`PersonID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_012",
                            Description = "Initial schema: systemlogs",
                            Sql = @"CREATE TABLE IF NOT EXISTS `systemlogs` (
                              `LogID` int NOT NULL AUTO_INCREMENT,
                              `LogLevel` varchar(30) NOT NULL,
                              `Message` text NOT NULL,
                              `StackTrace` longtext,
                              `Source` varchar(255) DEFAULT NULL,
                              `UserID` int DEFAULT NULL,
                              `MachineName` varchar(150) DEFAULT NULL,
                              `Timestamp` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              PRIMARY KEY (`LogID`),
                              KEY `ix_systemlogs_timestamp` (`Timestamp`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_013",
                            Description = "Initial schema: users",
                            Sql = @"CREATE TABLE IF NOT EXISTS `users` (
                              `UserID` int NOT NULL AUTO_INCREMENT,
                              `PersonID` int NOT NULL,
                              `UserName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
                              `Password` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
                              `IsActive` tinyint(1) NOT NULL DEFAULT '1',
                              `RoleID` int NOT NULL,
                              `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
                              PRIMARY KEY (`UserID`),
                              UNIQUE KEY `UserName` (`UserName`),
                              KEY `FK_Users_Persons` (`PersonID`),
                              KEY `FK_Users_Roles` (`RoleID`),
                              CONSTRAINT `FK_Users_Persons` FOREIGN KEY (`PersonID`) REFERENCES `persons` (`PersonID`),
                              CONSTRAINT `FK_Users_Roles` FOREIGN KEY (`RoleID`) REFERENCES `roles` (`RoleID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_014",
                            Description = "Initial schema: tbl_registration_account",
                            Sql = @"CREATE TABLE IF NOT EXISTS `tbl_registration_account` (
                              `RegistrationID` int NOT NULL AUTO_INCREMENT,
                              `FullName` varchar(200) NOT NULL,
                              `DateOfBirth` date NOT NULL,
                              `Gender` tinyint unsigned NOT NULL,
                              `Phone` varchar(20) NOT NULL,
                              `Email` varchar(150) DEFAULT NULL,
                              `Address` varchar(500) NOT NULL,
                              `CountryID` int NOT NULL,
                              `Username` varchar(20) NOT NULL,
                              `PasswordHash` varchar(255) NOT NULL,
                              `IsActive` tinyint(1) NOT NULL DEFAULT '0',
                              `ApprovalStatus` varchar(20) NOT NULL DEFAULT 'Pending',
                              `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `ApprovedAt` datetime DEFAULT NULL,
                              `ApprovedBy` varchar(100) DEFAULT NULL,
                              PRIMARY KEY (`RegistrationID`),
                              UNIQUE KEY `Username` (`Username`),
                              KEY `fk_registration_country` (`CountryID`),
                              CONSTRAINT `fk_registration_country` FOREIGN KEY (`CountryID`) REFERENCES `countries` (`CountryID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_015",
                            Description = "Initial schema: patients",
                            Sql = @"CREATE TABLE IF NOT EXISTS `patients` (
                              `PatientID` int NOT NULL AUTO_INCREMENT,
                              `PersonID` int NOT NULL,
                              `EmergencyContact` varchar(100) DEFAULT NULL,
                              `BloodTypeID` int DEFAULT NULL,
                              `MedicalHistory` text,
                              `CreatedDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `CreatedByUserID` int DEFAULT NULL,
                              `IsActive` tinyint(1) NOT NULL DEFAULT '1',
                              PRIMARY KEY (`PatientID`),
                              KEY `ix_patients_person` (`PersonID`),
                              KEY `fk_patients_blood` (`BloodTypeID`),
                              KEY `fk_patients_creator` (`CreatedByUserID`),
                              CONSTRAINT `fk_patients_blood` FOREIGN KEY (`BloodTypeID`) REFERENCES `bloodtypes` (`BloodTypeID`),
                              CONSTRAINT `fk_patients_creator` FOREIGN KEY (`CreatedByUserID`) REFERENCES `users` (`UserID`),
                              CONSTRAINT `fk_patients_person` FOREIGN KEY (`PersonID`) REFERENCES `persons` (`PersonID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_016",
                            Description = "Initial schema: doctors",
                            Sql = @"CREATE TABLE IF NOT EXISTS `doctors` (
                              `DoctorID` int NOT NULL AUTO_INCREMENT,
                              `PersonID` int NOT NULL,
                              `SpecializationID` int DEFAULT NULL,
                              `ConsultationFees` decimal(12,2) NOT NULL DEFAULT '0.00',
                              `LicenseNumber` varchar(100) DEFAULT NULL,
                              `CreatedByUserID` int DEFAULT NULL,
                              `IsActive` tinyint(1) NOT NULL DEFAULT '1',
                              PRIMARY KEY (`DoctorID`),
                              KEY `ix_doctors_person` (`PersonID`),
                              KEY `ix_doctors_specialization` (`SpecializationID`),
                              KEY `fk_doctors_creator` (`CreatedByUserID`),
                              CONSTRAINT `fk_doctors_creator` FOREIGN KEY (`CreatedByUserID`) REFERENCES `users` (`UserID`),
                              CONSTRAINT `fk_doctors_person` FOREIGN KEY (`PersonID`) REFERENCES `persons` (`PersonID`),
                              CONSTRAINT `fk_doctors_specialization` FOREIGN KEY (`SpecializationID`) REFERENCES `specializations` (`SpecializationID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_017",
                            Description = "Initial schema: doctorspecialties",
                            Sql = @"CREATE TABLE IF NOT EXISTS `doctorspecialties` (
                              `DoctorID` int NOT NULL,
                              `SpecializationID` int NOT NULL,
                              PRIMARY KEY (`DoctorID`,`SpecializationID`),
                              KEY `fk_ds_specialization` (`SpecializationID`),
                              CONSTRAINT `fk_ds_doctor` FOREIGN KEY (`DoctorID`) REFERENCES `doctors` (`DoctorID`),
                              CONSTRAINT `fk_ds_specialization` FOREIGN KEY (`SpecializationID`) REFERENCES `specializations` (`SpecializationID`)
                            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_018",
                            Description = "Initial schema: doctorworkingdays",
                            Sql = @"CREATE TABLE IF NOT EXISTS `doctorworkingdays` (
                              `DoctorID` int NOT NULL,
                              `DayID` int NOT NULL,
                              `StartTime` time NOT NULL,
                              `EndTime` time NOT NULL,
                              PRIMARY KEY (`DoctorID`,`DayID`),
                              KEY `fk_dwd_day` (`DayID`),
                              CONSTRAINT `fk_dwd_day` FOREIGN KEY (`DayID`) REFERENCES `days` (`DayID`),
                              CONSTRAINT `fk_dwd_doctor` FOREIGN KEY (`DoctorID`) REFERENCES `doctors` (`DoctorID`)
                            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_019",
                            Description = "Initial schema: appointments",
                            Sql = @"CREATE TABLE IF NOT EXISTS `appointments` (
                              `AppointmentID` int NOT NULL AUTO_INCREMENT,
                              `PatientID` int NOT NULL,
                              `DoctorID` int NOT NULL,
                              `CreatedByUserID` int DEFAULT NULL,
                              `AppointmentStatus` varchar(40) NOT NULL DEFAULT 'Scheduled',
                              `AppointmentTypeID` int DEFAULT NULL,
                              `AppointmentFees` decimal(12,2) NOT NULL DEFAULT '0.00',
                              `AppointmentDate` datetime NOT NULL,
                              PRIMARY KEY (`AppointmentID`),
                              KEY `ix_appointments_date` (`AppointmentDate`),
                              KEY `fk_appointments_patient` (`PatientID`),
                              KEY `fk_appointments_doctor` (`DoctorID`),
                              KEY `fk_appointments_creator` (`CreatedByUserID`),
                              KEY `fk_appointments_type` (`AppointmentTypeID`),
                              CONSTRAINT `fk_appointments_creator` FOREIGN KEY (`CreatedByUserID`) REFERENCES `users` (`UserID`),
                              CONSTRAINT `fk_appointments_doctor` FOREIGN KEY (`DoctorID`) REFERENCES `doctors` (`DoctorID`),
                              CONSTRAINT `fk_appointments_patient` FOREIGN KEY (`PatientID`) REFERENCES `patients` (`PatientID`),
                              CONSTRAINT `fk_appointments_type` FOREIGN KEY (`AppointmentTypeID`) REFERENCES `appointmenttypes` (`AppointmentTypeID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_020",
                            Description = "Initial schema: visits",
                            Sql = @"CREATE TABLE IF NOT EXISTS `visits` (
                              `VisitID` int NOT NULL AUTO_INCREMENT,
                              `PatientID` int NOT NULL,
                              `AppointmentID` int DEFAULT NULL,
                              `DoctorID` int NOT NULL,
                              `VisitDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `VisitStatus` varchar(40) NOT NULL DEFAULT 'Open',
                              `CreatedByUserID` int DEFAULT NULL,
                              PRIMARY KEY (`VisitID`),
                              KEY `fk_visits_patient` (`PatientID`),
                              KEY `fk_visits_appointment` (`AppointmentID`),
                              KEY `fk_visits_doctor` (`DoctorID`),
                              KEY `fk_visits_creator` (`CreatedByUserID`),
                              CONSTRAINT `fk_visits_appointment` FOREIGN KEY (`AppointmentID`) REFERENCES `appointments` (`AppointmentID`),
                              CONSTRAINT `fk_visits_creator` FOREIGN KEY (`CreatedByUserID`) REFERENCES `users` (`UserID`),
                              CONSTRAINT `fk_visits_doctor` FOREIGN KEY (`DoctorID`) REFERENCES `doctors` (`DoctorID`),
                              CONSTRAINT `fk_visits_patient` FOREIGN KEY (`PatientID`) REFERENCES `patients` (`PatientID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_021",
                            Description = "Initial schema: vitals",
                            Sql = @"CREATE TABLE IF NOT EXISTS `vitals` (
                              `VitalID` int NOT NULL AUTO_INCREMENT,
                              `VisitID` int NOT NULL,
                              `AppointmentID` int DEFAULT NULL,
                              `BloodPressure` varchar(30) DEFAULT NULL,
                              `Temperature` decimal(5,2) DEFAULT NULL,
                              `Weight` decimal(7,2) DEFAULT NULL,
                              `Pulse` int DEFAULT NULL,
                              `RecordedDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `CreatedByUserID` int DEFAULT NULL,
                              PRIMARY KEY (`VitalID`),
                              KEY `fk_vitals_visit` (`VisitID`),
                              KEY `fk_vitals_appointment` (`AppointmentID`),
                              KEY `fk_vitals_creator` (`CreatedByUserID`),
                              CONSTRAINT `fk_vitals_appointment` FOREIGN KEY (`AppointmentID`) REFERENCES `appointments` (`AppointmentID`),
                              CONSTRAINT `fk_vitals_creator` FOREIGN KEY (`CreatedByUserID`) REFERENCES `users` (`UserID`),
                              CONSTRAINT `fk_vitals_visit` FOREIGN KEY (`VisitID`) REFERENCES `visits` (`VisitID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_022",
                            Description = "Initial schema: bills",
                            Sql = @"CREATE TABLE IF NOT EXISTS `bills` (
                              `BillID` int NOT NULL AUTO_INCREMENT,
                              `VisitID` int NOT NULL,
                              `PaymentStatus` varchar(40) NOT NULL DEFAULT 'Unpaid',
                              `CreatedByUserID` int DEFAULT NULL,
                              `BillDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `TotalAmount` decimal(12,2) NOT NULL DEFAULT '0.00',
                              PRIMARY KEY (`BillID`),
                              KEY `fk_bills_visit` (`VisitID`),
                              KEY `fk_bills_creator` (`CreatedByUserID`),
                              CONSTRAINT `fk_bills_creator` FOREIGN KEY (`CreatedByUserID`) REFERENCES `users` (`UserID`),
                              CONSTRAINT `fk_bills_visit` FOREIGN KEY (`VisitID`) REFERENCES `visits` (`VisitID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_023",
                            Description = "Initial schema: billservices",
                            Sql = @"CREATE TABLE IF NOT EXISTS `billservices` (
                              `BillServiceID` int NOT NULL AUTO_INCREMENT,
                              `BillID` int NOT NULL,
                              `ServiceID` int NOT NULL,
                              `Quantity` decimal(12,3) NOT NULL DEFAULT '1.000',
                              `UnitPrice` decimal(12,2) NOT NULL DEFAULT '0.00',
                              `TotalAmount` decimal(12,2) NOT NULL DEFAULT '0.00',
                              PRIMARY KEY (`BillServiceID`),
                              KEY `fk_billservices_bill` (`BillID`),
                              KEY `fk_billservices_service` (`ServiceID`),
                              CONSTRAINT `fk_billservices_bill` FOREIGN KEY (`BillID`) REFERENCES `bills` (`BillID`),
                              CONSTRAINT `fk_billservices_service` FOREIGN KEY (`ServiceID`) REFERENCES `services` (`ServiceID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_024",
                            Description = "Initial schema: payments",
                            Sql = @"CREATE TABLE IF NOT EXISTS `payments` (
                              `PaymentID` int NOT NULL AUTO_INCREMENT,
                              `BillID` int NOT NULL,
                              `PaymentAmount` decimal(12,2) NOT NULL,
                              `PaymentDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `PaymentMethod` varchar(40) NOT NULL,
                              `CreatedByUserID` int DEFAULT NULL,
                              PRIMARY KEY (`PaymentID`),
                              KEY `fk_payments_bill` (`BillID`),
                              KEY `fk_payments_creator` (`CreatedByUserID`),
                              CONSTRAINT `fk_payments_bill` FOREIGN KEY (`BillID`) REFERENCES `bills` (`BillID`),
                              CONSTRAINT `fk_payments_creator` FOREIGN KEY (`CreatedByUserID`) REFERENCES `users` (`UserID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                                                new DatabaseMigration
                        {
                            Version = "20261119_PAYMENT_001",
                            Description = "Add DebitAccountID to payments for selected COA account",
                            Sql = @"
                                ALTER TABLE `payments`
                                ADD COLUMN `DebitAccountID` INT NULL;
                            "
                        },
                                                new DatabaseMigration
{
    Version = "20261119_COA_001",
    Description = "Create Chart of Accounts Level 1",
    Sql = @"
        CREATE TABLE IF NOT EXISTS tbl_coa_level_1 (
            id INT NOT NULL AUTO_INCREMENT,
            name VARCHAR(150) NOT NULL,
            code INT DEFAULT NULL,
            category_code VARCHAR(50) NOT NULL,
            PRIMARY KEY (id)
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_general_ci;
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_002",
    Description = "Create Chart of Accounts Level 2",
    Sql = @"
        CREATE TABLE IF NOT EXISTS tbl_coa_level_2 (
            id INT NOT NULL AUTO_INCREMENT,
            name VARCHAR(50) NOT NULL,
            code INT NOT NULL,
            main_id INT NOT NULL,
            SyncStatus TINYINT NOT NULL DEFAULT 0,
            PRIMARY KEY (id)
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_general_ci;
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_003",
    Description = "Create Chart of Accounts Level 3",
    Sql = @"
        CREATE TABLE IF NOT EXISTS tbl_coa_level_3 (
            id INT NOT NULL AUTO_INCREMENT,
            name VARCHAR(50) NOT NULL,
            code INT NOT NULL,
            main_id INT NOT NULL,
            SyncStatus TINYINT NOT NULL DEFAULT 0,
            PRIMARY KEY (id)
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_general_ci;
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_004",
    Description = "Create Chart of Accounts Level 4",
    Sql = @"
        CREATE TABLE IF NOT EXISTS tbl_coa_level_4 (
            id INT NOT NULL AUTO_INCREMENT,
            name VARCHAR(50) NOT NULL,
            code INT NOT NULL,
            main_id INT NOT NULL,
            debit DECIMAL(20,3) DEFAULT 0.000,
            credit DECIMAL(20,3) DEFAULT 0.000,
            date DATETIME DEFAULT NULL,
            SyncStatus TINYINT NOT NULL DEFAULT 0,
            PRIMARY KEY (id)
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_general_ci;
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_005",
    Description = "Create default account configuration",
    Sql = @"
        CREATE TABLE IF NOT EXISTS tbl_coa_config (
            id INT NOT NULL AUTO_INCREMENT,
            account_id INT DEFAULT NULL,
            category VARCHAR(150) NOT NULL,
            PRIMARY KEY (id),
            UNIQUE KEY category (category)
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_general_ci;
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_006",
    Description = "Create accounting transaction table",
    Sql = @"
        CREATE TABLE IF NOT EXISTS tbl_transaction (
            id INT NOT NULL AUTO_INCREMENT,
            date DATE DEFAULT NULL,
            account_id INT DEFAULT NULL,
            debit DECIMAL(20,4) DEFAULT NULL,
            credit DECIMAL(20,4) DEFAULT NULL,
            transaction_id INT NOT NULL DEFAULT 0,
            hum_id INT DEFAULT 0,
            type VARCHAR(200) DEFAULT NULL,
            t_type VARCHAR(200) DEFAULT NULL,
            description VARCHAR(200) DEFAULT NULL,
            created_by INT DEFAULT NULL,
            created_date DATE DEFAULT NULL,
            modified_by INT DEFAULT NULL,
            modified_date DATE DEFAULT NULL,
            state INT DEFAULT NULL,
            voucher_no VARCHAR(50) DEFAULT '',
            GlobalId VARCHAR(36) NOT NULL DEFAULT '0',
            DeviceId VARCHAR(50) DEFAULT NULL,
            LastModified DATETIME DEFAULT CURRENT_TIMESTAMP,
            SyncStatus TINYINT NOT NULL DEFAULT 0,
            project_id INT NOT NULL DEFAULT 0,
            PRIMARY KEY (id)
        ) ENGINE=InnoDB
          DEFAULT CHARSET=utf8mb4
          COLLATE=utf8mb4_general_ci;
    "
},
new DatabaseMigration
{
    Version = "20261119_COA_007",
    Description = "Initialize Assets account",
    Sql = @"
        INSERT INTO tbl_coa_level_1
            (name, code, category_code)
        SELECT 'Assets', 1, 'ASSET'
        WHERE NOT EXISTS (
            SELECT 1 FROM tbl_coa_level_1
            WHERE code = 1
        );
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_008",
    Description = "Initialize Current Assets",
    Sql = @"
        INSERT INTO tbl_coa_level_2
            (name, code, main_id)
        SELECT 'Current Assets', 11, p.id
        FROM tbl_coa_level_1 p
        WHERE p.code = 1
          AND NOT EXISTS (
              SELECT 1 FROM tbl_coa_level_2
              WHERE code = 11
          );
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_009",
    Description = "Initialize Cash and Cash Equivalents",
    Sql = @"
        INSERT INTO tbl_coa_level_3
            (name, code, main_id)
        SELECT 'Cash & Cash Equivalents', 1102, p.id
        FROM tbl_coa_level_2 p
        WHERE p.code = 11
          AND NOT EXISTS (
              SELECT 1 FROM tbl_coa_level_3
              WHERE code = 1102
          );
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_010",
    Description = "Initialize Cash On Hand ledger",
    Sql = @"
        INSERT INTO tbl_coa_level_4
            (name, code, main_id, debit, credit, date)
        SELECT 'Cash On Hand', 1102001, p.id,
               0, 0, NOW()
        FROM tbl_coa_level_3 p
        WHERE p.code = 1102
          AND NOT EXISTS (
              SELECT 1 FROM tbl_coa_level_4
              WHERE code = 1102001
          );
    "
},

new DatabaseMigration
{
    Version = "20261119_COA_011",
    Description = "Configure default Cash account",
    Sql = @"
        INSERT INTO tbl_coa_config
            (account_id, category)
        SELECT id, 'Default Account For Cash'
        FROM tbl_coa_level_4
        WHERE code = 1102001
          AND name = 'Cash On Hand'
          AND NOT EXISTS (
              SELECT 1 FROM tbl_coa_config
              WHERE category = 'Default Account For Cash'
          );
    "
},
                                                                      new DatabaseMigration
{
    Version = "20261119_PAYMENT_002",
    Description = "Backfill missing Cash payment account IDs",
    Sql = @"
        UPDATE payments p

        INNER JOIN tbl_coa_config cfg
            ON cfg.category = 'Default Account For Cash'

        INNER JOIN tbl_coa_level_4 coa
            ON coa.id = cfg.account_id

        SET p.DebitAccountID = coa.id

        WHERE p.PaymentMethod = 'Cash'
          AND p.DebitAccountID IS NULL;
    "
},
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_025",
                            Description = "Initial schema: invoices",
                            Sql = @"CREATE TABLE IF NOT EXISTS `invoices` (
                              `InvoiceID` int NOT NULL AUTO_INCREMENT,
                              `BillID` int DEFAULT NULL,
                              `InvoiceDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `TotalAmount` decimal(12,2) NOT NULL DEFAULT '0.00',
                              `InvoiceStatus` varchar(40) NOT NULL DEFAULT 'Open',
                              PRIMARY KEY (`InvoiceID`),
                              KEY `fk_invoices_bill` (`BillID`),
                              CONSTRAINT `fk_invoices_bill` FOREIGN KEY (`BillID`) REFERENCES `bills` (`BillID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_027",
                            Description = "Initial schema: prescriptions",
                            Sql = @"CREATE TABLE IF NOT EXISTS `prescriptions` (
                              `PrescriptionID` int NOT NULL AUTO_INCREMENT,
                              `VisitID` int NOT NULL,
                              `PrescriptionDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `PrescriptionNotes` text,
                              `PrescriptionStatus` varchar(40) DEFAULT NULL,
                              `Prescriptiontype` varchar(40) DEFAULT NULL,
                              PRIMARY KEY (`PrescriptionID`),
                              KEY `fk_prescriptions_visit` (`VisitID`),
                              CONSTRAINT `fk_prescriptions_visit` FOREIGN KEY (`VisitID`) REFERENCES `visits` (`VisitID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration

                        {
                            Version = "20261028_BASE_026",
                            Description = "Alter table prescriptions add BillID",
                            Sql = @"ALTER TABLE `prescriptions` ADD COLUMN `BillID` int DEFAULT NULL;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261111_001",
                            Description = "Update missing Prescription BillID for visits with one bill",
                            Sql = @"
                                UPDATE Prescriptions P
                                INNER JOIN
                                (
                                    SELECT
                                        VisitID,
                                        MIN(BillID) AS BillID
                                    FROM Bills
                                    GROUP BY VisitID
                                    HAVING COUNT(*) = 1
                                ) B ON P.VisitID = B.VisitID
                                SET P.BillID = B.BillID
                                WHERE P.BillID IS NULL;
                            "
                        },new DatabaseMigration
                        {
                            Version = "20261111_002",
                            Description = "Fix missing Prescription BillID for single-bill visits",
                            Sql = @"
                                UPDATE Prescriptions P
                                INNER JOIN
                                (
                                    SELECT
                                        VisitID,
                                        MIN(BillID) AS BillID
                                    FROM Bills
                                    GROUP BY VisitID
                                    HAVING COUNT(*) = 1
                                ) B ON P.VisitID = B.VisitID
                                SET P.BillID = B.BillID
                                WHERE P.BillID IS NULL;
                            "
                        },
                      new DatabaseMigration
                        {
                            Version = "20261111_003",
                            Description = "Update missing Prescription BillID for visits with one bill",
                            Sql = @"
                                UPDATE Prescriptions P
                                INNER JOIN
                                (
                                    SELECT
                                        VisitID,
                                        MIN(BillID) AS BillID
                                    FROM Bills
                                    GROUP BY VisitID
                                    HAVING COUNT(*) = 1
                                ) B ON P.VisitID = B.VisitID
                                SET P.BillID = B.BillID
                                WHERE P.BillID IS NULL;
                            "
                       },
                      new DatabaseMigration
                        {
                            Version = "20261015_BASE_028",
                            Description = "Initial schema: prescriptiondetails",
                            Sql = @"CREATE TABLE IF NOT EXISTS `prescriptiondetails` (
                              `PrescriptionDetailID` int NOT NULL AUTO_INCREMENT,
                              `PrescriptionID` int NOT NULL,
                              `MedicineID` int DEFAULT NULL,
                              `Quantity` decimal(12,3) NOT NULL DEFAULT '0.000',
                              `Dosage` varchar(150) DEFAULT NULL,
                              `Instructions` text,
                              `SavedMedicineName` varchar(200) DEFAULT NULL,
                              `SavedMedicinePrice` decimal(12,2) DEFAULT NULL,
                              `Frequency` varchar(150) DEFAULT NULL,
                              `DiscountAmount` decimal(12,2) NOT NULL DEFAULT '0.00',
                              PRIMARY KEY (`PrescriptionDetailID`),
                              KEY `fk_prescriptiondetails_master` (`PrescriptionID`),
                              KEY `fk_prescriptiondetails_medicine` (`MedicineID`),
                              CONSTRAINT `fk_prescriptiondetails_master` FOREIGN KEY (`PrescriptionID`) REFERENCES `prescriptions` (`PrescriptionID`),
                              CONSTRAINT `fk_prescriptiondetails_medicine` FOREIGN KEY (`MedicineID`) REFERENCES `medicines` (`MedicineID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                       },
                      new DatabaseMigration
                      {
                            Version = "20261019_ERP_034",
                            Description = "Create tbl_items",
                            Sql = @"
                        CREATE TABLE IF NOT EXISTS `tbl_items` (
	                                            `id` INT(10) NOT NULL AUTO_INCREMENT,
	                                            `code` VARCHAR(50) NOT NULL DEFAULT '0' COLLATE 'utf8mb4_general_ci',
	                                            `type` VARCHAR(50) NOT NULL DEFAULT '0' COLLATE 'utf8mb4_general_ci',
	                                            `warehouse_id` INT(10) NOT NULL DEFAULT '0',
	                                            `name` VARCHAR(500) NOT NULL DEFAULT '0' COLLATE 'utf8mb4_general_ci',
	                                            `unit_id` INT(10) NOT NULL DEFAULT '0',
	                                            `barcode` VARCHAR(70) NOT NULL DEFAULT '0' COLLATE 'utf8mb4_general_ci',
	                                            `cost_price` DECIMAL(20,4) NOT NULL DEFAULT '0.000',
	                                            `cogs_account_id` INT(10) NOT NULL DEFAULT '0',
	                                            `vendor_id` INT(10) NOT NULL DEFAULT '0',
	                                            `sales_price` DECIMAL(20,4) NOT NULL DEFAULT '0.000',
	                                            `tax_code_id` INT(10) NOT NULL DEFAULT '0',
	                                            `income_account_id` INT(10) NOT NULL DEFAULT '0',
	                                            `asset_account_id` INT(10) NOT NULL DEFAULT '0',
	                                            `min_amount` DECIMAL(20,4) NOT NULL DEFAULT '0.000',
	                                            `max_amount` DECIMAL(20,4) NOT NULL DEFAULT '0.000',
	                                            `on_hand` DECIMAL(20,4) NOT NULL DEFAULT '0.000',
	                                            `total_value` DECIMAL(20,6) NOT NULL DEFAULT '0.000000',
	                                            `date` DATE NOT NULL,
	                                            `img` BLOB NULL DEFAULT NULL,
                                                `ItemImg` LONGBLOB NULL DEFAULT NULL,
	                                            `active` INT(10) NOT NULL DEFAULT '0',
	                                            `method` VARCHAR(50) NOT NULL DEFAULT '0' COLLATE 'utf8mb4_general_ci',
	                                            `state` INT(10) NOT NULL DEFAULT '0',
	                                            `created_By` INT(10) NOT NULL DEFAULT '0',
	                                            `created_date` DATE NOT NULL,
	                                            `deleted_by` INT(10) NOT NULL DEFAULT '0',
	                                            `category_id` INT(10) NULL DEFAULT NULL,
	                                            `posItem` INT(10) NULL DEFAULT NULL,
                                                `item_type` VARCHAR(50) NOT NULL DEFAULT '0' COLLATE 'utf8mb4_general_ci',
                        `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                          `DeviceId` varchar(50) DEFAULT NULL,
                          `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                          `SyncStatus` tinyint NOT NULL DEFAULT 0,
	                                            PRIMARY KEY (`id`) USING BTREE
                                            )
                                            COLLATE='utf8mb4_general_ci' ENGINE=InnoDB ;
                            "
                      },
                      new DatabaseMigration
                      {
                            Version = "20261022_CLINIC_00053",
                            Description = "Link prescriptiondetails MedicineID to tbl_items",
                            Sql = @"
                                ALTER TABLE prescriptiondetails
                                    DROP FOREIGN KEY fk_prescriptiondetails_medicine;

                                ALTER TABLE prescriptiondetails
                                    DROP INDEX fk_prescriptiondetails_medicine;

                                ALTER TABLE prescriptiondetails
                                    ADD CONSTRAINT fk_prescriptiondetails_item
                                    FOREIGN KEY (MedicineID)
                                    REFERENCES tbl_items(id);
                            "
                      },

                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_029",
                            Description = "Initial schema: inventorytransactions",
                            Sql = @"CREATE TABLE IF NOT EXISTS `inventorytransactions` (
                              `InventoryTransactionID` int NOT NULL AUTO_INCREMENT,
                              `MedicineID` int NOT NULL,
                              `QuantityChange` decimal(14,3) NOT NULL,
                              `ReferenceID` int DEFAULT NULL,
                              `TransactionDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `UserID` int DEFAULT NULL,
                              PRIMARY KEY (`InventoryTransactionID`),
                              KEY `fk_inventory_medicine` (`MedicineID`),
                              KEY `fk_inventory_user` (`UserID`),
                              CONSTRAINT `fk_inventory_medicine` FOREIGN KEY (`MedicineID`) REFERENCES `medicines` (`MedicineID`),
                              CONSTRAINT `fk_inventory_user` FOREIGN KEY (`UserID`) REFERENCES `users` (`UserID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },
                         new DatabaseMigration
                        {
                            Version = "20261013_001",
                            Description = "Create laboratory tests table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS laboratorytests
                                (
                                    TestID INT AUTO_INCREMENT PRIMARY KEY,
                                    TestName VARCHAR(200) NOT NULL,
                                    TestPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
                                    IsActive TINYINT(1) NOT NULL DEFAULT 1
                                ) ENGINE=InnoDB;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_LAB_001",
                            Description = "Create laboratory requests table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS labrequests
                                (
                                    LabRequestID INT NOT NULL AUTO_INCREMENT,
                                    VisitID INT NOT NULL,
                                    TestID INT NOT NULL,
                                    RequestedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                    Status VARCHAR(30) NOT NULL DEFAULT 'Ordered',
                                    ResultValue TEXT NULL,
                                    ResultNotes TEXT NULL,
                                    ResultedAt DATETIME NULL,

                                    PRIMARY KEY (LabRequestID),

                                    INDEX IX_LabRequests_Visit (VisitID),
                                    INDEX IX_LabRequests_Test (TestID),
                                    INDEX IX_LabRequests_Status (Status),

                                    CONSTRAINT FK_LabRequests_Visit
                                        FOREIGN KEY (VisitID)
                                        REFERENCES visits(VisitID),

                                    CONSTRAINT FK_LabRequests_Test
                                        FOREIGN KEY (TestID)
                                        REFERENCES laboratorytests(TestID)

                                ) ENGINE=InnoDB;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261118_ATT_001",
                            Description = "Create attendance settings table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS tbl_setting_attendance
                                (
                                    id INT NOT NULL AUTO_INCREMENT,
                                    date DATE NULL DEFAULT NULL,
                                    day VARCHAR(150) COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
                                    timein TIME NULL DEFAULT NULL,
                                    timeout TIME NULL DEFAULT NULL,
                                    state INT NULL DEFAULT NULL,

                                    PRIMARY KEY (id)

                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261118_ATT_002",
                            Description = "Create attendance deduction configuration table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS tbl_setting_deduction_config
                                (
                                    id INT NOT NULL AUTO_INCREMENT,
                                    latearrivaldeduction DECIMAL(20,2) NULL DEFAULT NULL,
                                    delaytime TIME NULL DEFAULT NULL,

                                    PRIMARY KEY (id)

                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;"
                        },

                        // Attendance defaults for installations without configured settings.
                        // Do not overwrite an administrator's existing active configuration.
                        new DatabaseMigration
                        {
                            Version = "20261118_ATT_003",
                            Description = "Seed default attendance schedule when no active schedule exists",
                            Sql = @"
                                INSERT INTO tbl_setting_attendance
                                    (`date`, `day`, `timein`, `timeout`, `state`)
                                SELECT '2000-01-01', 'All', '08:00:00', '18:00:00', 1
                                WHERE NOT EXISTS
                                (SELECT 1 FROM tbl_setting_attendance WHERE `state` = 1);"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261118_ATT_004",
                            Description = "Seed zero late-arrival deduction if configuration is missing",
                            Sql = @"
                                INSERT INTO tbl_setting_deduction_config
                                    (`latearrivaldeduction`, `delaytime`)
                                SELECT 0.00, '08:00:00'
                                WHERE NOT EXISTS
                                (SELECT 1 FROM tbl_setting_deduction_config);"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_001",
                            Description = "Initial reference data: appointmenttypes",
                            Sql = @"INSERT IGNORE INTO `appointmenttypes` (`AppointmentTypeID`, `AppointmentTypeName`, `Description`) VALUES
	                        (1, 'Consultation', 'Standard doctor consultation'),
	                        (2, 'Follow-up', 'Review after consultation'),
	                        (3, 'Emergency', 'Urgent assessment');"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_002",
                            Description = "Initial reference data: bloodtypes",
                            Sql = @"INSERT IGNORE INTO `bloodtypes` (`BloodTypeID`, `BloodTypeName`) VALUES
	                        (1, 'O+'),
	                        (2, 'O-'),
	                        (3, 'A+'),
	                        (4, 'A-'),
	                        (5, 'B+'),
	                        (6, 'B-'),
	                        (7, 'AB+'),
	                        (8, 'AB-');"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_003",
                            Description = "Initial reference data: countries",
                            Sql = @"INSERT IGNORE INTO `countries` (`CountryID`, `CountryName`) VALUES
	                        (1, 'Afghanistan'),
	                        (2, 'Albania'),
	                        (3, 'Algeria'),
	                        (4, 'Andorra'),
	                        (5, 'Angola'),
	                        (6, 'Antigua and Barbuda'),
	                        (7, 'Argentina'),
	                        (8, 'Armenia'),
	                        (9, 'Australia'),
	                        (10, 'Austria'),
	                        (11, 'Azerbaijan'),
	                        (12, 'Bahamas'),
	                        (13, 'Bahrain'),
	                        (14, 'Bangladesh'),
	                        (15, 'Barbados'),
	                        (16, 'Belarus'),
	                        (17, 'Belgium'),
	                        (18, 'Belize'),
	                        (19, 'Benin'),
	                        (20, 'Bhutan'),
	                        (21, 'Bolivia'),
	                        (22, 'Bosnia and Herzegovina'),
	                        (23, 'Botswana'),
	                        (24, 'Brazil'),
	                        (25, 'Brunei'),
	                        (26, 'Bulgaria'),
	                        (27, 'Burkina Faso'),
	                        (28, 'Burundi'),
	                        (29, 'Cabo Verde'),
	                        (30, 'Cambodia'),
	                        (31, 'Cameroon'),
	                        (32, 'Canada'),
	                        (33, 'Central African Republic'),
	                        (34, 'Chad'),
	                        (35, 'Chile'),
	                        (36, 'China'),
	                        (37, 'Colombia'),
	                        (38, 'Comoros'),
	                        (39, 'Congo'),
	                        (40, 'Costa Rica'),
	                        (41, 'Croatia'),
	                        (42, 'Cuba'),
	                        (43, 'Cyprus'),
	                        (44, 'Czechia'),
	                        (45, 'Denmark'),
	                        (46, 'Djibouti'),
	                        (47, 'Dominica'),
	                        (48, 'Dominican Republic'),
	                        (49, 'Ecuador'),
	                        (50, 'Egypt'),
	                        (51, 'El Salvador'),
	                        (52, 'Equatorial Guinea'),
	                        (53, 'Eritrea'),
	                        (54, 'Estonia'),
	                        (55, 'Eswatini'),
	                        (56, 'Ethiopia'),
	                        (57, 'Fiji'),
	                        (58, 'Finland'),
	                        (59, 'France'),
	                        (60, 'Gabon'),
	                        (61, 'Gambia'),
	                        (62, 'Georgia'),
	                        (63, 'Germany'),
	                        (64, 'Ghana'),
	                        (65, 'Greece'),
	                        (66, 'Grenada'),
	                        (67, 'Guatemala'),
	                        (68, 'Guinea'),
	                        (69, 'Guinea-Bissau'),
	                        (70, 'Guyana'),
	                        (71, 'Haiti'),
	                        (72, 'Honduras'),
	                        (73, 'Hungary'),
	                        (74, 'Iceland'),
	                        (75, 'India'),
	                        (76, 'Indonesia'),
	                        (77, 'Iran'),
	                        (78, 'Iraq'),
	                        (79, 'Ireland'),
	                        (80, 'Israel'),
	                        (81, 'Italy'),
	                        (82, 'Jamaica'),
	                        (83, 'Japan'),
	                        (84, 'Jordan'),
	                        (85, 'Kazakhstan'),
	                        (86, 'Kenya'),
	                        (87, 'Kiribati'),
	                        (88, 'Kuwait'),
	                        (89, 'Kyrgyzstan'),
	                        (90, 'Laos'),
	                        (91, 'Latvia'),
	                        (92, 'Lebanon'),
	                        (93, 'Lesotho'),
	                        (94, 'Liberia'),
	                        (95, 'Libya'),
	                        (96, 'Liechtenstein'),
	                        (97, 'Lithuania'),
	                        (98, 'Luxembourg'),
	                        (99, 'Madagascar'),
	                        (100, 'Malawi'),
	                        (101, 'Malaysia'),
	                        (102, 'Maldives'),
	                        (103, 'Mali'),
	                        (104, 'Malta'),
	                        (105, 'Marshall Islands'),
	                        (106, 'Mauritania'),
	                        (107, 'Mauritius'),
	                        (108, 'Mexico'),
	                        (109, 'Micronesia'),
	                        (110, 'Moldova'),
	                        (111, 'Monaco'),
	                        (112, 'Mongolia'),
	                        (113, 'Montenegro'),
	                        (114, 'Morocco'),
	                        (115, 'Mozambique'),
	                        (116, 'Myanmar'),
	                        (117, 'Namibia'),
	                        (118, 'Nauru'),
	                        (119, 'Nepal'),
	                        (120, 'Netherlands'),
	                        (121, 'New Zealand'),
	                        (122, 'Nicaragua'),
	                        (123, 'Niger'),
	                        (124, 'Nigeria'),
	                        (125, 'North Korea'),
	                        (126, 'North Macedonia'),
	                        (127, 'Norway'),
	                        (128, 'Oman'),
	                        (129, 'Pakistan'),
	                        (130, 'Palau'),
	                        (131, 'Palestine'),
	                        (132, 'Panama'),
	                        (133, 'Papua New Guinea'),
	                        (134, 'Paraguay'),
	                        (135, 'Peru'),
	                        (136, 'Philippines'),
	                        (137, 'Poland'),
	                        (138, 'Portugal'),
	                        (139, 'Qatar'),
	                        (140, 'Romania'),
	                        (141, 'Russia'),
	                        (142, 'Rwanda'),
	                        (143, 'Saint Kitts and Nevis'),
	                        (144, 'Saint Lucia'),
	                        (145, 'Saint Vincent and the Grenadines'),
	                        (146, 'Samoa'),
	                        (147, 'San Marino'),
	                        (148, 'Sao Tome and Principe'),
	                        (149, 'Saudi Arabia'),
	                        (150, 'Senegal'),
	                        (151, 'Serbia'),
	                        (152, 'Seychelles'),
	                        (153, 'Sierra Leone'),
	                        (154, 'Singapore'),
	                        (155, 'Slovakia'),
	                        (156, 'Slovenia'),
	                        (157, 'Solomon Islands'),
	                        (158, 'Somalia'),
	                        (159, 'South Africa'),
	                        (160, 'South Korea'),
	                        (161, 'South Sudan'),
	                        (162, 'Spain'),
	                        (163, 'Sri Lanka'),
	                        (164, 'Sudan'),
	                        (165, 'Suriname'),
	                        (166, 'Sweden'),
	                        (167, 'Switzerland'),
	                        (168, 'Syria'),
	                        (169, 'Taiwan'),
	                        (170, 'Tajikistan'),
	                        (171, 'Tanzania'),
	                        (172, 'Thailand'),
	                        (173, 'Togo'),
	                        (174, 'Tonga'),
	                        (175, 'Trinidad and Tobago'),
	                        (176, 'Tunisia'),
	                        (177, 'Turkey'),
	                        (178, 'Turkmenistan'),
	                        (179, 'Tuvalu'),
	                        (180, 'Uganda'),
	                        (181, 'Ukraine'),
	                        (182, 'United Arab Emirates'),
	                        (183, 'United Kingdom'),
	                        (184, 'United States'),
	                        (185, 'Uruguay'),
	                        (186, 'Uzbekistan'),
	                        (187, 'Vanuatu'),
	                        (188, 'Vatican City'),
	                        (189, 'Venezuela'),
	                        (190, 'Vietnam'),
	                        (191, 'Yemen'),
	                        (192, 'Zambia'),
	                        (193, 'Zimbabwe');"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_004",
                            Description = "Initial reference data: days",
                            Sql = @"INSERT IGNORE INTO `days` (`DayID`, `DayName`) VALUES
	                        (1, 'Saturday'),
	                        (2, 'Sunday'),
	                        (3, 'Monday'),
	                        (4, 'Tuesday'),
	                        (5, 'Wednesday'),
	                        (6, 'Thursday'),
	                        (7, 'Friday');"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_005",
                            Description = "Initial reference data: discounts",
                            Sql = @"INSERT IGNORE INTO `discounts` (`DiscountID`, `DiscountName`, `DiscountPercentage`, `IsActive`) VALUES
	                        (1, 'Senior Citizen', 10.00, 1),
	                        (2, 'Staff Benefit', 15.00, 1),
	                        (3, 'Promotional', 5.00, 1);"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_006",
                            Description = "Initial reference data: roles",
                            Sql = @"INSERT IGNORE INTO `roles` (`RoleID`, `RoleName`) VALUES
	                        (1, 'Administrator'),
	                        (2, 'Doctor'),
	                        (3, 'Nurse'),
	                        (4, 'Receptionist'),
	                        (5, 'Staff'),
	                        (6, 'Pharmacist'),
	                        (7, 'Cashier');"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_007",
                            Description = "Initial reference data: specializations",
                            Sql = @"INSERT IGNORE INTO `specializations` (`SpecializationID`, `SpecializationName`) VALUES
	                        (1, 'General Medicine'),
	                        (2, 'Cardiology'),
	                        (3, 'Pediatrics'),
	                        (4, 'Dermatology'),
	                        (5, 'Orthopedics');"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_SEED_008",
                            Description = "Initial reference data: tbl_country",
                            Sql = @"INSERT IGNORE INTO `tbl_country` (`CountryID`, `CountryName`) VALUES
	                        (1, 'Afghanistan'),
	                        (2, 'Albania'),
	                        (3, 'Algeria'),
	                        (4, 'Andorra'),
	                        (5, 'Angola'),
	                        (6, 'Antigua and Barbuda'),
	                        (7, 'Argentina'),
	                        (8, 'Armenia'),
	                        (9, 'Australia'),
	                        (10, 'Austria'),
	                        (11, 'Azerbaijan'),
	                        (12, 'Bahamas'),
	                        (13, 'Bahrain'),
	                        (14, 'Bangladesh'),
	                        (15, 'Barbados'),
	                        (16, 'Belarus'),
	                        (17, 'Belgium'),
	                        (18, 'Belize'),
	                        (19, 'Benin'),
	                        (20, 'Bhutan'),
	                        (21, 'Bolivia'),
	                        (22, 'Bosnia and Herzegovina'),
	                        (23, 'Botswana'),
	                        (24, 'Brazil'),
	                        (25, 'Brunei'),
	                        (26, 'Bulgaria'),
	                        (27, 'Burkina Faso'),
	                        (28, 'Burundi'),
	                        (29, 'Cabo Verde'),
	                        (30, 'Cambodia'),
	                        (31, 'Cameroon'),
	                        (32, 'Canada'),
	                        (33, 'Central African Republic'),
	                        (34, 'Chad'),
	                        (35, 'Chile'),
	                        (36, 'China'),
	                        (37, 'Colombia'),
	                        (38, 'Comoros'),
	                        (39, 'Congo'),
	                        (40, 'Costa Rica'),
	                        (41, 'Croatia'),
	                        (42, 'Cuba'),
	                        (43, 'Cyprus'),
	                        (44, 'Czechia'),
	                        (45, 'Denmark'),
	                        (46, 'Djibouti'),
	                        (47, 'Dominica'),
	                        (48, 'Dominican Republic'),
	                        (49, 'Ecuador'),
	                        (50, 'Egypt'),
	                        (51, 'El Salvador'),
	                        (52, 'Equatorial Guinea'),
	                        (53, 'Eritrea'),
	                        (54, 'Estonia'),
	                        (55, 'Eswatini'),
	                        (56, 'Ethiopia'),
	                        (57, 'Fiji'),
	                        (58, 'Finland'),
	                        (59, 'France'),
	                        (60, 'Gabon'),
	                        (61, 'Gambia'),
	                        (62, 'Georgia'),
	                        (63, 'Germany'),
	                        (64, 'Ghana'),
	                        (65, 'Greece'),
	                        (66, 'Grenada'),
	                        (67, 'Guatemala'),
	                        (68, 'Guinea'),
	                        (69, 'Guinea-Bissau'),
	                        (70, 'Guyana'),
	                        (71, 'Haiti'),
	                        (72, 'Honduras'),
	                        (73, 'Hungary'),
	                        (74, 'Iceland'),
	                        (75, 'India'),
	                        (76, 'Indonesia'),
	                        (77, 'Iran'),
	                        (78, 'Iraq'),
	                        (79, 'Ireland'),
	                        (80, 'Israel'),
	                        (81, 'Italy'),
	                        (82, 'Jamaica'),
	                        (83, 'Japan'),
	                        (84, 'Jordan'),
	                        (85, 'Kazakhstan'),
	                        (86, 'Kenya'),
	                        (87, 'Kiribati'),
	                        (88, 'Kuwait'),
	                        (89, 'Kyrgyzstan'),
	                        (90, 'Laos'),
	                        (91, 'Latvia'),
	                        (92, 'Lebanon'),
	                        (93, 'Lesotho'),
	                        (94, 'Liberia'),
	                        (95, 'Libya'),
	                        (96, 'Liechtenstein'),
	                        (97, 'Lithuania'),
	                        (98, 'Luxembourg'),
	                        (99, 'Madagascar'),
	                        (100, 'Malawi'),
	                        (101, 'Malaysia'),
	                        (102, 'Maldives'),
	                        (103, 'Mali'),
	                        (104, 'Malta'),
	                        (105, 'Marshall Islands'),
	                        (106, 'Mauritania'),
	                        (107, 'Mauritius'),
	                        (108, 'Mexico'),
	                        (109, 'Micronesia'),
	                        (110, 'Moldova'),
	                        (111, 'Monaco'),
	                        (112, 'Mongolia'),
	                        (113, 'Montenegro'),
	                        (114, 'Morocco'),
	                        (115, 'Mozambique'),
	                        (116, 'Myanmar'),
	                        (117, 'Namibia'),
	                        (118, 'Nauru'),
	                        (119, 'Nepal'),
	                        (120, 'Netherlands'),
	                        (121, 'New Zealand'),
	                        (122, 'Nicaragua'),
	                        (123, 'Niger'),
	                        (124, 'Nigeria'),
	                        (125, 'North Korea'),
	                        (126, 'North Macedonia'),
	                        (127, 'Norway'),
	                        (128, 'Oman'),
	                        (129, 'Pakistan'),
	                        (130, 'Palau'),
	                        (131, 'Palestine'),
	                        (132, 'Panama'),
	                        (133, 'Papua New Guinea'),
	                        (134, 'Paraguay'),
	                        (135, 'Peru'),
	                        (136, 'Philippines'),
	                        (137, 'Poland'),
	                        (138, 'Portugal'),
	                        (139, 'Qatar'),
	                        (140, 'Romania'),
	                        (141, 'Russia'),
	                        (142, 'Rwanda'),
	                        (143, 'Saint Kitts and Nevis'),
	                        (144, 'Saint Lucia'),
	                        (145, 'Saint Vincent and the Grenadines'),
	                        (146, 'Samoa'),
	                        (147, 'San Marino'),
	                        (148, 'Sao Tome and Principe'),
	                        (149, 'Saudi Arabia'),
	                        (150, 'Senegal'),
	                        (151, 'Serbia'),
	                        (152, 'Seychelles'),
	                        (153, 'Sierra Leone'),
	                        (154, 'Singapore'),
	                        (155, 'Slovakia'),
	                        (156, 'Slovenia'),
	                        (157, 'Solomon Islands'),
	                        (158, 'Somalia'),
	                        (159, 'South Africa'),
	                        (160, 'South Korea'),
	                        (161, 'South Sudan'),
	                        (162, 'Spain'),
	                        (163, 'Sri Lanka'),
	                        (164, 'Sudan'),
	                        (165, 'Suriname'),
	                        (166, 'Sweden'),
	                        (167, 'Switzerland'),
	                        (168, 'Syria'),
	                        (169, 'Taiwan'),
	                        (170, 'Tajikistan'),
	                        (171, 'Tanzania'),
	                        (172, 'Thailand'),
	                        (173, 'Togo'),
	                        (174, 'Tonga'),
	                        (175, 'Trinidad and Tobago'),
	                        (176, 'Tunisia'),
	                        (177, 'Turkey'),
	                        (178, 'Turkmenistan'),
	                        (179, 'Tuvalu'),
	                        (180, 'Uganda'),
	                        (181, 'Ukraine'),
	                        (182, 'United Arab Emirates'),
	                        (183, 'United Kingdom'),
	                        (184, 'United States'),
	                        (185, 'Uruguay'),
	                        (186, 'Uzbekistan'),
	                        (187, 'Vanuatu'),
	                        (188, 'Vatican City'),
	                        (189, 'Venezuela'),
	                        (190, 'Vietnam'),
	                        (191, 'Yemen'),
	                        (192, 'Zambia'),
	                        (193, 'Zimbabwe');"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_021",
                            Description = "Add BillNumber column to Bills",
                            Sql = @"
                                ALTER TABLE bills
                                ADD COLUMN BillNumber VARCHAR(30) NULL;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_0022",
                            Description = "Create XRayTests and XRayRequests tables",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS xraytests (
                                    XRayTestID INT NOT NULL AUTO_INCREMENT,
                                    TestName VARCHAR(200) NOT NULL,
                                    TestPrice DECIMAL(12,2) NOT NULL DEFAULT 0.00,
                                    IsActive TINYINT(1) NOT NULL DEFAULT 1,
                                    PRIMARY KEY (XRayTestID),
                                    UNIQUE KEY UQ_XRayTests_Name (TestName)
                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_0900_ai_ci;

                                CREATE TABLE IF NOT EXISTS xrayrequests (
                                    XRayRequestID INT NOT NULL AUTO_INCREMENT,
                                    VisitID INT NOT NULL,
                                    XRayTestID INT NOT NULL,
                                    RequestedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                    Status VARCHAR(30) NOT NULL DEFAULT 'Ordered',
                                    ClinicalNotes TEXT,
                                    Findings TEXT,
                                    Impression TEXT,
                                    ImagePath VARCHAR(1000) DEFAULT NULL,
                                    ResultedAt DATETIME DEFAULT NULL,

                                    PRIMARY KEY (XRayRequestID),

                                    KEY IX_XRayRequests_Visit (VisitID),
                                    KEY IX_XRayRequests_Test (XRayTestID),
                                    KEY IX_XRayRequests_Status (Status),

                                    CONSTRAINT FK_XRayRequests_Test
                                        FOREIGN KEY (XRayTestID)
                                        REFERENCES xraytests (XRayTestID),

                                    CONSTRAINT FK_XRayRequests_Visit
                                        FOREIGN KEY (VisitID)
                                        REFERENCES visits (VisitID)

                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_0900_ai_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0024",
                            Description = "Create Chart of Accounts Configuration table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_coa_config` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `account_id` int DEFAULT NULL,
                                    `category` varchar(150)
                                        CHARACTER SET utf8mb4
                                        COLLATE utf8mb4_general_ci NOT NULL UNIQUE,
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0025",
                            Description = "Insert default Chart of Accounts Configuration",
                            Sql = @"
                                INSERT IGNORE INTO `tbl_coa_config`
                                (`id`, `account_id`, `category`)
                                VALUES
                                    (1, 23, 'Consultation Revenue'),
                                    (2, 25, 'COGS'),
                                    (3, 42, 'Default Account For Cash'),
                                    (4, 5, 'Inventory'),
                                    (5, 4, 'Item Damage'),
                                    (6, 42, 'Invoice Payment Cash Method'),
                                    (7, 13, 'Invoice Payment Credit Method'),
                                    (8, 17, 'Vat Output'),
                                    (9, 13, 'Vendor'),
                                    (10, 10, 'Vat Input'),
                                    (11, 42, 'Purchase Payment Cash Method'),
                                    (12, 13, 'Purchase Payment Credit Method'),
                                    (13, 3, 'Opening Balance'),
                                    (14, 22, 'Opening Balance Equity'),
                                    (15, 14, 'Accrued Salaries'),
                                    (16, 16, 'Acroal Leave Salary'),
                                    (17, 28, 'Employee Receivable'),
                                    (18, 8, 'Prepaid Expense Debit Account'),
                                    (19, 12, 'Fixed Asset Credit Account'),
                                    (20, 37, 'PDC Payable'),
                                    (21, 38, 'PDC Payable Return'),
                                    (22, 39, 'PDC Payable Hold'),
                                    (23, 40, 'PDC Payable Cancel'),
                                    (24, 33, 'PDC Receivable'),
                                    (25, 34, 'PDC Receivable Return'),
                                    (26, 35, 'PDC Receivable Hold'),
                                    (27, 36, 'PDC Receivable Cancel'),
                                    (28, 3, 'Patient'),
                                    (29, 2, 'Petty Cash Account'),
                                    (30, 14, 'End of Service Debit'),
                                    (31, 30, 'End of Service Credit'),
                                    (32, 30, 'Leave Salary Debit'),
                                    (33, 30, 'Leave Salary Credit'),
                                    (34, 13, 'Purchase'),
                                    (35, 13, 'PurchaseReturn'),
                                    (36, 43, 'SalesReturn'),
                                    (37, 1, 'Default Account For Bank'),
                                    (38, 1, 'Salaries'),
                                    (39, 31, 'Stock Settlement'),
                                    (40, 47, 'Medicine Revenue'),
                                    (41, 48, 'Service Revenue'),
                                    (42, 1, 'Insurance'),
                                    (43, 46, 'Retention Purchase');
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0027",
                            Description = "Create General Settings table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_general_settings` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `name` varchar(150)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci
                                        NOT NULL DEFAULT '',
                                    `value` int NOT NULL DEFAULT '0',
                                    `description` varchar(150)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci
                                        NOT NULL DEFAULT '',
                                    `status` int DEFAULT '0',
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                            {
                                Version = "20261019_0028",
                                Description = "Insert default General Settings",
                                Sql = @"
                                    INSERT INTO `tbl_general_settings`
                                        (`id`, `name`, `value`, `description`, `status`)
                                    VALUES
                                        (1, 'ALL ITEMS IN SALES', 0, '', 0),
                                        (2, 'ALL ITEMS IN PURCHASE', 0, '', 0),
                                        (3, 'ALLOW ITEM WITHOUT QTY', 0, '', 0),
                                        (4, 'DEFAULT TAX PERCENTAGE', 1, '', 1),
                                        (5, 'PRINT KITCHEN KOT', 0, '', 1),
                                        (6, 'PRINT BILL', 0, '', 1),
                                        (7, 'PROJECT OPTION', 0, '', 0),
                                        (8, 'ENABLE PETTYCASH APPROVAL', 0, '', 0),
                                        (9, 'ENABLE BARCODE', 0, '', 0),
                                        (10, 'ENABLE ITEM SERIAL NO', 0, '', 0),
                                        (11, 'ENABLE ITEM EXPIREDATE', 0, '', 0),
                                        (12, 'FINISHED GOODS SAVE WITHOUT QTY', 0, '', 0),
                                        (13, 'USE PREPAYMENTS (DEPOSITS) FOR SALES ORDERS', 0, '', 0)
                                    ON DUPLICATE KEY UPDATE `id` = `id`;
                                "
                            },
                        new DatabaseMigration
                        {
                            Version = "20261019_0029",
                            Description = "Create Petty Cash Category table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_petty_cash_category` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `name` varchar(200)
                                        CHARACTER SET utf8mb4
                                        COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `description` varchar(500)
                                        CHARACTER SET utf8mb4
                                        COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0031",
                            Description = "Create Bank table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_bank` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `name` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `abb_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `ent_id` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `route_num` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `country_id` int DEFAULT NULL,
                                    `state` int DEFAULT NULL,
                                    `created_by` int DEFAULT NULL,
                                    `created_date` date DEFAULT NULL,
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0030",
                            Description = "Create Vendor Category table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_vendor_category` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `name` varchar(200)
                                        CHARACTER SET utf8mb4
                                        COLLATE utf8mb4_general_ci
                                        NOT NULL DEFAULT '0',
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0026",
                            Description = "Create Company Information table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_company` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `name` varchar(200)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `descriptions` varchar(200)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `phone1` varchar(50)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `phone2` varchar(50)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `gmail` varchar(50)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `mobile_number` varchar(50)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `website` varchar(100)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `address` varchar(100)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `trn_no` varchar(100)
                                        CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                    `country_id` int NOT NULL DEFAULT 0,
                                    `logoComp` longblob,
                                    `stampComp` longblob,
                                    PRIMARY KEY (`id`) USING BTREE
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                       
                        // Paste these entries into your existing List<DatabaseMigration>.
                        // Generated from the supplied ERP createDataBase source.
                        // Schema only; seed data provided separately.
                        // Verify against a test database before production.

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_001",
                            Description = "Create tbl_coa_level_1",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_coa_level_1` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
                                                  `code` int DEFAULT NULL,
                                                  `category_code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_002",
                            Description = "Create tbl_coa_level_2",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_coa_level_2` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
                                                  `code` int NOT NULL,
                                                  `main_id` int NOT NULL,
                                                  `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_003",
                            Description = "Create tbl_coa_level_3",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_coa_level_3` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
                                                  `code` int NOT NULL,
                                                  `main_id` int NOT NULL,
                                                  `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_004",
                            Description = "Create tbl_coa_level_4",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_coa_level_4` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
                                                  `code` int NOT NULL,
                                                  `main_id` int NOT NULL,
                                                  `debit` decimal(20,3) DEFAULT '0.000',
                                                  `credit` decimal(20,3) DEFAULT '0.000',
                                                  `date` datetime DEFAULT NULL,
                                                  `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_005",
                            Description = "Create tbl_cost_center",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_cost_center` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` int DEFAULT NULL,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_006",
                            Description = "Create tbl_sub_cost_center",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_sub_cost_center` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` int DEFAULT NULL,
                                                  `name` varchar(350) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `main_id` int DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_007",
                            Description = "Create tbl_fixed_assets",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_fixed_assets` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `brand` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `category_id` int DEFAULT NULL,
                                                  `model` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `supplier` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `status` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `invoice_number` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `purchase_date` date DEFAULT NULL,
                                                  `end_date` date DEFAULT NULL,
                                                  `depreciation_life` int DEFAULT NULL,
                                                  `purchase_price` decimal(20,6) DEFAULT NULL,
                                                  `debit_account_id` int DEFAULT NULL,
                                                  `credit_account_id` int DEFAULT NULL,
                                                  `expence_account_id` int DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `modified_by` int DEFAULT NULL,
                                                  `modified_date` date DEFAULT NULL,
                                                  `state` int DEFAULT '0',
                                                  `manufacture` int DEFAULT '0',
                                                  `manufactureStatus` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_008",
                            Description = "Create tbl_fixed_assets_category",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_fixed_assets_category` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `category_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
	                                              `assets_account_id` INT(10) NOT NULL DEFAULT '0',
	                                              `depreciation_account_id` INT(10) NOT NULL DEFAULT '0',
	                                              `expence_account_id` INT(10) NOT NULL DEFAULT '0',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_009",
                            Description = "Create tbl_deleted_records",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS tbl_deleted_records (
                                                    id INT AUTO_INCREMENT PRIMARY KEY,
                                                    table_name VARCHAR(100),
                                                    record_data TEXT,
                                                    deleted_by INT,
                                                    deleted_at DATETIME DEFAULT CURRENT_TIMESTAMP
                                                );
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_010",
                            Description = "Create tbl_journal_voucher_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_journal_voucher_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date NOT NULL,
                                                  `debit` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `credit` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `inv_id` int NOT NULL DEFAULT '0',
                                                  `description` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `partner` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '',
                                                  `account_id` int NOT NULL DEFAULT '0',
                                                  `project_id` INT NOT NULL DEFAULT 0, 
                                                  `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                                                  `DeviceId` varchar(50) DEFAULT NULL,
                                                  `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                                                  `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_011",
                            Description = "Create tbl_journal_voucher",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_journal_voucher` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `debit` decimal(20,4) DEFAULT NULL,
                                                  `credit` decimal(20,4) DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `modified_by` int DEFAULT NULL,
                                                  `modified_date` date DEFAULT NULL,
                                                  `state` int DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                 `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                                                  `DeviceId` varchar(50) DEFAULT NULL,
                                                  `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                                                  `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`) USING BTREE

                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0032",
                            Description = "Create Bank Card table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_bank_card` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `bank_id` int DEFAULT NULL,
                                    `account_name` varchar(70) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `account_type` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `account_no` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `swift` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `iban_no` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `branch_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `emirates` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `currency` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `account_manager` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `account_sign` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `account_mob` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `account_id` int DEFAULT NULL,
                                    `state` int DEFAULT NULL,
                                    `created_by` int DEFAULT NULL,
                                    `created_date` date DEFAULT NULL,
                                    `company_ac` int DEFAULT '0',
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0034",
                            Description = "Create Departments table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_departments` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `name` varchar(200)
                                        CHARACTER SET utf8mb4
                                        COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `Department` varchar(100)
                                        CHARACTER SET utf8mb4
                                        COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0035",
                            Description = "Create Position table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_position` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `name` varchar(200)
                                        CHARACTER SET utf8mb4
                                        COLLATE utf8mb4_general_ci DEFAULT NULL,
                                    `department_id` int DEFAULT NULL,
                                    `AnnualLeaveDays` INT DEFAULT 30,
                                    `EOSDaysPerYear` INT DEFAULT 0,
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_0033",
                            Description = "Create Bank Register table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_bank_register` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `bank_id` int DEFAULT NULL,
                                    `created_by` int DEFAULT NULL,
                                    `created_date` date DEFAULT NULL,
                                    PRIMARY KEY (`id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_012",
                            Description = "Create tbl_check_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_check_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `check_id` int DEFAULT NULL,
                                                  `check_no` int DEFAULT NULL,
                                                  `check_date` date DEFAULT NULL,
                                                  `check_type` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `pvc_no` int DEFAULT NULL,
                                                  `check_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `amount` decimal(20,6) DEFAULT NULL,
                                                  `pass_date` date DEFAULT NULL,
                                                  `return_date` date DEFAULT NULL,
                                                  `hold_date` date DEFAULT NULL,
                                                  `cancel_date` date DEFAULT NULL,
                                                  `state` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_013",
                            Description = "Create tbl_payment_voucher_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_payment_voucher_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `payment_id` int DEFAULT NULL,
                                                  `hum_id` int DEFAULT NULL,
                                                  `inv_id` int DEFAULT NULL,
                                                  `inv_code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `total` decimal(20,6) DEFAULT NULL,
                                                  `payment` decimal(20,6) DEFAULT NULL,
                                                  `description` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `voucher_type` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                                  `cost_center_id` int DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                                `DeviceId` varchar(50) DEFAULT NULL,
                              `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                                `SyncStatus` tinyint NOT NULL DEFAULT 0,

                                                  PRIMARY KEY (`id`)

                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_014",
                            Description = "Create tbl_payment_voucher",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_payment_voucher` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `type` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `method` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `amount` decimal(20,4) DEFAULT NULL,
                                                  `debit_account_id` int DEFAULT NULL,
                                                  `debit_cost_center_id` int DEFAULT NULL,
                                                  `description` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `credit_account_id` int DEFAULT NULL,
                                                  `credit_cost_center_id` int DEFAULT NULL,
                                                  `bank_id` int DEFAULT NULL,
                                                  `bank_account_id` int DEFAULT NULL,
                                                  `book_no` int DEFAULT NULL,
                                                  `check_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `check_no` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `check_date` date DEFAULT NULL,
                                                  `trans_date` date DEFAULT NULL,
                                                  `trans_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `trans_ref` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `modified_by` int DEFAULT NULL,
                                                  `modified_date` date DEFAULT NULL,
                                                  `state` int DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,`GlobalId` varchar(36) NOT NULL DEFAULT '0',
                          `DeviceId` varchar(50) DEFAULT NULL,
                          `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                          `SyncStatus` tinyint NOT NULL DEFAULT 0,

                                                  PRIMARY KEY (`id`)

                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },
                      new DatabaseMigration
                        {
                            Version = "20261019_ERP_015",
                            Description = "Create tbl_advance_payment_voucher_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_advance_payment_voucher_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `payment_id` int NOT NULL DEFAULT '0',
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `bank_name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `check_name` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `check_no` int DEFAULT NULL,
                                                  `check_date` date DEFAULT NULL,
                                                  `bank_account_name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `book_no` int DEFAULT NULL,
                                                  `trans_date` date DEFAULT NULL,
                                                  `trans_name` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `trans_ref` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `description` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `amount` decimal(20,6) DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,

                            -- Sync columns (IMPORTANT)
                            `GlobalId` VARCHAR(36) NOT NULL,
                            `DeviceId` VARCHAR(50) DEFAULT NULL,
                            `LastModified` DATETIME DEFAULT CURRENT_TIMESTAMP,
                            `SyncStatus` TINYINT(1) NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_016",
                            Description = "Create tbl_advance_payment_voucher",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_advance_payment_voucher` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `pv_code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `type` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `method` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `amount` decimal(20,4) DEFAULT NULL,
                                                  `debit_account_id` int DEFAULT NULL,
                                                  `debit_cost_center_id` int DEFAULT NULL,
                                                  `description` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `credit_account_id` int DEFAULT NULL,
                                                  `credit_cost_center_id` int DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `modified_by` int DEFAULT NULL,
                                                  `modified_date` date DEFAULT NULL,
                                                  `state` int DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                                                  `DeviceId` varchar(50) DEFAULT '',
                                                  `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                                                  `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_017",
                            Description = "Create tbl_petty_cash_card",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_petty_cash_card` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `name` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `account_id` int DEFAULT NULL,
                                                  `mobile` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `whatsapp_no` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `email` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_018",
                            Description = "Create tbl_petty_cash_submition_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_petty_cash_submition_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `petty_id` int NOT NULL DEFAULT '0',
                                                  `date` date DEFAULT NULL,
                                                  `account_id` int DEFAULT NULL,
                                                  `category` int DEFAULT NULL,
                                                  `cost_center_id` int DEFAULT NULL,
                                                  `amount` decimal(20,6) DEFAULT NULL,
                                                  `vat` decimal(20,6) DEFAULT NULL,
                                                  `total` decimal(20,6) DEFAULT NULL,
                                                  `note` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `state` VARCHAR(50) NULL DEFAULT NULL COLLATE 'utf8mb4_general_ci',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_019",
                            Description = "Create tbl_petty_cash_submition",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_petty_cash_submition` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `amount` decimal(20,6) DEFAULT NULL,
                                                  `total_before_vat` decimal(20,6) DEFAULT NULL,
                                                  `total_vat` decimal(20,6) DEFAULT NULL,
                                                  `net_amount` decimal(20,6) DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_020",
                            Description = "Create tbl_petty_cash_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS tbl_petty_cash_details(
                                                    id int NOT NULL AUTO_INCREMENT,
                                                    petty_cash_id INT NOT NULL,
                                                    entry_date DATE NOT NULL,
                                                    ref_id VARCHAR(100) NULL,
                                                    hum_id INT NOT NULL,
                                                    hum_name VARCHAR(300) NOT NULL DEFAULT '',
                                                    category INT(10) NOT NULL DEFAULT '0',
                                                    cost_center_id INT NOT NULL,
                                                    description TEXT NULL,
                                                    amount DECIMAL(18,2) NOT NULL DEFAULT 0,
                                                    vatP DECIMAL(18,2) NOT NULL DEFAULT 0,
                                                    vat int DEFAULT NULL,
                                                    total DECIMAL(18,2) NOT NULL DEFAULT 0,
                                                    project_id INT(10) NOT NULL DEFAULT '0',
                                                    note TEXT NULL,
                                                    PRIMARY KEY (`id`)
                                                );
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_021",
                            Description = "Create tbl_petty_cash",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS tbl_petty_cash(
                                                    id int NOT NULL AUTO_INCREMENT,
                                                    code VARCHAR(50) NOT NULL,
                                                    voucher_date DATE NOT NULL,
                                                    cash_account_id INT NOT NULL,
                                                    employee_id INT NOT NULL,
                                                    amount decimal(20,6) DEFAULT 0,
                                                    vat decimal(20,6) DEFAULT 0,
                                                    total decimal(20,6) DEFAULT 0,
                                                    notes TEXT NULL,
                                                    created_by INT NULL,
                                                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                                                    project_id INT NOT NULL DEFAULT '0',
                                                    status INT NOT NULL DEFAULT '0',
                                                    PRIMARY KEY (`id`)
                                                );
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_023",
                            Description = "Create tbl_petty_cash_request",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_petty_cash_request` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `request_date` date DEFAULT NULL,
                                                  `request_ref` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Petty_cash_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `amount` decimal(20,6) DEFAULT NULL,
                                                  `description` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `debit_account_id` int DEFAULT NULL,
                                                  `credit_account_id` int DEFAULT NULL,
                                                  `approved_date` date DEFAULT NULL,
                                                  `state` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `pay` decimal(20,6) DEFAULT NULL,
                                                  `change` decimal(20,6) DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_024",
                            Description = "Create tbl_city",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_city` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `country_id` int DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_025",
                            Description = "Create tbl_salary_adjustments",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_salary_adjustments` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `name` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `adjustment_type` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `description` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `amount` decimal(10,6) DEFAULT NULL,
                                                  `date` date DEFAULT NULL,
                                                  `ref_id` int NOT NULL DEFAULT '0',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_026",
                            Description = "Create tbl_attendance_salary",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_attendance_salary` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `emp_code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `absence_days` int DEFAULT NULL,
                                                  `total_absence` decimal(20,6) DEFAULT NULL,
                                                  `delay_minutes` decimal(20,6) DEFAULT NULL,
                                                  `total_delay` decimal(20,6) DEFAULT NULL,
                                                  `total_loan` decimal(20,6) DEFAULT NULL,
                                                  `net_salary` decimal(20,6) DEFAULT NULL,
                                                  `pay` decimal(20,6) DEFAULT NULL,
                                                  `change` decimal(20,6) DEFAULT NULL,
                                                  `ss_no` int DEFAULT '0',
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_027",
                            Description = "Create tbl_attendancesheet",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_attendancesheet` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `attendance_salary_id` int NOT NULL DEFAULT '0',
                                                  `code` int NOT NULL,
                                                  `WorkDate` date NOT NULL,
                                                  `TimeIn` time DEFAULT NULL,
                                                  `TimeOut` time DEFAULT NULL,
                                                  `DayOfWeek` varchar(10) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Status` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Reference` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Ref_Code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_028",
                            Description = "Create tbl_end_of_service",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_end_of_service` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `code` int DEFAULT NULL,
                                                  `name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Reference` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `description` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `debit` decimal(20,6) DEFAULT 0,
                                                  `leave_days` decimal(20,6) DEFAULT 0,
                                                  `credit` decimal(20,6) DEFAULT 0,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_029",
                            Description = "Create tbl_leave_salary",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_leave_salary` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `code` int DEFAULT NULL,
                                                  `name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Reference` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `description` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `debit` decimal(20,6) DEFAULT '0.000000',
                                                  `leave_days` decimal(20,6) DEFAULT NULL,
                                                  `credit` decimal(20,6) DEFAULT '0.000000',
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_030",
                            Description = "Create tbl_employee",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_employee` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` int NOT NULL DEFAULT '0',
                                                  `name` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `city_id` int DEFAULT 0,
                                                  `address` varchar(350) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `phone` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `birth_day` date DEFAULT NULL,
                                                  `Social_Status` varchar(80) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Social_Insurance_Number` varchar(80) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `EmergencyName` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `EmergencyAddress` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `EmergencyPhone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Relation` varchar(80) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `BasicSalary` decimal(10,2) DEFAULT 0,
                                                  `HousingAllowance` decimal(10,2) DEFAULT 0,
                                                  `TransportationAllowance` decimal(10,2) DEFAULT 0,
                                                  `Other` decimal(10,2) DEFAULT 0,
                                                  `bank_id` int DEFAULT 0,
                                                  `Iban_Number` varchar(70) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Bank_account_Number` varchar(70) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `EmiratesIDFileNumber` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `EmiratesIDIssuingAuthority` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `EmiratesIDIssueDate` date DEFAULT NULL,
                                                  `EmiratesIDExpiryDate` date DEFAULT NULL,
                                                  `PassportNumber` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `CountryOfIssue` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `PassportIssueDate` date DEFAULT NULL,
                                                  `PassportExpiryDate` date DEFAULT NULL,
                                                  `WorkContractNumber` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `WorkContractType` varchar(80) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Position_id` int DEFAULT 0,
                                                  `Department_id` int DEFAULT 0,
                                                  `WorkDays` int DEFAULT 0,
                                                  `workinghours` int DEFAULT 0,
                                                  `ContractIssueDate` date DEFAULT NULL,
                                                  `ContractExpiryDate` date DEFAULT NULL,
                                                  `ResidencyFileNumber` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `ResidencyIssuingAuthority` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `ResidencyIssueDate` date DEFAULT NULL,
                                                  `ResidencyExpiryDate` date DEFAULT NULL,
                                                  `account_id` int DEFAULT 0,
                                                  `Accrued_Salaries_id` int DEFAULT 0,
                                                  `Employee_Recivable_id` int DEFAULT 0,
                                                  `Acroal_Leave_Salary_id` int DEFAULT 0,
                                                  `Gratuit_id` int DEFAULT 0,
                                                  `Petty_Cash_id` int DEFAULT 0,
                                                  `active` int NOT NULL DEFAULT '0',
                                                  `state` int NOT NULL DEFAULT '0',
                                                  `sRole` VARCHAR(50) NULL DEFAULT NULL COLLATE 'utf8mb4_general_ci',
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_031",
                            Description = "Create tbl_final_settlement",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_final_settlement` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Date` date DEFAULT NULL,
                                                  `emp_id` int DEFAULT NULL,
                                                  `DateCommencement` date DEFAULT NULL,
                                                  `DateLastWork` date DEFAULT NULL,
                                                  `TotalSalary` decimal(20,2) DEFAULT NULL,
                                                  `OtherAdditions` decimal(20,2) DEFAULT NULL,
                                                  `TotalAdditions` decimal(20,2) DEFAULT NULL,
                                                  `Payments` decimal(20,2) DEFAULT NULL,
                                                  `OtherDeductions` decimal(20,2) DEFAULT NULL,
                                                  `TotalDeductions` decimal(20,2) DEFAULT NULL,
                                                  `NetAccruals` decimal(20,2) DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_032",
                            Description = "Create tbl_loan",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_loan` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `LoanDate` date DEFAULT NULL,
                                                  `EmployeeID` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `EmployeeName` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `RequestAmount` decimal(20,6) DEFAULT NULL,
                                                  `Installments` int DEFAULT NULL,
                                                  `StartDate` date DEFAULT NULL,
                                                  `EndDate` date DEFAULT NULL,
                                                  `loanDates` date DEFAULT NULL,
                                                  `Months` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Description` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Amount` decimal(20,6) DEFAULT NULL,
                                                  `debit_account_id` int DEFAULT NULL,
                                                  `credit_account_id` int DEFAULT NULL,
                                                  `pay` decimal(20,6) DEFAULT '0.000000',
                                                  `change` decimal(20,6) DEFAULT '0.000000',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_033",
                            Description = "Create tbl_damage_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_damage_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `damage_id` int NOT NULL,
                                                  `item_id` int NOT NULL,
                                                  `qty` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `cost_price` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `total` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_035",
                            Description = "Create tbl_item_category",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_item_category` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '0',
                                                  `name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_036",
                            Description = "Create tbl_unit",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_unit` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_037",
                            Description = "Create tbl_warehouse",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_warehouse` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `name` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `emp_id` int DEFAULT NULL,
                                                  `city` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `building_name` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `account_id` int DEFAULT NULL,
                                                  `state` int DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_042",
                            Description = "Create tbl_item_warehouse_transaction",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_item_warehouse_transaction` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `warehouse_from` int DEFAULT NULL,
                                                  `warehouse_to` int DEFAULT NULL,
                                                  `item_id` int DEFAULT NULL,
                                                  `qty` decimal(20,6) DEFAULT NULL,
                                                  `description` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_043",
                            Description = "Create tbl_items_warehouse",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_items_warehouse` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `warehouse_id` int DEFAULT NULL,
                                                  `item_id` int DEFAULT NULL,
                                                  `qty` decimal(20,6) DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_044",
                            Description = "Create tbl_item_stock_settlement_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_item_stock_settlement_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `settle_id` int DEFAULT NULL,
                                                  `item_id` int DEFAULT NULL,
                                                  `on_hand` decimal(20,4) DEFAULT NULL,
                                                  `price` decimal(20,4) DEFAULT NULL,
                                                  `new_on_hand` decimal(20,4) DEFAULT NULL,
                                                  `qty` decimal(20,4) DEFAULT NULL,
                                                  `minusamount` decimal(20,4) DEFAULT NULL,
                                                  `plusamount` decimal(20,4) DEFAULT NULL,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_045",
                            Description = "Create tbl_item_stock_settlement",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_item_stock_settlement` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `date` date DEFAULT NULL,
                                                  `warehouse_id` int DEFAULT NULL,
                                                  `total_plus` decimal(20,6) DEFAULT NULL,
                                                  `total_minus` decimal(20,6) DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `modified_by` int DEFAULT NULL,
                                                  `modified_date` date DEFAULT NULL,
                                                  `state` int DEFAULT '0',
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_046",
                            Description = "Create tbl_item_transaction",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_item_transaction` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `type` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `reference` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `item_id` int DEFAULT NULL,
                                                  `cost_price` decimal(20,8) DEFAULT NULL,
                                                  `qty_in` decimal(20,4) DEFAULT NULL,
                                                  `sales_price` decimal(20,4) DEFAULT NULL,
                                                  `qty_out` decimal(20,4) DEFAULT NULL,
                                                  `qty_inc` decimal(20,4) DEFAULT NULL,
                                                  `description` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `warehouse_id` INT NOT NULL DEFAULT 0,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                        `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                          `DeviceId` varchar(50) DEFAULT NULL,
                          `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                          `SyncStatus` tinyint NOT NULL DEFAULT 0,

                                                  PRIMARY KEY (`id`)

                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_047",
                            Description = "Create tbl_stock_reconciliation",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS tbl_stock_reconciliation
                                                (
                                                    reconciliation_id INT AUTO_INCREMENT PRIMARY KEY,
                                                    reconciliation_no VARCHAR(30) NOT NULL,
                                                    reconciliation_date DATE NOT NULL,
                                                    warehouse_id INT NOT NULL,
                                                    project_id INT NULL,
                                                    reconciliation_type VARCHAR(30) DEFAULT 'Periodic',
                                                    checked_by INT NULL,
                                                    approved_by INT NULL,
                                                    status VARCHAR(30) DEFAULT 'Draft',
                                                    remarks VARCHAR(500),
                                                    created_by INT,
                                                    created_date DATETIME DEFAULT CURRENT_TIMESTAMP
                                                );
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_048",
                            Description = "Create tbl_stock_reconciliation_item",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS tbl_stock_reconciliation_item
                                                (
                                                    id INT AUTO_INCREMENT PRIMARY KEY,
                                                    reconciliation_id INT NOT NULL,
                                                    item_id INT NOT NULL,
                                                    system_qty DECIMAL(18,4) DEFAULT 0,
                                                    physical_qty DECIMAL(18,4) DEFAULT 0,
                                                    variance_qty DECIMAL(18,4) DEFAULT 0,
                                                    adjustment_type VARCHAR(20),
                                                    uom VARCHAR(30),
                                                    unit_cost DECIMAL(18,4) DEFAULT 0,
                                                    variance_value DECIMAL(18,4) DEFAULT 0,
                                                    remarks VARCHAR(250)
                                                );
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_049",
                            Description = "Create tbl_tax",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_tax` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `name` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `value` int DEFAULT NULL,
                                                  `description` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `state` int DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261102_LAB_002",
                            Description = "Add Low, Medium and High values to laboratory tests",
                            Sql = @"
                                ALTER TABLE laboratorytests
                                    ADD COLUMN LowValue DECIMAL(14,4) NULL,
                                    ADD COLUMN MediumValue DECIMAL(14,4) NULL,
                                    ADD COLUMN HighValue DECIMAL(14,4) NULL;
                            "
                        },
                        //laboratorytests `Unit` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_003",
                            Description = "Add Unit column to laboratorytests table",
                            Sql = @"
                                ALTER TABLE laboratorytests
                                    ADD COLUMN `Unit` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_051",
                            Description = "Create tbl_purchase",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_purchase` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date NOT NULL,
                                                  `vendor_id` int NOT NULL DEFAULT '0',
                                                  `invoice_id` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `warehouse_id` int NOT NULL DEFAULT '0',
                                                  `po_num` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `bill_to` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `city` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `sales_man` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '',
                                                  `ship_date` date DEFAULT NULL,
                                                  `ship_via` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `ship_to` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `payment_method` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `account_cash_id` int NOT NULL DEFAULT '0',
                                                  `payment_terms` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                                                  `payment_date` date NOT NULL,
                                                  `total` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `vat` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `net` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `pay` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `change` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `retention_percentage` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `retention_amount` decimal(20,4) NOT NULL DEFAULT '0.000',
                                                  `created_by` int NOT NULL DEFAULT '0',
                                                  `created_date` date NOT NULL,
                                                  `modified_by` int DEFAULT NULL,
                                                  `modified_date` date DEFAULT NULL,
                                                  `state` int NOT NULL DEFAULT '0',
                                                  `purchase_type` VARCHAR(50) NOT NULL DEFAULT '0' COLLATE 'utf8mb4_general_ci',
                                                  `fixed_asset_category_id` int NOT NULL DEFAULT '0',
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  `description` varchar(300) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                                  `reference_no` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                        `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                          `DeviceId` varchar(50) DEFAULT NULL,
                          `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                          `SyncStatus` tinyint NOT NULL DEFAULT 0,

                                                  PRIMARY KEY (`id`)

                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_050",
                            Description = "Create tbl_purchase_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_purchase_details` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `purchase_id` int DEFAULT NULL,
                                                  `item_id` int DEFAULT NULL,
                                                  `qty` decimal(20,4) DEFAULT NULL,
                                                  `cost_price` decimal(20,4) DEFAULT NULL,
                                                  `price` decimal(20,4) DEFAULT NULL,
                                                  `vatp` decimal(20,4) DEFAULT '0.000',
                                                  `vat` int DEFAULT NULL,
                                                  `total` decimal(20,4) DEFAULT NULL,
                                                  `discount` decimal(20,4) DEFAULT NULL,
                                                  `cost_center_id` int DEFAULT NULL,
                                                  `project_id` INT NOT NULL DEFAULT 0,`GlobalId` varchar(36) NOT NULL DEFAULT '0',
                          `DeviceId` varchar(50) DEFAULT NULL,
                          `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                          `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)

                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261021_ERP_051",
                            Description = "Create tbl_purchase_return",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_purchase_return` (
                                `id` int NOT NULL AUTO_INCREMENT,
                                `date` date NOT NULL,
                              `vendor_id` int NOT NULL DEFAULT '0',
                              `invoice_id` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                              `warehouse_id` int NOT NULL DEFAULT '0',
	                          `purchase_ref_id` INT NOT NULL DEFAULT '0',
                              `po_num` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                              `bill_to` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                              `city` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                              `sales_man` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '',
                              `ship_date` date DEFAULT NULL,
                              `ship_via` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                              `ship_to` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                              `payment_method` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                              `account_cash_id` int NOT NULL DEFAULT '0',
                              `payment_terms` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
                              `payment_date` date NOT NULL,
                              `total` decimal(20,4) NOT NULL DEFAULT '0.000',
                              `vat` decimal(20,4) NOT NULL DEFAULT '0.000',
                              `net` decimal(20,4) NOT NULL DEFAULT '0.000',
                              `pay` decimal(20,4) NOT NULL DEFAULT '0.000',
                              `change` decimal(20,4) NOT NULL DEFAULT '0.000',
                              `created_by` int NOT NULL DEFAULT '0',
                              `created_date` date NOT NULL,
                              `modified_by` int DEFAULT NULL,
                              `modified_date` date DEFAULT NULL,
                              `state` int NOT NULL DEFAULT '0',
                              `project_id` INT NOT NULL DEFAULT 0,
                              `description` varchar(300) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                              `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                              `DeviceId` varchar(50) DEFAULT NULL,
                              `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                              `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                PRIMARY KEY (`id`) USING BTREE
                            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261021_ERP_052",
                            Description = "Create tbl_purchase_return_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_purchase_return_details` (
                            `id` int NOT NULL AUTO_INCREMENT,
                                                    `purchase_id` int DEFAULT NULL,
                                                    `item_id` int DEFAULT NULL,
                                                    `qty` decimal(20,4) DEFAULT NULL,
                                                        unit_id INT NOT NULL DEFAULT 0,
                                                        unit_factor decimal(20,4) NOT NULL DEFAULT 1,
                                                        base_qty decimal(20,4) NOT NULL DEFAULT 0,
                                                    `cost_price` decimal(20,4) DEFAULT NULL,
                                                    `price` decimal(20,4) DEFAULT NULL,
                                                    `vatp` decimal(20,4) DEFAULT '0.000',
                                                    `vat` int DEFAULT NULL,
                                                    `total` decimal(20,4) DEFAULT NULL,
                                                    `discount` decimal(20,4) DEFAULT NULL,
                                                    `cost_center_id` int DEFAULT NULL,
                                                    `project_id` INT NOT NULL DEFAULT 0,
                        `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                            `DeviceId` varchar(50) DEFAULT NULL,
                            `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                            `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                        PRIMARY KEY (`id`) USING BTREE
                                                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                                "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_0051",
                            Description = "add columns to purchase_details",
                            Sql = @"
                            ALTER TABLE `tbl_purchase_details`
                            ADD COLUMN `item_unit_id` int DEFAULT 0,
                              ADD COLUMN `factor` decimal(20,4) DEFAULT 0,
                              ADD COLUMN `batch_no` VARCHAR(100),
                              ADD COLUMN `expiry_date` DATE;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_0052",
                            Description = "add columns to purchase_return_details",
                            Sql = @"
                            ALTER TABLE `tbl_purchase_return_details`
                            ADD COLUMN `item_unit_id` int DEFAULT 0,
                              ADD COLUMN `factor` decimal(20,4) DEFAULT 0,
                              ADD COLUMN `batch_no` VARCHAR(100),
                              ADD COLUMN `expiry_date` DATE;
                            "
                        },
                        new DatabaseMigration {
                            Version = "20261020_ERP_00052",
                            Description = "add column to tbl_purchase",
                            Sql = @"
                            ALTER TABLE tbl_purchase
                                ADD COLUMN cost_center_id int default 0;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261021_ERP_00035",
                            Description = "create table tbl_item_batches",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS tbl_item_batches (
                                id INT AUTO_INCREMENT PRIMARY KEY,
                                item_id INT NOT NULL DEFAULT 0,
                                batch_no VARCHAR(100) NOT NULL DEFAULT '0',
                                expiry_date DATE NOT NULL DEFAULT '2000-01-01',
                                manufacture_date DATE,
                                cost_price DECIMAL(20,4) NOT NULL DEFAULT 0,
                                sale_price DECIMAL(20,4) NOT NULL DEFAULT 0,
                                warehouse_id INT NOT NULL DEFAULT 0,
                                qty_in DECIMAL(20,4) NOT NULL DEFAULT 0,
                                qty_out DECIMAL(20,4) NOT NULL DEFAULT 0,
                                factor DECIMAL(20,4) NOT NULL DEFAULT 0,
                                base_cost decimal(20,4) NOT NULL DEFAULT 0,
                                created_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

                            CREATE INDEX idx_expiry_item ON tbl_item_batches(item_id, expiry_date);
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_052",
                            Description = "Create tbl_vendor",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_vendor` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `code` int NOT NULL DEFAULT '0',
                                                  `name` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `Cat_id` int DEFAULT NULL,
                                                  `Balance` decimal(20,4) DEFAULT NULL,
                                                  `date` date DEFAULT NULL,
                                                  `main_phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `work_phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `mobile` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `email` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `ccemail` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `website` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `country` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `city` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `region` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `building_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `account_id` int DEFAULT NULL,
                                                  `trn` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `facilty_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `active` int DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `state` int DEFAULT NULL,
                                                  `type` VARCHAR(150) NULL DEFAULT 'Vendor' COLLATE 'utf8mb4_general_ci',
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  `project_site` VARCHAR(150) DEFAULT '' COLLATE 'utf8mb4_general_ci',
                        `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                          `DeviceId` varchar(50) DEFAULT NULL,
                          `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                          `SyncStatus` tinyint NOT NULL DEFAULT 0,

                                                  PRIMARY KEY (`id`)

                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_053",
                            Description = "Create tbl_cost_center_transaction",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_cost_center_transaction` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `type` varchar(50) COLLATE utf8mb4_general_ci NOT NULL DEFAULT '',
                                                  `date` datetime DEFAULT NULL,
                                                  `ref_id` int DEFAULT '0',
                                                  `debit` decimal(20,4) DEFAULT '0.000',
                                                  `credit` decimal(20,4) DEFAULT '0.000',
                                                  `description` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                                                  `cost_center_id` int DEFAULT '0',
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_054",
                            Description = "Create tbl_transaction",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_transaction` (
                                                  `id` int NOT NULL AUTO_INCREMENT,
                                                  `date` date DEFAULT NULL,
                                                  `account_id` int DEFAULT NULL,
                                                  `debit` decimal(20,4) DEFAULT NULL,
                                                  `credit` decimal(20,4) DEFAULT NULL,
                                                  `transaction_id` INT NOT NULL DEFAULT 0,
                                                  `hum_id` int DEFAULT '0',
                                                  `type` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `t_type` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `description` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
                                                  `created_by` int DEFAULT NULL,
                                                  `created_date` date DEFAULT NULL,
                                                  `modified_by` int DEFAULT NULL,
                                                  `modified_date` date DEFAULT NULL,
                                                  `state` int DEFAULT NULL,
                                                  `voucher_no` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
                        `GlobalId` varchar(36) NOT NULL DEFAULT '0',
                          `DeviceId` varchar(50) DEFAULT NULL,
                          `LastModified` datetime DEFAULT CURRENT_TIMESTAMP,
                          `SyncStatus` tinyint NOT NULL DEFAULT 0,
                                                  `project_id` INT NOT NULL DEFAULT 0,
                                                  PRIMARY KEY (`id`)
                                                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_055",
                            Description = "Create tbl_item_card_details",
                            Sql = @"
                            CREATE TABLE IF NOT EXISTS `tbl_item_card_details` (
	                                                `id` INT(10) NOT NULL AUTO_INCREMENT,
	                                                `itemId` INT(10) NOT NULL DEFAULT '0',
	                                                `date` DATE NULL DEFAULT NULL,
	                                                `wharehouse_id` INT(10) NOT NULL DEFAULT '0',
	                                                `inv_no` VARCHAR(50) NOT NULL DEFAULT '' COLLATE 'utf8mb4_general_ci',
	                                                `trans_no` INT(10) NOT NULL DEFAULT '0',
	                                                `trans_type` VARCHAR(50) NOT NULL DEFAULT '' COLLATE 'utf8mb4_general_ci',
	                                                `description` VARCHAR(500) NOT NULL DEFAULT '' COLLATE 'utf8mb4_general_ci',
	                                                `price` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `qty_in` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `qty_out` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `qty_balance` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `debit` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `credit` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `balance` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `fifo_qty` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                `fifo_cost` DECIMAL(20,4) NOT NULL DEFAULT '0.0000',
	                                                PRIMARY KEY (`id`) USING BTREE
                                                )
                                                COLLATE='utf8mb4_general_ci'
                                                ENGINE=InnoDB
                                                ;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261021_ERP_trans_001",
                            Description = "add columns to table tbl_item_transaction",
                            Sql = @"
                            ALTER TABLE tbl_item_transaction
                            ADD COLUMN batch_id INT NOT NULL DEFAULT 0,
                            ADD COLUMN unit_id INT NOT NULL DEFAULT 0,
                            ADD COLUMN factor decimal(20,4) DEFAULT 0,
                            ADD COLUMN qty_display decimal(20,4) DEFAULT 0;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261015_BASE_026",
                            Description = "Initial schema: salesreturns",
                            Sql = @"CREATE TABLE IF NOT EXISTS `salesreturns` (
                              `SalesReturnID` int NOT NULL AUTO_INCREMENT,
                              `BillID` int NOT NULL,
                              `ReturnDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              `TotalRefund` decimal(12,2) NOT NULL DEFAULT '0.00',
                              `CashierID` int DEFAULT NULL,
                              PRIMARY KEY (`SalesReturnID`),
                              KEY `fk_salesreturns_bill` (`BillID`),
                              KEY `fk_salesreturns_cashier` (`CashierID`),
                              CONSTRAINT `fk_salesreturns_bill` FOREIGN KEY (`BillID`) REFERENCES `bills` (`BillID`),
                              CONSTRAINT `fk_salesreturns_cashier` FOREIGN KEY (`CashierID`) REFERENCES `users` (`UserID`)
                            ) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261022_CLINIC_00054",
                            Description = "Create salesreturndetails table with foreign keys",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `salesreturndetails`
                                (
                                    `ReturnDetailsID` INT NOT NULL AUTO_INCREMENT,
                                    `ReturnID` INT NOT NULL,
                                    `PrescriptionDetailsID` INT NOT NULL,
                                    `QtyReturned` INT NOT NULL,
                                    `UnitPrice` DECIMAL(18,2) NOT NULL,

                                    PRIMARY KEY (`ReturnDetailsID`),

                                    KEY `fk_salesreturndetails_return` (`ReturnID`),
                                    KEY `fk_salesreturndetails_prescription` (`PrescriptionDetailsID`),

                                    CONSTRAINT `fk_salesreturndetails_return`
                                        FOREIGN KEY (`ReturnID`)
                                        REFERENCES `salesreturns` (`SalesReturnID`),

                                    CONSTRAINT `fk_salesreturndetails_prescription`
                                        FOREIGN KEY (`PrescriptionDetailsID`)
                                        REFERENCES `prescriptiondetails` (`PrescriptionDetailID`)
                                )
                                ENGINE=InnoDB
                                DEFAULT CHARSET=utf8mb4
                                COLLATE=utf8mb4_0900_ai_ci;
                            "
                        },
                        // Optional reference seed migrations. Run only after schema migrations.
                        // tbl_city has no unique (country_id,name) constraint; do not rerun under a new version.

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_SEED_001",
                            Description = "Seed tbl_coa_level_1",
                            Sql = @"
                            INSERT IGNORE INTO `tbl_coa_level_1` (`id`, `name`, `code`, `category_code`) VALUES
	                                                (1, 'Assets', 1,'ASSET'),
	                                                (2, 'Liabilities', 2,'LIABILITY'),
	                                                (3, 'Equity', 3,'EQUITY'),
	                                                (4, 'Income', 4,'INCOME'),
	                                                (5, 'Cost', 5,'COST'),
	                                                (6, 'General & Direct Expenses', 6,'EXPENSE');
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_SEED_002",
                            Description = "Seed tbl_coa_level_2",
                            Sql = @"
                            INSERT IGNORE INTO `tbl_coa_level_2` (`id`, `name`, `code`, `main_id`,`SyncStatus`) VALUES
	                                                (1, 'Current Assets', 11, 1, 1),
	                                                (2, 'Long-Term Assets', 12, 1, 1),
	                                                (3, 'Current Liabilities', 21, 2, 1),
	                                                (4, 'Long-Term Liabilities', 22, 2,1),
	                                                (5, 'Equity & Capital', 31, 3,1),
	                                                (6, 'Direct Income', 41, 4,1),
	                                                (7, 'Indirect Income', 42, 4,1),
	                                                (8, 'Cost', 51, 5,1),
	                                                (9, 'Direct Expenses', 61, 6,1),
	                                                (10, 'Operating Expenses', 62, 6,1),
	                                                (11, 'Inventory Adjustments', 63, 6,1),
	                                                (12, 'Other Income', 465, 4,1);
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_SEED_003",
                            Description = "Seed tbl_coa_level_3",
                            Sql = @"
                            INSERT IGNORE INTO `tbl_coa_level_3` (`id`, `name`, `code`, `main_id`,`SyncStatus`) VALUES
	                                                (1, 'Banks', 1101, 1,1),
	                                                (2, 'Petty Cash', 1102, 1,1),
	                                                (3, 'Accounts Receivable', 1103, 1,1),
	                                                (4, 'Inventory', 1104, 1,1),
	                                                (5, 'Prepayment', 1105, 1,1),
	                                                (6, 'Other\'s Receivable', 1106, 1,1),
	                                                (7, 'Related parties Receivable', 1107, 1,1),
	                                                (8, 'Fixed Assets', 1201, 2,1),
	                                                (9, 'Suppliers', 2101, 3,1),
	                                                (10, 'Accrued Employee benefits Expense', 2102, 3,1),
	                                                (11, 'Other Current Liabilities', 2103, 3,1),
	                                                (12, 'Long-term employee benefits', 2201, 4,1),
	                                                (13, 'Capital', 3101, 5,1),
	                                                (14, 'Members Draw', 3102, 5,1),
	                                                (15, 'Opening Balance Equity', 3201, 5,1),
	                                                (16, 'Reserve', 3301, 5,1),
	                                                (17, 'Retained earnings', 3401, 5,1),
	                                                (18, 'Sales', 4101, 6,1),
	                                                (19, 'Sales Return', 4102, 6,1),
	                                                (20, 'Maintenance Income', 4201, 7,1),
	                                                (21, 'Cost of Goods Sold', 5101, 8,1),
	                                                (22, 'Freight Shipping Cost', 5102, 8,1),
	                                                (23, 'Customs & Clearance', 5103, 8,1),
	                                                (24, 'Other Cost', 5104, 8,1),
	                                                (25, 'General Expenses', 6101, 9,1),
                                                    (26, 'Payroll Liabilities', 2104, 3,1),
	                                                (27, 'Employee Receivable', 1108, 1,1),
	                                                (28, 'Short Term Investment', 1109, 1,1),
	                                                (29, 'Other Payable', 2105, 3,1),
	                                                (30, 'Cash & Cash Equivalents', 1110, 1,1),
	                                                (31, 'Losses', 6201, 16,1),
	                                                (32, 'Stock Write-offs', 6387, 17,1),
	                                                (33, 'Stock Adjustments', 46501, 18,1),
	                                                (34, 'Accounts Payable', 1111, 1,1),
	                                                (35, 'Other Income', 46502, 12,1);
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_SEED_004",
                            Description = "Seed tbl_coa_level_4",
                            Sql = @"
                            INSERT IGNORE INTO `tbl_coa_level_4` (`id`, `name`, `code`, `main_id`, `debit`, `credit`, `date`,`SyncStatus`) VALUES
	                                                (1, 'Bank Account', 1101001, 1, 0.000, 0.000, NULL,1),
	                                                (2, 'Petty Cash', 1102001, 2, 0.000, 0.000, NULL,1),
	                                                (3, 'Accounts Receivable', 1103001, 3, 0.000, 0.000, NULL,1),
	                                                (4, 'Raw Material Inventory', 1104001, 4, 0.000, 0.000, NULL,1),
	                                                (5, 'Finish Goods Inventory', 1104002, 4, 0.000, 0.000, NULL,1),
	                                                (6, 'Prepayment Government', 1105001, 5, 0.000, 0.000, NULL,1),
	                                                (7, 'Prepayment Rent', 1105002, 5, 0.000, 0.000, NULL,1),
	                                                (8, 'Prepayment Other\'s', 1105003, 5, 0.000, 0.000, NULL,1),
	                                                (9, 'Deposits', 1106001, 6, 0.000, 0.000, NULL,1),
	                                                (10, 'Taxes Paid (Input)', 1106002, 6, 0.000, 0.000, NULL,1),
	                                                (11, 'Advance payments to employees', 1106003, 6, 0.000, 0.000, NULL,1),
	                                                (12, 'Fixed Assets Net', 1201001, 8, 0.000, 0.000, NULL,1),
	                                                (13, 'Suppliers (Creditors)  Net', 2101001, 9, 0.000, 0.000, NULL,1),
	                                                (14, 'Accrued Salaries', 2102001, 10, 0.000, 0.000, NULL,1),
	                                                (15, 'Accrued Sales commission', 2102002, 10, 0.000, 0.000, NULL,1),
	                                                (16, 'Accrued Leave Salary', 2102003, 10, 0.000, 0.000, NULL,1),
	                                                (17, 'Sales Tax Payable', 2103001, 11, 0.000, 0.000, NULL,1),
	                                                (18, 'PDC CHQ', 2103002, 11, 0.000, 0.000, NULL,1),
	                                                (19, 'Advance from Customers', 2103004, 11, 0.000, 0.000, NULL,1),
	                                                (20, 'Gratuity Provision', 2201001, 12, 0.000, 0.000, NULL,1),
	                                                (21, 'Capital - Opening Balance', 3101001, 13, 0.000, 0.000, NULL,1),
	                                                (22, 'Opening Balance Equity', 3201001, 15, 0.000, 0.000, NULL,1),
	                                                (23, 'Consultation Revenue', 4101001, 18, 0.000, 0.000, NULL,1),
	                                                (24, 'Sales - GCC', 4101002, 18, 0.000, 0.000, NULL,1),
	                                                (25, 'Materials Purchased', 5101001, 21, 0.000, 0.000, NULL,1),
	                                                (26, 'Employee Salary Advance', 1108001, 27, 0.000, 0.000, NULL,1),
	                                                (27, 'Employee Loans', 1108002, 27, 0.000, 0.000, NULL,1),
	                                                (28, 'Other Employee Receivables', 1101002, 27, 0.000, 0.000, NULL,1),
	                                                (29, 'Accrued Salary', 2102004, 10, 0.000, 0.000, NULL,1),
	                                                (30, 'Employee Payables', 2105001, 29, 0.000, 0.000, NULL,1),
	                                                (31, 'Stock Settlement Gain', 46501001, 35, 0.000, 0.000, NULL,1),
	                                                (32, 'Accumulated Dep Fur', 1201002, 25, 0.000, 0.000, NULL,1),
	                                                (33, 'PDC Receivable', 1103002, 3, 0.000, 0.000, NULL,1),
	                                                (34, 'PDC Receivable Return', 1103003, 3, 0.000, 0.000, NULL,1),
	                                                (35, 'PDC Receivable Hold', 1103004, 3, 0.000, 0.000, NULL,1),
	                                                (36, 'PDC Receivable Cancel', 1103005, 3, 0.000, 0.000, NULL,1),
	                                                (37, 'PDC Payable', 1111001, 34, 0.000, 0.000, NULL,1),
	                                                (38, 'PDC Payable Return', 1111002, 34, 0.000, 0.000, NULL,1),
	                                                (39, 'PDC Payable Hold', 1111003, 34, 0.000, 0.000, NULL,1),
	                                                (40, 'PDC Payable Cancel', 1111003, 34, 0.000, 0.000, NULL,1),
	                                                (41, 'Sales Discount', 6101004, 25, 0.000, 0.000, NULL,1),
	                                                (42, 'Cash On Hand', 1103006, 3, 0.000, 0.000, NULL,1),
	                                                (43, 'Sales Return', 4101003, 19, 0.000, 0.000, NULL,1),
	                                                (44, 'Customer Advances', 2105002, 29, 0.000, 0.000, NULL,1),
	                                                (45, 'Retention Receivable', 1103007, 3, 0.000, 0.000, NULL,1),
	                                                (46, 'Medicine Revenue', 4101004, 18, 0.000, 0.000, NULL,1),
	                                                (47, 'Service Revenue', 4101005, 18, 0.000, 0.000, NULL,1);
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261019_ERP_SEED_005",
                            Description = "Seed tbl_city",
                            Sql = @"
                            INSERT INTO `tbl_city` ( `country_id`, `name`) VALUES
                                                    (1,'Kabul'),
                                                    (2,'Tirana'),
                                                    (3,'Algiers'),
                                                    (4,'Andorra la Vella'),
                                                    (5,'Luanda'),
                                                    (6,'Saint John''s'),
                                                    (7,'Buenos Aires'),
                                                    (8,'Yerevan'),
                                                    (9,'Canberra'),
                                                    (10,'Vienna'),
                                                    (11,'Baku'),
                                                    (12,'Nassau'),
                                                    (13,'Manama'),
                                                    (14,'Dhaka'),
                                                    (15,'Bridgetown'),
                                                    (16,'Minsk'),
                                                    (17,'Brussels'),
                                                    (18,'Belmopan'),
                                                    (19,'Porto-Novo'),
                                                    (20,'Thimphu'),
                                                    (21,'Sucre'),
                                                    (22,'Sarajevo'),
                                                    (23,'Gaborone'),
                                                    (24,'Brasilia'),
                                                    (25,'Bandar Seri Begawan'),
                                                    (26,'Sofia'),
                                                    (27,'Ouagadougou'),
                                                    (28,'Gitega'),
                                                    (29,'Praia'),
                                                    (30,'Phnom Penh'),
                                                    (31,'Yaounde'),
                                                    (32,'Ottawa'),
                                                    (33,'Bangui'),
                                                    (34,'N''Djamena'),
                                                    (35,'Santiago'),
                                                    (36,'Beijing'),
                                                    (37,'Bogota'),
                                                    (38,'Moroni'),
                                                    (39,'Brazzaville'),
                                                    (40,'San Jose'),
                                                    (41,'Zagreb'),
                                                    (42,'Havana'),
                                                    (43,'Nicosia'),
                                                    (44,'Prague'),
                                                    (45,'Copenhagen'),
                                                    (46,'Djibouti'),
                                                    (47,'Roseau'),
                                                    (48,'Santo Domingo'),
                                                    (49,'Quito'),
                                                    (50,'Cairo'),
                                                    (51,'San Salvador'),
                                                    (52,'Malabo'),
                                                    (53,'Asmara'),
                                                    (54,'Tallinn'),
                                                    (55,'Mbabane'),
                                                    (56,'Addis Ababa'),
                                                    (57,'Suva'),
                                                    (58,'Helsinki'),
                                                    (59,'Paris'),
                                                    (60,'Libreville'),
                                                    (61,'Banjul'),
                                                    (62,'Tbilisi'),
                                                    (63,'Berlin'),
                                                    (64,'Accra'),
                                                    (65,'Athens'),
                                                    (66,'St George''s'),
                                                    (67,'Guatemala City'),
                                                    (68,'Conakry'),
                                                    (69,'Bissau'),
                                                    (70,'Georgetown'),
                                                    (71,'Port-au-Prince'),
                                                    (72,'Tegucigalpa'),
                                                    (73,'Budapest'),
                                                    (74,'Reykjavik'),
                                                    (75,'New Delhi'),
                                                    (76,'Jakarta'),
                                                    (77,'Tehran'),
                                                    (78,'Baghdad'),
                                                    (79,'Dublin'),
                                                    (80,'Jerusalem'),
                                                    (81,'Rome'),
                                                    (82,'Kingston'),
                                                    (83,'Tokyo'),
                                                    (84,'Amman'),
                                                    (85,'Astana'),
                                                    (86,'Nairobi'),
                                                    (87,'Tarawa'),
                                                    (88,'Kuwait City'),
                                                    (89,'Bishkek'),
                                                    (90,'Vientiane'),
                                                    (91,'Riga'),
                                                    (92,'Beirut'),
                                                    (93,'Maseru'),
                                                    (94,'Monrovia'),
                                                    (95,'Tripoli'),
                                                    (96,'Vaduz'),
                                                    (97,'Vilnius'),
                                                    (98,'Luxembourg'),
                                                    (99,'Antananarivo'),
                                                    (100,'Lilongwe'),
                                                    (101,'Kuala Lumpur'),
                                                    (102,'Male'),
                                                    (103,'Bamako'),
                                                    (104,'Valletta'),
                                                    (105,'Majuro'),
                                                    (106,'Nouakchott'),
                                                    (107,'Port Louis'),
                                                    (108,'Mexico City'),
                                                    (109,'Palikir'),
                                                    (110,'Chișinău'),
                                                    (111,'Monaco'),
                                                    (112,'Ulaanbaatar'),
                                                    (113,'Podgorica'),
                                                    (114,'Rabat'),
                                                    (115,'Maputo'),
                                                    (116,'Nay Pyi Taw'),
                                                    (117,'Windhoek'),
                                                    (118,'Nauru'),
                                                    (119,'Kathmandu'),
                                                    (120,'Amsterdam'),
                                                    (121,'Wellington'),
                                                    (122,'Managua'),
                                                    (123,'Niamey'),
                                                    (124,'Abuja'),
                                                    (125,'Pyongyang'),
                                                    (126,'Skopje'),
                                                    (127,'Oslo'),
                                                    (128,'Muscat'),
                                                    (129,'Islamabad'),
                                                    (130,'Ngerulmud'),
                                                    (131,'Jerusalem'),
                                                    (132,'Panama City'),
                                                    (133,'Port Moresby'),
                                                    (134,'Asuncion'),
                                                    (135,'Lima'),
                                                    (136,'Manila'),
                                                    (137,'Warsaw'),
                                                    (138,'Lisbon'),
                                                    (139,'Doha'),
                                                    (140,'Bucharest'),
                                                    (141,'Moscow'),
                                                    (142,'Kigali'),
                                                    (143,'Basseterre'),
                                                    (144,'Castries'),
                                                    (145,'Kingstown'),
                                                    (146,'Apia'),
                                                    (147,'San Marino'),
                                                    (148,'Sao Tome'),
                                                    (149,'Riyadh'),
                                                    (150,'Dakar'),
                                                    (151,'Belgrade'),
                                                    (152,'Victoria'),
                                                    (153,'Freetown'),
                                                    (154,'Singapore'),
                                                    (155,'Bratislava'),
                                                    (156,'Ljubljana'),
                                                    (157,'Honiara'),
                                                    (158,'Mogadishu'),
                                                    (159,'Pretoria'),
                                                    (160,'Seoul'),
                                                    (161,'Juba'),
                                                    (162,'Madrid'),
                                                    (163,'Sri Jayawardenapura Kotte'),
                                                    (164,'Khartoum'),
                                                    (165,'Paramaribo'),
                                                    (166,'Stockholm'),
                                                    (167,'Bern'),
                                                    (168,'Damascus'),
                                                    (169,'Dushanbe'),
                                                    (170,'Dodoma'),
                                                    (171,'Bangkok'),
                                                    (172,'Taipei'),
                                                    (173,'Lome'),
                                                    (174,'Nuku''alofa'),
                                                    (175,'Port of Spain'),
                                                    (176,'Tunis'),
                                                    (177,'Ankara'),
                                                    (178,'Ashgabat'),
                                                    (179,'Funafuti'),
                                                    (180,'Kampala'),
                                                    (181,'Kyiv or Kiev'),
	                                                (182,'Abu Dhabi'),
	                                                (182,'Dubai'),
	                                                (182,'Sharjah'),
	                                                (182,'Ajman'),
	                                                (182,'Umm Al-Quwain'),
	                                                (182,'Ras Al Khaimah'),
	                                                (182,'Fujairah'),
                                                    (183,'London'),
                                                    (184,'Washington D.C.'),
                                                    (185,'Montevideo'),
                                                    (186,'Tashkent'),
                                                    (187,'Port Vila'),
                                                    (188,'Vatican City'),
                                                    (189,'Caracas'),
                                                    (190,'Hanoi'),
                                                    (191,'Sana''a'),
                                                    (192,'Lusaka'),
                                                    (193,'Harare');
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261013_002",
                            Description = "Create visit services table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS visitservices
                                (
                                    VisitServiceID INT AUTO_INCREMENT PRIMARY KEY,
                                    VisitID INT NOT NULL,
                                    ServiceID INT NOT NULL,
                                    SavedServicePrice DECIMAL(18,2) NOT NULL DEFAULT 0,
                                    Quantity DECIMAL(18,3) NOT NULL DEFAULT 1,
                                    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,

                                    INDEX IX_VisitServices_VisitID (VisitID),
                                    INDEX IX_VisitServices_ServiceID (ServiceID)
                                ) ENGINE=InnoDB;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261020_001",
                            Description = "Create tbl_uom_category tables",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_uom_category`
                                (
                                    `id` INT NOT NULL AUTO_INCREMENT,
                                    `name` VARCHAR(100) NOT NULL DEFAULT '' COLLATE 'utf8mb4_general_ci',
                                    `active` TINYINT(1) NOT NULL DEFAULT 1,
                                    `state` INT NOT NULL DEFAULT 0,
                                    `created_by` INT NOT NULL DEFAULT 0,
                                    `created_date` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                    `modified_by` INT NOT NULL DEFAULT 0,
                                    `modified_date` DATETIME NULL DEFAULT NULL,
                                    PRIMARY KEY (`id`),
                                    UNIQUE KEY `uq_uom_category_name` (`name`)
                                )
                                ENGINE=InnoDB
                                DEFAULT CHARSET=utf8mb4
                                COLLATE=utf8mb4_general_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261020_002",
                            Description = "Create tbl_uom tables",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_uom`
                                (
                                    `id` INT NOT NULL AUTO_INCREMENT,
                                    `category_id` INT NOT NULL DEFAULT 0,
                                    `name` VARCHAR(100) NOT NULL DEFAULT '' COLLATE 'utf8mb4_general_ci',
                                    `uom_type` VARCHAR(20) NOT NULL DEFAULT 'reference' COLLATE 'utf8mb4_general_ci',
                                    `ratio` DECIMAL(20,6) NOT NULL DEFAULT 1.000000,
                                    `rounding_precision` DECIMAL(20,6) NOT NULL DEFAULT 0.010000,
                                    `active` TINYINT(1) NOT NULL DEFAULT 1,
                                    `state` INT NOT NULL DEFAULT 0,
                                    `created_by` INT NOT NULL DEFAULT 0,
                                    `created_date` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                    `modified_by` INT NOT NULL DEFAULT 0,
                                    `modified_date` DATETIME NULL DEFAULT NULL,
                                    PRIMARY KEY (`id`),
                                    UNIQUE KEY `uq_uom_category_name` (`category_id`, `name`),
                                    KEY `ix_uom_category` (`category_id`),
                                    KEY `ix_uom_reference` (`category_id`, `uom_type`, `active`, `state`)
                                )
                                ENGINE=InnoDB
                                DEFAULT CHARSET=utf8mb4
                                COLLATE=utf8mb4_general_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261020_003",
                            Description = "Create tbl_item_assembly tables",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_item_assembly`
                                (
                                    `id` INT NOT NULL AUTO_INCREMENT,
                                    `assembly_id` INT DEFAULT NULL,
                                    `item_id` INT DEFAULT NULL,
                                    `qty` DECIMAL(20,4) DEFAULT NULL,
                                    PRIMARY KEY (`id`)
                                )
                                ENGINE=InnoDB
                                DEFAULT CHARSET=utf8mb4
                                COLLATE=utf8mb4_general_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261103_LAB_PARAMETERS_001",
                            Description = "Create laboratory test parameters",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS laboratorytestparameters
                                (
                                    ParameterID INT NOT NULL AUTO_INCREMENT,
                                    TestID INT NOT NULL,
                                    ParameterName VARCHAR(200) NOT NULL,
                                    Unit VARCHAR(50) NULL,
                                    LowLimit DECIMAL(18,4) NULL,
                                    HighLimit DECIMAL(18,4) NULL,
                                    ReferenceRange VARCHAR(200) NULL,
                                    MaleReferenceRange VARCHAR(200) NULL,
                                    FemaleReferenceRange VARCHAR(200) NULL,
                                    ResultType VARCHAR(30) NOT NULL DEFAULT 'Numeric',
                                    DisplayOrder INT NOT NULL DEFAULT 0,
                                    IsActive TINYINT(1) NOT NULL DEFAULT 1,

                                    PRIMARY KEY (ParameterID),
                                    INDEX IX_LabParameters_Test (TestID),

                                    CONSTRAINT FK_LabParameters_Test
                                        FOREIGN KEY (TestID)
                                        REFERENCES laboratorytests(TestID)
                                ) ENGINE=InnoDB
                                DEFAULT CHARSET=utf8mb4
                                COLLATE=utf8mb4_unicode_ci;"
                        },
                        //new DatabaseMigration
                        //{
                        //    Version = "20261103_LAB_PARAMETER_RESULTS_002",
                        //    Description = "Create patient laboratory parameter results",
                        //    Sql = @"
                        //        CREATE TABLE IF NOT EXISTS laboratoryparameterresults
                        //        (
                        //            ResultID INT NOT NULL AUTO_INCREMENT,
                        //            LabRequestID INT NOT NULL,
                        //            ParameterID INT NOT NULL,
                        //            ResultValue VARCHAR(500) NOT NULL,
                        //            ResultFlag VARCHAR(30) NULL,
                        //            UnitSnapshot VARCHAR(50) NULL,
                        //            ReferenceRangeSnapshot VARCHAR(200) NULL,
                        //            RecordedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

                        //            PRIMARY KEY (ResultID),

                        //            UNIQUE KEY UQ_LabParameterResult
                        //                (LabRequestID, ParameterID),

                        //            CONSTRAINT FK_LabParameterResult_Request
                        //                FOREIGN KEY (LabRequestID)
                        //                REFERENCES labrequests(LabRequestID),

                        //            CONSTRAINT FK_LabParameterResult_Parameter
                        //                FOREIGN KEY (ParameterID)
                        //                REFERENCES laboratorytestparameters(ParameterID)
                        //        ) ENGINE=InnoDB
                        //        DEFAULT CHARSET=utf8mb4
                        //        COLLATE=utf8mb4_unicode_ci;"
                        //},
                        new DatabaseMigration
                        {
                            Version = "20261102_LAB_003",
                            Description = "Create patient laboratory parameter results",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS laboratoryparameterresults
                                (
                                    ResultID INT NOT NULL AUTO_INCREMENT,
                                    LabRequestID INT NOT NULL,
                                    ParameterID INT NOT NULL,

                                    ObservedValue VARCHAR(200) NULL,
                                    NumericValue DECIMAL(14,4) NULL,

                                    SavedParameterName VARCHAR(200) NOT NULL,
                                    SavedUnit VARCHAR(50) NULL,
                                    SavedLowLimit DECIMAL(14,4) NULL,
                                    SavedHighLimit DECIMAL(14,4) NULL,
                                    SavedReferenceRange VARCHAR(200) NULL,

                                    ResultFlag VARCHAR(30) NULL,
                                    ResultNotes TEXT NULL,
                                    EnteredAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

                                    PRIMARY KEY (ResultID),

                                    UNIQUE KEY UQ_LabResult_RequestParameter
                                        (LabRequestID, ParameterID),

                                    INDEX IX_LabResult_ParameterID (ParameterID),

                                    CONSTRAINT FK_LabResult_Request
                                        FOREIGN KEY (LabRequestID)
                                        REFERENCES labrequests(LabRequestID),

                                    CONSTRAINT FK_LabResult_Parameter
                                        FOREIGN KEY (ParameterID)
                                        REFERENCES laboratorytestparameters(ParameterID)

                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_unicode_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261102_LAB_002_PARAMETERS",
                            Description = "Create laboratory test parameters with reference ranges",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS laboratorytestparameters
                                (
                                    ParameterID INT NOT NULL AUTO_INCREMENT,
                                    TestID INT NOT NULL,
                                    ParameterName VARCHAR(200) NOT NULL,
                                    Unit VARCHAR(50) NULL,
                                    LowLimit DECIMAL(14,4) NULL,
                                    HighLimit DECIMAL(14,4) NULL,
                                    ReferenceRange VARCHAR(200) NULL,
                                    ResultType VARCHAR(20) NOT NULL DEFAULT 'Numeric',
                                    DisplayOrder INT NOT NULL DEFAULT 0,
                                    IsActive TINYINT(1) NOT NULL DEFAULT 1,

                                    PRIMARY KEY (ParameterID),
                                    INDEX IX_LabParameters_TestID (TestID),

                                    CONSTRAINT FK_LabParameters_Test
                                        FOREIGN KEY (TestID)
                                        REFERENCES laboratorytests(TestID)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_unicode_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261103_LAB_RESULT_ENTRIES_004",
                            Description = "Create lab parameter result entries for new result form",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS labparameterresultentries
                                (
                                    ResultID INT NOT NULL AUTO_INCREMENT,
                                    LabRequestID INT NOT NULL,
                                    ParameterID INT NOT NULL,

                                    ObservedValue VARCHAR(500) NULL,
                                    NumericValue DECIMAL(18,4) NULL,

                                    SavedParameterName VARCHAR(200) NOT NULL,
                                    SavedUnit VARCHAR(50) NULL,
                                    SavedReferenceRange VARCHAR(200) NULL,

                                    ResultFlag VARCHAR(30) NULL,
                                    ResultNotes TEXT NULL,
                                    EnteredAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

                                    PRIMARY KEY (ResultID),

                                    UNIQUE KEY UQ_LabEntry_RequestParameter
                                        (LabRequestID, ParameterID),

                                    INDEX IX_LabEntry_ParameterID (ParameterID),

                                    CONSTRAINT FK_LabEntry_Request
                                        FOREIGN KEY (LabRequestID)
                                        REFERENCES labrequests(LabRequestID),

                                    CONSTRAINT FK_LabEntry_Parameter
                                        FOREIGN KEY (ParameterID)
                                        REFERENCES laboratorytestparameters(ParameterID)

                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_unicode_ci;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261023_CLINIC_Col_01",
                            Description = "Add dispensing fields to prescription details",
                            Sql = @"
                                ALTER TABLE `PrescriptionDetails`
                                    ADD COLUMN `DispensedQuantity`
                                        DECIMAL(12,3) NOT NULL DEFAULT 0.000,
                                    ADD COLUMN `IsDispensed`
                                        TINYINT(1) NOT NULL DEFAULT 0;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261023_CLINIC_insert_tax_01",
                            Description = "Insert data to table tbl_tax",
                            Sql = @"INSERT INTO tbl_tax(name,value,description) 
                                    VALUES
                                        ('0 %', 0, ''),
                                        ('5 %', 5, ''),
                                        ('15 %', 15, ''),
                                        ('18 %', 18, '')"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261024_CLINIC_PatientBlacklist_01",
                            Description = "add new table PatientBlacklist",
                            Sql = @"
                                    CREATE TABLE IF NOT EXISTS PatientBlacklist(
	                                    BlacklistID INT NOT NULL AUTO_INCREMENT,
	                                    PatientID int NOT NULL,
	                                    BlockedUserID int NOT NULL,
	                                    BlacklistReason varchar(255) NULL,
	                                    BlacklistDate datetime NULL,
	                                    UnbanDate datetime NULL,
                                        PRIMARY KEY (`BlacklistID`)
                                    )
                                    ENGINE=InnoDB
                                    DEFAULT CHARSET=utf8mb4
                                    COLLATE=utf8mb4_general_ci;
                                    "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261024_CLINIC_RoleDiscountLimits_01",
                            Description = "Create RoleDiscountLimits table and insert default role discount limits",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS RoleDiscountLimits (
                                    RoleID INT NOT NULL,
                                    MaxDiscountLimit DECIMAL(5,2) NOT NULL,
                                    PRIMARY KEY (RoleID)
                                ) ENGINE=InnoDB
                                DEFAULT CHARSET=utf8mb4
                                COLLATE=utf8mb4_general_ci;

                                INSERT INTO RoleDiscountLimits (RoleID, MaxDiscountLimit)
                                VALUES
                                    (1, 50.00),
                                    (2, 15.00),
                                    (3, 5.00),
                                    (4, 5.00),
                                    (1004, 2.00),
                                    (1005, 2.00)
                                ON DUPLICATE KEY UPDATE
                                    MaxDiscountLimit = VALUES(MaxDiscountLimit);
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261024_CLINIC_DiscountPolicies_01",
                            Description = "Create DiscountPolicies table and insert default discount policies",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS DiscountPolicies
                                (
                                    DiscountID INT NOT NULL AUTO_INCREMENT,
                                    DiscountName VARCHAR(100) NOT NULL,
                                    MaxPercentage DECIMAL(5,2) NOT NULL,
                                    TargetType INT NOT NULL,
                                    IsActive BIT NULL DEFAULT b'1',
                                    CreatedDate DATETIME NULL,
                                    PRIMARY KEY (DiscountID)
                                ) ENGINE=InnoDB
                                DEFAULT CHARSET=utf8mb4
                                COLLATE=utf8mb4_general_ci;

                                INSERT INTO DiscountPolicies
                                (
                                    DiscountID,
                                    DiscountName,
                                    MaxPercentage,
                                    TargetType,
                                    IsActive,
                                    CreatedDate
                                )
                                VALUES
                                (
                                    1,
                                    'General Visit Discount',
                                    5.00,
                                    1,
                                    b'1',
                                    '2026-06-14 00:06:17.217'
                                ),
                                (
                                    2,
                                    'Medical Service Discount',
                                    10.00,
                                    2,
                                    b'1',
                                    '2026-06-14 00:06:17.217'
                                ),
                                (
                                    3,
                                    'Laboratory Discount',
                                    15.00,
                                    3,
                                    b'1',
                                    '2026-06-14 00:06:17.217'
                                ),
                                (
                                    4,
                                    'Medicine Discount',
                                    20.00,
                                    4,
                                    b'1',
                                    '2026-06-14 00:06:17.217'
                                )
                                ON DUPLICATE KEY UPDATE
                                    DiscountName = VALUES(DiscountName),
                                    MaxPercentage = VALUES(MaxPercentage),
                                    TargetType = VALUES(TargetType),
                                    IsActive = VALUES(IsActive),
                                    CreatedDate = VALUES(CreatedDate);
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261028_BASE_028",
                            Description = "Fix InventoryTransactions medicine foreign key to reference tbl_items",
                            Sql = @"
                                ALTER TABLE `inventorytransactions`
                                DROP FOREIGN KEY `fk_inventory_medicine`;

                                ALTER TABLE `inventorytransactions`
                                ADD CONSTRAINT `fk_inventory_medicine`
                                FOREIGN KEY (`MedicineID`)
                                REFERENCES `tbl_items` (`id`);
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261103_LAB_003_GENDER_RANGES",
                            Description = "Add male and female reference ranges to laboratory test parameters",
                            Sql = @"
                                ALTER TABLE laboratorytestparameters
                                    ADD COLUMN MaleReferenceRange VARCHAR(200) NULL,
                                    ADD COLUMN FemaleReferenceRange VARCHAR(200) NULL;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261014_004",
                            Description = "Synchronize fully paid bills with visit status",
                            Sql = @"
                                UPDATE visits V
                                INNER JOIN bills B
                                    ON B.VisitID = V.VisitID
                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        SUM(PaymentAmount) AS PaidAmount
                                    FROM payments
                                    GROUP BY BillID
                                ) PAY
                                    ON PAY.BillID = B.BillID
                                SET V.VisitStatus = 'Completed'
                                WHERE V.VisitStatus = 'Pending_Billing'
                                  AND B.PaymentStatus = 'Paid'
                                  AND COALESCE(PAY.PaidAmount, 0)
                                      >= B.TotalAmount;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261014_007",
                            Description = "Configure working days for Doctor ID 2",
                            Sql = @"
                                INSERT INTO doctorworkingdays
                                (
                                    DoctorID,
                                    DayID,
                                    StartTime,
                                    EndTime
                                )
                                SELECT
                                    2,
                                    D.DayID,
                                    '09:00:00',
                                    '17:00:00'
                                FROM days D
                                WHERE D.DayID IN (3, 4, 5, 6, 7)
                                  AND EXISTS
                                  (
                                      SELECT 1
                                      FROM doctors DR
                                      WHERE DR.DoctorID = 2
                                  )
                                  AND NOT EXISTS
                                  (
                                      SELECT 1
                                      FROM doctorworkingdays DW
                                      WHERE DW.DoctorID = 2
                                        AND DW.DayID = D.DayID
                                  );"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_009",
                            Description = "Add last modified tracking columns to appointments",
                            Sql = @"
                                ALTER TABLE appointments
                                ADD COLUMN LastModifiedDate DATETIME NULL,
                                ADD COLUMN LastModifiedByUserID INT NULL;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_014",
                            Description = "Add IsDeleted column to persons",
                            Sql = @"
                                ALTER TABLE persons
                                ADD COLUMN IsDeleted TINYINT(1) NOT NULL DEFAULT 0;
                            "
                        },
                        //add column Diagnosis to Visits
                        new DatabaseMigration
                        {
                            Version = "20261016_00014",
                            Description = "Add Diagnosis column to visits",
                            Sql = @"
                                ALTER TABLE visits
                                ADD COLUMN Diagnosis VARCHAR(500) NOT NULL DEFAULT('');
                            "
                        },
                        //add col [VisitNotes] [nvarchar](max) NULL, to Visits
                        new DatabaseMigration
                        {
                            Version = "20261016_00015",
                            Description = "Add VisitNotes column to visits",
                            Sql = @"
                                ALTER TABLE visits
                                ADD COLUMN VisitNotes VARCHAR(500) NOT NULL DEFAULT('');
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_019",
                            Description = "Add waiting queue columns to appointments",
                            Sql = @"
                                ALTER TABLE appointments
                                ADD COLUMN CallType INT NOT NULL DEFAULT 0,
                                ADD COLUMN IsCalled TINYINT(1) NOT NULL DEFAULT 0,
                                ADD COLUMN CheckInTime DATETIME NULL;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261110_LAB_BILL_COLUMNS_001A",
                            Description = "Add missing direct laboratory billing columns",
                            // Executed conditionally in ApplyMigrations below.
                            Sql = @"ALTER TABLE labrequests
                                    ADD COLUMN BillID INT NOT NULL DEFAULT 0;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261110_LAB_BILL_COLUMNS_001B",
                            Description = "Add missing direct laboratory SavedTestPrice columns",
                            // Executed conditionally in ApplyMigrations below.
                            Sql = @"ALTER TABLE labrequests
                                    ADD COLUMN SavedTestPrice DECIMAL(12,3) NOT NULL DEFAULT 0;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261017_XRAY_001",
                            Description = "Create radiology test catalog",
                            Sql = @"CREATE TABLE IF NOT EXISTS xraytests (
                                XRayTestID INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                                TestName VARCHAR(200) NOT NULL,
                                Description TEXT NULL,
                                Price DECIMAL(12,2) NOT NULL DEFAULT 0,
                                IsActive TINYINT(1) NOT NULL DEFAULT 1
                            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261017_XRAY_002",
                            Description = "Create radiology requests with stored image paths",
                            Sql = @"CREATE TABLE IF NOT EXISTS xrayrequests (
                                XRayRequestID INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                                VisitID INT NOT NULL,
                                XRayTestID INT NOT NULL,
                                RequestedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                Status VARCHAR(30) NOT NULL DEFAULT 'Ordered',
                                ClinicalNotes TEXT NULL,
                                Findings TEXT NULL,
                                Impression TEXT NULL,
                                ImagePath VARCHAR(1000) NULL,
                                ResultedAt DATETIME NULL,
                                INDEX IX_XRayRequests_Visit (VisitID),
                                INDEX IX_XRayRequests_Test (XRayTestID),
                                INDEX IX_XRayRequests_Status (Status),
                                CONSTRAINT FK_XRayRequests_Visit FOREIGN KEY (VisitID) REFERENCES visits(VisitID),
                                CONSTRAINT FK_XRayRequests_Test FOREIGN KEY (XRayTestID) REFERENCES xraytests(XRayTestID)
                            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"
                        },
                        
                        // ======================================================
                        // LABORATORY WALK-IN AND DOCTOR ORDER SUPPORT
                        // ======================================================

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_001",
                            Description = "Create laboratory orders table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS laborders
                                (
                                    LabOrderID INT NOT NULL AUTO_INCREMENT,
                                    PatientID INT NOT NULL,
                                    VisitID INT NULL,
                                    DoctorID INT NULL,
                                    RequestSource VARCHAR(30) NOT NULL DEFAULT 'WalkIn',
                                    OrderStatus VARCHAR(30) NOT NULL DEFAULT 'Ordered',
                                    ClinicalNotes TEXT NULL,
                                    RequestedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                    CreatedByUserID INT NULL,

                                    PRIMARY KEY (LabOrderID),

                                    KEY IX_LabOrders_Patient (PatientID),
                                    KEY IX_LabOrders_Visit (VisitID),
                                    KEY IX_LabOrders_Doctor (DoctorID),

                                    CONSTRAINT FK_LabOrders_Patient
                                        FOREIGN KEY (PatientID)
                                        REFERENCES patients(PatientID),

                                    CONSTRAINT FK_LabOrders_Visit
                                        FOREIGN KEY (VisitID)
                                        REFERENCES visits(VisitID),

                                    CONSTRAINT FK_LabOrders_Doctor
                                        FOREIGN KEY (DoctorID)
                                        REFERENCES doctors(DoctorID),

                                    CONSTRAINT FK_LabOrders_Creator
                                        FOREIGN KEY (CreatedByUserID)
                                        REFERENCES users(UserID)

                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_002",
                            Description = "Allow lab requests without visit",
                            Sql = @"
                                ALTER TABLE labrequests
                                MODIFY COLUMN VisitID INT NULL;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_003",
                            Description = "Add PatientID and LabOrderID to lab requests",
                            Sql = @"
                                ALTER TABLE labrequests
                                ADD COLUMN PatientID INT NULL,
                                ADD COLUMN LabOrderID INT NULL;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_004",
                            Description = "Update existing lab request patient IDs",
                            Sql = @"
                                ALTER TABLE labrequests add PatientID  int;
                                UPDATE labrequests LR
                                INNER JOIN visits V
                                    ON V.VisitID = LR.VisitID
                                SET LR.PatientID = V.PatientID
                                WHERE LR.PatientID IS NULL;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_005",
                            Description = "Make lab request PatientID required",
                            Sql = @"
                                ALTER TABLE labrequests
                                MODIFY COLUMN PatientID INT NOT NULL;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_006",
                            Description = "Add lab request patient foreign key",
                            Sql = @"
                                ALTER TABLE labrequests add LabOrderID int;
                              
                                ALTER TABLE labrequests
                                ADD CONSTRAINT FK_LabRequests_Patient
                                FOREIGN KEY (PatientID)
                                REFERENCES patients(PatientID);"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_007",
                            Description = "Add lab request order foreign key",
                            Sql = @"
                                ALTER TABLE labrequests
                                ADD CONSTRAINT FK_LabRequests_Order
                                FOREIGN KEY (LabOrderID)
                                REFERENCES laborders(LabOrderID);"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_008",
                            Description = "Allow bills without visit",
                            Sql = @"
                                ALTER TABLE bills
                                MODIFY COLUMN VisitID INT NULL;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_009",
                            Description = "Add PatientID and LabOrderID to bills",
                            Sql = @"
                                ALTER TABLE bills
                                ADD COLUMN PatientID INT NULL,
                                ADD COLUMN LabOrderID INT NULL;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_010",
                            Description = "Update existing bill patient IDs",
                            Sql = @"
                                UPDATE bills B
                                INNER JOIN visits V
                                    ON V.VisitID = B.VisitID
                                SET B.PatientID = V.PatientID
                                WHERE B.PatientID IS NULL;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_011",
                            Description = "Add bills patient foreign key",
                            Sql = @"
                                ALTER TABLE bills
                                ADD CONSTRAINT FK_Bills_Patient
                                FOREIGN KEY (PatientID)
                                REFERENCES patients(PatientID);"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_012",
                            Description = "Add bills laboratory order foreign key",
                            Sql = @"
                                ALTER TABLE bills
                                ADD CONSTRAINT FK_Bills_LabOrder
                                FOREIGN KEY (LabOrderID)
                                REFERENCES laborders(LabOrderID);"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261112_LAB_013",
                            Description = "Create index for bills laboratory orders",
                            Sql = @"
                                CREATE INDEX IX_Bills_LabOrder
                                ON bills(LabOrderID);"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261112_INVLOC_001",
                            Description = "Create warehouse locations table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_warehouse_location` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `warehouse_id` int NOT NULL DEFAULT '0',
                                    `code` varchar(50) NOT NULL DEFAULT '',
                                    `name` varchar(150) NOT NULL DEFAULT '',
                                    `active` tinyint(1) NOT NULL DEFAULT '1',
                                    `state` int NOT NULL DEFAULT '0',
                                    PRIMARY KEY (`id`),
                                    KEY `ix_warehouse_location_warehouse` (`warehouse_id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261112_INVLOC_002",
                            Description = "Create inventory location stock table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_inventory_location_stock` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `warehouse_id` int NOT NULL DEFAULT '0',
                                    `location_id` int NOT NULL DEFAULT '0',
                                    `item_id` int NOT NULL DEFAULT '0',
                                    `on_hand` decimal(20,4) NOT NULL DEFAULT '0.0000',
                                    `reserved_qty` decimal(20,4) NOT NULL DEFAULT '0.0000',
                                    `last_modified` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                    PRIMARY KEY (`id`),
                                    UNIQUE KEY `uq_inventory_location_stock`
                                        (`warehouse_id`, `location_id`, `item_id`),
                                    KEY `ix_inventory_location_stock_item` (`item_id`),
                                    KEY `ix_inventory_location_stock_location` (`location_id`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261112_INVLOC_003",
                            Description = "Create inventory location history table",
                            Sql = @"
                                CREATE TABLE IF NOT EXISTS `tbl_inventory_location_history` (
                                    `id` int NOT NULL AUTO_INCREMENT,
                                    `movement_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                    `reference_no` varchar(100) NOT NULL DEFAULT '',
                                    `reference_type` varchar(50) NOT NULL DEFAULT '',
                                    `item_id` int NOT NULL DEFAULT '0',
                                    `from_warehouse_id` int NOT NULL DEFAULT '0',
                                    `from_location_id` int NOT NULL DEFAULT '0',
                                    `to_warehouse_id` int NOT NULL DEFAULT '0',
                                    `to_location_id` int NOT NULL DEFAULT '0',
                                    `quantity` decimal(20,4) NOT NULL DEFAULT '0.0000',
                                    `status` varchar(30) NOT NULL DEFAULT 'Done',
                                    `created_by` int NOT NULL DEFAULT '0',
                                    `note` varchar(500) NOT NULL DEFAULT '',
                                    PRIMARY KEY (`id`),
                                    KEY `ix_inventory_location_history_item` (`item_id`),
                                    KEY `ix_inventory_location_history_date` (`movement_date`)
                                ) ENGINE=InnoDB
                                  DEFAULT CHARSET=utf8mb4
                                  COLLATE=utf8mb4_0900_ai_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261112_SCHEMA_001",
                            Description = "Align sales return details columns with Database 1",
                            Sql = @"
                                ALTER TABLE `salesreturndetails`
                                    CHANGE COLUMN `ReturnDetailsID` `ReturnDetailID` INT NOT NULL AUTO_INCREMENT,
                                    MODIFY COLUMN `QtyReturned` DECIMAL(12,3) NOT NULL,
                                    MODIFY COLUMN `UnitPrice` DECIMAL(12,2) NOT NULL;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261112_SCHEMA_002",
                            Description = "Align lab requests bill and saved test price columns",
                            Sql = @"
                                -- First allow BillID to accept NULL
                                ALTER TABLE `labrequests`
                                    MODIFY COLUMN `BillID` INT DEFAULT NULL;

                                -- Now convert zero bill references to NULL
                                UPDATE `labrequests`
                                SET `BillID` = NULL
                                WHERE `BillID` = 0;

                                -- Align saved test price
                                ALTER TABLE `labrequests`
                                    MODIFY COLUMN `SavedTestPrice` DECIMAL(12,2) DEFAULT NULL;

                                -- Add bill index
                                ALTER TABLE `labrequests`
                                    ADD INDEX `IX_LabRequests_BillID` (`BillID`);

                                -- Add bill foreign key
                                ALTER TABLE `labrequests`
                                    ADD CONSTRAINT `FK_LabRequests_Bill`
                                    FOREIGN KEY (`BillID`)
                                    REFERENCES `bills` (`BillID`);
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261112_SCHEMA_003",
                            Description = "Align visits diagnosis and notes columns",
                            Sql = @"
                                ALTER TABLE `visits`
                                    MODIFY COLUMN `Diagnosis` TEXT NULL,
                                    MODIFY COLUMN `VisitNotes` TEXT NULL;
                            "
                        },
                        new DatabaseMigration{ 
                            Version = "20261124_SCHEMA_01",
                            Description = "alter and allow visitId as null too.",
                            Sql = @"ALTER TABLE prescriptions
                                MODIFY COLUMN VisitID INT NULL DEFAULT NULL;"
                        },
                        //new DatabaseMigration
                        //{
                        //    Version = "20261112_SCHEMA_005",
                        //    Description = "Align X-ray test price column and unique test name index",
                        //    Sql = @"
                        //        -- Check whether Price or TestPrice already exists
                        //        SET @has_price = (
                        //            SELECT COUNT(*)
                        //            FROM information_schema.COLUMNS
                        //            WHERE TABLE_SCHEMA = DATABASE()
                        //              AND TABLE_NAME = 'xraytests'
                        //              AND COLUMN_NAME = 'Price'
                        //        );

                        //        SET @has_testprice = (
                        //            SELECT COUNT(*)
                        //            FROM information_schema.COLUMNS
                        //            WHERE TABLE_SCHEMA = DATABASE()
                        //              AND TABLE_NAME = 'xraytests'
                        //              AND COLUMN_NAME = 'TestPrice'
                        //        );

                        //        -- Rename Price, modify TestPrice, or create TestPrice
                        //        SET @xray_sql = CASE
                        //            WHEN @has_price > 0 AND @has_testprice = 0 THEN
                        //                'ALTER TABLE `xraytests`
                        //                 CHANGE COLUMN `Price` `TestPrice`
                        //                 DECIMAL(12,2) NOT NULL DEFAULT 0.00'

                        //            WHEN @has_testprice > 0 THEN
                        //                'ALTER TABLE `xraytests`
                        //                 MODIFY COLUMN `TestPrice`
                        //                 DECIMAL(12,2) NOT NULL DEFAULT 0.00'

                        //            ELSE
                        //                'ALTER TABLE `xraytests`
                        //                 ADD COLUMN `TestPrice`
                        //                 DECIMAL(12,2) NOT NULL DEFAULT 0.00'
                        //        END;

                        //        PREPARE xray_stmt FROM @xray_sql;
                        //        EXECUTE xray_stmt;
                        //        DEALLOCATE PREPARE xray_stmt;

                        //        -- Add unique index only if it does not already exist
                        //        SET @has_index = (
                        //            SELECT COUNT(*)
                        //            FROM information_schema.STATISTICS
                        //            WHERE TABLE_SCHEMA = DATABASE()
                        //              AND TABLE_NAME = 'xraytests'
                        //              AND INDEX_NAME = 'UQ_XRayTests_Name'
                        //        );

                        //        SET @index_sql = IF(
                        //            @has_index = 0,
                        //            'ALTER TABLE `xraytests`
                        //             ADD UNIQUE KEY `UQ_XRayTests_Name` (`TestName`)',
                        //            'SELECT 1'
                        //        );

                        //        PREPARE index_stmt FROM @index_sql;
                        //        EXECUTE index_stmt;
                        //        DEALLOCATE PREPARE index_stmt;
                        //    "
                        //},

/*************************************Table Views************************************************/

                        //Views  
                        new DatabaseMigration
                        {
                            Version = "20261015_VIEW_001",
                            Description = "Initial view: view_doctorsdetails",
                            Sql = @"CREATE OR REPLACE VIEW `view_doctorsdetails` AS select `d`.`DoctorID` AS `DoctorID`,`d`.`PersonID` AS `PersonID`,`p`.`FullName` AS `FullName`,`d`.`LicenseNumber` AS `LicenseNumber`,`d`.`ConsultationFees` AS `ConsultationFees`,coalesce((select group_concat(distinct `s`.`SpecializationName` order by `s`.`SpecializationName` ASC separator ', ') from (`doctorspecialties` `ds` join `specializations` `s` on((`s`.`SpecializationID` = `ds`.`SpecializationID`))) where (`ds`.`DoctorID` = `d`.`DoctorID`)),'') AS `Specializations`,coalesce((select group_concat(`dy`.`DayName` order by `dw`.`DayID` ASC separator ', ') from (`doctorworkingdays` `dw` join `days` `dy` on((`dy`.`DayID` = `dw`.`DayID`))) where (`dw`.`DoctorID` = `d`.`DoctorID`)),'') AS `WorkingDays`,coalesce(`c`.`CountryName`,'') AS `CountryName`,`d`.`IsActive` AS `IsActive` from ((`doctors` `d` left join `persons` `p` on((`p`.`PersonID` = `d`.`PersonID`))) left join `countries` `c` on((`c`.`CountryID` = `p`.`NationalityCountryID`)));"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_VIEW_002",
                            Description = "Initial view: view_visitdetails",
                            Sql = @"CREATE OR REPLACE VIEW `view_visitdetails` AS select `v`.`VisitID` AS `VisitID`,`v`.`PatientID` AS `PatientID`,`v`.`DoctorID` AS `DoctorID`,`v`.`AppointmentID` AS `AppointmentID`,`pp`.`FullName` AS `PatientName`,`dp`.`FullName` AS `DoctorName`,`v`.`VisitDate` AS `VisitDate`,`v`.`VisitStatus` AS `VisitStatus`,'' AS `Diagnosis`,(case when (`v`.`VisitStatus` = 'Open') then 'Open' when (`v`.`VisitStatus` = 'Completed') then 'Completed' else coalesce(`v`.`VisitStatus`,'') end) AS `StatusText`,`v`.`CreatedByUserID` AS `CreatedByUserID` from ((((`visits` `v` left join `patients` `p` on((`p`.`PatientID` = `v`.`PatientID`))) left join `persons` `pp` on((`pp`.`PersonID` = `p`.`PersonID`))) left join `doctors` `d` on((`d`.`DoctorID` = `v`.`DoctorID`))) left join `persons` `dp` on((`dp`.`PersonID` = `d`.`PersonID`)));"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261015_VIEW_003",
                            Description = "Initial view: view_patientswaitingfordoctors",
                            Sql = @"CREATE OR REPLACE VIEW `view_patientswaitingfordoctors` AS select `v`.`VisitID` AS `VisitID`,`v`.`AppointmentID` AS `AppointmentID`,`p`.`FullName` AS `PatientName`,`a`.`AppointmentDate` AS `CheckInTime`,`a`.`AppointmentStatus` AS `StatusText`,0 AS `IsCalled`,`d`.`PersonID` AS `DoctorPersonID` from ((((`visits` `v` join `appointments` `a` on((`a`.`AppointmentID` = `v`.`AppointmentID`))) join `patients` `pt` on((`pt`.`PatientID` = `v`.`PatientID`))) join `persons` `p` on((`p`.`PersonID` = `pt`.`PersonID`))) join `doctors` `d` on((`d`.`DoctorID` = `v`.`DoctorID`)));"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261014_005",
                            Description = "Create or repair appointments details view",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_AppointmentsDetails AS
                                SELECT
                                    A.AppointmentID,
                                    A.PatientID,
                                    PE.FullName AS PatientName,
                                    A.DoctorID,
                                    DPE.FullName AS DoctorName,
                                    A.AppointmentDate,
                                    A.AppointmentStatus,
                                    A.AppointmentStatus AS AppointmentStatusText,
                                    A.AppointmentTypeID,
                                    AT.AppointmentTypeName AS TypeName,
                                    A.AppointmentFees,
                                    A.CreatedByUserID

                                FROM appointments A

                                LEFT JOIN patients P
                                    ON A.PatientID = P.PatientID

                                LEFT JOIN persons PE
                                    ON P.PersonID = PE.PersonID

                                LEFT JOIN doctors D
                                    ON A.DoctorID = D.DoctorID

                                LEFT JOIN persons DPE
                                    ON D.PersonID = DPE.PersonID

                                LEFT JOIN appointmenttypes AT
                                    ON A.AppointmentTypeID = AT.AppointmentTypeID;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261015_008",
                            Description = "Fix appointment status text in registry",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_AppointmentsDetails AS
                                SELECT
                                    A.AppointmentID,
                                    A.PatientID,
                                    PE.FullName AS PatientName,
                                    A.DoctorID,
                                    DPE.FullName AS DoctorName,
                                    A.AppointmentDate,

                                    A.AppointmentStatus,

                                    CASE CAST(A.AppointmentStatus AS CHAR)
                                        WHEN '1' THEN 'Scheduled'
                                        WHEN '2' THEN 'InQueue'
                                        WHEN '3' THEN 'Progress'
                                        WHEN '4' THEN 'Postponed'
                                        WHEN '5' THEN 'Completed'
                                        WHEN '6' THEN 'Cancelled'
                                        WHEN '7' THEN 'Waiting_For_Vitals'
                                        WHEN '8' THEN 'Ready_For_Doctor'
                                        WHEN '9' THEN 'In_Billing'
                                        ELSE CAST(A.AppointmentStatus AS CHAR)
                                    END AS AppointmentStatusText,

                                    A.AppointmentTypeID,
                                    AT.AppointmentTypeName AS TypeName,
                                    A.AppointmentFees,
                                    A.CreatedByUserID

                                FROM appointments A

                                LEFT JOIN patients P
                                    ON A.PatientID = P.PatientID

                                LEFT JOIN persons PE
                                    ON P.PersonID = PE.PersonID

                                LEFT JOIN doctors D
                                    ON A.DoctorID = D.DoctorID

                                LEFT JOIN persons DPE
                                    ON D.PersonID = DPE.PersonID

                                LEFT JOIN appointmenttypes AT
                                    ON A.AppointmentTypeID = AT.AppointmentTypeID;"
                        },

                        new DatabaseMigration
                        {
                            Version = "20261016_010",
                            Description = "Create View_UserDetails",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_UserDetails AS
                                SELECT
                                    U.UserID,
                                    P.PersonID,
                                    P.FullName,
                                    U.UserName,
                                    R.RoleName,
                                    U.IsActive
                                FROM users U
                                INNER JOIN persons P
                                    ON U.PersonID = P.PersonID
                                INNER JOIN roles R
                                    ON U.RoleID = R.RoleID
                                WHERE P.IsDeleted = 0;
                            "
                        },
                       new DatabaseMigration
{
    Version = "20261016_011",
    Description = "Create View_PrescriptionDetails",
    Sql = @"
        CREATE OR REPLACE VIEW View_PrescriptionDetails AS
        SELECT
            P.PrescriptionID,

            DATE_FORMAT(
                P.PrescriptionDate,
                '%Y-%m-%d'
            ) AS PrescriptionDate,

            CASE
                WHEN P.PrescriptionType = 2
                    THEN 'Pharmacy Sale'
                ELSE COALESCE(
                    PP.FullName,
                    'Unknown Patient'
                )
            END AS PatientName,

            CASE
                WHEN P.PrescriptionType = 2
                    THEN 'Pharmacy System'
                ELSE COALESCE(
                    PD.FullName,
                    'Unknown Doctor'
                )
            END AS DoctorName,

            P.VisitID,

            CASE
                WHEN TRIM(P.PrescriptionStatus) IN ('1', 'Pending')
                    THEN 'Pending'

                WHEN TRIM(P.PrescriptionStatus) IN ('2', 'Waiting For Payment')
                    THEN 'Waiting For Payment'

                WHEN TRIM(P.PrescriptionStatus) IN ('3', 'Ready For Dispensing')
                    THEN 'Ready For Dispensing'

                WHEN TRIM(P.PrescriptionStatus) IN ('4', 'Dispensed')
                    THEN 'Dispensed'

                WHEN TRIM(P.PrescriptionStatus) IN
                     ('5', 'Partially Dispensed', 'PartiallyDispensed')
                    THEN 'Partially Dispensed'

                WHEN TRIM(P.PrescriptionStatus) IN ('6', 'Cancelled')
                    THEN 'Cancelled'

                ELSE 'Unknown'
            END AS Status,

            P.PrescriptionNotes AS Notes

        FROM prescriptions P

        LEFT JOIN visits V
            ON P.VisitID = V.VisitID

        LEFT JOIN patients Pat
            ON V.PatientID = Pat.PatientID

        LEFT JOIN persons PP
            ON Pat.PersonID = PP.PersonID

        LEFT JOIN doctors D
            ON V.DoctorID = D.DoctorID

        LEFT JOIN persons PD
            ON D.PersonID = PD.PersonID;
    "
},
                       new DatabaseMigration
{
    Version = "20261113_PHARMACY_001",
    Description = "Update prescription status view",
    Sql = @"
        CREATE OR REPLACE VIEW View_PrescriptionDetails AS
        SELECT
            P.PrescriptionID,

            DATE_FORMAT(
                P.PrescriptionDate,
                '%Y-%m-%d'
            ) AS PrescriptionDate,

            CASE
                WHEN P.PrescriptionType = 2
                    THEN 'Pharmacy Sale'
                ELSE COALESCE(
                    PP.FullName,
                    'Unknown Patient'
                )
            END AS PatientName,

            CASE
                WHEN P.PrescriptionType = 2
                    THEN 'Pharmacy System'
                ELSE COALESCE(
                    PD.FullName,
                    'Unknown Doctor'
                )
            END AS DoctorName,

            P.VisitID,

            CASE
                WHEN TRIM(P.PrescriptionStatus) IN ('1', 'Pending')
                    THEN 'Pending'

                WHEN TRIM(P.PrescriptionStatus) IN
                     ('2', 'Waiting For Payment')
                    THEN 'Waiting For Payment'

                WHEN TRIM(P.PrescriptionStatus) IN
                     ('3', 'Ready For Dispensing')
                    THEN 'Ready For Dispensing'

                WHEN TRIM(P.PrescriptionStatus) IN
                     ('4', 'Dispensed')
                    THEN 'Dispensed'

                WHEN TRIM(P.PrescriptionStatus) IN
                     ('5', 'Partially Dispensed', 'PartiallyDispensed')
                    THEN 'Partially Dispensed'

                WHEN TRIM(P.PrescriptionStatus) IN
                     ('6', 'Cancelled')
                    THEN 'Cancelled'

                ELSE 'Unknown'
            END AS Status,

            P.PrescriptionNotes AS Notes

        FROM prescriptions P

        LEFT JOIN visits V
            ON P.VisitID = V.VisitID

        LEFT JOIN patients Pat
            ON V.PatientID = Pat.PatientID

        LEFT JOIN persons PP
            ON Pat.PersonID = PP.PersonID

        LEFT JOIN doctors D
            ON V.DoctorID = D.DoctorID

        LEFT JOIN persons PD
            ON D.PersonID = PD.PersonID;
    "
},
                        new DatabaseMigration
                        {
                            Version = "20261016_012",
                            Description = "Create View_PatientsDetails",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_PatientsDetails AS
                                SELECT
                                    Pat.PatientID,
                                    P.PersonID,
                                    P.FullName,
                                    Pat.MedicalHistory,
                                    Pat.CreatedDate,
                                    C.CountryName,
                                    B.BloodTypeName,
                                    Pat.EmergencyContact
                                FROM persons P
                                INNER JOIN patients Pat
                                    ON P.PersonID = Pat.PersonID
                                INNER JOIN countries C
                                    ON P.NationalityCountryID = C.CountryID
                                INNER JOIN bloodtypes B
                                    ON Pat.BloodTypeID = B.BloodTypeID
                                WHERE P.IsDeleted = 0;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_013",
                            Description = "Create View_PersonDetails",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_PersonDetails AS
                                SELECT
                                    P.PersonID,
                                    P.FullName,
                                    P.DateOfBirth,

                                    CASE P.Gender
                                        WHEN 0 THEN 'Male'
                                        ELSE 'Female'
                                    END AS GenderCaption,

                                    P.PhoneNumber,
                                    C.CountryName,
                                    P.Address,
                                    P.Email

                                FROM persons P

                                INNER JOIN countries C
                                    ON P.NationalityCountryID = C.CountryID
                                WHERE P.IsDeleted = 0;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_015",
                            Description = "Create View_PersonTrashDetails",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_PersonTrashDetails AS
                                SELECT
                                    P.PersonID,
                                    P.FullName,
                                    P.DateOfBirth,

                                    CASE P.Gender
                                        WHEN 0 THEN 'Male'
                                        ELSE 'Female'
                                    END AS GenderCaption,

                                    P.PhoneNumber,
                                    C.CountryName,
                                    P.Address,
                                    P.Email

                                FROM persons P

                                INNER JOIN countries C
                                    ON P.NationalityCountryID = C.CountryID

                                WHERE P.IsDeleted = 1;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_016",
                            Description = "Create View_BillSummaries",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_BillSummaries AS
                                SELECT
                                    CONCAT(
                                        'INV-',
                                        YEAR(B.BillDate),
                                        '-',
                                        LPAD(B.BillID, 4, '0')
                                    ) AS BillNumber,

                                    B.BillID,

                                    COALESCE(P.FullName, 'Pharmacy Sale') AS PatientName,

                                    CASE
                                        WHEN B.VisitID IS NULL THEN
                                            CONCAT(
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Pharmacy Sale'
                                            )
                                        ELSE
                                            CONCAT(
                                                COALESCE(S.ServiceCount, 0),
                                                ' Servs, ',
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Presc'
                                            )
                                    END AS ItemsTotal,

                                    COALESCE(A.AppointmentFees, 0) AS AppointmentFees,

                                    COALESCE(M.TotalMedicinesOnly, 0) AS MedicinesTotal,

                                    COALESCE(S.TotalServicesOnly, 0) AS ServicesTotal,

                                    (
                                        COALESCE(S.ServiceDiscount, 0)
                                        + COALESCE(M.MedsDiscount, 0)
                                    ) AS TotalDiscount,

                                    COALESCE(M.TotalTax, 0) AS TotalTax,

                                    (
                                        COALESCE(A.AppointmentFees, 0)
                                        + COALESCE(M.TotalMedicinesNet, 0)
                                        + COALESCE(S.TotalServicesNet, 0)
                                    ) AS Subtotal,

                                    COALESCE(Pay.TotalPaid, 0) AS PaymentAmount,

                                    (
                                        COALESCE(A.AppointmentFees, 0)
                                        + COALESCE(M.TotalMedicinesNet, 0)
                                        + COALESCE(S.TotalServicesNet, 0)
                                        - COALESCE(Pay.TotalPaid, 0)
                                    ) AS BalanceDue

                                FROM bills B

                                LEFT JOIN visits V
                                    ON B.VisitID = V.VisitID

                                LEFT JOIN appointments A
                                    ON V.AppointmentID = A.AppointmentID

                                LEFT JOIN patients PA
                                    ON V.PatientID = PA.PatientID

                                LEFT JOIN persons P
                                    ON PA.PersonID = P.PersonID

                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        SUM(PaymentAmount) AS TotalPaid
                                    FROM payments
                                    GROUP BY BillID
                                ) Pay
                                    ON B.BillID = Pay.BillID

                                LEFT JOIN
                                (
                                    SELECT
                                        VisitID,

                                        COUNT(*) AS ServiceCount,

                                        SUM(
                                            SavedServicePrice * Quantity
                                        ) AS TotalServicesOnly,

                                        SUM(
                                            Discount * Quantity
                                        ) AS ServiceDiscount,

                                        SUM(
                                            (SavedServicePrice * Quantity)
                                            - (Discount * Quantity)
                                        ) AS TotalServicesNet

                                    FROM visitservices
                                    GROUP BY VisitID
                                ) S
                                    ON B.VisitID = S.VisitID

                                LEFT JOIN
                                (
                                    SELECT
                                        PR.VisitID,

                                        COUNT(DISTINCT PR.PrescriptionID)
                                            AS PrescriptionCount,

                                        COALESCE(
                                            SUM(
                                                PD.SavedMedicinePrice
                                                * PD.Quantity
                                            ), 0
                                        ) AS TotalMedicinesOnly,

                                        COALESCE(
                                            SUM(
                                                PD.DiscountAmount
                                                * PD.Quantity
                                            ), 0
                                        ) AS MedsDiscount,

                                        CAST(
                                            ROUND(
                                                COALESCE(
                                                    SUM(
                                                        CASE
                                                            WHEN PD.Quantity > 0 THEN
                                                                (
                                                                    (
                                                                        PD.SavedMedicinePrice
                                                                        * PD.Quantity
                                                                    )
                                                                    -
                                                                    (
                                                                        PD.DiscountAmount
                                                                        * PD.Quantity
                                                                    )
                                                                )
                                                                *
                                                                (
                                                                    COALESCE(MED.TaxRate, 0)
                                                                    / 100.0
                                                                )
                                                            ELSE 0
                                                        END
                                                    ), 0
                                                ),
                                                2
                                            ) AS DECIMAL(18,2)
                                        ) AS TotalTax,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.Quantity > 0 THEN
                                                        (
                                                            (
                                                                PD.SavedMedicinePrice
                                                                * PD.Quantity
                                                            )
                                                            -
                                                            (
                                                                PD.DiscountAmount
                                                                * PD.Quantity
                                                            )
                                                        )
                                                        *
                                                        (
                                                            1 +
                                                            (
                                                                COALESCE(MED.TaxRate, 0)
                                                                / 100.0
                                                            )
                                                        )
                                                    ELSE 0
                                                END
                                            ), 0
                                        ) AS TotalMedicinesNet

                                    FROM prescriptions PR

                                    LEFT JOIN prescriptiondetails PD
                                        ON PR.PrescriptionID = PD.PrescriptionID

                                    LEFT JOIN medicines MED
                                        ON PD.MedicineID = MED.MedicineID

                                    GROUP BY PR.VisitID
                                ) M
                                    ON B.VisitID = M.VisitID;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261102_001A",
                            Description = "Separate direct laboratory bill items",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_BillItems AS

                                -- Medicines belonging to normal visit bills only
                                SELECT
                                    B.BillID,

                                    CONVERT('Medicine' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT(PD.SavedMedicineName USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    PD.Quantity,
                                    PD.SavedMedicinePrice AS Price,
                                    PD.SavedMedicinePrice * PD.Quantity AS Total

                                FROM prescriptiondetails PD

                                INNER JOIN prescriptions PR
                                    ON PD.PrescriptionID = PR.PrescriptionID

                                INNER JOIN bills B
                                    ON PR.VisitID = B.VisitID

                                WHERE NOT EXISTS
                                (
                                    SELECT 1
                                    FROM labrequests LR
                                    WHERE LR.BillID = B.BillID
                                )

                                UNION ALL

                                -- Services belonging to normal visit bills only
                                SELECT
                                    B.BillID,

                                    CONVERT('Service' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT(S.ServiceName USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    VS.Quantity,
                                    VS.SavedServicePrice AS Price,
                                    VS.SavedServicePrice * VS.Quantity AS Total

                                FROM visitservices VS

                                INNER JOIN services S
                                    ON VS.ServiceID = S.ServiceID

                                INNER JOIN bills B
                                    ON VS.VisitID = B.VisitID

                                WHERE NOT EXISTS
                                (
                                    SELECT 1
                                    FROM labrequests LR
                                    WHERE LR.BillID = B.BillID
                                )

                                UNION ALL

                                -- Appointment fees on normal visit bills only
                                SELECT
                                    B.BillID,

                                    CONVERT('Appointment' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT('Appointment Fees' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    1 AS Quantity,
                                    A.AppointmentFees AS Price,
                                    A.AppointmentFees AS Total

                                FROM appointments A

                                INNER JOIN visits V
                                    ON A.AppointmentID = V.AppointmentID

                                INNER JOIN bills B
                                    ON V.VisitID = B.VisitID

                                WHERE A.AppointmentFees > 0

                                  AND NOT EXISTS
                                  (
                                      SELECT 1
                                      FROM labrequests LR
                                      WHERE LR.BillID = B.BillID
                                  )

                                UNION ALL

                                -- Exactly the test linked to this laboratory bill
                                SELECT
                                    LR.BillID,

                                    CONVERT('Laboratory' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT(LT.TestName USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    1 AS Quantity,

                                    COALESCE(
                                        LR.SavedTestPrice,
                                        LT.TestPrice,
                                        0
                                    ) AS Price,

                                    COALESCE(
                                        LR.SavedTestPrice,
                                        LT.TestPrice,
                                        0
                                    ) AS Total

                                FROM labrequests LR

                                INNER JOIN laboratorytests LT
                                    ON LT.TestID = LR.TestID

                                WHERE LR.BillID IS NOT NULL;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261102_001",
                            Description = "Add separate direct laboratory billing to invoice views",
                            Sql = @"
                                    CREATE OR REPLACE VIEW View_BillItems AS

                                    SELECT
                                        B.BillID,
                                        _utf8mb4'Medicine' COLLATE utf8mb4_general_ci AS ItemType,
                                        CONVERT(PD.SavedMedicineName USING utf8mb4)
                                            COLLATE utf8mb4_general_ci AS ItemName,
                                        PD.Quantity,
                                        PD.SavedMedicinePrice AS Price,
                                        PD.SavedMedicinePrice * PD.Quantity AS Total

                                    FROM prescriptiondetails PD

                                    INNER JOIN prescriptions PR
                                        ON PD.PrescriptionID = PR.PrescriptionID

                                    INNER JOIN bills B
                                        ON PR.VisitID = B.VisitID

                                    WHERE NOT EXISTS
                                    (
                                        SELECT 1
                                        FROM labrequests LR
                                        WHERE LR.BillID = B.BillID
                                    )

                                    UNION ALL

                                    SELECT
                                        B.BillID,
                                        _utf8mb4'Service' COLLATE utf8mb4_general_ci AS ItemType,
                                        CONVERT(S.ServiceName USING utf8mb4)
                                            COLLATE utf8mb4_general_ci AS ItemName,
                                        VS.Quantity,
                                        VS.SavedServicePrice AS Price,
                                        VS.SavedServicePrice * VS.Quantity AS Total

                                    FROM visitservices VS

                                    INNER JOIN services S
                                        ON VS.ServiceID = S.ServiceID

                                    INNER JOIN bills B
                                        ON VS.VisitID = B.VisitID

                                    WHERE NOT EXISTS
                                    (
                                        SELECT 1
                                        FROM labrequests LR
                                        WHERE LR.BillID = B.BillID
                                    )

                                    UNION ALL

                                    SELECT
                                        B.BillID,
                                        _utf8mb4'Appointment' COLLATE utf8mb4_general_ci AS ItemType,
                                        _utf8mb4'Appointment Fees' COLLATE utf8mb4_general_ci AS ItemName,
                                        1 AS Quantity,
                                        A.AppointmentFees AS Price,
                                        A.AppointmentFees AS Total

                                    FROM appointments A

                                    INNER JOIN visits V
                                        ON A.AppointmentID = V.AppointmentID

                                    INNER JOIN bills B
                                        ON V.VisitID = B.VisitID

                                    WHERE A.AppointmentFees > 0
                                      AND NOT EXISTS
                                      (
                                          SELECT 1
                                          FROM labrequests LR
                                          WHERE LR.BillID = B.BillID
                                      )

                                    UNION ALL

                                    SELECT
                                        LR.BillID,
                                        _utf8mb4'Laboratory' COLLATE utf8mb4_general_ci AS ItemType,
                                        CONVERT(LT.TestName USING utf8mb4)
                                            COLLATE utf8mb4_general_ci AS ItemName,
                                        1 AS Quantity,

                                        COALESCE(
                                            LR.SavedTestPrice,
                                            LT.TestPrice,
                                            0
                                        ) AS Price,

                                        COALESCE(
                                            LR.SavedTestPrice,
                                            LT.TestPrice,
                                            0
                                        ) AS Total

                                    FROM labrequests LR

                                    INNER JOIN laboratorytests LT
                                        ON LT.TestID = LR.TestID

                                    WHERE LR.BillID IS NOT NULL;
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261016_017",
                            Description = "Create View_BillItems",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_BillItems AS

                                -- 1. Medicine Items
                                SELECT
                                    B.BillID,
                                    'Medicine' AS ItemType,
                                    PD.SavedMedicineName AS ItemName,
                                    PD.Quantity AS Quantity,
                                    PD.SavedMedicinePrice AS Price,
                                    (
                                        PD.SavedMedicinePrice * PD.Quantity
                                    ) AS Total

                                FROM prescriptiondetails PD

                                INNER JOIN prescriptions PR
                                    ON PD.PrescriptionID = PR.PrescriptionID

                                INNER JOIN bills B
                                    ON PR.VisitID = B.VisitID

                                UNION ALL

                                -- 2. Service Items
                                SELECT
                                    B.BillID,
                                    'Service' AS ItemType,
                                    S.ServiceName AS ItemName,
                                    VS.Quantity AS Quantity,
                                    VS.SavedServicePrice AS Price,
                                    (
                                        VS.SavedServicePrice * VS.Quantity
                                    ) AS Total

                                FROM visitservices VS

                                INNER JOIN services S
                                    ON VS.ServiceID = S.ServiceID

                                INNER JOIN bills B
                                    ON VS.VisitID = B.VisitID

                                UNION ALL

                                -- 3. Appointment Fees
                                SELECT
                                    B.BillID,
                                    'Appointment' AS ItemType,
                                    'Appointment Fees' AS ItemName,
                                    1 AS Quantity,
                                    A.AppointmentFees AS Price,
                                    A.AppointmentFees AS Total

                                FROM appointments A

                                INNER JOIN visits V
                                    ON A.AppointmentID = V.AppointmentID

                                INNER JOIN bills B
                                    ON V.VisitID = B.VisitID

                                WHERE A.AppointmentFees > 0;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_018",
                            Description = "Create View_PatientsWaitingForVitals",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_PatientsWaitingForVitals AS
                                SELECT
                                    V.VisitID,
                                    A.AppointmentID,
                                    P.FullName AS PatientName,
                                    A.CheckInTime,

                                    CAST(a.AppointmentStatus AS CHAR) AS StatusText,

                                    A.IsCalled

                                FROM appointments A

                                INNER JOIN visits V
                                    ON A.AppointmentID = V.AppointmentID

                                INNER JOIN patients PT
                                    ON A.PatientID = PT.PatientID

                                INNER JOIN persons P
                                    ON PT.PersonID = P.PersonID;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261016_019",
                            Description = "Create View_WaitingPatients",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_WaitingPatients AS
                                SELECT
                                    A.AppointmentID,
                                    Pe.FullName AS PatientName,
                                    A.CallType,
                                    A.IsCalled,
                                    A.CheckInTime,
                                    A.AppointmentStatus,
                                    D.DoctorID,

                                    CASE A.AppointmentStatus
                                        WHEN 2 THEN 'In-Queue'
                                        WHEN 7 THEN 'Waiting_For_Vitals'
                                        WHEN 8 THEN 'Ready_For_Doctor'
                                        ELSE 'Unknown'
                                    END AS StatusText

                                FROM appointments A

                                INNER JOIN patients P
                                    ON A.PatientID = P.PatientID

                                INNER JOIN persons Pe
                                    ON P.PersonID = Pe.PersonID

                                INNER JOIN doctors D
                                    ON A.DoctorID = D.DoctorID;
                            "
                        },
                        // Fix existing nurse queue view without changing previous migrations.
                        new DatabaseMigration
                        {
                            Version = "20261020_NURSE_001",
                            Description = "Fix nurse vitals queue statuses and duplicate appointment rows",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_PatientsWaitingForVitals AS
                                SELECT
                                    V.VisitID,
                                    A.AppointmentID,
                                    P.FullName AS PatientName,
                                    A.CheckInTime,
                                    A.AppointmentStatus AS StatusText,
                                    A.IsCalled
                                FROM appointments A
                                INNER JOIN visits V
                                    ON V.VisitID = (
                                        SELECT MAX(V2.VisitID)
                                        FROM visits V2
                                        WHERE V2.AppointmentID = A.AppointmentID
                                    )
                                INNER JOIN patients PT
                                    ON PT.PatientID = A.PatientID
                                INNER JOIN persons P
                                    ON P.PersonID = PT.PersonID;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261020_NURSE_002",
                            Description = "Fix waiting patients view string appointment statuses",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_WaitingPatients AS
                                SELECT
                                    A.AppointmentID,
                                    Pe.FullName AS PatientName,
                                    A.CallType,
                                    A.IsCalled,
                                    A.CheckInTime,
                                    A.AppointmentStatus,
                                    D.DoctorID,
                                    A.AppointmentStatus AS StatusText
                                FROM appointments A
                                INNER JOIN patients P
                                    ON A.PatientID = P.PatientID
                                INNER JOIN persons Pe
                                    ON P.PersonID = Pe.PersonID
                                INNER JOIN doctors D
                                    ON A.DoctorID = D.DoctorID;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261023_CLINIC_01",
                            Description = "Replace medicines table with tbl_items view",
                            Sql = @"
                                DROP TABLE IF EXISTS `medicines`;

                                CREATE OR REPLACE VIEW `medicines` AS
                                SELECT
                                    i.`id` AS `MedicineID`,
                                    i.`Name` AS `MedicineName`,
                                    COALESCE(i.`sales_price`, 0) AS `MedicinePrice`,
                                    COALESCE(i.`cost_price`, 0) AS `MedicineCost`,
                                    COALESCE(i.`on_hand`, 0) AS `CurrentStock`,
                                    0.000 AS `ReorderLevel`,
                                    0.000 AS `TaxRate`
                                FROM `tbl_items` i WHERE i.`type` = '11 - Inventory Part';
                            "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261023_CLINIC_View_03",
                            Description = "Replace services table with tbl_items view",
                            Sql = @"
                                ALTER TABLE `billservices`
                                    DROP FOREIGN KEY `fk_billservices_service`;

                                DROP TABLE `services`;

                                CREATE OR REPLACE VIEW `services` AS
                                SELECT
                                    i.`id` AS `ServiceID`,
                                    i.`Name` AS `ServiceName`,
                                    COALESCE(i.`sales_price`, 0.00) AS `ServicePrice`,
                                    CASE
                                        WHEN i.`active` = 0 THEN 1
                                        ELSE 0
                                    END AS `IsActive`
                                FROM `tbl_items` i
                                WHERE i.`type` = '12 - Service';

                                ALTER TABLE `billservices`
                                    ADD CONSTRAINT `fk_billservices_item`
                                    FOREIGN KEY (`ServiceID`)
                                    REFERENCES `tbl_items` (`id`);
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261103_LAB_BATCH_002",
                            Description = "Aggregate lab billing summaries",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_BillSummaries AS
                                SELECT
                                    CONCAT(
                                        'INV-',
                                        YEAR(B.BillDate),
                                        '-',
                                        LPAD(B.BillID, 4, '0')
                                    ) AS BillNumber,

                                    B.BillID,

                                    COALESCE(P.FullName, 'Pharmacy Sale') AS PatientName,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN
                                            CONCAT(LR.TestCount, ' Lab Tests')

                                        WHEN B.VisitID IS NULL THEN
                                            CONCAT(
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Pharmacy Sale'
                                            )

                                        ELSE
                                            CONCAT(
                                                COALESCE(S.ServiceCount, 0),
                                                ' Servs, ',
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Presc'
                                            )
                                    END AS ItemsTotal,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(A.AppointmentFees, 0)
                                    END AS AppointmentFees,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(M.TotalMedicinesOnly, 0)
                                    END AS MedicinesTotal,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(S.TotalServicesOnly, 0)
                                    END AS ServicesTotal,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE
                                            COALESCE(S.ServiceDiscount, 0)
                                            + COALESCE(M.MedsDiscount, 0)
                                    END AS TotalDiscount,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(M.TotalTax, 0)
                                    END AS TotalTax,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN
                                            COALESCE(LR.LabTotal, 0)
                                        ELSE
                                            COALESCE(A.AppointmentFees, 0)
                                            + COALESCE(M.TotalMedicinesNet, 0)
                                            + COALESCE(S.TotalServicesNet, 0)
                                    END AS Subtotal,

                                    COALESCE(Pay.TotalPaid, 0) AS PaymentAmount,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN
                                            COALESCE(LR.LabTotal, 0)
                                            - COALESCE(Pay.TotalPaid, 0)
                                        ELSE
                                            COALESCE(A.AppointmentFees, 0)
                                            + COALESCE(M.TotalMedicinesNet, 0)
                                            + COALESCE(S.TotalServicesNet, 0)
                                            - COALESCE(Pay.TotalPaid, 0)
                                    END AS BalanceDue

                                FROM bills B

                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        COUNT(*) AS TestCount,
                                        SUM(
                                            COALESCE(SavedTestPrice, 0)
                                        ) AS LabTotal

                                    FROM labrequests

                                    WHERE BillID IS NOT NULL
                                      AND Status <> 'Cancelled'

                                    GROUP BY BillID

                                ) LR
                                    ON LR.BillID = B.BillID

                                LEFT JOIN visits V
                                    ON B.VisitID = V.VisitID

                                LEFT JOIN appointments A
                                    ON V.AppointmentID = A.AppointmentID

                                LEFT JOIN patients PA
                                    ON V.PatientID = PA.PatientID

                                LEFT JOIN persons P
                                    ON PA.PersonID = P.PersonID

                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        SUM(PaymentAmount) AS TotalPaid

                                    FROM payments

                                    GROUP BY BillID

                                ) Pay
                                    ON B.BillID = Pay.BillID

                                LEFT JOIN
                                (
                                    SELECT
                                        VisitID,

                                        COUNT(*) AS ServiceCount,

                                        SUM(
                                            SavedServicePrice * Quantity
                                        ) AS TotalServicesOnly,

                                        SUM(
                                            Discount * Quantity
                                        ) AS ServiceDiscount,

                                        SUM(
                                            (SavedServicePrice * Quantity)
                                            - (Discount * Quantity)
                                        ) AS TotalServicesNet

                                    FROM visitservices

                                    GROUP BY VisitID

                                ) S
                                    ON B.VisitID = S.VisitID

                                LEFT JOIN
                                (
                                    SELECT
                                        PR.VisitID,

                                        COUNT(DISTINCT PR.PrescriptionID)
                                            AS PrescriptionCount,

                                        COALESCE(
                                            SUM(
                                                PD.SavedMedicinePrice
                                                * PD.Quantity
                                            ),
                                            0
                                        ) AS TotalMedicinesOnly,

                                        COALESCE(
                                            SUM(
                                                PD.DiscountAmount
                                                * PD.Quantity
                                            ),
                                            0
                                        ) AS MedsDiscount,

                                        CAST(
                                            ROUND(
                                                COALESCE(
                                                    SUM(
                                                        CASE
                                                            WHEN PD.Quantity > 0 THEN
                                                                (
                                                                    (
                                                                        PD.SavedMedicinePrice
                                                                        * PD.Quantity
                                                                    )
                                                                    -
                                                                    (
                                                                        PD.DiscountAmount
                                                                        * PD.Quantity
                                                                    )
                                                                )
                                                                *
                                                                (
                                                                    COALESCE(MED.TaxRate, 0)
                                                                    / 100.0
                                                                )
                                                            ELSE 0
                                                        END
                                                    ),
                                                    0
                                                ),
                                                2
                                            ) AS DECIMAL(18,2)
                                        ) AS TotalTax,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.Quantity > 0 THEN
                                                        (
                                                            (
                                                                PD.SavedMedicinePrice
                                                                * PD.Quantity
                                                            )
                                                            -
                                                            (
                                                                PD.DiscountAmount
                                                                * PD.Quantity
                                                            )
                                                        )
                                                        *
                                                        (
                                                            1 +
                                                            (
                                                                COALESCE(MED.TaxRate, 0)
                                                                / 100.0
                                                            )
                                                        )
                                                    ELSE 0
                                                END
                                            ),
                                            0
                                        ) AS TotalMedicinesNet

                                    FROM prescriptions PR

                                    LEFT JOIN prescriptiondetails PD
                                        ON PR.PrescriptionID = PD.PrescriptionID

                                    LEFT JOIN medicines MED
                                        ON PD.MedicineID = MED.MedicineID

                                    GROUP BY PR.VisitID

                                ) M
                                    ON B.VisitID = M.VisitID;
                            "
                        },


                        new DatabaseMigration
                        {
                            Version = "20261110_CLINIC_FIX_DOCTORS_VIEW_001",
                            Description = "Fix View_DoctorsDetails table and restore original view",
                            Sql = @"
                                DROP TABLE IF EXISTS `view_doctorsdetails`;

                                CREATE OR REPLACE VIEW `view_doctorsdetails` AS
                                SELECT
                                    d.DoctorID AS DoctorID,
                                    d.PersonID AS PersonID,
                                    p.FullName AS FullName,
                                    d.LicenseNumber AS LicenseNumber,
                                    d.ConsultationFees AS ConsultationFees,

                                    COALESCE(
                                        (
                                            SELECT GROUP_CONCAT(
                                                DISTINCT s.SpecializationName
                                                ORDER BY s.SpecializationName ASC
                                                SEPARATOR ', '
                                            )
                                            FROM doctorspecialties ds
                                            INNER JOIN specializations s
                                                ON s.SpecializationID = ds.SpecializationID
                                            WHERE ds.DoctorID = d.DoctorID
                                        ),
                                        ''
                                    ) AS Specializations,

                                    COALESCE(
                                        (
                                            SELECT GROUP_CONCAT(
                                                dy.DayName
                                                ORDER BY dw.DayID ASC
                                                SEPARATOR ', '
                                            )
                                            FROM doctorworkingdays dw
                                            INNER JOIN days dy
                                                ON dy.DayID = dw.DayID
                                            WHERE dw.DoctorID = d.DoctorID
                                        ),
                                        ''
                                    ) AS WorkingDays,

                                    COALESCE(c.CountryName, '') AS CountryName,
                                    d.IsActive AS IsActive

                                FROM doctors d
                                LEFT JOIN persons p
                                    ON p.PersonID = d.PersonID
                                LEFT JOIN countries c
                                    ON c.CountryID = p.NationalityCountryID;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261026_001",
                            Description = "Fix View Bill Items",
                            Sql = @"
                                    CREATE OR REPLACE VIEW view_billitems AS

                                    SELECT
                                        b.BillID AS BillID,
                                        _utf8mb4'Medicine' COLLATE utf8mb4_0900_ai_ci AS ItemType,
                                        CONVERT(pd.SavedMedicineName USING utf8mb4)
                                            COLLATE utf8mb4_0900_ai_ci AS ItemName,
                                        pd.Quantity AS Quantity,
                                        pd.SavedMedicinePrice AS Price,
                                        (pd.SavedMedicinePrice * pd.Quantity) AS Total

                                    FROM prescriptiondetails pd

                                    INNER JOIN prescriptions pr
                                        ON pd.PrescriptionID = pr.PrescriptionID

                                    INNER JOIN bills b
                                        ON pr.VisitID = b.VisitID

                                    UNION ALL

                                    SELECT
                                        b.BillID AS BillID,
                                        _utf8mb4'Service' COLLATE utf8mb4_0900_ai_ci AS ItemType,
                                        CONVERT(s.ServiceName USING utf8mb4)
                                            COLLATE utf8mb4_0900_ai_ci AS ItemName,
                                        vs.Quantity AS Quantity,
                                        vs.SavedServicePrice AS Price,
                                        (vs.SavedServicePrice * vs.Quantity) AS Total

                                    FROM visitservices vs

                                    INNER JOIN services s
                                        ON vs.ServiceID = s.ServiceID

                                    INNER JOIN bills b
                                        ON vs.VisitID = b.VisitID

                                    UNION ALL

                                    SELECT
                                        b.BillID AS BillID,
                                        _utf8mb4'Appointment'
                                            COLLATE utf8mb4_0900_ai_ci AS ItemType,
                                        _utf8mb4'Appointment Fees'
                                            COLLATE utf8mb4_0900_ai_ci AS ItemName,
                                        1 AS Quantity,
                                        a.AppointmentFees AS Price,
                                        a.AppointmentFees AS Total

                                    FROM appointments a

                                    INNER JOIN visits v
                                        ON a.AppointmentID = v.AppointmentID

                                    INNER JOIN bills b
                                        ON v.VisitID = b.VisitID

                                    WHERE a.AppointmentFees > 0;
                                    "
                        },

                        new DatabaseMigration
                        {
                            Version = "20261110_CLINIC_REPAIR_BILLING_VIEWS_002",
                            Description = "Repair billing views and include linked laboratory requests",
                            Sql = @"
                        CREATE OR REPLACE VIEW `view_billitems` AS
                        SELECT B.BillID, _utf8mb4'Medicine' COLLATE utf8mb4_0900_ai_ci AS ItemType,
                               CONVERT(PD.SavedMedicineName USING utf8mb4) COLLATE utf8mb4_0900_ai_ci AS ItemName,
                               PD.Quantity, PD.SavedMedicinePrice AS Price,
                               (PD.Quantity * PD.SavedMedicinePrice) AS Total
                        FROM prescriptiondetails PD
                        JOIN prescriptions PR ON PR.PrescriptionID = PD.PrescriptionID
                        JOIN bills B ON B.VisitID = PR.VisitID
                        WHERE NOT EXISTS (SELECT 1 FROM labrequests LR WHERE LR.BillID = B.BillID)
                          AND B.BillID = (SELECT MIN(B2.BillID) FROM bills B2
                                          WHERE B2.VisitID = B.VisitID
                                            AND NOT EXISTS (SELECT 1 FROM labrequests L2 WHERE L2.BillID = B2.BillID))
                        UNION ALL
                        SELECT B.BillID, _utf8mb4'Service' COLLATE utf8mb4_0900_ai_ci,
                               CONVERT(S.ServiceName USING utf8mb4) COLLATE utf8mb4_0900_ai_ci,
                               VS.Quantity, VS.SavedServicePrice, VS.Quantity * VS.SavedServicePrice
                        FROM visitservices VS
                        JOIN services S ON S.ServiceID = VS.ServiceID
                        JOIN bills B ON B.VisitID = VS.VisitID
                        WHERE NOT EXISTS (SELECT 1 FROM labrequests LR WHERE LR.BillID = B.BillID)
                          AND B.BillID = (SELECT MIN(B2.BillID) FROM bills B2
                                          WHERE B2.VisitID = B.VisitID
                                            AND NOT EXISTS (SELECT 1 FROM labrequests L2 WHERE L2.BillID = B2.BillID))
                        UNION ALL
                        SELECT B.BillID, _utf8mb4'Appointment' COLLATE utf8mb4_0900_ai_ci,
                               _utf8mb4'Appointment Fees' COLLATE utf8mb4_0900_ai_ci,
                               1, A.AppointmentFees, A.AppointmentFees
                        FROM appointments A
                        JOIN visits V ON V.AppointmentID = A.AppointmentID
                        JOIN bills B ON B.VisitID = V.VisitID
                        WHERE A.AppointmentFees > 0
                          AND NOT EXISTS (SELECT 1 FROM labrequests LR WHERE LR.BillID = B.BillID)
                          AND B.BillID = (SELECT MIN(B2.BillID) FROM bills B2
                                          WHERE B2.VisitID = B.VisitID
                                            AND NOT EXISTS (SELECT 1 FROM labrequests L2 WHERE L2.BillID = B2.BillID))
                        UNION ALL
                        SELECT LR.BillID, _utf8mb4'Laboratory' COLLATE utf8mb4_0900_ai_ci,
                               CONVERT(LT.TestName USING utf8mb4) COLLATE utf8mb4_0900_ai_ci,
                               1, COALESCE(LR.SavedTestPrice, LT.TestPrice),
                               COALESCE(LR.SavedTestPrice, LT.TestPrice)
                        FROM labrequests LR
                        JOIN laboratorytests LT ON LT.TestID = LR.TestID
                        WHERE LR.BillID IS NOT NULL AND LR.Status <> 'Cancelled';


                                CREATE OR REPLACE VIEW View_BillSummaries AS
                                SELECT
                                    CONCAT(
                                        'INV-',
                                        YEAR(B.BillDate),
                                        '-',
                                        LPAD(B.BillID, 4, '0')
                                    ) AS BillNumber,

                                    B.BillID,

                                    COALESCE(P.FullName, 'Pharmacy Sale') AS PatientName,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN
                                            CONCAT(LR.TestCount, ' Lab Tests')

                                        WHEN B.VisitID IS NULL THEN
                                            CONCAT(
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Pharmacy Sale'
                                            )

                                        ELSE
                                            CONCAT(
                                                COALESCE(S.ServiceCount, 0),
                                                ' Servs, ',
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Presc'
                                            )
                                    END AS ItemsTotal,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(A.AppointmentFees, 0)
                                    END AS AppointmentFees,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(M.TotalMedicinesOnly, 0)
                                    END AS MedicinesTotal,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(S.TotalServicesOnly, 0)
                                    END AS ServicesTotal,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE
                                            COALESCE(S.ServiceDiscount, 0)
                                            + COALESCE(M.MedsDiscount, 0)
                                    END AS TotalDiscount,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN 0
                                        ELSE COALESCE(M.TotalTax, 0)
                                    END AS TotalTax,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN
                                            COALESCE(LR.LabTotal, 0)
                                        ELSE
                                            COALESCE(A.AppointmentFees, 0)
                                            + COALESCE(M.TotalMedicinesNet, 0)
                                            + COALESCE(S.TotalServicesNet, 0)
                                    END AS Subtotal,

                                    COALESCE(Pay.TotalPaid, 0) AS PaymentAmount,

                                    CASE
                                        WHEN LR.TestCount IS NOT NULL THEN
                                            COALESCE(LR.LabTotal, 0)
                                            - COALESCE(Pay.TotalPaid, 0)
                                        ELSE
                                            COALESCE(A.AppointmentFees, 0)
                                            + COALESCE(M.TotalMedicinesNet, 0)
                                            + COALESCE(S.TotalServicesNet, 0)
                                            - COALESCE(Pay.TotalPaid, 0)
                                    END AS BalanceDue

                                FROM bills B

                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        COUNT(*) AS TestCount,
                                        SUM(
                                            COALESCE(SavedTestPrice, 0)
                                        ) AS LabTotal

                                    FROM labrequests

                                    WHERE BillID IS NOT NULL
                                      AND Status <> 'Cancelled'

                                    GROUP BY BillID

                                ) LR
                                    ON LR.BillID = B.BillID

                                LEFT JOIN visits V
                                    ON B.VisitID = V.VisitID

                                LEFT JOIN appointments A
                                    ON V.AppointmentID = A.AppointmentID

                                LEFT JOIN patients PA
                                    ON V.PatientID = PA.PatientID

                                LEFT JOIN persons P
                                    ON PA.PersonID = P.PersonID

                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        SUM(PaymentAmount) AS TotalPaid

                                    FROM payments

                                    GROUP BY BillID

                                ) Pay
                                    ON B.BillID = Pay.BillID

                                LEFT JOIN
                                (
                                    SELECT
                                        VisitID,

                                        COUNT(*) AS ServiceCount,

                                        SUM(
                                            SavedServicePrice * Quantity
                                        ) AS TotalServicesOnly,

                                        SUM(
                                            Discount * Quantity
                                        ) AS ServiceDiscount,

                                        SUM(
                                            (SavedServicePrice * Quantity)
                                            - (Discount * Quantity)
                                        ) AS TotalServicesNet

                                    FROM visitservices

                                    GROUP BY VisitID

                                ) S
                                    ON B.VisitID = S.VisitID

                                LEFT JOIN
                                (
                                    SELECT
                                        PR.VisitID,

                                        COUNT(DISTINCT PR.PrescriptionID)
                                            AS PrescriptionCount,

                                        COALESCE(
                                            SUM(
                                                PD.SavedMedicinePrice
                                                * PD.Quantity
                                            ),
                                            0
                                        ) AS TotalMedicinesOnly,

                                        COALESCE(
                                            SUM(
                                                PD.DiscountAmount
                                                * PD.Quantity
                                            ),
                                            0
                                        ) AS MedsDiscount,

                                        CAST(
                                            ROUND(
                                                COALESCE(
                                                    SUM(
                                                        CASE
                                                            WHEN PD.Quantity > 0 THEN
                                                                (
                                                                    (
                                                                        PD.SavedMedicinePrice
                                                                        * PD.Quantity
                                                                    )
                                                                    -
                                                                    (
                                                                        PD.DiscountAmount
                                                                        * PD.Quantity
                                                                    )
                                                                )
                                                                *
                                                                (
                                                                    COALESCE(MED.TaxRate, 0)
                                                                    / 100.0
                                                                )
                                                            ELSE 0
                                                        END
                                                    ),
                                                    0
                                                ),
                                                2
                                            ) AS DECIMAL(18,2)
                                        ) AS TotalTax,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.Quantity > 0 THEN
                                                        (
                                                            (
                                                                PD.SavedMedicinePrice
                                                                * PD.Quantity
                                                            )
                                                            -
                                                            (
                                                                PD.DiscountAmount
                                                                * PD.Quantity
                                                            )
                                                        )
                                                        *
                                                        (
                                                            1 +
                                                            (
                                                                COALESCE(MED.TaxRate, 0)
                                                                / 100.0
                                                            )
                                                        )
                                                    ELSE 0
                                                END
                                            ),
                                            0
                                        ) AS TotalMedicinesNet

                                    FROM prescriptions PR

                                    LEFT JOIN prescriptiondetails PD
                                        ON PR.PrescriptionID = PD.PrescriptionID

                                    LEFT JOIN medicines MED
                                        ON PD.MedicineID = MED.MedicineID

                                    GROUP BY PR.VisitID

                                ) M
                                    ON B.VisitID = M.VisitID;
                            "
                        },


                        new DatabaseMigration
                        {
                            Version = "20261028_003",
                            Description = "Create billing list view",
                            Sql = @"
                                CREATE OR REPLACE
                                    ALGORITHM = UNDEFINED
                                    SQL SECURITY INVOKER
                                    VIEW view_bills AS
                                    SELECT
                                        b.BillID,
                                        COALESCE(
                                            b.BillNumber,
                                            CONCAT(
                                                'INV-',
                                                YEAR(b.BillDate),
                                                '-',
                                                LPAD(b.BillID, 4, '0')
                                            )
                                        ) AS BillNumber,

                                        b.VisitID,
                                        v.PatientID,
                                        p.PersonID,
                                        COALESCE(pe.FullName, 'Unknown Patient') AS PatientName,
                                        v.DoctorID,
                                        v.AppointmentID,
                                        b.BillDate,

                                        COALESCE(bs.Subtotal, 0) AS TotalAmount,
                                        b.PaymentStatus,
                                        b.CreatedByUserID,

                                        COALESCE(bs.PaymentAmount, 0) AS PaidAmount,

                                        GREATEST(
                                            COALESCE(bs.Subtotal, 0)
                                            - COALESCE(bs.PaymentAmount, 0),
                                            0
                                        ) AS BalanceDue,

                                        COALESCE(bs.ItemsTotal, '') AS ItemsTotal

                                    FROM bills b

                                    LEFT JOIN visits v
                                        ON v.VisitID = b.VisitID

                                    LEFT JOIN patients p
                                        ON p.PatientID = v.PatientID

                                    LEFT JOIN persons pe
                                        ON pe.PersonID = p.PersonID

                                    LEFT JOIN view_billsummaries bs
                                        ON bs.BillID = b.BillID;"
                        },
                      new DatabaseMigration
                      {
                          Version = "20261110_CLINIC_001_FIX_APPOINTMENTS_VIEW",
                          Description = "Repair View_AppointmentsDetails table and recreate as view",
                          Sql = @"
                            CREATE OR REPLACE VIEW View_AppointmentsDetails AS
                            SELECT
                                A.AppointmentID,
                                A.PatientID,
                                PE.FullName AS PatientName,
                                A.DoctorID,
                                DPE.FullName AS DoctorName,
                                A.AppointmentDate,
                                A.AppointmentStatus,

                                CASE CAST(A.AppointmentStatus AS CHAR)
                                    WHEN '1' THEN 'Scheduled'
                                    WHEN '2' THEN 'InQueue'
                                    WHEN '3' THEN 'Progress'
                                    WHEN '4' THEN 'Postponed'
                                    WHEN '5' THEN 'Completed'
                                    WHEN '6' THEN 'Cancelled'
                                    WHEN '7' THEN 'Waiting_For_Vitals'
                                    WHEN '8' THEN 'Ready_For_Doctor'
                                    WHEN '9' THEN 'In_Billing'
                                    ELSE CAST(A.AppointmentStatus AS CHAR)
                                END AS AppointmentStatusText,

                                A.AppointmentTypeID,
                                AT.AppointmentTypeName AS TypeName,
                                A.AppointmentFees,
                                A.CreatedByUserID

                            FROM appointments A

                            LEFT JOIN patients P
                                ON A.PatientID = P.PatientID

                            LEFT JOIN persons PE
                                ON P.PersonID = PE.PersonID

                            LEFT JOIN doctors D
                                ON A.DoctorID = D.DoctorID

                            LEFT JOIN persons DPE
                                ON D.PersonID = DPE.PersonID

                            LEFT JOIN appointmenttypes AT
                                ON A.AppointmentTypeID = AT.AppointmentTypeID;"
                      },
                      new DatabaseMigration
                      {
                          Version = "20261110_NURSE_003_FIX_VITALS_QUEUE",
                          Description = "Repair nurse vitals queue for text appointment statuses",
                          Sql = @"
                              CREATE OR REPLACE VIEW View_PatientsWaitingForVitals AS
                              SELECT
                                  V.VisitID,
                                  A.AppointmentID,
                                  PE.FullName AS PatientName,
                                  A.CheckInTime,
                                  A.AppointmentStatus AS StatusText,
                                  A.IsCalled
                              FROM appointments A
                              INNER JOIN visits V
                                  ON V.VisitID = (
                                      SELECT MAX(V2.VisitID)
                                      FROM visits V2
                                      WHERE V2.AppointmentID = A.AppointmentID
                                  )
                              INNER JOIN patients PT
                                  ON PT.PatientID = A.PatientID
                              INNER JOIN persons PE
                                  ON PE.PersonID = PT.PersonID
                              WHERE A.AppointmentStatus IN
                                  ('Waiting_For_Vitals', 'In-Queue', 'In_Queue');"
                      },
                      new DatabaseMigration
                      {
                          Version = "20261110_DOCTOR_001_FIX_READY_QUEUE",
                          Description = "Repair doctor queue using ready status and actual call/check-in fields",
                          Sql = @"
                              CREATE OR REPLACE VIEW view_patientswaitingfordoctors AS
                              SELECT
                                  V.VisitID,
                                  A.AppointmentID,
                                  PE.FullName AS PatientName,
                                  COALESCE(A.CheckInTime, A.AppointmentDate) AS CheckInTime,
                                  A.AppointmentStatus AS StatusText,
                                  COALESCE(A.IsCalled, 0) AS IsCalled,
                                  D.PersonID AS DoctorPersonID
                              FROM appointments A
                              INNER JOIN visits V
                                  ON V.VisitID = (
                                      SELECT MAX(V2.VisitID)
                                      FROM visits V2
                                      WHERE V2.AppointmentID = A.AppointmentID
                                  )
                              INNER JOIN patients PT
                                  ON PT.PatientID = A.PatientID
                              INNER JOIN persons PE
                                  ON PE.PersonID = PT.PersonID
                              INNER JOIN doctors D
                                  ON D.DoctorID = A.DoctorID
                              WHERE A.AppointmentStatus IN
                                  ('Ready_For_Doctor', 'In_Progress');"
                      },

new DatabaseMigration
{
    Version = "20261113_BILLING_PATIENT_001",
    Description = "Resolve patient names from lab requests for bills without visits",
    Sql = @"
        CREATE OR REPLACE
        ALGORITHM = UNDEFINED
        SQL SECURITY INVOKER
        VIEW view_bills AS
        SELECT
            b.BillID,
            COALESCE(
                b.BillNumber,
                CONCAT('INV-', YEAR(b.BillDate), '-',
                       LPAD(b.BillID, 4, '0'))
            ) AS BillNumber,

            b.VisitID,
            COALESCE(v.PatientID, lr.PatientID) AS PatientID,
            COALESCE(p.PersonID, lp.PersonID) AS PersonID,
            COALESCE(pe.FullName, lpe.FullName, 'Unknown Patient')
                AS PatientName,
            v.DoctorID,
            v.AppointmentID,
            b.BillDate,

            COALESCE(bs.Subtotal, 0) AS TotalAmount,
            b.PaymentStatus,
            b.CreatedByUserID,
            COALESCE(bs.PaymentAmount, 0) AS PaidAmount,

            GREATEST(
                COALESCE(bs.Subtotal, 0)
                - COALESCE(bs.PaymentAmount, 0),
                0
            ) AS BalanceDue,

            COALESCE(bs.ItemsTotal, '') AS ItemsTotal

        FROM bills b

        LEFT JOIN visits v
            ON v.VisitID = b.VisitID

        LEFT JOIN patients p
            ON p.PatientID = v.PatientID

        LEFT JOIN persons pe
            ON pe.PersonID = p.PersonID

        LEFT JOIN (
            SELECT
                BillID,
                MIN(PatientID) AS PatientID
            FROM labrequests
            WHERE BillID IS NOT NULL
              AND PatientID IS NOT NULL
            GROUP BY BillID
            HAVING COUNT(DISTINCT PatientID) = 1
        ) lr ON lr.BillID = b.BillID

        LEFT JOIN patients lp
            ON lp.PatientID = lr.PatientID

        LEFT JOIN persons lpe
            ON lpe.PersonID = lp.PersonID

        LEFT JOIN view_billsummaries bs
            ON bs.BillID = b.BillID;
    "
},

new DatabaseMigration
{
    Version = "20261112_DOCTOR_002_FIX_INQUEUE",
    Description = "Fix doctor waiting queue to include InQueue appointments",
    Sql = @"
        CREATE OR REPLACE VIEW view_patientswaitingfordoctors AS
        SELECT
            V.VisitID,
            A.AppointmentID,
            PE.FullName AS PatientName,
            COALESCE(
                A.CheckInTime,
                A.AppointmentDate
            ) AS CheckInTime,
            A.AppointmentStatus AS StatusText,
            COALESCE(A.IsCalled, 0) AS IsCalled,
            D.PersonID AS DoctorPersonID
        FROM appointments A
        INNER JOIN visits V
            ON V.VisitID = (
                SELECT MAX(V2.VisitID)
                FROM visits V2
                WHERE V2.AppointmentID = A.AppointmentID
            )
        INNER JOIN patients PT
            ON PT.PatientID = A.PatientID
        INNER JOIN persons PE
            ON PE.PersonID = PT.PersonID
        INNER JOIN doctors D
            ON D.DoctorID = A.DoctorID
        WHERE A.AppointmentStatus IN
        (
            'InQueue',
            'In-Queue',
            'In_Queue',
            'Ready_For_Doctor',
            'Progress',
            'InProgress',
            'In-Progress',
            'In_Progress'
        );"
},

                        new DatabaseMigration
                        {
                            Version = "20261119_HR_001",
                            Description = "Register employee leave requests independently of payroll",
                            Sql = @"CREATE TABLE IF NOT EXISTS `tbl_employee_leave_requests` (
                                `LeaveID` INT NOT NULL AUTO_INCREMENT,
                                `EmployeeID` INT NOT NULL,
                                `LeaveType` VARCHAR(50) NOT NULL,
                                `StartDate` DATE NOT NULL,
                                `EndDate` DATE NOT NULL,
                                `DurationDays` DECIMAL(10,2) NOT NULL,
                                `Status` VARCHAR(20) NOT NULL DEFAULT 'Pending',
                                `Notes` VARCHAR(500) NULL,
                                `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                                PRIMARY KEY (`LeaveID`),
                                KEY `IX_EmployeeLeave_EmployeeDates` (`EmployeeID`, `StartDate`, `EndDate`),
                                CONSTRAINT `FK_EmployeeLeave_Employee` FOREIGN KEY (`EmployeeID`)
                                    REFERENCES `tbl_employee` (`id`)
                            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;"
                        },
                        new DatabaseMigration
                        {
                            Version = "20261124_SCHEMA_02",
                            Description = "Update View_BillSummaries for Direct Pharmacy Sales and Dispensed Quantities",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_BillSummaries AS
                                SELECT
                                    CONCAT(
                                        'INV-',
                                        YEAR(B.BillDate),
                                        '-',
                                        LPAD(B.BillID, 4, '0')
                                    ) AS BillNumber,

                                    B.BillID,

                                    COALESCE(P.FullName, 'Pharmacy Sale') AS PatientName,

                                    CASE
                                        WHEN B.VisitID IS NULL THEN
                                            CONCAT(
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Pharmacy Sale'
                                            )
                                        ELSE
                                            CONCAT(
                                                COALESCE(S.ServiceCount, 0),
                                                ' Servs, ',
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Presc'
                                            )
                                    END AS ItemsTotal,

                                    COALESCE(A.AppointmentFees, 0) AS AppointmentFees,

                                    COALESCE(M.TotalMedicinesOnly, 0) AS MedicinesTotal,

                                    COALESCE(S.TotalServicesOnly, 0) AS ServicesTotal,

                                    (
                                        COALESCE(S.ServiceDiscount, 0)
                                        + COALESCE(M.MedsDiscount, 0)
                                    ) AS TotalDiscount,

                                    COALESCE(M.TotalTax, 0) AS TotalTax,

                                    (
                                        COALESCE(A.AppointmentFees, 0)
                                        + COALESCE(M.TotalMedicinesNet, 0)
                                        + COALESCE(S.TotalServicesNet, 0)
                                    ) AS Subtotal,

                                    COALESCE(Pay.TotalPaid, 0) AS PaymentAmount,

                                    GREATEST(
                                        (
                                            COALESCE(A.AppointmentFees, 0)
                                            + COALESCE(M.TotalMedicinesNet, 0)
                                            + COALESCE(S.TotalServicesNet, 0)
                                            - COALESCE(Pay.TotalPaid, 0)
                                        ),
                                        0
                                    ) AS BalanceDue

                                FROM bills B

                                LEFT JOIN visits V
                                    ON B.VisitID = V.VisitID

                                LEFT JOIN appointments A
                                    ON V.AppointmentID = A.AppointmentID

                                LEFT JOIN patients PA
                                    ON V.PatientID = PA.PatientID

                                LEFT JOIN persons P
                                    ON PA.PersonID = P.PersonID

                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        SUM(PaymentAmount) AS TotalPaid
                                    FROM payments
                                    GROUP BY BillID
                                ) Pay
                                    ON B.BillID = Pay.BillID

                                LEFT JOIN
                                (
                                    SELECT
                                        VisitID,

                                        COUNT(*) AS ServiceCount,

                                        SUM(
                                            SavedServicePrice * Quantity
                                        ) AS TotalServicesOnly,

                                        SUM(
                                            Discount * Quantity
                                        ) AS ServiceDiscount,

                                        SUM(
                                            (SavedServicePrice * Quantity)
                                            - (Discount * Quantity)
                                        ) AS TotalServicesNet

                                    FROM visitservices
                                    GROUP BY VisitID
                                ) S
                                    ON B.VisitID = S.VisitID

                                LEFT JOIN
                                (
                                    SELECT
                                        PR.BillID,

                                        COUNT(DISTINCT PR.PrescriptionID)
                                            AS PrescriptionCount,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.IsDispensed = 1
                                                     AND PD.DispensedQuantity > 0
                                                    THEN
                                                        PD.SavedMedicinePrice
                                                        * PD.DispensedQuantity
                                                    ELSE 0
                                                END
                                            ), 0
                                        ) AS TotalMedicinesOnly,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.IsDispensed = 1
                                                     AND PD.DispensedQuantity > 0
                                                    THEN
                                                        COALESCE(PD.DiscountAmount, 0)
                                                        * PD.DispensedQuantity
                                                    ELSE 0
                                                END
                                            ), 0
                                        ) AS MedsDiscount,

                                        CAST(
                                            ROUND(
                                                COALESCE(
                                                    SUM(
                                                        CASE
                                                            WHEN PD.IsDispensed = 1
                                                             AND PD.DispensedQuantity > 0
                                                            THEN
                                                                (
                                                                    (
                                                                        PD.SavedMedicinePrice
                                                                        - COALESCE(PD.DiscountAmount, 0)
                                                                    )
                                                                    * PD.DispensedQuantity
                                                                )
                                                                * (
                                                                    COALESCE(MED.TaxRate, 0)
                                                                    / 100.0
                                                                )
                                                            ELSE 0
                                                        END
                                                    ), 0
                                                ),
                                                2
                                            ) AS DECIMAL(18,2)
                                        ) AS TotalTax,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.IsDispensed = 1
                                                     AND PD.DispensedQuantity > 0
                                                    THEN
                                                        (
                                                            (
                                                                PD.SavedMedicinePrice
                                                                - COALESCE(PD.DiscountAmount, 0)
                                                            )
                                                            * PD.DispensedQuantity
                                                        )
                                                        * (
                                                            1 +
                                                            (
                                                                COALESCE(MED.TaxRate, 0)
                                                                / 100.0
                                                            )
                                                        )
                                                    ELSE 0
                                                END
                                            ), 0
                                        ) AS TotalMedicinesNet

                                    FROM prescriptions PR

                                    INNER JOIN prescriptiondetails PD
                                        ON PR.PrescriptionID = PD.PrescriptionID

                                    LEFT JOIN medicines MED
                                        ON PD.MedicineID = MED.MedicineID

                                    WHERE PR.BillID IS NOT NULL

                                    GROUP BY PR.BillID

                                ) M
                                    ON B.BillID = M.BillID;
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261124_SCHEMA_03",
                            Description = "Update View_BillItems for Direct Pharmacy Sales and Dispensed Quantities",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_BillItems AS

                                -- 1. Medicine Items
                                -- Supports both normal visit bills and direct pharmacy bills.
                                SELECT
                                    PR.BillID AS BillID,

                                    CONVERT('Medicine' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT(PD.SavedMedicineName USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    PD.DispensedQuantity AS Quantity,

                                    PD.SavedMedicinePrice AS Price,

                                    PD.SavedMedicinePrice * PD.DispensedQuantity AS Total

                                FROM prescriptiondetails PD

                                INNER JOIN prescriptions PR
                                    ON PR.PrescriptionID = PD.PrescriptionID

                                WHERE PR.BillID IS NOT NULL
                                  AND PD.IsDispensed = 1
                                  AND PD.DispensedQuantity > 0


                                UNION ALL


                                -- 2. Service Items
                                -- Normal visit bills only.
                                SELECT
                                    B.BillID,

                                    CONVERT('Service' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT(S.ServiceName USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    VS.Quantity,

                                    VS.SavedServicePrice AS Price,

                                    VS.SavedServicePrice * VS.Quantity AS Total

                                FROM visitservices VS

                                INNER JOIN services S
                                    ON S.ServiceID = VS.ServiceID

                                INNER JOIN bills B
                                    ON B.VisitID = VS.VisitID

                                WHERE NOT EXISTS
                                (
                                    SELECT 1
                                    FROM labrequests LR
                                    WHERE LR.BillID = B.BillID
                                )

                                  AND B.BillID =
                                  (
                                      SELECT MIN(B2.BillID)
                                      FROM bills B2
                                      WHERE B2.VisitID = B.VisitID
                                        AND NOT EXISTS
                                        (
                                            SELECT 1
                                            FROM labrequests L2
                                            WHERE L2.BillID = B2.BillID
                                        )
                                  )


                                UNION ALL


                                -- 3. Appointment Fees
                                -- Normal visit bills only.
                                SELECT
                                    B.BillID,

                                    CONVERT('Appointment' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT('Appointment Fees' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    1 AS Quantity,

                                    A.AppointmentFees AS Price,

                                    A.AppointmentFees AS Total

                                FROM appointments A

                                INNER JOIN visits V
                                    ON V.AppointmentID = A.AppointmentID

                                INNER JOIN bills B
                                    ON B.VisitID = V.VisitID

                                WHERE A.AppointmentFees > 0

                                  AND NOT EXISTS
                                  (
                                      SELECT 1
                                      FROM labrequests LR
                                      WHERE LR.BillID = B.BillID
                                  )

                                  AND B.BillID =
                                  (
                                      SELECT MIN(B2.BillID)
                                      FROM bills B2
                                      WHERE B2.VisitID = B.VisitID
                                        AND NOT EXISTS
                                        (
                                            SELECT 1
                                            FROM labrequests L2
                                            WHERE L2.BillID = B2.BillID
                                        )
                                  )


                                UNION ALL


                                -- 4. Laboratory Items
                                -- Only tests linked to this bill; cancelled tests excluded.
                                SELECT
                                    LR.BillID,

                                    CONVERT('Laboratory' USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemType,

                                    CONVERT(LT.TestName USING utf8mb4)
                                        COLLATE utf8mb4_unicode_ci AS ItemName,

                                    1 AS Quantity,

                                    COALESCE(
                                        LR.SavedTestPrice,
                                        LT.TestPrice,
                                        0
                                    ) AS Price,

                                    COALESCE(
                                        LR.SavedTestPrice,
                                        LT.TestPrice,
                                        0
                                    ) AS Total

                                FROM labrequests LR

                                INNER JOIN laboratorytests LT
                                    ON LT.TestID = LR.TestID

                                WHERE LR.BillID IS NOT NULL
                                  AND LR.Status <> 'Cancelled';
                            "
                        },
                        new DatabaseMigration
                        {
                            Version = "20261124_SCHEMA_04",
                            Description = "Add laboratory totals to View_BillSummaries",
                            Sql = @"
                                CREATE OR REPLACE VIEW View_BillSummaries AS

                                SELECT
                                    CONCAT(
                                        'INV-',
                                        YEAR(B.BillDate),
                                        '-',
                                        LPAD(B.BillID, 4, '0')
                                    ) AS BillNumber,

                                    B.BillID,

                                    COALESCE(P.FullName, 'Pharmacy Sale') AS PatientName,

                                    CASE
                                        WHEN COALESCE(L.LabCount, 0) > 0
                                            THEN CONCAT(L.LabCount, ' Lab Tests')

                                        WHEN B.VisitID IS NULL
                                            THEN CONCAT(
                                                COALESCE(M.PrescriptionCount, 0),
                                                ' Pharmacy Sale'
                                            )

                                        ELSE CONCAT(
                                            COALESCE(S.ServiceCount, 0),
                                            ' Servs, ',
                                            COALESCE(M.PrescriptionCount, 0),
                                            ' Presc'
                                        )
                                    END AS ItemsTotal,

                                    COALESCE(A.AppointmentFees, 0) AS AppointmentFees,

                                    COALESCE(M.TotalMedicinesOnly, 0) AS MedicinesTotal,

                                    COALESCE(S.TotalServicesOnly, 0) AS ServicesTotal,

                                  (
    COALESCE(S.ServiceDiscount, 0) +
    COALESCE(M.MedsDiscount, 0) +
    GREATEST(
        (
            COALESCE(A.AppointmentFees, 0) +
            COALESCE(M.TotalMedicinesNet, 0) +
            COALESCE(S.TotalServicesNet, 0) +
            COALESCE(L.TotalLaboratory, 0) -
            COALESCE(NULLIF(B.TotalAmount, 0),
                COALESCE(A.AppointmentFees, 0) +
                COALESCE(M.TotalMedicinesNet, 0) +
                COALESCE(S.TotalServicesNet, 0) +
                COALESCE(L.TotalLaboratory, 0)
            )
        ),
        0
    )
) AS TotalDiscount,
                                    COALESCE(M.TotalTax, 0) AS TotalTax,

                                    (
                                        COALESCE(A.AppointmentFees, 0) +
                                        COALESCE(M.TotalMedicinesNet, 0) +
                                        COALESCE(S.TotalServicesNet, 0) +
                                        COALESCE(L.TotalLaboratory, 0)
                                    ) AS Subtotal,

                                    COALESCE(PAY.TotalPaid, 0) AS PaymentAmount,

                                   GREATEST(
    COALESCE(
        NULLIF(B.TotalAmount, 0),
        (
            COALESCE(A.AppointmentFees, 0) +
            COALESCE(M.TotalMedicinesNet, 0) +
            COALESCE(S.TotalServicesNet, 0) +
            COALESCE(L.TotalLaboratory, 0)
        )
    ) - COALESCE(PAY.TotalPaid, 0),
    0
) AS BalanceDue

                                FROM bills B

                                LEFT JOIN visits V
                                    ON B.VisitID = V.VisitID

                                LEFT JOIN appointments A
                                    ON V.AppointmentID = A.AppointmentID

                                LEFT JOIN patients PA
                                    ON V.PatientID = PA.PatientID

                                LEFT JOIN persons P
                                    ON PA.PersonID = P.PersonID

                                -- Payments
                                LEFT JOIN
                                (
                                    SELECT
                                        BillID,
                                        SUM(PaymentAmount) AS TotalPaid
                                    FROM payments
                                    GROUP BY BillID
                                ) PAY
                                    ON B.BillID = PAY.BillID

                                -- Services belonging to the normal visit bill
                                LEFT JOIN
                                (
                                    SELECT
                                        VS.VisitID,

                                        COUNT(*) AS ServiceCount,

                                        SUM(
                                            VS.SavedServicePrice * VS.Quantity
                                        ) AS TotalServicesOnly,

                                        SUM(
                                            VS.Discount * VS.Quantity
                                        ) AS ServiceDiscount,

                                        SUM(
                                            (
                                                VS.SavedServicePrice * VS.Quantity
                                            ) -
                                            (
                                                VS.Discount * VS.Quantity
                                            )
                                        ) AS TotalServicesNet

                                    FROM visitservices VS
                                    GROUP BY VS.VisitID

                                ) S
                                    ON B.VisitID = S.VisitID

                                -- Medicines grouped by their actual bill
                                LEFT JOIN
                                (
                                    SELECT
                                        PR.BillID,

                                        COUNT(DISTINCT PR.PrescriptionID)
                                            AS PrescriptionCount,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.IsDispensed = 1
                                                     AND PD.DispensedQuantity > 0
                                                    THEN
                                                        PD.SavedMedicinePrice *
                                                        PD.DispensedQuantity
                                                    ELSE 0
                                                END
                                            ),
                                            0
                                        ) AS TotalMedicinesOnly,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.IsDispensed = 1
                                                     AND PD.DispensedQuantity > 0
                                                    THEN
                                                        COALESCE(PD.DiscountAmount, 0) *
                                                        PD.DispensedQuantity
                                                    ELSE 0
                                                END
                                            ),
                                            0
                                        ) AS MedsDiscount,

                                        CAST(
                                            ROUND(
                                                COALESCE(
                                                    SUM(
                                                        CASE
                                                            WHEN PD.IsDispensed = 1
                                                             AND PD.DispensedQuantity > 0
                                                            THEN
                                                                (
                                                                    (
                                                                        PD.SavedMedicinePrice -
                                                                        COALESCE(PD.DiscountAmount, 0)
                                                                    ) *
                                                                    PD.DispensedQuantity
                                                                ) *
                                                                (
                                                                    COALESCE(MED.TaxRate, 0) / 100.0
                                                                )
                                                            ELSE 0
                                                        END
                                                    ),
                                                    0
                                                ),
                                                2
                                            ) AS DECIMAL(18,2)
                                        ) AS TotalTax,

                                        COALESCE(
                                            SUM(
                                                CASE
                                                    WHEN PD.IsDispensed = 1
                                                     AND PD.DispensedQuantity > 0
                                                    THEN
                                                        (
                                                            (
                                                                PD.SavedMedicinePrice -
                                                                COALESCE(PD.DiscountAmount, 0)
                                                            ) *
                                                            PD.DispensedQuantity
                                                        ) *
                                                        (
                                                            1 +
                                                            (
                                                                COALESCE(MED.TaxRate, 0) / 100.0
                                                            )
                                                        )
                                                    ELSE 0
                                                END
                                            ),
                                            0
                                        ) AS TotalMedicinesNet

                                    FROM prescriptions PR

                                    INNER JOIN prescriptiondetails PD
                                        ON PR.PrescriptionID = PD.PrescriptionID

                                    LEFT JOIN medicines MED
                                        ON PD.MedicineID = MED.MedicineID

                                    WHERE PR.BillID IS NOT NULL

                                    GROUP BY PR.BillID

                                ) M
                                    ON B.BillID = M.BillID

                                -- Laboratory tests grouped by their actual bill
                                LEFT JOIN
                                (
                                    SELECT
                                        LR.BillID,

                                        COUNT(*) AS LabCount,

                                        COALESCE(
                                            SUM(
                                                COALESCE(
                                                    LR.SavedTestPrice,
                                                    LT.TestPrice,
                                                    0
                                                )
                                            ),
                                            0
                                        ) AS TotalLaboratory

                                    FROM labrequests LR

                                    INNER JOIN laboratorytests LT
                                        ON LT.TestID = LR.TestID

                                    WHERE LR.BillID IS NOT NULL
                                      AND LR.Status <> 'Cancelled'

                                    GROUP BY LR.BillID

                                ) L
                                    ON B.BillID = L.BillID

                                WHERE
                                    -- Laboratory bills contain their own laboratory items.
                                    -- Normal visit items belong to the first non-laboratory bill.
                                    (
                                        COALESCE(L.LabCount, 0) > 0

                                        OR B.BillID =
                                        (
                                            SELECT MIN(B2.BillID)
                                            FROM bills B2
                                            WHERE B2.VisitID = B.VisitID

                                              AND NOT EXISTS
                                              (
                                                  SELECT 1
                                                  FROM labrequests L2
                                                  WHERE L2.BillID = B2.BillID
                                              )
                                        )

                                        OR B.VisitID IS NULL
                                    );
                            "
                        },
                        new DatabaseMigration
{
    Version = "20261217_COA_FIX_001",

    Description = "Repair clinic revenue and cash account mappings",

    Sql = @"

        -- Consultation Revenue
        INSERT INTO tbl_coa_config (account_id, category)
        SELECT id, 'Consultation Revenue'
        FROM tbl_coa_level_4
        WHERE name = 'Consultation Revenue'
          AND code = 4101001
        ON DUPLICATE KEY UPDATE
            account_id = VALUES(account_id);


        -- Medicine Revenue
        INSERT INTO tbl_coa_config (account_id, category)
        SELECT id, 'Medicine Revenue'
        FROM tbl_coa_level_4
        WHERE name = 'Medicine Revenue'
          AND code = 4101004
        ON DUPLICATE KEY UPDATE
            account_id = VALUES(account_id);


        -- Service Revenue
        INSERT INTO tbl_coa_config (account_id, category)
        SELECT id, 'Service Revenue'
        FROM tbl_coa_level_4
        WHERE name = 'Service Revenue'
          AND code = 4101005
        ON DUPLICATE KEY UPDATE
            account_id = VALUES(account_id);


        -- Correct default cash account
        INSERT INTO tbl_coa_config (account_id, category)
        SELECT coa.id, 'Default Account For Cash'
        FROM tbl_coa_level_4 coa
        INNER JOIN tbl_coa_level_3 parent
            ON parent.id = coa.main_id
        WHERE coa.name = 'Cash On Hand'
          AND coa.code = 1102001
          AND parent.name = 'Cash & Cash Equivalents'
        ON DUPLICATE KEY UPDATE
            account_id = VALUES(account_id);


        -- Use the configured cash account for cash payments
        UPDATE tbl_coa_config cfg
        INNER JOIN tbl_coa_config cash
            ON cash.category = 'Default Account For Cash'
        SET cfg.account_id = cash.account_id
        WHERE cfg.category IN
        (
            'Invoice Payment Cash Method',
            'Purchase Payment Cash Method'
        );

    "
},

new DatabaseMigration
{
    Version = "20261222_LAB_REFUND_001",
    Description = "Add missing columns for laboratory refunds",
    Sql = @"
        ALTER TABLE salesreturndetails
            MODIFY COLUMN PrescriptionDetailsID INT NULL,
            ADD COLUMN LabRequestID INT NULL,
            ADD COLUMN ReturnType VARCHAR(50) NULL,
            ADD COLUMN RefundReason TEXT NULL;
    "
},

new DatabaseMigration
{
    Version = "20261222_XRAY_REFUND_001",
    Description = "Add X-Ray refund reference column",
    Sql = @"
        ALTER TABLE salesreturndetails
        ADD COLUMN XRayRequestID INT NULL AFTER LabRequestID;
    "
},


                  };

                // STEP 4: Apply pending migrations
                foreach (DatabaseMigration migration in migrations)
                {
                    // Check if this migration was already applied
                    using (MySqlCommand command = new MySqlCommand(@"
                        SELECT COUNT(*)
                        FROM schema_migrations
                        WHERE version = @version;",
                        connection))
                    {
                        command.Parameters.AddWithValue(
                            "@version", migration.Version);

                        long count = Convert.ToInt64(
                            command.ExecuteScalar());

                        if (count > 0)
                        {
                            Debug.WriteLine(
                                "Already applied: " +
                                migration.Version);

                            continue;
                        }
                    }

                    try
                    {
                        Debug.WriteLine(
                            "Executing migration: " + migration.Version);

                        bool shouldExecute = true;


                        if (migration.Version ==
                            "20261110_LAB_BILL_COLUMNS_001A" ||
                            migration.Version ==
                            "20261110_LAB_BILL_COLUMNS_001B")
                        {
                            string columnName =
                                migration.Version.EndsWith("001A")
                                    ? "BillID"
                                    : "SavedTestPrice";

                            using (MySqlCommand check = new MySqlCommand(@"
        SELECT COUNT(*)
        FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'labrequests'
          AND COLUMN_NAME = @ColumnName;",
                                connection))
                            {
                                check.Parameters.AddWithValue(
                                    "@ColumnName", columnName);

                                long columnCount =
                                    Convert.ToInt64(check.ExecuteScalar());

                                if (columnCount > 0)
                                {
                                    shouldExecute = false;

                                    Debug.WriteLine(
                                        "Column already exists: " +
                                        columnName +
                                        ". Skipping ALTER TABLE.");
                                }
                            }
                        }


                        if (migration.Version ==
                            "20261110_CLINIC_001_FIX_APPOINTMENTS_VIEW")
                        {
                            string tableType;

                            using (MySqlCommand check = new MySqlCommand(@"
                                    SELECT TABLE_TYPE
                                    FROM information_schema.TABLES
                                    WHERE TABLE_SCHEMA = DATABASE()
                                      AND TABLE_NAME = 'View_AppointmentsDetails';",
                                connection))
                            {
                                tableType = Convert.ToString(check.ExecuteScalar());
                            }

                            if (string.Equals(tableType, "BASE TABLE",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                string backupName =
                                    "View_AppointmentsDetails_Backup_20261110";

                                using (MySqlCommand check = new MySqlCommand(@"
                                    SELECT COUNT(*)
                                    FROM information_schema.TABLES
                                    WHERE TABLE_SCHEMA = DATABASE()
                                      AND TABLE_NAME = @name;",
                                    connection))
                                {
                                    check.Parameters.AddWithValue("@name", backupName);

                                    if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                                    {
                                        throw new InvalidOperationException(
                                            "Backup table already exists: " + backupName);
                                    }
                                }

                                using (MySqlCommand rename = new MySqlCommand(@"
                                    RENAME TABLE `View_AppointmentsDetails`
                                    TO `View_AppointmentsDetails_Backup_20261110`;",
                                    connection))
                                {
                                    rename.ExecuteNonQuery();
                                }
                            }
                        }

                        // BillNumber may already exist in older databases.
                        if (migration.Version == "20261016_021")
                        {
                            using (MySqlCommand checkCommand = new MySqlCommand(@"
                                SELECT COUNT(*)
                                FROM information_schema.COLUMNS
                                WHERE TABLE_SCHEMA = DATABASE()
                                  AND TABLE_NAME = 'bills'
                                  AND COLUMN_NAME = 'BillNumber';",
                                connection))
                            {
                                long columnCount =
                                    Convert.ToInt64(checkCommand.ExecuteScalar());

                                if (columnCount > 0)
                                {
                                    shouldExecute = false;

                                    Debug.WriteLine(
                                        "BillNumber already exists. Skipping ALTER TABLE.");
                                }
                            }
                        }

                        if (migration.Version == "20261110_CLINIC_REPAIR_BILLING_VIEWS_002")
                        {
                            // Some older installations accidentally contain BASE TABLES
                            // with these view names. Preserve their data before recreating views.
                            foreach (string viewName in new[] { "view_billitems", "view_billsummaries" })
                            {
                                string tableType;
                                using (MySqlCommand check = new MySqlCommand(@"
                                    SELECT TABLE_TYPE FROM information_schema.TABLES
                                    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @name;", connection))
                                {
                                    check.Parameters.AddWithValue("@name", viewName);
                                    tableType = Convert.ToString(check.ExecuteScalar());
                                }
                                if (string.Equals(tableType, "BASE TABLE", StringComparison.OrdinalIgnoreCase))
                                {
                                    string backup = viewName + "_backup_20261110";
                                    using (MySqlCommand check = new MySqlCommand(@"
                                        SELECT COUNT(*) FROM information_schema.TABLES
                                        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @name;", connection))
                                    {
                                        check.Parameters.AddWithValue("@name", backup);
                                        if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                                            throw new InvalidOperationException("Backup table already exists: " + backup);
                                    }
                                    using (MySqlCommand rename = new MySqlCommand(
                                        "RENAME TABLE `" + viewName + "` TO `" + backup + "`;", connection))
                                    {
                                        rename.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // Repair nurse queue objects created as BASE TABLES in older installations.
                        // Keep the old table as a backup before CREATE OR REPLACE VIEW.
                        if (migration.Version == "20261016_018" ||
                            migration.Version == "20261110_NURSE_003_FIX_VITALS_QUEUE")
                        {
                            const string queueObject = "view_patientswaitingforvitals";
                            string objectType;
                            using (MySqlCommand check = new MySqlCommand(@"
                                SELECT TABLE_TYPE
                                FROM information_schema.TABLES
                                WHERE TABLE_SCHEMA = DATABASE()
                                  AND LOWER(TABLE_NAME) = @objectName
                                LIMIT 1;", connection))
                            {
                                check.Parameters.AddWithValue("@objectName", queueObject);
                                objectType = Convert.ToString(check.ExecuteScalar());
                            }

                            if (string.Equals(objectType, "BASE TABLE",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                const string backupName =
                                    "view_patientswaitingforvitals_backup_20261110";
                                using (MySqlCommand check = new MySqlCommand(@"
                                    SELECT COUNT(*)
                                    FROM information_schema.TABLES
                                    WHERE TABLE_SCHEMA = DATABASE()
                                      AND LOWER(TABLE_NAME) = @backupName;", connection))
                                {
                                    check.Parameters.AddWithValue("@backupName", backupName);
                                    if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                                        throw new InvalidOperationException(
                                            "Nurse queue backup already exists: " + backupName +
                                            ". Check the database manually before retrying.");
                                }

                                using (MySqlCommand rename = new MySqlCommand(
                                    "RENAME TABLE `" + queueObject + "` TO `" + backupName + "`;",
                                    connection))
                                {
                                    rename.ExecuteNonQuery();
                                }
                                Debug.WriteLine("Preserved old nurse queue table as " + backupName);
                            }
                        }

                        // Preserve an old doctor queue BASE TABLE before creating its VIEW.
                        if (migration.Version == "20261110_DOCTOR_001_FIX_READY_QUEUE")
                        {
                            const string queueObject = "view_patientswaitingfordoctors";
                            const string backupName = "view_patientswaitingfordoctors_backup_20261110";
                            string objectType;
                            using (MySqlCommand check = new MySqlCommand(@"
                                SELECT TABLE_TYPE
                                FROM information_schema.TABLES
                                WHERE TABLE_SCHEMA = DATABASE()
                                  AND LOWER(TABLE_NAME) = @objectName
                                LIMIT 1;", connection))
                            {
                                check.Parameters.AddWithValue("@objectName", queueObject);
                                objectType = Convert.ToString(check.ExecuteScalar());
                            }

                            if (string.Equals(objectType, "BASE TABLE", StringComparison.OrdinalIgnoreCase))
                            {
                                using (MySqlCommand check = new MySqlCommand(@"
                                    SELECT COUNT(*)
                                    FROM information_schema.TABLES
                                    WHERE TABLE_SCHEMA = DATABASE()
                                      AND LOWER(TABLE_NAME) = @backupName;", connection))
                                {
                                    check.Parameters.AddWithValue("@backupName", backupName);
                                    if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                                        throw new InvalidOperationException(
                                            "Doctor queue backup already exists: " + backupName);
                                }

                                using (MySqlCommand rename = new MySqlCommand(
                                    "RENAME TABLE `" + queueObject + "` TO `" + backupName + "`;",
                                    connection))
                                {
                                    rename.ExecuteNonQuery();
                                }
                                Debug.WriteLine("Preserved old doctor queue table as " + backupName);
                            }
                        }

                        // Add gender-specific laboratory ranges only when missing.
                        // Handles new databases and partially upgraded installations.
                        if (migration.Version == "20261103_LAB_003_GENDER_RANGES")
                        {
                            shouldExecute = false;
                            foreach (string columnName in new[] { "MaleReferenceRange", "FemaleReferenceRange" })
                            {
                                using (MySqlCommand check = new MySqlCommand(@"
                                    SELECT COUNT(*) FROM information_schema.COLUMNS
                                    WHERE TABLE_SCHEMA = DATABASE()
                                      AND TABLE_NAME = 'laboratorytestparameters'
                                      AND COLUMN_NAME = @columnName;", connection))
                                {
                                    check.Parameters.AddWithValue("@columnName", columnName);
                                    if (Convert.ToInt64(check.ExecuteScalar()) == 0)
                                    {
                                        // columnName is from the fixed allowlist above, not user input.
                                        using (MySqlCommand add = new MySqlCommand(
                                            "ALTER TABLE `laboratorytestparameters` ADD COLUMN `" +
                                            columnName + "` VARCHAR(200) NULL;", connection))
                                        {
                                            add.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }
                        }

                        if (shouldExecute)
                        {
                            using (MySqlCommand command =
                                new MySqlCommand(migration.Sql, connection))
                            {
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        throw new InvalidOperationException(
                            "Database migration failed: " +
                            migration.Version + Environment.NewLine +
                            migration.Description + Environment.NewLine +
                            ex.Message,
                            ex);
                    }

                    // Save migration history after successful execution
                    using (MySqlCommand command = new MySqlCommand(@"
                        INSERT INTO schema_migrations
                            (version, description)
                        VALUES
                            (@version, @description);",
                        connection))
                    {
                        command.Parameters.AddWithValue(
                            "@version", migration.Version);

                        command.Parameters.AddWithValue(
                            "@description", migration.Description);

                        command.ExecuteNonQuery();
                    }

                    Debug.WriteLine(
                        "Migration applied: " +
                        migration.Version);
                }

                Debug.WriteLine(
                    "All database migrations completed.");
            }
        }
    }
}
