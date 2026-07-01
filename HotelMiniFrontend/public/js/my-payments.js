requireCustomer();

const API_URL = API_BASE_URL;

async function loadPayments(){

    const token =
        localStorage.getItem("token");

    const response =
        await fetch(
            `${API_URL}/payments/my`,
            {
                headers:{
                    "Authorization":
                        `Bearer ${token}`
                }
            }
        );

    const result =
        await response.json();

    const payments =
        result.data || [];

    let html = "";

    payments.forEach(item => {

        html += `
            <tr>

                <td>
                    ${item.bookingCode}
                </td>

                <td>
                    ${Number(item.amount)
                        .toLocaleString()} VNĐ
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
                            : "bg-warning text-dark"
                        }
                    ">
                        ${item.paymentStatus}
                    </span>

                </td>

                <td>
                    ${item.paidAt || ""}
                </td>

            </tr>
        `;
    });

    document.getElementById(
        "paymentTable"
    ).innerHTML = html;
}

loadPayments();