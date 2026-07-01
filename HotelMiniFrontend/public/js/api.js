async function apiGet(url) {
    const res = await fetch(API_BASE_URL + url, {
        headers: {
            ...authHeader()
        }
    });

    return await res.json();
}

async function apiPost(url, data) {
    const res = await fetch(API_BASE_URL + url, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            ...authHeader()
        },
        body: JSON.stringify(data)
    });

    return await res.json();
}

async function apiPut(url, data) {
    const res = await fetch(API_BASE_URL + url, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json",
            ...authHeader()
        },
        body: JSON.stringify(data)
    });

    return await res.json();
}

async function apiDelete(url) {
    const res = await fetch(API_BASE_URL + url, {
        method: "DELETE",
        headers: {
            ...authHeader()
        }
    });

    return await res.json();
}