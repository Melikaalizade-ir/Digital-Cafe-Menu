document.addEventListener("DOMContentLoaded", function () {

    // DOM Elements
    const cartItems = document.getElementById("cartItems");
    const emptyCart = document.getElementById("emptyCart");
    const cartSummary = document.getElementById("cartSummary");

    const totalQuantity = document.getElementById("totalQuantity");
    const totalPrice = document.getElementById("totalPrice");

    const checkoutButton = document.getElementById("checkoutButton");
    const cartCount = document.querySelector(".cart-count");


    // Safe LocalStorage
    function getCart() {
        try {
            const data = JSON.parse(localStorage.getItem("cafeCart"));
            return Array.isArray(data) ? data : [];
        } catch {
            return [];
        }
    }

    let cart = getCart();


    // Format Price
    const formatPrice = (price) => {
        return new Intl.NumberFormat("fa-IR").format(price) + " تومان";
    };


    // Save Cart
    function saveCart() {
        localStorage.setItem("cafeCart", JSON.stringify(cart));
        updateCartCount();
    }


    // Update Header Cart Count
    function updateCartCount() {

        const quantity = cart.reduce((sum, item) => {
            return sum + (Number(item.quantity) || 0);
        }, 0);

        if (cartCount) {
            cartCount.textContent =
                new Intl.NumberFormat("fa-IR").format(quantity);
        }
    }


    // Render Cart
    function renderCart() {

        cartItems.innerHTML = "";

        if (cart.length === 0) {

            emptyCart.style.display = "block";
            cartSummary.style.display = "none";

            updateCartCount();

            return;
        }

        emptyCart.style.display = "none";
        cartSummary.style.display = "block";

        let quantity = 0;
        let total = 0;

        cart.forEach((item, index) => {

            const itemQuantity = Math.max(1, Number(item.quantity) || 1);
            const itemPrice = Math.max(0, Number(item.price) || 0);

            quantity += itemQuantity;
            total += itemPrice * itemQuantity;


            // Card
            const card = document.createElement("article");
            card.className = "cart-item";


            // Image
            const image = document.createElement("img");

            image.className = "cart-item-image";
            image.alt = item.name || "محصول کافه";

            if (item.imageUrl) {
                image.src = item.imageUrl;
            } else {
                image.style.display = "none";
            }


            // Info
            const info = document.createElement("div");
            info.className = "cart-item-info";


            // Name
            const name = document.createElement("h3");
            name.textContent = item.name || "محصول بدون نام";


            // Price
            const price = document.createElement("div");
            price.className = "cart-item-price";
            price.textContent = formatPrice(itemPrice);


            // Actions
            const actions = document.createElement("div");
            actions.className = "cart-item-actions";


            // Decrease
            const decrease = document.createElement("button");

            decrease.className = "quantity-button";
            decrease.type = "button";
            decrease.textContent = "−";

            decrease.addEventListener("click", () => {
                changeQuantity(index, -1);
            });


            // Quantity
            const quantityText = document.createElement("span");

            quantityText.className = "quantity-value";

            quantityText.textContent =
                new Intl.NumberFormat("fa-IR").format(itemQuantity);


            // Increase
            const increase = document.createElement("button");

            increase.className = "quantity-button";
            increase.type = "button";
            increase.textContent = "+";

            increase.addEventListener("click", () => {
                changeQuantity(index, 1);
            });


            // Remove
            const remove = document.createElement("button");

            remove.className = "remove-button";
            remove.type = "button";
            remove.textContent = "حذف";

            remove.addEventListener("click", () => {
                removeItem(index);
            });


            // Build Card
            actions.append(decrease, quantityText, increase, remove);

            info.append(name, price, actions);

            card.append(image, info);

            cartItems.appendChild(card);

        });


        // Update Summary
        totalQuantity.textContent =
            new Intl.NumberFormat("fa-IR").format(quantity);

        totalPrice.textContent = formatPrice(total);

        updateCartCount();
    }


    // Change Quantity
    function changeQuantity(index, amount) {

        if (!cart[index]) return;

        cart[index].quantity =
            (Number(cart[index].quantity) || 1) + amount;

        if (cart[index].quantity <= 0) {
            cart.splice(index, 1);
        }

        saveCart();
        renderCart();
    }


    // Remove Product
    function removeItem(index) {

        if (!cart[index]) return;

        cart.splice(index, 1);

        saveCart();
        renderCart();
    }


    // Checkout
    if (checkoutButton) {

        checkoutButton.addEventListener("click", function () {

            if (cart.length === 0) {
                return;
            }

            window.location.href = "/Customer/Checkout";
        });
    }


    // Initialize
    updateCartCount();
    renderCart();

});