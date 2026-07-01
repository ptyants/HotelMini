const API_URL =
    API_BASE_URL || "https://localhost:7097/api";

requireAdmin();

async function loadUsers() {

    const token =
        localStorage.getItem("token");

    try {

        const response =
            await fetch(
                `${API_URL}/admin/users`,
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

        const users =
            result.data || [];

        let html = "";

        users.forEach(user => {

            html += `
                <tr>

                    <td>
                        ${user.userId}
                    </td>

                    <td>

                        <img
                            src="${
                                user.avatarUrl ||
                                'https://i.pravatar.cc/100'
                            }"
                            width="50"
                            height="50"
                            class="rounded-circle"
                            style="object-fit:cover"
                        >

                    </td>

                    <td>
                        ${user.fullName}
                    </td>

                    <td>
                        ${user.email}
                    </td>

                    <td>
                        ${user.phone || ""}
                    </td>

                    <td>

                        <span class="
                            badge
                            ${
                                user.role === "Admin"
                                ? "bg-danger"
                                : user.role === "Staff"
                                ? "bg-warning text-dark"
                                : "bg-primary"
                            }
                        ">
                            ${user.role}
                        </span>

                    </td>

                    <td>

                        ${
                            user.isActive
                            ?
                            `<span class="badge bg-success">
                                Active
                            </span>`
                            :
                            `<span class="badge bg-secondary">
                                Disabled
                            </span>`
                        }

                    </td>

                </tr>
            `;
        });

        document.getElementById(
            "userTable"
        ).innerHTML = html;

    }
    catch(err){

        console.log(err);

        alert("Cannot load users");
    }
}

loadUsers();