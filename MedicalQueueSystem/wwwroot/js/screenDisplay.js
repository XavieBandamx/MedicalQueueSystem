const statusEl = document.getElementById("liveStatus");

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/queue")
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .build();

function setStatus(text) {
    if (statusEl) statusEl.innerText = text;
}

function render(data) {
    const currentEl = document.getElementById("currentTicket");
    const nextEl = document.getElementById("nextTickets");

    currentEl.classList.remove("pulse");
    void currentEl.offsetWidth;
    currentEl.classList.add("pulse");

    currentEl.innerText = data.currentTicket ?? "-";

    nextEl.innerHTML = "";
    (data.nextTickets || []).forEach(t => {
        const div = document.createElement("div");
        div.className = "next-item";
        div.innerText = t;
        nextEl.appendChild(div);
    });
}

connection.on("QueueUpdated", (data) => {
    console.log("✅ QueueUpdated received:", data);
    setStatus("Live");
    render(data);
});

connection.onreconnecting(() => setStatus("Reconnecting..."));
connection.onreconnected(() => {
    setStatus("Live");
    connection.invoke("JoinQueue", window.queueId).catch(() => { });
});
connection.onclose(() => setStatus("Disconnected"));

async function start() {
    try {
        setStatus("Connecting...");
        await connection.start();
        setStatus("Connected, joining queue...");
        await connection.invoke("JoinQueue", window.queueId);
        setStatus("Live");
        console.log("✅ Connected and joined group queue:", window.queueId);
    } catch (err) {
        console.error("❌ SignalR start failed:", err);
        setStatus("Retrying...");
        setTimeout(start, 2000);
    }
}

start();
