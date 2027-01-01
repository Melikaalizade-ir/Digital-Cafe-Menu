document.addEventListener("DOMContentLoaded", function () {

    // عناصر صفحه
    const categoryButtons = document.querySelectorAll(".category-item");
    const productCards = document.querySelectorAll(".product-card");
    const searchInput = document.getElementById("productSearch");
    const cartCount = document.querySelector(".cart-count");

    // خواندن امن اطلاعات از LocalStorage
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


    // ذخیره سبد خرید
    function saveCart() {
        localStorage.setItem("cafeCart", JSON.stringify(cart));
        updateCartCount();
    }


    // ذخیره علاقه‌مندی‌ها
    function saveFavorites() {
        localStorage.setItem("cafeFavorites", JSON.stringify(favorites));
    }


    // به‌روزرسانی تعداد محصولات سبد خرید
    function updateCartCount() {

        const total = cart.reduce((sum, item) => {
            return sum + (Number(item.quantity) || 0);
        }, 0);

        if (cartCount) {
            cartCount.textContent = total;
        }
    }


    // افزودن محصول به سبد خرید
    function addToCart(product) {

        if (!product.isAvailable) {
            showMessage("این محصول در حال حاضر ناموجود است.");
            return;
        }

        const existingProduct = cart.find(item =>
            String(item.id) === String(product.id)
        );

        if (existingProduct) {
            existingProduct.quantity++;
        } else {
            cart.push({
                ...product,
                quantity: 1
            });
        }

        saveCart();

        showMessage("به سبد خرید اضافه شد ♡");
    }


    // علاقه‌مندی‌ها
    function initializeFavorites() {

        document.querySelectorAll(".favorite-button").forEach(button => {

            const card = button.closest(".product-card");
            const productId = String(card.dataset.productId);

            if (favorites.includes(productId)) {
                button.classList.add("active");
                button.textContent = "♥";
            }

            button.addEventListener("click", function () {

                if (favorites.includes(productId)) {

                    favorites = favorites.filter(id => id !== productId);

                    button.classList.remove("active");
                    button.textContent = "♡";

                    showMessage("از علاقه‌مندی‌ها حذف شد.");

                } else {

                    favorites.push(productId);

                    button.classList.add("active");
                    button.textContent = "♥";

                    showMessage("به علاقه‌مندی‌ها اضافه شد ♡");
                }

                saveFavorites();
            });
        });
    }


    // دکمه‌های افزودن به سبد خرید
    function initializeCartButtons() {

        document.querySelectorAll(".add-button").forEach(button => {

            if (button.disabled) {
                return;
            }

            button.addEventListener("click", function () {

                const card = button.closest(".product-card");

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


    // فیلتر دسته‌بندی‌ها
    function initializeCategories() {

        categoryButtons.forEach(button => {

            button.addEventListener("click", function () {

                categoryButtons.forEach(item => {
                    item.classList.remove("active");
                });

                button.classList.add("active");

                const selectedCategory = button.dataset.categoryId;

                filterProducts(selectedCategory);
            });
        });
    }


    // جست‌وجو و فیلتر محصولات
    function filterProducts(categoryId = "all") {

        const searchTerm = searchInput
            ? searchInput.value.trim().toLowerCase()
            : "";

        productCards.forEach(card => {

            const productCategory = card.dataset.categoryId;

            const productName = (
                card.dataset.productName || ""
            ).toLowerCase();

            const matchesCategory =
                categoryId === "all" ||
                productCategory === categoryId;

            const matchesSearch =
                productName.includes(searchTerm);

            card.style.display =
                matchesCategory && matchesSearch ? "" : "none";
        });
    }


    // رویداد جست‌وجو
    if (searchInput) {

        searchInput.addEventListener("input", function () {

            const activeCategory = document.querySelector(
                ".category-item.active"
            );

            const categoryId = activeCategory
                ? activeCategory.dataset.categoryId
                : "all";

            filterProducts(categoryId);
        });
    }


    // نمایش پیام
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


    // راه‌اندازی اولیه
    updateCartCount();

    initializeFavorites();

    initializeCartButtons();

    initializeCategories();

});