const API_URL = API_BASE_URL || "https://localhost:7097/api";

async function loadRoomTypes(){

    const response =
        await fetch(
            `${API_URL}/room-types`
        );

    const roomTypes =
        await response.json();

    const container =
        document.getElementById(
            "roomTypeList"
        );

    container.innerHTML = "";

    roomTypes.forEach(room => {

        container.innerHTML += `
            <div class="col-lg-4 mb-4">

                <div class="card shadow border-0 h-100">

                    <img
                        src="${room.thumbnailUrl}"
                        class="card-img-top"
                        style="
                            height:250px;
                            object-fit:cover;
                        "
                    >

                    <div class="card-body">

                        <h4 class="fw-bold">
                            ${room.name}
                        </h4>

                        <p class="text-secondary">
                            ${room.description || ""}
                        </p>

                        <div class="mb-2">
                            👨 Max Adults:
                            ${room.maxAdults}
                        </div>

                        <div class="mb-2">
                            👶 Max Children:
                            ${room.maxChildren}
                        </div>

                        <div class="mb-2">
                            🛏 Available:
                            ${room.availableRooms}
                        </div>

                        <div class="fw-bold text-primary fs-4 mb-3">
                            ${room.basePrice.toLocaleString()} VNĐ
                        </div>

                        <a
                            href="/booking-create?roomTypeId=${room.roomTypeId}"
                            class="btn btn-primary w-100"
                        >
                            Book Now
                        </a>

                    </div>

                </div>

            </div>
        `;
    });
}

loadRoomTypes();