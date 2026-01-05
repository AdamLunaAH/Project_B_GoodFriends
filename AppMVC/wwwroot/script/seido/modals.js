//Just to ensure we force js into strict mode in HTML scrips - we don't want any sloppy code
"use strict";

//Script to set title and body of modals
function launchModal(event) {
    //Extract info from data-* attributes
    var btn = event.relatedTarget;
    var mod_title = btn.dataset.seidoModalTitle;
    var mod_body = btn.dataset.seidoModalBody;
    var mod_cancel = btn.dataset.seidoModalCancel;
    var mod_ok = btn.dataset.seidoModalOk;

    //Set the attributes into the modal
    var modal = event.currentTarget;
    var title = modal.querySelector(".modal-title");
    var body = modal.querySelector(".modal-body");
    var btn_cancel = modal.querySelector(".btn-secondary");
    var btn_ok = modal.querySelector(".btn-primary");

    title.textContent = mod_title ?? title.textContent;
    body.textContent = mod_body ?? body.textContent;
    btn_cancel.textContent = mod_cancel ?? btn_cancel.textContent;
    btn_ok.textContent = mod_ok ?? btn_ok.textContent;
}

//Add launchHandler to all you modals
/*
  document.getElementById('softModal').addEventListener('show.bs.modal', launchModal);
  document.getElementById('hardModal').addEventListener('show.bs.modal', launchModal);
  document.getElementById('dangerModal').addEventListener('show.bs.modal', launchModal);
*/

let melems = document.querySelectorAll(".modal.fade");
// melems.forEach(elem => {
//   elem.addEventListener('show.bs.modal', launchModal);
// });

// Changed to ignore softDeleteModal to keep all modal script in the same file
document
    .querySelectorAll(
        ".modal.fade:not(#softDeleteModal):not(#delModal):not(#delMainModal)"
    )
    .forEach((elem) => {
        elem.addEventListener("show.bs.modal", launchModal);
    });

    function launchDeleteFriendModal(event) {
        const button = event.relatedTarget;
        const modal = event.currentTarget;

        // Read values from the delete button
        const friendId = button.dataset.seidoSelectedItemId;
        const bodyText = button.dataset.seidoModalBody;
        const useSeeds = button.dataset.useSeeds;
        const searchFilter = button.dataset.searchFilter;

        // Populate modal fields
        modal.querySelector("#deleteFriendId").value = friendId;
        modal.querySelector(".modal-body").textContent = bodyText;
        modal.querySelector("#deleteUseSeeds").value = useSeeds ?? false;
        modal.querySelector("#deleteSearchFilter").value = searchFilter ?? "";
    }


function launchSoftDeleteModal(event) {
    const btn = event.relatedTarget;
    const modal = event.currentTarget;

    // Read data from button
    const handler = btn.dataset.seidoHandler;
    let idTarget;
    if (handler === "DeletePet")
        idTarget = document.getElementById("petIdTarget");
    else if (handler === "DeleteQuote")
        idTarget = document.getElementById("quoteIdTarget");
    else if (handler === "DeleteAddress")
        idTarget = document.getElementById("addressIdTarget");
    const id = btn.dataset.seidoId;
    const title = btn.dataset.seidoModalTitle;
    const body = btn.dataset.seidoModalBody;

    // Update modal text
    modal.querySelector(".modal-title").textContent = title;
    modal.querySelector(".modal-body").textContent = body;

    // Update form action
    const form = modal.closest("form");
    form.setAttribute("action", `/Friends/${handler}`);

    // Set correct hidden ID
    // const idTarget = document.querySelector(
    //     "[data-seido-selected-item-id-target]"
    // );
    idTarget.value = id;
}

// Delete modal FriendId transfer from result list to delete modal.
// const delModal = document.getElementById("delModal");

// delModal.addEventListener("show.bs.modal", (event) => {
function deleteFriendSaveSearch(event) {
    debugger;
    const button = event.relatedTarget;
    const delModal = event.currentTarget;

    const FriendId = button.getAttribute("data-seido-selected-item-id");
    const bodyText = button.getAttribute("data-seido-modal-body");
    const UseSeeds = button.getAttribute("data-use-seeds");
    const SearchFilter = button.getAttribute("data-search-filter");
    const CountryFilter = button.getAttribute("data-country-filter");
    const CityFilter = button.getAttribute("data-city-filter");
    const SortOrder = button.getAttribute("data-sort-order");
    const ThisPageNr = button.getAttribute("data-this-page-nr");

    delModal.querySelector("#deleteFriendId").value = FriendId;
    delModal.querySelector(".modal-body").textContent = bodyText;
    delModal.querySelector("#deleteUseSeeds").value = UseSeeds;
    delModal.querySelector("#deleteSearchFilter").value = SearchFilter;
    delModal.querySelector("#deleteCountryFilter").value = CountryFilter;
    delModal.querySelector("#deleteCityFilter").value = CityFilter;
    delModal.querySelector("#deleteSortOrder").value = SortOrder;
    delModal.querySelector("#deleteThisPageNr").value = ThisPageNr;
}

// Attach event
const delMainModal = document.getElementById("delMainModal");
if (delMainModal) {
    delMainModal.addEventListener("show.bs.modal", launchDeleteFriendModal);
}

const delModal = document.getElementById("delModal");
if (delModal) {
    delModal.addEventListener("show.bs.modal", deleteFriendSaveSearch);
}

const softDeleteModal = document.getElementById("softDeleteModal");
if (softDeleteModal) {
    softDeleteModal.addEventListener("show.bs.modal", launchSoftDeleteModal);
}
