hotelmini-fe/
│
├── server.js
├── package.json
│
├── public/
│   ├── css/
│   │   └── style.css
│   │
│   ├── js/
│   │   ├── config.js
│   │   ├── auth.js
│   │   ├── api.js
│   │   ├── dashboard.js
│   │   ├── rooms.js
│   │   ├── bookings.js
│   │   ├── payments.js
│   │   ├── users.js
│   │   └── reviews.js
│   │
│   └── images/
│
├── views/
│   ├── partials/
│   │   ├── header.ejs
│   │   ├── navbar.ejs
│   │   └── footer.ejs
│   │
│   ├── index.ejs
│   ├── login.ejs
│   ├── register.ejs
│   ├── dashboard.ejs
│   ├── rooms.ejs
│   ├── bookings.ejs
│   ├── payments.ejs
│   ├── users.ejs
│   ├── reviews.ejs
│   ├── profile.ejs
│   ├── booking-create.ejs
│   ├── payment-create.ejs
│   ├── checkin.ejs
│   └── checkout.ejs


BOOK ROOM
↓
BookingStatus = PendingPayment
RoomStatus = Available

PAY SUCCESS
↓
BookingStatus = Confirmed
RoomStatus = Reserved

CHECK IN
↓
BookingStatus = CheckedIn
RoomStatus = Occupied

CHECK OUT
↓
BookingStatus = CheckedOut
RoomStatus = Available
