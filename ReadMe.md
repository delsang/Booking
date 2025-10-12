# Rome2Rio - Take Home Exercise

## Overview
This project implements a simple booking system that allows the user to manage hotel room availability by date.

## Assumptions
- Bookings are per night.
- The Checkout date is exclusive (to mimic real life scenario).
- No concept of guests, room Ids.
- 1 room type per booking.
- If a room has no availability within a date range, the booking will not proceed.

## Design decision
### The domain model:
- `RoomType` as an enum to prevent inputs of different types of rooms or typos.
- `RoomsInventory` as a class to show the stock of available rooms available on a given day.
- `RoomInventoryByDate` as a dictionary to mimic a calendar feature and track daily availability.

### Fail Fast:
I choose a fail fast approach by :
- Validating against dates being invalid; either because they were in the past and the checkin and checkout dates being reversed or the same.
- In case one of the nights requested was fully booked to prevent a partial booking and having to deal with cancelling the booking.

I'm just throwing an exception in this case, in real life I'd be using custom exceptions and add structured logging to help debug in live environments.

### Static State:
I used a static dictionary for simplicity and availability of the data in this project. 
However since it was initialized at runtime, that meant that the tests had to have the dictionary cleared if we were to run them in parallel to ensure isolation.
This is not a viable and scalable solution, and would need to replace the dictionary with a repository abstraction, and instantiate its creation at each test.
 
### Tests
I first had a lot of tests for each of the methods but ended up refactoring them to be private.
The two main methods `BookRoom()` and `RoomsAvailable()` are testing each use case, indirectly testing the private functions.
If I had wanted to test the private methods in isolation, I would have exposed them using `InternalsVisibleTo` in the .csproj file.
Tests are testing the happy paths as well as the edge cases described below

## Edge Cases 
- Booking in the past.
- Checkin and checkout dates are reversed.
- Checkin and checkout dates are the same.
- A fully booked night within range.

## How to run the tests
Using the IDE, you can run the tests separately or all at once. 

Alternatively, you can run these commands in the terminal: 
```
dotnet restore
dotnet build
dotnet test
```

## Out of scope
- Logging
We would implement structured logging to help with debugging and capture metrics in a live environment.
- Indempotency requests
We would need to safe guard against double bookings by using a booking key for example.
- Locking threads
To prevent concurrent requests to oversell rooms, we would need to implement locking or transactional handling.
- Handling requests to book an infinite number of nights
The system is allowing bookings to happen within an infinite time range. Booking boundaries would need to be defined and implemented.

## Time spent on the exercise
I spent around 2.5 hours on thinking about the design and reaching a working solution. 
Then 45 minutes to refactor, comment and clean up.
And another 1 hour on the ReadMe.

Thank you for taking the time to review this assessment, I'm looking forward to discussing it with you.