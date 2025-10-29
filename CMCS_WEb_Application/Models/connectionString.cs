using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Intrinsics.X86;
using System.Security.Claims;

namespace CMCS_WEb_Application.Models
{
    public class connectionString
    {
        public string connects()
        {
            return @"Server=(localdb)\claim_system;Database=claims_database";
        }
       /* -- Creating the database: claims_database
CREATE DATABASE claims_database;
        USE claims_database;

-- Creating table: Users
CREATE TABLE Users(
    userID int NOT NULL,
    full_names varchar (100) NULL,
    email varchar(100) NULL,
    role varchar(100) NULL,
    password varchar(100) NULL
);

-- Inserting data into table: Users
INSERT INTO Users(userID, full_names, email, role, password) VALUES('8', 'gugule', 'gu3@gmail.com', 'Lecturer', '123456');
        INSERT INTO Users(userID, full_names, email, role, password) VALUES('9', 'ntombi', 'ntombi3@gmail.com', 'Admin', '147');
        INSERT INTO Users(userID, full_names, email, role, password) VALUES('10', 'simpliwe', 'phiwe@gmail', 'Lecturer', 'abec');
        INSERT INTO Users(userID, full_names, email, role, password) VALUES('11', 'amukelani', 'amu@gmail', 'Admin', '100');

-- Creating table: Claims
CREATE TABLE Claims(
    claimID int NOT NULL,
    userID int NULL,
    FacallyName nvarchar (255) NULL,
    ModuleName nvarchar(255) NULL,
    Hourworked int NULL,
    Hourlyrate int NULL,
    TotalAmount int NULL,
    claim_status nvarchar(50) NULL,
    creating_date datetime  NULL,
    SupportingDocuments varbinary(1) NULL
);

-- Inserting data into table: Claims
INSERT INTO Claims(claimID, userID, FacallyName, ModuleName, Hourworked, Hourlyrate, TotalAmount, claim_status, creating_date, SupportingDocuments) VALUES('4', '8', 'DISD', 'PDATABASE', '122', '1235', '150670', 'Declined', '10/25/2025 2:44:56 AM', NULL);
        INSERT INTO Claims(claimID, userID, FacallyName, ModuleName, Hourworked, Hourlyrate, TotalAmount, claim_status, creating_date, SupportingDocuments) VALUES('5', '10', 'education', 'English', '5', '2', '10', 'Approved', '10/25/2025 6:14:08 AM', NULL);
        INSERT INTO Claims(claimID, userID, FacallyName, ModuleName, Hourworked, Hourlyrate, TotalAmount, claim_status, creating_date, SupportingDocuments) VALUES('6', '8', 'education', 'English', '5', '2', '10', 'Declined', '10/25/2025 7:40:27 AM', NULL);
        INSERT INTO Claims(claimID, userID, FacallyName, ModuleName, Hourworked, Hourlyrate, TotalAmount, claim_status, creating_date, SupportingDocuments) VALUES('7', '8', 'education', 'English', '5', '2', '10', 'Pending', '10/25/2025 9:07:08 AM', NULL);

        */

    }
}


    
   
