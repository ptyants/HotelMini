function saveToken(token) {
    localStorage.setItem("token", token);
}

function getToken() {
    return localStorage.getItem("token");
}

function logout() {
    localStorage.removeItem("token");
    location.href = "/login";
}

function authHeader() {
    return {
        Authorization: `Bearer ${getToken()}`
    };
}

const currentUser =
    JSON.parse(
        localStorage.getItem("user")
    );

function requireLogin(){

    if(!user){

        window.location.href =
            "/login";
    }
}

function requireAdmin(){

    if(
        !currentUser  ||
        (
            currentUser .role !== "Admin" &&
            currentUser .role !== "Staff"
        )
    ){
        alert("Access denied");

        window.location.href = "/";
    }
}

function requireCustomer(){

    if(
        !currentUser  ||
        currentUser .role !== "Customer"
    ){
        window.location.href =
            "/login";
    }
}