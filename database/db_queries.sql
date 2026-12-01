

# Check what extras we currently offer
SELECT * FROM BookingExtras;

# Check all past or current guests
SELECT * FROM Guest;



# List guests currently staying in the hotel
SELECT g.* FROM Guest g
JOIN Booking b on g.Id = b.GuestID
WHERE CURDATE() >= b.CheckInDate AND CURDATE() < b.CheckOutDate AND b.Status = 'Checked In';

# Check all currently available rooms
SELECT Room.Type, Room.RoomNumber
FROM Room
WHERE Room.id NOT IN (
    SELECT Booking.RoomID
    FROM Booking
    WHERE CURDATE() BETWEEN CheckInDate AND CheckOutDate
);

# Get which room a specific guest is staying in
SELECT Room.RoomNumber, Room.Type FROM Room
JOIN Booking on Room.id = Booking.RoomID
JOIN Guest on Booking.GuestID = Guest.Id
WHERE Guest.Email = 'leia.organa@email.com';
