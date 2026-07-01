require("dotenv").config();

const express = require("express");

const multer = require("multer");

const multerS3 = require("multer-s3");

const { S3Client } = require("@aws-sdk/client-s3");

const app = express();


// ======================
// AWS S3 CONFIG
// ======================

const s3 = new S3Client({

    region: process.env.AWS_REGION,

    credentials: {

        accessKeyId: process.env.AWS_ACCESS_KEY,

        secretAccessKey: process.env.AWS_SECRET_KEY
    }
});


// ======================
// MULTER S3
// ======================

const upload = multer({

    storage: multerS3({

        s3: s3,

        bucket: process.env.AWS_BUCKET_NAME,

        contentType: multerS3.AUTO_CONTENT_TYPE,

        key: function (req, file, cb) {

            const fileName =
                Date.now() + "-" + file.originalname;

            cb(null, fileName);
        }
    })
});


// ======================
// HOME
// ======================

app.get("/", (req, res) => {

    res.send(`

        <h2>Upload Image To AWS S3</h2>

        <form
            action="/upload"
            method="POST"
            enctype="multipart/form-data"
        >

            <input type="file" name="image" />

            <button type="submit">
                Upload
            </button>

        </form>
    `);
});


// ======================
// UPLOAD ROUTE
// ======================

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

            return res.status(500).json({

                success: false,

                error: error.message
            });
        }
    }
);


// ======================
// START SERVER
// ======================

app.listen(3000, () => {

    console.log("Server running at:");
    console.log("http://localhost:3000");
});

console.log("END");