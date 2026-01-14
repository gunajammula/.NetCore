"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const unitPriceElement = document.querySelector('#UnitPrice');
const quantityElement = document.querySelector('#Quantity');
const orderTotalElement = document.querySelector('#orderTotal');
if (quantityElement && unitPriceElement && orderTotalElement) {
    const updateDisplay = () => {
        const unitPrice = Number(unitPriceElement.value) || 0;
        const quantity = Number(quantityElement.value) || 0;
        const orderTotal = unitPrice * quantity;
        // Dynamic update with local currency formatting
        orderTotalElement.textContent = orderTotal.toLocaleString('en-GB', {
            style: 'currency',
            currency: 'GBP',
        });
    };
    // 'input' event captures every keystroke and arrow click immediately
    quantityElement.addEventListener('input', updateDisplay);
    // Initial run to set total on page load
    updateDisplay();
}
//# sourceMappingURL=Order.js.map