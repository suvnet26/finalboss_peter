-- MariaDB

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
  Email        VARCHAR(128) NOT NULL,
  SSN          VARCHAR(128) NOT NULL,
  PRIMARY KEY (Id)
);

CREATE TABLE Room (
  id         INT NOT NULL AUTO_INCREMENT,
  RoomNumber INT NOT NULL,
  Type       VARCHAR(128) NOT NULL,
  Capacity   INT NOT NULL,
  RatePerNight       DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (id)
);

CREATE TABLE Booking (
  Id           INT NOT NULL AUTO_INCREMENT,
  Status       VARCHAR(128) NOT NULL,
  GuestID      INT NOT NULL,
  RoomID       INT NOT NULL,
  Cost         DECIMAL(10,2) NOT NULL,
  BookingDate  DATE NOT NULL,
  CheckInDate  DATE NOT NULL,
  CheckOutDate DATE NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_Booking_GuestID FOREIGN KEY (GuestID) REFERENCES Guest(Id),
  CONSTRAINT FK_Booking_RoomID FOREIGN KEY (RoomID) REFERENCES Room(id)
);

CREATE TABLE Review (
  id         INT NOT NULL AUTO_INCREMENT,
  BookingId  INT NOT NULL,
  Rating     INT NOT NULL,
  Message    VARCHAR(1024) NOT NULL,
  ReviewDate DATE NOT NULL,
  PRIMARY KEY (id),
  CONSTRAINT FK_Review_BookingId FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);

CREATE TABLE BookingExtras (
  id        INT NOT NULL AUTO_INCREMENT,
  BookingId INT NOT NULL,
  Name      VARCHAR(128) NOT NULL,
  Price     DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (id),
  CONSTRAINT FK_BookingExtras_BookingId FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);

ALTER TABLE Room
ADD CONSTRAINT UQ_Room_RoomNumber UNIQUE (RoomNumber);

ALTER TABLE Guest
ADD CONSTRAINT UQ_Guest_Email UNIQUE (Email);

ALTER TABLE Guest
ADD CONSTRAINT UQ_Guest_SSN UNIQUE (SSN);

-- Guests
INSERT INTO Guest (FName, LName, MobileNumber, Email, SSN) VALUES
('Darth', 'Vader', '555-1001', 'darth.vader@email.com', '123-45-6789'),
('Luke', 'Skywalker', '555-1002', 'luke.skywalker@email.com', '234-56-7890'),
('Han', 'Solo', '555-1003', 'han.solo@email.com', '345-67-8901'),
('Boba', 'Fett', '555-1004', 'boba.fett@email.com', '456-78-9012'),
('Lando', 'Calrissian', '555-1005', 'lando.calrissian@email.com', '567-89-0123'),
('Leia', 'Organa', '555-1006', 'leia.organa@email.com', '678-90-1234'),
('Obi-Wan', 'Kenobi', '555-1007', 'obiwan.kenobi@email.com', '789-01-2345'),
('Ahsoka', 'Tano', '555-1008', 'ahsola.tano@email.com', '890-12-3456');

-- Rooms
INSERT INTO Room (RoomNumber, Type, Capacity, RatePerNight) VALUES
(101, 'Single', 1, 890.00),
(102, 'Single', 1, 890.00),
(103, 'Double', 2, 1290.00),
(104, 'Double', 2, 1290.00),
(201, 'Deluxe', 2, 1790.00),
(202, 'Deluxe', 2, 1790.00),
(301, 'Suite', 4, 2990.00),
(302, 'Presidential Suite', 6, 4999.00);

-- Bookings
INSERT INTO Booking
(Status, GuestID, RoomID, Cost, BookingDate, CheckInDate, CheckOutDate)
VALUES
('Completed', 1, 1, 269.97, '2024-01-10', '2024-02-01', '2024-02-04'),
('Completed', 2, 5, 359.98, '2024-02-15', '2024-03-10', '2024-03-12'),
('Checked Out', 3, 3, 259.98, '2024-03-01', '2024-03-15', '2024-03-17'),
('Confirmed', 4, 7, 599.98, '2024-04-12', '2024-06-01', '2024-06-03'),
('Confirmed', 5, 4, 389.97, '2024-04-20', '2024-06-10', '2024-06-13'),
('Cancelled', 6, 8, 0.00, '2024-05-05', '2024-07-01', '2024-07-05'),
('Completed', 7, 6, 539.97, '2024-05-15', '2024-05-20', '2024-05-23'),
('Confirmed', 8, 2, 179.98, '2024-05-20', '2024-08-01', '2024-08-03'),
('Confirmed', '8', 8, 600.00, '2026-10-10','2026-11-24', '2026-12-12');
-- Reviews
INSERT INTO Review
(BookingId, Rating, Message, ReviewDate)
VALUES
(1, 5, 'Excellent room and very friendly staff.', '2024-02-05'),
(2, 4, 'Comfortable stay and good location.', '2024-03-13'),
(3, 3, 'Room was nice, but check-in took too long.', '2024-03-18'),
(7, 5, 'Fantastic deluxe room and great breakfast.', '2024-05-24');

-- Booking Extras
INSERT INTO BookingExtras
(BookingId, Name, Price)
VALUES
(1, 'Breakfast Package', 399.00),
(1, 'Airport Shuttle', 250.00),
(2, 'Spa Access', 500.00),
(3, 'Breakfast Package', 190.00),
(4, 'Room Service', 450.00),
(4, 'Parking', 200.00),
(7, 'Laundry Service', 150.00),
(7, 'Dinner Package', 600.00);