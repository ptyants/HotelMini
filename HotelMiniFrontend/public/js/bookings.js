const API_URL = API_BASE_URL || "https://localhost:7097/api";

requireAdmin();

async function loadBookings() {

    const token =
        localStorage.getItem("token");

    try {

        const response =
            await fetch(
                `${API_URL}/admin/bookings`,
                {
                    headers: {
                        "Authorization":
                            `Bearer ${token}`
                    }
                }
            );

        const result =
            await response.json();

        const bookings =
            result.data || [];

        let html = "";

        bookings.forEach(item => {

            html += `
                <tr>

                    <td>
                        ${item.bookingId}
                    </td>

                    <td>
                        ${item.bookingCode}
                    </td>

                    <td>
                        ${item.fullName}
                    </td>

                    <td>
                        ${item.roomCode}
                    </td>

                    <td>

                        <span class="
                            badge
                            ${
                                item.bookingStatus === "Confirmed"
                                ? "bg-success"
                                : item.bookingStatus === "PendingPayment"
                                ? "bg-warning text-dark"
                                : item.bookingStatus === "Cancelled"
                                ? "bg-danger"
                                : "bg-secondary"
                            }
                        ">
                            ${item.bookingStatus}
                        </span>

                    </td>

                    <td>
                        ${Number(
                            item.totalAmount
                        ).toLocaleString()} đ
                    </td>

                    <td>

                        <button
                            class="btn btn-danger btn-sm"
                            onclick="deleteBooking(${item.bookingId})"
                        >
                            Delete
                        </button>

                    </td>

                </tr>
            `;
        });

        document.getElementById(
            "bookingTable"
        ).innerHTML = html;

    }
    catch(err){

        console.log(err);

        alert(
            "Cannot load bookings"
        );
    }
}

async function deleteBooking(id) {

    const confirmDelete =
        confirm(
            "Delete this booking?"
        );

    if(!confirmDelete)
        return;

    const token =
        localStorage.getItem("token");

    try {

        const response =
            await fetch(
                `${API_URL}/admin/bookings/${id}`,
                {
                    method: "DELETE",

                    headers: {
                        "Authorization":
                            `Bearer ${token}`
                    }
                }
            );

        if(response.ok){

            alert("Delete success");

            loadBookings();

        }else{

            alert("Delete failed");
        }

    }
    catch(err){

        console.log(err);

        alert("Server error");
    }
}

loadBookings();