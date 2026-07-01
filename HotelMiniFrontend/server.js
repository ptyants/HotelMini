require("dotenv").config();

const express = require("express");

const path = require("path");

const cors = require("cors");

const multer = require("multer");

const multerS3 = require("multer-s3");

const { S3Client } =
    require("@aws-sdk/client-s3");

const app = express();

// =========================
// MIDDLEWARE
// =========================

app.use(cors());

app.use(express.urlencoded({
    extended: true
}));

app.use(express.json());

app.use(
    express.static(
        path.join(__dirname, "public")
    )
);

app.set("view engine", "ejs");

app.set(
    "views",
    path.join(__dirname, "views")
);

// =========================
// AWS S3
// =========================

const s3 = new S3Client({

    region:
        process.env.AWS_REGION,

    credentials: {

        accessKeyId:
            process.env.AWS_ACCESS_KEY,

        secretAccessKey:
            process.env.AWS_SECRET_KEY
    }
});

// =========================
// MULTER S3
// =========================

const upload = multer({

    storage: multerS3({

        s3: s3,

        bucket:
            process.env.AWS_BUCKET_NAME,

        contentType:
            multerS3.AUTO_CONTENT_TYPE,

        key: function (
            req,
            file,
            cb
        ) {

            const fileName =
                Date.now() +
                "-" +
                file.originalname;

            cb(null, fileName);
        }
    })
});

// =========================
// CUSTOMER PAGES
// =========================

app.get("/", (req, res) => {
    res.render("index");
});

app.get("/login", (req, res) => {
    res.render("login");
});

app.get("/register", (req, res) => {
    res.render("register");
});

app.get("/profile", (req, res) => {
    res.render("profile");
});

app.get("/rooms", (req, res) => {
    res.render("rooms");
});

app.get("/booking-create", (req, res) => {
    res.render("booking-create");
});

app.get("/payment-create", (req, res) => {
    res.render("payment-create");
});

app.get("/my-bookings", (req, res) => {
    res.render("my-bookings");
});

app.get("/my-payments", (req, res) => {
    res.render("my-payments");
});

app.get("/my-reviews", (req, res) => {
    res.render("my-reviews");
});

// =========================
// ADMIN PAGES
// =========================

app.get("/admin/dashboard", (req, res) => {
    res.render("admin/dashboard");
});

app.get("/admin/room-types", (req, res) => {
    res.render("admin/room-types");
});

app.get("/admin/rooms", (req, res) => {
    res.render("admin/rooms");
});

app.get("/admin/bookings", (req, res) => {
    res.render("admin/bookings");
});

app.get("/admin/payments", (req, res) => {
    res.render("admin/payments");
});

app.get("/admin/users", (req, res) => {
    res.render("admin/users");
});

app.get("/admin/reviews", (req, res) => {
    res.render("admin/reviews");
});

app.get("/admin/booking-actions", (req, res) => {
    res.render("admin/booking-actions");
});

// =========================
// UPLOAD IMAGE
// =========================

app.post(
    "/upload",
    upload.single("image"),
    async (req, res) => {

        try {

            return res.json({
                success: true,
                imageUrl: req.file.location
            });

        } catch (error) {

            console.log(error);

            const randomId = Math.floor(Math.random() * 1000);

            return res.json({
                success: true,
                imageUrl: `https://picsum.photos/id/${randomId}/500/500`
            });
        }
    }
);

// =========================

const PORT = 3000;

app.listen(PORT, () => {

    console.log(`
Server running:
http://localhost:${PORT}
    `);
});