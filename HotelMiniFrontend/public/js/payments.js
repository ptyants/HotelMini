const API_URL =
    API_BASE_URL || "https://localhost:7097/api";

requireAdmin();

async function loadPayments() {

    const token =
        localStorage.getItem("token");

    try {

        const response =
            await fetch(
                `${API_URL}/admin/payments`,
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

        const payments =
            result.data || [];

        let html = "";

        payments.forEach(item => {

            html += `
                <tr>

                    <td>
                        ${item.paymentId}
                    </td>

                    <td>
                        ${item.bookingId}
                    </td>

                    <td>
                        ${Number(
                            item.amount
                        ).toLocaleString()} VNĐ
                    </td>

                    <td>
                        ${item.provider}
                    </td>

                    <td>

                        <span class="
                            badge
                            ${
                                item.paymentStatus === "Paid"
                                ? "bg-success"
                                : item.paymentStatus === "Pending"
                                ? "bg-warning text-dark"
                                : "bg-danger"
                            }
                        ">
                            ${item.paymentStatus}
                        </span>

                    </td>

                </tr>
            `;
        });

        document.getElementById(
            "paymentTable"
        ).innerHTML = html;

    }
    catch(err){

        console.log(err);

        alert("Cannot load payments");
    }
}

loadPayments();