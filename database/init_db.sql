-- MariaDB

DROP TABLE IF EXISTS RoomReservation;
DROP TABLE IF EXISTS BookingExtras;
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
  SSN          VARCHAR(128) NOT NULL UNIQUE,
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

CREATE TABLE BookingExtras (
  Id        INT NOT NULL AUTO_INCREMENT,
  BookingId INT NOT NULL,
  Name      VARCHAR(128) NOT NULL,
  Price     DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_BookingExtras_BookingId FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);

CREATE TABLE RoomReservation (
  Id             INT NOT NULL AUTO_INCREMENT,
  GuestId        INT NOT NULL,
  RoomId         INT NOT NULL,
  BookingId      INT NOT NULL,
  CheckInDate    DATE NOT NULL,
  CheckOutDate   DATE NOT NULL,
  ActualCheckIn  DATE NOT NULL,
  ActualCheckOut DATE NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_RoomReservation_GuestId FOREIGN KEY (GuestId) REFERENCES Guest(Id),
  CONSTRAINT FK_RoomReservation_RoomId FOREIGN KEY (RoomId) REFERENCES Room(Id),
  CONSTRAINT FK_RoomReservation_BookingId FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);

ALTER TABLE Room
ADD CONSTRAINT UQ_Room_RoomNumber UNIQUE (RoomNumber);

ALTER TABLE Guest
ADD CONSTRAINT UQ_Guest_Email UNIQUE (Email);

ALTER TABLE Guest
ADD CONSTRAINT UQ_Guest_SSN UNIQUE (SSN);

-- Guests
INSERT INTO Guest (Id, FName, LName, MobileNumber, Email, SSN)
VALUES
(1, 'John', 'Smith', '+15551234567', 'john.smith@email.com', '123-45-6789'),
(2, 'Emma', 'Johnson', '+15552345678', 'emma.johnson@email.com', '234-56-7890'),
(3, 'Michael', 'Brown', '+15553456789', 'michael.brown@email.com', '345-67-8901'),
(4, 'Sophia', 'Davis', '+15554567890', 'sophia.davis@email.com', '456-78-9012'),
(5, 'James', 'Wilson', '+15555678901', 'james.wilson@email.com', '567-89-0123');

-- Rooms
INSERT INTO Room (Id, RoomNumber, Type, Capacity, RatePerNight)
VALUES
(1, 101, 'Single', 1, 89.99),
(2, 102, 'Single', 1, 89.99),
(3, 201, 'Double', 2, 129.99),
(4, 202, 'Double', 2, 129.99),
(5, 301, 'Suite', 4, 249.99);

-- Bookings
INSERT INTO Booking (Id, Status, Cost, BookingDate)
VALUES
(1, 'Confirmed', 269.97, '2026-01-10'),
(2, 'Completed', 519.96, '2026-02-15'),
(3, 'Confirmed', 249.99, '2026-03-05'),
(4, 'Cancelled', 0.00, '2026-03-20'),
(5, 'Completed', 389.97, '2026-04-01');

-- Room Reservations
INSERT INTO RoomReservation
(Id, GuestId, RoomId, BookingId, CheckInDate, CheckOutDate, ActualCheckIn, ActualCheckOut)
VALUES
(1, 1, 3, 1, '2026-05-01', '2026-05-03', '2026-05-01', NULL),
(2, 2, 5, 2, '2026-04-10', '2026-04-12', '2026-04-10', '2026-04-12'),
(3, 3, 1, 3, '2026-06-01', '2026-06-02', NULL, NULL),
(4, 4, 4, 4, '2026-07-15', '2026-07-18', NULL, NULL),
(5, 5, 3, 5, '2026-03-01', '2026-03-03', '2026-03-01', '2026-03-03');

-- Booking Extras
INSERT INTO BookingExtras (Id, BookingId, Name, Price)
VALUES
(1, 1, 'Breakfast', 19.99),
(2, 1, 'Airport Shuttle', 35.00),
(3, 2, 'Spa Package', 79.99),
(4, 3, 'Late Checkout', 25.00),
(5, 5, 'Breakfast', 19.99),
(6, 5, 'Parking', 15.00);

-- Reviews
INSERT INTO Review (Id, BookingId, Rating, Message, ReviewDate)
VALUES
(1, 2, 5, 'Excellent service and very clean room.', '2026-04-13'),
(2, 5, 4, 'Comfortable stay, breakfast was great.', '2026-03-04');