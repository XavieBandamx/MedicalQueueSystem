const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/queue")
    .withAutomaticReconnect()
    .build();

function updatePanel(data) {
    const currentEl = document.getElementById("currentTicket");
    const nextList = document.getElementById("nextTickets");

    currentEl.innerText = data.currentTicket ?? "-";

    const ticketId = data.currentTicketId ?? "";

    document.getElementById("ticketIdStart").value = ticketId;
    document.getElementById("ticketIdFinish").value = ticketId;

    nextList.innerHTML = "";
    (data.nextTickets || []).forEach(t => {
        const li = document.createElement("li");
        li.className = "list-group-item fs-5";
        li.innerText = t;
        nextList.appendChild(li);
    });
}

connection.on("QueueUpdated", (data) => {
    updatePanel(data);
});

async function start() {
    await connection.start();
    await connection.invoke("JoinQueue", window.queueId);
}

start();
