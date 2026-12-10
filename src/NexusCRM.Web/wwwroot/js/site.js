document.addEventListener("DOMContentLoaded", () => {
    // Tampilkan notifikasi sukses
    const successMsg = document.getElementById("temp-data-success");
    if (successMsg) {
        showToast(successMsg.value, "success");
    }
    
    // Tampilkan notifikasi error
    const errorMsg = document.getElementById("temp-data-error");
    if (errorMsg) {
        showToast(errorMsg.value, "error");
    }
});

function showToast(message, type = "success") {
    const container = document.getElementById("toast-container");
    if (!container) return;

    const toast = document.createElement("div");
    toast.className = "nx-toast";
    toast.style.borderLeftColor = type === "success" ? "#1E8E5A" : "#C0392B";
    
    toast.innerHTML = `
        <div>
            <strong style="display:block; font-size: 0.9rem; color: ${type === "success" ? "#1E8E5A" : "#C0392B"};">${type === "success" ? "Sukses" : "Error"}</strong>
            <span style="color: var(--nx-muted); font-size: 0.85rem;">${message}</span>
        </div>
        <button onclick="this.parentElement.remove()" style="background:none; border:none; font-size:1.2rem; cursor:pointer; color:#999;">&times;</button>
    `;
    container.appendChild(toast);

    setTimeout(() => { 
        toast.style.opacity = '0'; 
        setTimeout(() => toast.remove(), 300); 
    }, 4000);
}