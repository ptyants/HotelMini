requireCustomer();

const API_URL = API_BASE_URL;

let selectedRating = 5;

// =========================
// STAR RATING
// =========================

const stars =
    document.querySelectorAll(".star");

function renderStars(rating) {

    stars.forEach(star => {

        const value =
            Number(star.dataset.value);

        if (value <= rating) {

            star.classList.remove(
                "fa-regular"
            );

            star.classList.add(
                "fa-solid"
            );

            star.style.color =
                "#ffc107";

        } else {

            star.classList.remove(
                "fa-solid"
            );

            star.classList.add(
                "fa-regular"
            );

            star.style.color =
                "#999";
        }
    });
}

renderStars(selectedRating);

stars.forEach(star => {

    star.addEventListener(
        "click",
        function () {

            selectedRating =
                Number(this.dataset.value);

            document.getElementById(
                "rating"
            ).value =
                selectedRating;

            renderStars(selectedRating);
        }
    );
});

// =========================
// IMAGE PREVIEW
// =========================

document
    .getElementById("imageFile")
    .addEventListener(
        "change",
        function (e) {

            const file =
                e.target.files[0];

            const image =
                document.getElementById(
                    "previewImage"
                );

            if (file) {

                image.src =
                    URL.createObjectURL(file);

                image.classList.remove(
                    "d-none"
                );

            } else {

                image.classList.add(
                    "d-none"
                );
            }
        }
    );

// =========================
// LOAD REVIEWS
// =========================

async function loadReviews() {

    const token =
        localStorage.getItem("token");

    try {

        const response =
            await fetch(
                `${API_URL}/reviews/my`,
                {
                    headers: {
                        "Authorization":
                            `Bearer ${token}`
                    }
                }
            );

        const result =
            await response.json();

        const reviews =
            result.data || [];

        let html = "";

        reviews.forEach(item => {

            html += `
                <div class="col-lg-4 mb-4">

                    <div class="card shadow border-0 h-100">

                        ${item.imageUrl
                    ?
                    `
                            <img
                                src="${item.imageUrl}"
                                class="card-img-top"
                                style="
                                    height:220px;
                                    object-fit:cover;
                                "
                            >
                            `
                    :
                    ""
                }

                        <div class="card-body">

                            <div class="
                                d-flex
                                align-items-center
                                mb-3
                            ">

                                <img
                                    src="${item.avatarUrl ||
                'https://i.pravatar.cc/100'
                }"
                                    width="55"
                                    height="55"
                                    class="
                                        rounded-circle
                                        me-3
                                    "
                                    style="
                                        object-fit:cover
                                    "
                                >

                                <div>

                                    <h6 class="mb-1">
                                        ${item.fullName}
                                    </h6>

                                    <div class="text-warning">
                                        ${"⭐".repeat(item.rating)}
                                    </div>

                                </div>

                            </div>

                            ${item.comment
                    ?
                    `
                                <p>
                                    ${item.comment}
                                </p>
                                `
                    :
                    ""
                }

                            ${item.staffReply
                    ?
                    `
                                <div class="
                                    alert
                                    alert-success
                                ">
                                    <strong>
                                        Staff Reply
                                    </strong>

                                    <br>

                                    ${item.staffReply}
                                </div>
                                `
                    :
                    ""
                }

                        </div>

                    </div>

                </div>
            `;
        });

        document.getElementById(
            "reviewList"
        ).innerHTML = html;

    } catch (err) {

        console.log(err);

        alert("Cannot load reviews");
    }
}

// =========================
// SUBMIT REVIEW
// =========================

async function submitReview() {

    const token =
        localStorage.getItem("token");

    const comment =
        document.getElementById(
            "comment"
        ).value.trim();

    const imageFile =
        document.getElementById(
            "imageFile"
        ).files[0];

    // =====================
    // VALIDATE
    // =====================

    if (!comment) {

        alert("Please enter comment");
        return;
    }

    if (!imageFile) {

        alert("Please choose image");
        return;
    }

    try {

        // =====================
        // UPLOAD IMAGE
        // =====================

        const formData =
            new FormData();

        formData.append(
            "image",
            imageFile
        );

        const uploadResponse =
            await fetch(
                "http://localhost:3000/upload",
                {
                    method: "POST",
                    body: formData
                }
            );

        const uploadResult =
            await uploadResponse.json();

        if (!uploadResponse.ok) {

            alert("Upload image failed");
            return;
        }

        const imageUrl =
            uploadResult.imageUrl;

        // =====================
        // CREATE REVIEW
        // =====================

        // Lấy booking CheckedOut mới nhất của user
        const bookingResponse =
            await fetch(
                `${API_URL}/bookings/my`,
                {
                    headers: {
                        "Authorization":
                            `Bearer ${token}`
                    }
                }
            );

        const bookingResult =
            await bookingResponse.json();

        const checkedOutBooking =
            (bookingResult.data || [])
                .filter(
                    x => x.bookingStatus === "CheckedOut"
                )
                .sort(
                    (a, b) => b.bookingId - a.bookingId
                )[0];

        if (!checkedOutBooking) {

            alert(
                "You do not have any checked out booking"
            );

            return;
        }

        const data = {

            bookingId:
                checkedOutBooking.bookingId,

            rating:
                parseInt(
                    document.getElementById(
                        "rating"
                    ).value
                ),

            comment,

            imageUrl
        };

        const response =
            await fetch(
                `${API_URL}/reviews`,
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json",

                        "Authorization":
                            `Bearer ${token}`
                    },

                    body:
                        JSON.stringify(data)
                }
            );

        const result =
            await response.json();

        if (response.ok) {

            alert("Review success");

            location.reload();

        } else {

            alert(
                result.message ||
                "Review failed"
            );
        }

    } catch (err) {

        console.log(err);

        alert("Server error");
    }
}

loadReviews();