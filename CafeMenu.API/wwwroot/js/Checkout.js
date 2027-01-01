document.addEventListener("DOMContentLoaded", function () {
    const tableNumberInput = document.getElementById("tableNumber");
    const quantityElement = document.getElementById("checkoutQuantity");
    const totalElement = document.getElementById("checkoutTotal");
    const placeOrderButton = document.getElementById("placeOrderButton");
    const messageBox = document.getElementById("checkoutMessage");

    // دریافت امن سبد خرید
    function getCart() {
        try {
            const cart = JSON.parse(localStorage.getItem("cafeCart")) || [];
            return Array.isArray(cart) ? cart : [];
        } catch {
            return [];
        }
    }

    let cart = getCart();

    const formatPrice = (price) =>
        new Intl.NumberFormat("fa-IR").format(price) + " تومان";

    // نمایش خلاصه سفارش
    function renderSummary() {

        const totalQuantity = cart.reduce(
            (sum, item) => sum + Number(item.quantity || 0), 0
        );

        const totalPrice = cart.reduce(
            (sum, item) => sum + (Number(item.price) || 0) * (Number(item.quantity) || 0), 0
        );

        quantityElement.textContent =
            new Intl.NumberFormat("fa-IR").format(totalQuantity);

        totalElement.textContent = formatPrice(totalPrice);
    }

    // نمایش پیام
    function showMessage(message, isSuccess = false) {
        messageBox.textContent = message;
        messageBox.style.display = "block";

        messageBox.style.background = isSuccess
            ? "rgba(60, 160, 100, 0.15)"
            : "rgba(220, 70, 70, 0.15)";

        messageBox.style.color = isSuccess
            ? "#9BE2B1"
            : "#FFAAAA";
    }

    // جلوگیری از ثبت سفارش خالی
    if (cart.length === 0) {
        placeOrderButton.disabled = true;
        placeOrderButton.style.opacity = "0.5";
        showMessage("سبد خرید شما خالی است.");
    }

    renderSummary();

    // ثبت سفارش
    placeOrderButton.addEventListener("click", async function () {

        const tableNumber = Number(tableNumberInput.value);

        if (!Number.isInteger(tableNumber) || tableNumber <= 0) {
            showMessage("لطفاً شماره میز معتبر وارد کنید.");
            tableNumberInput.focus();
            return;
        }

        cart = getCart();

        if (cart.length === 0) {
            showMessage("سبد خرید شما خالی است.");
            return;
        }

        const items = cart.map(item => ({
            productId: Number(item.id),
            quantity: Number(item.quantity)
        }));

        if (items.some(item =>
            !Number.isInteger(item.productId) ||
            item.productId <= 0 ||
            !Number.isInteger(item.quantity) ||
            item.quantity < 1 ||
            item.quantity > 100
        )) {
            showMessage("اطلاعات محصولات سبد خرید معتبر نیست.");
            return;
        }

        const orderData = {
            tableNumber: tableNumber,
            items: items
        };

        placeOrderButton.disabled = true;
        placeOrderButton.textContent = "در حال ثبت سفارش...";

        try {

            const response = await fetch("/api/orders", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(orderData)
            });

            const result = await response.json();

            if (!response.ok) {
                throw new Error(
                    result.message || "ثبت سفارش با مشکل مواجه شد."
                );
            }

            // پاک کردن سبد خرید پس از ثبت موفق
            localStorage.removeItem("cafeCart");

            showMessage(
                `سفارش شما با موفقیت ثبت شد. شماره سفارش: ${result.orderId}`,
                true
            );

            placeOrderButton.textContent = "سفارش ثبت شد";

            // به‌روزرسانی شمارنده سبد خرید
            const cartCount = document.getElementById("cartCount");
            if (cartCount) {
                cartCount.textContent = "۰";
            }

            // انتقال به صفحه اصلی پس از چند ثانیه
            setTimeout(() => {
                window.location.href = "/Customer/Index";
            }, 3000);

        } catch (error) {

            showMessage(error.message || "خطا در ارتباط با سرور.");

            placeOrderButton.disabled = false;
            placeOrderButton.innerHTML = 'ثبت سفارش <span>←</span>';
        }
    });
});