const jewelryProducts = window.dbProductsJson || window.dbJewelryJson || [];

let currentFilter = 'all';
let cart = JSON.parse(localStorage.getItem('globalCart') || '[]');
let wishlistIds = JSON.parse(localStorage.getItem('lamsat_wishlist') || '[]');
let isLogin = true;

function saveCart() {
    localStorage.setItem('globalCart', JSON.stringify(cart));
    updateCartBadge();
}

function saveWishlist() {
    localStorage.setItem('lamsat_wishlist', JSON.stringify(wishlistIds));
    updateWishBadge();
    renderWishlistItems();
}

function renderProducts(filter = currentFilter) {
    const productsGrid = document.getElementById('productsGrid');
    if (!productsGrid) return;

    const filtered = filter === 'all'
        ? jewelryProducts
        : jewelryProducts.filter(p => p.Title && p.Title.toLowerCase().includes(filter.toLowerCase()));

    if (filtered.length === 0) {
        productsGrid.innerHTML = `<div class="no-results" style="grid-column: 1 / -1; text-align: center; padding: 50px;">
            <p>No products found matching this category.</p>
        </div>`;
        return;
    }

    productsGrid.innerHTML = filtered.map(p => {
        const cartItem = cart.find(i => i.id === p.ProductId);
        const qtyInCart = cartItem ? (cartItem.quantity || 1) : 0;
        const isLiked = wishlistIds.includes(p.ProductId);

        return `
        <div class="product-card" data-id="${p.ProductId}" onclick="handleProductClick(${p.ProductId})">
            <div class="product-card-img">
                ${p.Images ? `<img src="${p.Images}" alt="${p.Title}" onerror="this.style.display='none';this.nextElementSibling.style.display='flex';">` : ''}
                <span style="${p.Images ? 'display:none;' : 'display:flex;'} font-size:6rem;">🏺</span>
            </div>
            <div class="product-card-body">
                <p class="category-tag">📍 ${p.HandmadeCreditName || 'Handcrafted'}</p>
                <h3>${p.Title}</h3>
                <div class="stars-row">
                    ${'★'.repeat(Math.floor(p.AverageRating || 0))}${'☆'.repeat(5 - Math.floor(p.AverageRating || 0))} 
                    ${(p.AverageRating || 0).toFixed(1)} 
                    <span style="color:var(--text-light);">(${p.ReviewsCount || 0})</span>
                </div>
                <div class="price-row">
                    <span class="price">EGP ${(p.FinalPrice || p.Price || 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}</span>
                    <div class="btn-row">
                        ${qtyInCart > 0 ? `<span style="background:var(--primary); color:white; padding:2px 8px; border-radius:20px; font-size:0.7rem;">${qtyInCart}</span>` : ''}
                        <button class="btn-heart ${isLiked ? 'liked' : ''}" onclick="toggleHeart(event, ${p.ProductId})">
                            <i class="${isLiked ? 'fas' : 'far'} fa-heart"></i>
                        </button>
                        <button class="btn-add" onclick="addToCart(event, ${p.ProductId})">${qtyInCart > 0 ? '➕' : 'Add'}</button>
                    </div>
                </div>
            </div>
        </div>`;
    }).join('');
}

function handleProductClick(id) {
    const product = jewelryProducts.find(p => p.ProductId === id);
    if (product) toast(`📄 "${product.Title}" - Details coming soon!`);
}

function toggleHeart(e, id) {
    e.stopPropagation();
    const idx = wishlistIds.indexOf(id);
    const product = jewelryProducts.find(p => p.ProductId === id);
    if (!product) return;

    if (idx > -1) {
        wishlistIds.splice(idx, 1);
        toast(`💔 "${product.Title}" removed from wishlist`);
    } else {
        wishlistIds.push(id);
        toast(`❤️ "${product.Title}" added to wishlist!`);
    }
    saveWishlist();
    renderProducts();
}

function filterCategory(category, element) {
    document.querySelectorAll('.cat-pill').forEach(pill => pill.classList.remove('active'));
    element.classList.add('active');
    currentFilter = category;
    renderProducts(category);
}

function addToCart(event, productId) {
    event.stopPropagation();
    const product = jewelryProducts.find(p => p.ProductId === productId);
    if (!product) return;

    const existing = cart.find(i => i.id === product.ProductId);
    if (existing) {
        existing.quantity = (existing.quantity || 1) + 1;
    } else {
        cart.push({
            id: product.ProductId,
            name: product.Title,
            price: product.FinalPrice || product.Price,
            emoji: '🏺',
            image: product.Images,
            quantity: 1
        });
    }
    saveCart();
    toast(`✅ ${product.Title} added to cart!`);
    renderProducts();

    // 💡 FIXED: Safely wrapped the text feedback animation inside the actual click handler context!
    const btn = event.currentTarget || event.target;
    if (btn && btn.tagName === 'BUTTON') {
        const originalText = btn.textContent;
        btn.textContent = '✓';
        btn.classList.add('added');
        setTimeout(() => {
            btn.textContent = originalText;
            btn.classList.remove('added');
        }, 500);
    }
}

function updateCartBadge() {
    const total = cart.reduce((sum, item) => sum + (item.quantity || 1), 0);
    const badge = document.getElementById('cartBadge');
    if (badge) {
        badge.textContent = total;
        badge.style.display = total > 0 ? 'flex' : 'none';
    }
}

function goToCheckout() {
    localStorage.setItem('globalCart', JSON.stringify(cart));
    window.location.href = '../pages/checkout.html';
}

function openCartModal() { renderCartItems(); document.getElementById('cartOverlay').classList.add('active'); }
function closeCartModal() { document.getElementById('cartOverlay').classList.remove('active'); }

function renderCartItems() {
    const container = document.getElementById('cartItems');
    const totalRow = document.getElementById('cartTotalRow');
    const totalPriceSpan = document.getElementById('cartTotalPrice');
    const checkoutBtn = document.getElementById('checkoutBtn');

    if (!cart.length) {
        if (container) container.innerHTML = '<div style="text-align:center;padding:40px;">Your cart is empty</div>';
        if (totalRow) totalRow.style.display = 'none';
        if (checkoutBtn) checkoutBtn.style.display = 'none';
        return;
    }

    container.innerHTML = cart.map((item, idx) => {
        const qty = item.quantity || 1;
        const imgSrc = item.image || '';
        const emojiChar = item.emoji || '🏺';
        return `
            <div class="cart-item">
                <div class="cart-item-img">
                    ${imgSrc ? `<img src="${imgSrc}" onerror="this.style.display='none';this.parentElement.innerHTML='${emojiChar}';">` : `<span>${emojiChar}</span>`}
                </div>
                <div class="cart-item-info">
                    <strong>${item.name}</strong>
                    <p>EGP ${item.price.toLocaleString()} × ${qty}</p>
                </div>
                <button onclick="removeFromCart(${idx})" style="background:none;border:none;cursor:pointer;color:#e74c3c;">🗑️</button>
                <button onclick="updateCartQuantity(${idx}, ${qty + 1})" style="background:none;border:none;cursor:pointer;color:var(--primary);">➕</button>
            </div>
        `;
    }).join('');

    const total = cart.reduce((sum, item) => sum + (item.price * (item.quantity || 1)), 0);
    if (totalPriceSpan) totalPriceSpan.textContent = `EGP ${total.toLocaleString()}`;
    if (totalRow) totalRow.style.display = 'flex';
    if (checkoutBtn) checkoutBtn.style.display = 'block';
}

function updateCartQuantity(idx, newQty) {
    if (newQty <= 0) {
        removeFromCart(idx);
    } else {
        cart[idx].quantity = newQty;
        saveCart();
        renderCartItems();
        renderProducts();
    }
}

function removeFromCart(idx) {
    cart.splice(idx, 1);
    saveCart();
    renderCartItems();
    renderProducts();
    toast('Item removed from cart');
}

function openWishlistModal() { renderWishlistItems(); document.getElementById('wishlistOverlay').classList.add('active'); }
function closeWishlistModal() { document.getElementById('wishlistOverlay').classList.remove('active'); }

function renderWishlistItems() {
    const container = document.getElementById('wishlistItems');
    if (!container) return;
    const wp = jewelryProducts.filter(p => wishlistIds.includes(p.ProductId));
    if (wp.length === 0) {
        container.innerHTML = '<div style="text-align:center;padding:40px;">Wishlist is empty</div>';
        return;
    }
    // 💡 FIXED: Changed p.ImageUrl to p.Images to match your entity property structure perfectly!
    container.innerHTML = wp.map(p => `
        <div class="wishlist-item">
            <div class="wishlist-item-img">
                ${p.Images ? `<img src="${p.Images}" onerror="this.style.display='none';this.parentElement.innerHTML='🏺';">` : `<span>🏺</span>`}
            </div>
            <div class="cart-item-info" style="flex:1;">
                <strong>${p.Title}</strong>
                <p>EGP ${(p.FinalPrice || p.Price).toLocaleString()}</p>
            </div>
            <button onclick="removeFromWishlistById(${p.ProductId})" style="background:none;border:none;cursor:pointer;color:#e74c3c;">💔</button>
        </div>
    `).join('');
}

function removeFromWishlistById(id) {
    wishlistIds = wishlistIds.filter(pid => pid !== id);
    saveWishlist();
    renderWishlistItems();
    renderProducts();
    toast('Removed from wishlist');
}

function updateWishBadge() {
    const badge = document.getElementById('wishBadge');
    if (badge) { badge.textContent = wishlistIds.length; badge.style.display = wishlistIds.length > 0 ? 'flex' : 'none'; }
    const wishIcon = document.getElementById('wishIcon');
    if (wishIcon && wishlistIds.length > 0) { wishIcon.className = 'fas fa-heart'; }
    else if (wishIcon) { wishIcon.className = 'far fa-heart'; }
}

function openSearch() {
    document.getElementById('searchOverlay').classList.add('active');
    document.getElementById('searchInput').focus();
    document.getElementById('searchResults').innerHTML = '<p style="text-align:center;color:var(--text-muted);">Type to search...</p>';
}
function closeSearch() { document.getElementById('searchOverlay').classList.remove('active'); }

function doSearch() {
    const q = document.getElementById('searchInput').value.toLowerCase().trim();
    const r = document.getElementById('searchResults');
    if (!q) { r.innerHTML = '<p style="text-align:center;color:var(--text-muted);">Type to search...</p>'; return; }
    const found = jewelryProducts.filter(p => p.Title.toLowerCase().includes(q));
    if (found.length === 0) { r.innerHTML = '<p style="text-align:center;">No results found</p>'; return; }
    r.innerHTML = found.map(p => `
        <p style="padding:10px;cursor:pointer;border-radius:8px;margin:4px 0;background:var(--bg-cream);" 
           onclick="closeSearch();scrollToProduct(${p.ProductId})">
            🔍 ${p.Title} - EGP ${(p.FinalPrice || p.Price).toLocaleString()}
        </p>
    `).join('');
}

function scrollToProduct(productId) {
    const productCard = document.querySelector(`.product-card[data-id="${productId}"]`);
    if (productCard) {
        productCard.scrollIntoView({ behavior: 'smooth', block: 'center' });
        productCard.style.border = '2px solid var(--primary)';
        setTimeout(() => { productCard.style.border = ''; }, 2000);
    } else {
        toast(`🔍 Product found - Navigate to the section`);
    }
}

function toast(msg) {
    let c = document.getElementById('toastContainer');
    if (!c) return;
    let t = document.createElement('div');
    t.className = 'toast';
    t.textContent = msg;
    c.appendChild(t);
    setTimeout(() => {
        t.style.opacity = '0';
        t.style.transform = 'translateX(100px)';
        setTimeout(() => t.remove(), 300);
    }, 2500);
}

// Global initialization bindings logic setup safely
document.addEventListener('DOMContentLoaded', () => {
    renderProducts('all');
    updateCartBadge();
    updateWishBadge();
});