const API_URL =
    API_BASE_URL || "https://localhost:7097/api";

requireAdmin();

// =========================
// LOAD REVIEWS
// =========================

async function loadReviews() {

    const token =
        localStorage.getItem("token");

    try {

        const response =
            await fetch(
                `${API_URL}/admin/reviews`,
                {
                    headers: {
                        "Authorization":
                            `Bearer ${token}`
                    }
                }
            );

        const result =
            await response.json();

        console.log(result);

        const reviews =
            result.data || [];

        let html = "";

        reviews.forEach(item => {

            html += `
                <div class="col-lg-4 mb-4">

                    <div class="card shadow-sm border-0 h-100">

                        ${
                            item.imageUrl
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
                                    src="${
                                        item.avatarUrl ||
                                        "https://i.pravatar.cc/100"
                                    }"
                                    width="60"
                                    height="60"
                                    class="
                                        rounded-circle
                                        me-3
                                    "
                                    style="
                                        object-fit:cover
                                    "
                                >

                                <div>

                                    <h5 class="mb-1">
                                        ${item.fullName}
                                    </h5>

                                    <small class="text-warning">
                                        ${"⭐".repeat(item.rating)}
                                    </small>

                                </div>

                            </div>

                            ${
                                item.comment
                                ?
                                `
                                <p>
                                    ${item.comment}
                                </p>
                                `
                                :
                                `
                                <p class="text-muted">
                                    No comment
                                </p>
                                `
                            }

                           <!-- ${
                                item.staffReply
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
                                `
                                <div class="
                                    text-secondary
                                    small
                                ">
                                    No reply yet
                                </div>
                                `
                            }-->

                        </div>

                    </div>

                </div>
            `;
        });

        document.getElementById(
            "reviewList"
        ).innerHTML = html;

    }
    catch(err){

        console.log(err);

        alert("Cannot load reviews");
    }
}

loadReviews();