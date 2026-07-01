requireCustomer();

const API_URL = API_BASE_URL;

async function loadBookings() {

    const token =
        localStorage.getItem("token");

    const response =
        await fetch(
            `${API_URL}/bookings/my`,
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
                    ${item.bookingCode}
                </td>

                <td>
                    ${item.roomCode}
                </td>

                <td>

                    <span class="
                        badge
                        ${item.bookingStatus === "CheckedIn"
                ? "bg-success"
                : item.bookingStatus === "CheckedOut"
                    ? "bg-secondary"
                    : "bg-warning text-dark"
            }
                    ">
                        ${item.bookingStatus}
                    </span>

                </td>

                <td>
                    ${item.checkInDate}
                </td>

                <td>
                    ${item.checkOutDate}
                </td>

                <td>
                    ${Number(item.totalAmount)
                .toLocaleString()} VNĐ
                </td>

                <td>

                    ${
                        item.bookingStatus === "PendingPayment"
                        ?
                        `
                        <a
                            href="/payment-create?bookingId=${item.bookingId}&bookingCode=${item.bookingCode}&amount=${item.totalAmount}"
                            class="btn btn-success btn-sm"
                        >
                            Pay
                        </a>
                        `
                        :
                        `
                        <span class="badge bg-success">
                            Paid
                        </span>
                        `
                    }

                </td>

            </tr>
        `;
    });

    document.getElementById(
        "bookingTable"
    ).innerHTML = html;
}

loadBookings();