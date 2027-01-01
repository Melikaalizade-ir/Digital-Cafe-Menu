document.addEventListener("DOMContentLoaded", function () {

    // Elements
    const searchInput = document.getElementById("productSearch");
    const availableOnly = document.getElementById("availableOnly");
    const sortSelect = document.getElementById("productSort");

    const categoryButtons = document.querySelectorAll(".menu-category");
    const productsGrid = document.getElementById("menuProductsGrid");

    const productCount = document.getElementById("visibleProductCount");
    const productsTitle = document.getElementById("menuProductsTitle");
    const noResults = document.getElementById("menuNoResults");

    const cartCount = document.querySelector(".cart-count");

    if (!productsGrid) return;

    const originalCards = Array.from(
        productsGrid.querySelectorAll(".menu-product-card")
    );

    let selectedCategory = "all";


    // Safe LocalStorage
    function getStorageItem(key) {
        try {
            const data = JSON.parse(localStorage.getItem(key));
            return Array.isArray(data) ? data : [];
        } catch {
            return [];
        }
    }

    let cart = getStorageItem("cafeCart");
    let favorites = getStorageItem("cafeFavorites").map(String);


    // Cart
    function updateCartCount() {

        const total = cart.reduce((sum, item) => {
            return sum + (Number(item.quantity) || 0);
        }, 0);

        if (cartCount) {
            cartCount.textContent = total;
        }
    }

    function saveCart() {
        localStorage.setItem("cafeCart", JSON.stringify(cart));
        updateCartCount();
    }

    function addToCart(product) {

        if (!product.isAvailable) {
            showMessage("این محصول در حال حاضر ناموجود است.");
            return;
        }

        const existing = cart.find(item =>
            String(item.id) === String(product.id)
        );

        if (existing) {
            existing.quantity++;
        } else {
            cart.push({
                ...product,
                quantity: 1
            });
        }

        saveCart();
        showMessage("محصول به سبد خرید اضافه شد ♡");
    }


    // Favorites
    function initializeFavorites() {

        document.querySelectorAll(".favorite-button").forEach(button => {

            const card = button.closest(".menu-product-card");
            const id = String(card.dataset.productId);

            if (favorites.includes(id)) {
                button.classList.add("active");
                button.textContent = "♥";
            }

            button.addEventListener("click", function () {

                if (favorites.includes(id)) {

                    favorites = favorites.filter(item => item !== id);

                    button.classList.remove("active");
                    button.textContent = "♡";

                    showMessage("از علاقه‌مندی‌ها حذف شد.");

                } else {

                    favorites.push(id);

                    button.classList.add("active");
                    button.textContent = "♥";

                    showMessage("به علاقه‌مندی‌ها اضافه شد ♡");
                }

                localStorage.setItem(
                    "cafeFavorites",
                    JSON.stringify(favorites)
                );
            });
        });
    }


    // Add To Cart Buttons
    function initializeCartButtons() {

        document.querySelectorAll(".menu-product-card .add-button")
            .forEach(button => {

                if (button.disabled) return;

                button.addEventListener("click", function () {

                    const card = button.closest(".menu-product-card");

                    const product = {
                        id: card.dataset.productId,
                        name: card.dataset.productName,
                        price: Number(card.dataset.productPrice),
                        imageUrl: card.dataset.productImage,
                        isAvailable: card.dataset.isAvailable === "true"
                    };

                    addToCart(product);
                });
            });
    }


    // Filtering
    function filterProducts() {

        const searchTerm = searchInput
            ? searchInput.value.trim().toLowerCase()
            : "";

        const onlyAvailable = availableOnly
            ? availableOnly.checked
            : false;

        const visibleCards = [];

        originalCards.forEach(card => {

            const name = (card.dataset.productName || "").toLowerCase();

            const category = card.dataset.categoryId;

            const isAvailable = card.dataset.isAvailable === "true";

            const matchesSearch = name.includes(searchTerm);

            const matchesCategory =
                selectedCategory === "all" ||
                category === selectedCategory;

            const matchesAvailability =
                !onlyAvailable || isAvailable;

            const shouldShow =
                matchesSearch &&
                matchesCategory &&
                matchesAvailability;

            if (shouldShow) {
                visibleCards.push(card);
            }
        });


        // Sorting
        const sortType = sortSelect ? sortSelect.value : "default";

        if (sortType === "price-low") {

            visibleCards.sort((a, b) =>
                Number(a.dataset.productPrice) -
                Number(b.dataset.productPrice)
            );

        } else if (sortType === "price-high") {

            visibleCards.sort((a, b) =>
                Number(b.dataset.productPrice) -
                Number(a.dataset.productPrice)
            );

        } else if (sortType === "newest") {

            visibleCards.sort((a, b) =>
                new Date(b.dataset.createdAt) -
                new Date(a.dataset.createdAt)
            );
        }


        // Render filtered products
        originalCards.forEach(card => {
            card.style.display = "none";
        });

        visibleCards.forEach(card => {
            card.style.display = "";
            productsGrid.appendChild(card);
        });


        // Update count
        if (productCount) {
            productCount.textContent = visibleCards.length;
        }

        // Empty search result
        if (noResults) {
            noResults.style.display =
                visibleCards.length === 0 ? "block" : "none";
        }

        // Update category title
        if (productsTitle) {

            const activeButton = document.querySelector(
                ".menu-category.active"
            );

            productsTitle.textContent =
                selectedCategory === "all"
                    ? "همه محصولات"
                    : activeButton
                        ? activeButton.textContent.trim()
                        : "محصولات";
        }
    }


    // Category Buttons
    categoryButtons.forEach(button => {

        button.addEventListener("click", function () {

            categoryButtons.forEach(item => {
                item.classList.remove("active");
            });

            button.classList.add("active");

            selectedCategory = button.dataset.categoryId;

            filterProducts();
        });
    });


    // Search Event
    if (searchInput) {
        searchInput.addEventListener("input", filterProducts);
    }


    // Availability Filter
    if (availableOnly) {
        availableOnly.addEventListener("change", filterProducts);
    }


    // Sorting
    if (sortSelect) {
        sortSelect.addEventListener("change", filterProducts);
    }


    // Notification
    function showMessage(message) {

        let notification = document.querySelector(
            ".customer-notification"
        );

        if (!notification) {

            notification = document.createElement("div");
            notification.className = "customer-notification";

            document.body.appendChild(notification);
        }

        notification.textContent = message;
        notification.classList.add("show");

        clearTimeout(notification.timeout);

        notification.timeout = setTimeout(() => {
            notification.classList.remove("show");
        }, 2500);
    }


    // Initialize
    updateCartCount();
    initializeFavorites();
    initializeCartButtons();
    filterProducts();

});