const API_URL = API_BASE_URL || "https://localhost:7097/api";

const token =
    localStorage.getItem("token");

let roomTypes = [];

// ========================================
// LOAD ROOM TYPES
// ========================================

async function loadRoomTypes() {

    const response =
        await fetch(
            `${API_URL}/room-types`
        );

    const result =
        await response.json();

    roomTypes =
        result.data || result;

    // CREATE SELECT
    const select =
        document.getElementById(
            "roomTypeId"
        );

    select.innerHTML = "";

    roomTypes.forEach(rt => {

        select.innerHTML += `
            <option value="${rt.roomTypeId}">
                ${rt.name}
            </option>
        `;
    });

    // EDIT SELECT
    const editSelect =
        document.getElementById(
            "editRoomTypeId"
        );

    editSelect.innerHTML = "";

    roomTypes.forEach(rt => {

        editSelect.innerHTML += `
            <option value="${rt.roomTypeId}">
                ${rt.name}
            </option>
        `;
    });
}

// ========================================
// LOAD ROOMS
// ========================================

async function loadRooms() {

    const response =
        await fetch(
            `${API_URL}/rooms`
        );

    const result =
        await response.json();

    const rooms =
        result.data || result;

    const table =
        document.getElementById(
            "roomTable"
        );

    table.innerHTML = "";

    rooms.forEach(room => {

        const roomType =
            roomTypes.find(
                x =>
                    x.roomTypeId ==
                    room.roomTypeId
            );

        table.innerHTML += `
            <tr>

                <td>
                    ${room.roomId}
                </td>

                <td>
                    ${room.roomCode}
                </td>

                <td>
                    ${roomType?.name || ""}
                </td>

                <td>
                    ${room.floorNumber}
                </td>

                <td>
                    ${room.viewType || ""}
                </td>

                <td>
                    ${room.status}
                </td>

                <td>

                    <button
                        class="btn btn-warning btn-sm me-2"
                        onclick="openEditModal(
                            ${room.roomId},
                            '${room.roomCode}',
                            ${room.roomTypeId},
                            ${room.floorNumber},
                            '${room.viewType || ""}',
                            '${room.status}'
                        )"
                    >
                        Edit
                    </button>

                    <button
                        class="btn btn-danger btn-sm"
                        onclick="deleteRoom(${room.roomId})"
                    >
                        Delete
                    </button>

                </td>

            </tr>
        `;
    });
}

// ========================================
// CREATE ROOM
// ========================================

async function createRoom() {

    const data = {

        roomCode:
            document.getElementById(
                "roomCode"
            ).value,

        roomTypeId:
            parseInt(
                document.getElementById(
                    "roomTypeId"
                ).value
            ),

        floorNumber:
            parseInt(
                document.getElementById(
                    "floorNumber"
                ).value
            ),

        viewType:
            document.getElementById(
                "viewType"
            ).value,

        status:
            document.getElementById(
                "status"
            ).value
    };

    const response =
        await fetch(
            `${API_URL}/rooms`,
            {
                method: "POST",

                headers: {
                    "Content-Type":
                        "application/json",

                    Authorization:
                        `Bearer ${token}`
                },

                body:
                    JSON.stringify(data)
            }
        );

    if(response.ok){

        alert("Create success");

        location.reload();

    }else{

        alert("Create failed");
    }
}

// ========================================
// OPEN EDIT MODAL
// ========================================

function openEditModal(
    roomId,
    roomCode,
    roomTypeId,
    floorNumber,
    viewType,
    status
){

    document.getElementById(
        "editRoomId"
    ).value =
        roomId;

    document.getElementById(
        "editRoomCode"
    ).value =
        roomCode;

    document.getElementById(
        "editRoomTypeId"
    ).value =
        roomTypeId;

    document.getElementById(
        "editFloorNumber"
    ).value =
        floorNumber;

    document.getElementById(
        "editViewType"
    ).value =
        viewType;

    document.getElementById(
        "editStatus"
    ).value =
        status;

    const modal =
        new bootstrap.Modal(
            document.getElementById(
                "editModal"
            )
        );

    modal.show();
}

// ========================================
// UPDATE ROOM
// ========================================

async function updateRoom(){

    const roomId =
        document.getElementById(
            "editRoomId"
        ).value;

    const data = {

        roomCode:
            document.getElementById(
                "editRoomCode"
            ).value,

        roomTypeId:
            parseInt(
                document.getElementById(
                    "editRoomTypeId"
                ).value
            ),

        floorNumber:
            parseInt(
                document.getElementById(
                    "editFloorNumber"
                ).value
            ),

        viewType:
            document.getElementById(
                "editViewType"
            ).value,

        status:
            document.getElementById(
                "editStatus"
            ).value
    };

    const response =
        await fetch(
            `${API_URL}/rooms/${roomId}`,
            {
                method: "PUT",

                headers: {
                    "Content-Type":
                        "application/json",

                    Authorization:
                        `Bearer ${token}`
                },

                body:
                    JSON.stringify(data)
            }
        );

    if(response.ok){

        alert("Update success");

        location.reload();

    }else{

        alert("Update failed");
    }
}

// ========================================
// DELETE ROOM
// ========================================

async function deleteRoom(id){

    if(!confirm("Delete room?"))
        return;

    const response =
        await fetch(
            `${API_URL}/rooms/${id}`,
            {
                method: "DELETE",

                headers: {
                    Authorization:
                        `Bearer ${token}`
                }
            }
        );

    if(response.ok){

        alert("Delete success");

        loadRooms();

    }else{

        alert("Delete failed");
    }
}

// ========================================
// INIT
// ========================================

async function init(){

    await loadRoomTypes();

    await loadRooms();
}

init();

// ========================================
// CUSTOMER ROOM UI
// ========================================

async function loadCustomerRooms(){

    const roomContainer =
        document.getElementById(
            "roomList"
        );

    if(!roomContainer)
        return;

    try{

        const response =
            await fetch(
                `${API_URL}/room-types`
            );

        const result =
            await response.json();

        const rooms =
            result.data || result;

        roomContainer.innerHTML = "";

        rooms.forEach(room => {

            roomContainer.innerHTML += `
                <div class="col-lg-4 col-md-6 mb-4">

                    <div class="
                        card
                        border-0
                        shadow-sm
                        rounded-4
                        overflow-hidden
                        h-100
                    ">

                        <div class="position-relative">

                            <img
                                src="${
                                    room.thumbnailUrl ||
                                    'https://images.unsplash.com/photo-1566073771259-6a8506099945?q=80&w=1200'
                                }"
                                class="card-img-top"
                                style="
                                    height:240px;
                                    object-fit:cover;
                                "
                            >

                        </div>

                        <div class="card-body d-flex flex-column">

                            <h4 class="fw-bold mb-2">
                                ${room.name}
                            </h4>

                            <p class="text-secondary flex-grow-1">

                                ${
                                    room.description ||
                                    "Luxury room with modern hotel experience."
                                }

                            </p>

                            <div class="mb-2">

                                Max Adults:
                                ${room.maxAdults}

                            </div>

                            <div class="mb-2">

                                Max Children:
                                ${room.maxChildren}

                            </div>

                            <div class="
                                fw-bold
                                text-warning
                                fs-3
                                mb-3
                            ">
                                ${Number(
                                    room.basePrice || 0
                                ).toLocaleString()} VNĐ
                            </div>

                            <div class="d-grid">

                                <a
                                    href="/booking-create?roomTypeId=${room.roomTypeId}"
                                    class="
                                        btn
                                        btn-warning
                                        rounded-pill
                                    "
                                >
                                    Book Now
                                </a>

                            </div>

                        </div>

                    </div>

                </div>
            `;
        });

    }
    catch(err){

        console.log(err);
    }
}

loadCustomerRooms();