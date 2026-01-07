const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/queue")
    .withAutomaticReconnect()
    .build();

function statusText(status) {
    if (status === 2) return "CALLING";
    if (status === 3) return "IN PROGRESS";
    return "-";
}

async function start() {
    await connection.start();
    await connection.invoke("JoinQueue", window.queueId);
}

connection.on("QueueUpdated", (data) => {
    const currentEl = document.getElementById("currentTicket");
    const statusEl = document.getElementById("currentStatus");
    const nextList = document.getElementById("nextTickets");

    currentEl.innerText = data.currentTicket ?? "-";
    statusEl.innerText = statusText(data.currentStatus);

    nextList.innerHTML = "";
    (data.nextTickets || []).forEach(t => {
        const li = document.createElement("li");
        li.className = "list-group-item fs-4";
        li.innerText = t;
        nextList.appendChild(li);
    });
});

start();
