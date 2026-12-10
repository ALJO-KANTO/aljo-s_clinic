-- DEVELOPMENT DATABASE ONLY. Does not post to central clinic bills or accounting.
-- Confirm you are connected to an isolated copy before executing.
CREATE TABLE IF NOT EXISTS xr_sandbox_bills (
 BillID INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
 RequestID INT NOT NULL UNIQUE,
 Total DECIMAL(18,2) NOT NULL,
 CreatedBy INT NOT NULL,
 CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 CHECK (Total >= 0)
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS xr_sandbox_payments (
 PaymentID INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
 BillID INT NOT NULL,
 Amount DECIMAL(18,2) NOT NULL,
 Method VARCHAR(30) NOT NULL,
 Reference VARCHAR(150) NOT NULL DEFAULT '',
 ReceivedBy INT NOT NULL,
 OperationID CHAR(32) NOT NULL UNIQUE,
 PaidAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 CONSTRAINT FK_XRSandboxPayment_Bill FOREIGN KEY (BillID) REFERENCES xr_sandbox_bills(BillID),
 CHECK (Amount > 0), INDEX IX_XRSandboxPayment_BillDate(BillID,PaidAt)
) ENGINE=InnoDB;
