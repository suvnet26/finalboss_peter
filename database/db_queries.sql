
# Check what extras we currently offer
SELECT * FROM Service;

# Check all past or current guests
SELECT * FROM Guest;

# Check all room types
SELECT * FROM Room;

# List all RoomReservations
SELECT * FROM RoomReservation;

# List all Bookings
SELECT * FROM Booking;

# Add a new guest
INSERT INTO Guest(fname, lname, mobilenumber, email)
VALUES ('Darth', 'Vader', '01230213', 'darth.vader@email.com');

# List guests currently staying in the hotel
SELECT DISTINCT g.* FROM Guest g
JOIN RoomReservation rr ON g.Id = rr.GuestId
WHERE rr.ActualCheckIn IS NOT NULL
  AND rr.ActualCheckOut IS NULL;

# Check all currently available rooms
SELECT r.RoomNumber, r.Type FROM Room r
WHERE r.Id NOT IN (
    SELECT rr.RoomId
    FROM RoomReservation rr
    WHERE rr.ActualCheckIn IS NOT NULL
      AND rr.ActualCheckOut IS NULL
);

# Get which room a specific guest is staying in
SELECT r.RoomNumber, r.Type FROM Guest g
JOIN RoomReservation rr ON g.Id = rr.GuestId
JOIN Room r ON rr.RoomId = r.Id
WHERE g.Email = 'sophia.davis@email.com'
  AND rr.ActualCheckIn IS NOT NULL
  AND rr.ActualCheckOut IS NULL;

# Check if specific guest has a reservation
SELECT * FROM RoomReservation rr
JOIN Guest g ON g.Id = rr.GuestId
WHERE g.Email = 'john.smith@email.com';


# Check all guests with a specific room reservation
SELECT CONCAT(g.FName, ' ', g.LName) as "Full name" FROM Guest g
JOIN RoomReservation rr on g.Id = rr.GuestId
JOIN Room r on rr.RoomId = r.Id
WHERE r.RoomNumber = 201;

# Remove a guest from a reservation
START TRANSACTION;

SET @BookingId = 10;
SET @GuestId = 1;

DELETE FROM RoomReservation
WHERE GuestId = @GuestId
  AND BookingId = @BookingId;

IF NOT EXISTS (
    SELECT 1
    FROM RoomReservation
    WHERE BookingId = @BookingId
) THEN
    DELETE FROM Booking
    WHERE Id = @BookingId;
END IF;

COMMIT;