// Admin dashboard JS
requireAdmin();

const API_URL = API_BASE_URL || "https://localhost:7097/api";

const token =
    localStorage.getItem("token");

async function loadDashboard(){

    try{

        const response =
            await fetch(
                `${API_URL}/admin/dashboard`,
                {
                    headers:{
                        "Authorization":
                            `Bearer ${token}`
                    }
                }
            );

        const result =
            await response.json();

        console.log(result);

        const data =
            result.data;

        document.getElementById(
            "totalUsers"
        ).innerText =
            data.totalCustomers;

        document.getElementById(
            "totalBookings"
        ).innerText =
            data.totalRooms;

        document.getElementById(
            "totalRevenue"
        ).innerText =
            Number(
                data.revenue
            ).toLocaleString()
            + " VNĐ";

    }
    catch(err){

        console.log(err);

        alert(
            "Cannot load dashboard"
        );
    }
}

loadDashboard();