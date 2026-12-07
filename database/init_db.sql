-- MariaDB

DROP TABLE IF EXISTS RoomReservation;
DROP TABLE IF EXISTS BookingService;
DROP TABLE IF EXISTS Service;
DROP TABLE IF EXISTS Review;
DROP TABLE IF EXISTS Booking;
DROP TABLE IF EXISTS Room;
DROP TABLE IF EXISTS Guest;

CREATE TABLE Guest (
  Id           INT NOT NULL AUTO_INCREMENT,
  FName        VARCHAR(128) NOT NULL,
  LName        VARCHAR(128) NOT NULL,
  MobileNumber VARCHAR(128) NOT NULL,
  Email        VARCHAR(128) NOT NULL UNIQUE,
  PRIMARY KEY (Id)
);

CREATE TABLE Room (
  Id           INT NOT NULL AUTO_INCREMENT,
  RoomNumber   INT NOT NULL UNIQUE,
  Type         VARCHAR(128) NOT NULL,
  Capacity     INT NOT NULL,
  RatePerNight DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (Id)
);

CREATE TABLE Booking (
  Id          INT NOT NULL AUTO_INCREMENT,
  Status      VARCHAR(128) NOT NULL,
  Cost        DECIMAL(10,2) NOT NULL,
  BookingDate DATE NOT NULL,
  PRIMARY KEY (Id)
);

CREATE TABLE Review (
  Id         INT NOT NULL AUTO_INCREMENT,
  BookingId  INT NOT NULL,
  Rating     INT NOT NULL,
  Message    VARCHAR(1024) NOT NULL,
  ReviewDate DATE NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_Review_BookingId FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);

CREATE TABLE Service (
  Id    INT NOT NULL AUTO_INCREMENT,
  Name  VARCHAR(128) NOT NULL,
  Price DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (Id)
);

CREATE TABLE BookingService (
  Id        INT NOT NULL AUTO_INCREMENT,
  BookingId INT NOT NULL,
  ServiceId INT NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_BookingService_BookingId FOREIGN KEY (BookingId) REFERENCES Booking(Id),
  CONSTRAINT FK_BookingService_ServiceId FOREIGN KEY (ServiceId) REFERENCES Service(Id)
);

CREATE TABLE RoomReservation (
  Id             INT NOT NULL AUTO_INCREMENT,
  GuestId        INT NOT NULL,
  RoomId         INT NOT NULL,
  BookingId      INT NOT NULL,
  CheckInDate    DATE NOT NULL,
  CheckOutDate   DATE NOT NULL,
  ActualCheckIn  DATE NULL,
  ActualCheckOut DATE NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_RoomReservation_GuestId FOREIGN KEY (GuestId) REFERENCES Guest(Id),
  CONSTRAINT FK_RoomReservation_RoomId FOREIGN KEY (RoomId) REFERENCES Room(Id),
  CONSTRAINT FK_RoomReservation_BookingId FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);


ALTER TABLE Room
ADD CONSTRAINT UQ_Room_RoomNumber UNIQUE (RoomNumber);

ALTER TABLE Guest
ADD CONSTRAINT UQ_Guest_Email UNIQUE (Email);

-- Guest
INSERT INTO Guest (Id, FName, LName, MobileNumber, Email) VALUES
(1, 'John', 'Smith', '+46701234567', 'john.smith@email.com'),
(2, 'Emma', 'Johnson', '+46707654321', 'emma.johnson@email.com'),
(3, 'Michael', 'Brown', '+46709876543', 'michael.brown@email.com'),
(4, 'Sophia', 'Davis', '+46705556677', 'sophia.davis@email.com'),
(5, 'William', 'Wilson', '+46701112233', 'william.wilson@email.com');

-- Room
INSERT INTO Room (Id, RoomNumber, Type, Capacity, RatePerNight) VALUES
(1, 101, 'Single', 1, 89.99),
(2, 102, 'Double', 2, 129.99),
(3, 201, 'Suite', 4, 249.99),
(4, 202, 'Double', 2, 139.99),
(5, 301, 'Deluxe Suite', 6, 399.99);

-- Booking
INSERT INTO Booking (Id, Status, Cost, BookingDate) VALUES
(1, 'Completed', 269.98, '2026-10-01'),
(2, 'Confirmed', 519.98, '2026-11-12'),
(3, 'Completed', 129.99, '2026-09-18'),
(4, 'Checked-In', 799.98, '2026-12-01'),
(5, 'Cancelled', 0.00, '2026-11-20');

-- Service
INSERT INTO Service (Id, Name, Price) VALUES
(1, 'Breakfast Buffet', 15.00),
(2, 'Airport Shuttle', 25.00),
(3, 'Spa Access', 50.00),
(4, 'Laundry Service', 12.50),
(5, 'Room Service Dinner', 35.00);

-- RoomReservation
INSERT INTO RoomReservation
(Id, GuestId, RoomId, BookingId, CheckInDate, CheckOutDate, ActualCheckIn, ActualCheckOut)
VALUES
(1, 1, 2, 1, '2026-10-15', '2026-10-17', '2026-10-15', '2026-10-17'),
(2, 2, 3, 2, '2026-12-20', '2026-12-22', NULL, NULL),
(3, 3, 1, 3, '2026-09-25', '2026-09-26', '2026-09-25', '2026-09-26'),
(4, 4, 5, 4, '2026-12-05', '2026-12-07', '2026-12-05', NULL),
(5, 5, 4, 5, '2026-12-28', '2026-12-30', NULL, NULL);

-- BookingService
INSERT INTO BookingService (Id, BookingId, ServiceId) VALUES
(1, 1, 1),
(2, 1, 5),
(3, 2, 2),
(4, 2, 3),
(5, 4, 1),
(6, 4, 3),
(7, 4, 5);

-- Review
INSERT INTO Review (Id, BookingId, Rating, Message, ReviewDate) VALUES
(1, 1, 5, 'Excellent stay, very clean room and friendly staff.', '2026-10-18'),
(2, 3, 4, 'Comfortable room and good breakfast.', '2026-09-27');