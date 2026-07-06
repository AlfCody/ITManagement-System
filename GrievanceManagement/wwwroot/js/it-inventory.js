let currentData = null;
const detailsPanel = document.getElementById("details-panel");

document.addEventListener("click", e => {

    const row = e.target.closest(".asset-row");
    if (row) {
        currentData = JSON.parse(row.dataset.json);
        loadView();
        return;
    }

    if (e.target.id === "btnEdit") loadEdit();
    if (e.target.id === "btnCancel") loadView();
    if (e.target.id === "btnSave") saveEdit();

    if (e.target.id === "toggleViewPwd") {
        let span = document.getElementById("viewPwd");
        span.innerText = span.innerText === "****" ? span.dataset.pass : "****";
    }
});


function loadDetailView() {
    fetch(`/ITInventory/DetailsView?assetId=${currentData.AssetId}`)
        .then(r => r.text())
        .then(html => {
            document.getElementById("details-panel").innerHTML = html;
            showViewModeButtons();
        });
}

function enableEdit() {
    fetch(`/ITInventory/DetailsEdit?assetId=${currentData.AssetId}`)
        .then(r => r.text())
        .then(html => {
            document.getElementById("details-panel").innerHTML = html;
            showEditModeButtons();
            togglePCFields();
        });
}

function togglePCFields() {
    let type = document.getElementById("AssetType")?.value;
    document.getElementById("pcFields").style.display =
        ["Computer", "Laptop", "Server"].includes(type) ? "block" : "none";
}

function togglePCFields() {
    let type = document.getElementById("AssetType").value;
    document.getElementById("pcFields").style.display =
        ["Computer", "Laptop", "Server"].includes(type) ? "block" : "none";
}
