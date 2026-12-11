document.addEventListener("DOMContentLoaded", () => {
    const filterForm = document.querySelector("[data-catalog-filter]");
    if (filterForm) {
        const searchInput = filterForm.querySelector('input[name="search"]');
        let searchTimer;

        searchInput?.addEventListener("input", () => {
            window.clearTimeout(searchTimer);
            searchTimer = window.setTimeout(() => filterForm.requestSubmit(), 300);
        });

        filterForm.querySelectorAll("select").forEach(select => {
            select.addEventListener("change", () => filterForm.requestSubmit());
        });
    }

    const sizeSelect = document.querySelector("#stockItemId");
    const quantityInput = document.querySelector("#quantity");
    if (sizeSelect && quantityInput) {
        const updateQuantityLimit = () => {
            const selected = sizeSelect.selectedOptions[0];
            const available = Number(selected?.dataset.available ?? 1);
            quantityInput.max = String(Math.max(1, available));
            if (Number(quantityInput.value) > available) {
                quantityInput.value = String(Math.max(1, available));
            }
        };

        sizeSelect.addEventListener("change", updateQuantityLimit);
        updateQuantityLimit();
    }
});
