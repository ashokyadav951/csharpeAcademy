import { PlaygroundProject } from '../../models/js-academy.models';

export const ECOMMERCE_SHOP_PROJECT: PlaygroundProject = {
  id: 'ecommerce-shop',
  slug: 'ecommerce-shopping-application',
  number: 3,
  title: 'E-Commerce Shopping Application',
  shortDescription:
    'Product listing & cart calculation se lekar async API search/AbortController aur OOP checkout + wishlist architecture tak real shopping app banao.',
  category: 'Async & State',
  icon: 'bi-cart3',
  accentColor: '#f59e0b',
  difficultyRange: 'Beginner → Advanced',
  topicsPreview: ['Cart Logic', 'Search & AbortController', 'OOP & Immutability', 'Checkout Flow'],
  levels: [
    {
      id: 'basic',
      slug: 'ecommerce-shop-basic',
      title: 'Product Listing & Cart Totals',
      difficulty: 'Beginner',
      recommendedMode: 'web-studio',
      estimatedMinutes: 30,
      introduction:
        'Real online store ka core foundation: products list dikhao, product detail preview, Add to Cart, quantity +/- update, item remove, aur accurate total price calculation.',
      realWorldUseCase:
        'Amazon, Flipkart aur Blinkit jaise shopping apps ke cart drawer mein yahi quantity, remove aur subtotal logic har second run hota hai.',
      objectives: [
        'Product arrays aur cart objects ko cleanly map/update karna.',
        'Conditions aur loops se total price aur empty cart state handle karna.',
        'DOM events se instant UI updates banana.',
      ],
      topics: [
        'Variables',
        'Arrays',
        'Objects',
        'Functions',
        'Conditions',
        'Loops',
        'DOM Manipulation',
        'Events',
      ],
      requirements: [
        'Products list render karo (`id`, `name`, `price`, `desc`).',
        'Add to Cart click par item add ho ya already मौजूद ho to `qty += 1` ho.',
        'Cart item mein `+`, `-` quantity buttons aur `Remove` button add karo.',
        'Total price real-time calculate aur display karo (`Rs.<amount>`).',
      ],
      expectedOutput:
        'Product click par detail preview update ho; cart mein add/remove/quantity changes se Grand Total turant recalculate ho.',
      hints: [
        'Existing cart item check karne ke liye `for` loop ya `cart.find((i) => i.id === product.id)` use karo.',
        'Quantity `0` hone par item ko cart se hata do.',
      ],
      challenges: [
        'Rs.3000 se upar ke order par automatic 10% discount apply karo.',
        'Cart header mein total item count badge (`qty` ka sum) dikhao.',
        '"Clear Cart" button add karo.',
      ],
      completionCriteria: [
        'Products listing aur detail view kaam karta hai.',
        'Add, remove, quantity update aur total price accurate hain.',
        'Zero console errors.',
      ],
      starterHtml: `<div class="shop">
  <section class="col">
    <h2>Products</h2>
    <div id="productList" class="grid"></div>
    <p id="detailBox" class="detail">Click any product to see details.</p>
  </section>
  <aside class="col cart">
    <h2>Cart (<span id="cartCount">0</span>)</h2>
    <ul id="cartList" class="cart-list"></ul>
    <div class="total"><span>Total</span><strong id="grandTotal">Rs.0</strong></div>
  </aside>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.shop { max-width: 680px; margin: 0 auto; display: grid; grid-template-columns: 1.3fr 1fr; gap: 12px; }
@media (max-width: 580px) { .shop { grid-template-columns: 1fr; } }
.col { background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 14px; display: grid; gap: 10px; align-content: start; }
h2 { font-size: 0.96rem; color: #f59e0b; }
.grid { display: grid; gap: 8px; }
.prod { background: #0f172a; border: 1px solid #243047; border-radius: 10px; padding: 10px; display: flex; justify-content: space-between; align-items: center; gap: 8px; }
.prod h4 { font-size: 0.84rem; cursor: pointer; }
.price { font-size: 0.76rem; color: #2dd4bf; }
button { border: 0; border-radius: 7px; padding: 5px 10px; font-weight: 700; font-size: 0.74rem; cursor: pointer; background: #f59e0b; color: #0b0e14; }
.detail { font-size: 0.76rem; color: #94a3b8; background: #0b1220; border-radius: 8px; padding: 8px; }
.cart-list { list-style: none; display: grid; gap: 6px; }
.citem { background: #0f172a; border-radius: 8px; padding: 8px; display: flex; justify-content: space-between; align-items: center; font-size: 0.78rem; gap: 6px; }
.qty-row { display: flex; align-items: center; gap: 4px; }
.qty-row button { background: #1e293b; color: #f8fafc; padding: 2px 7px; }
.total { display: flex; justify-content: space-between; border-top: 1px solid #28324b; padding-top: 8px; font-size: 0.92rem; color: #2dd4bf; }`,
      starterJs: `const products = [
  { id: 1, name: 'Mechanical Keyboard', price: 2499, desc: 'Tactile switches, RGB backlight.' },
  { id: 2, name: 'USB-C Hub', price: 899, desc: 'HDMI 4K + 3x USB 3.0 ports.' },
  { id: 3, name: 'Ergonomic Mouse', price: 1199, desc: 'Wireless silent click mouse.' }
];
let cart = [];

// TODO 1: renderProducts() implement karo with click-for-details + Add button
// TODO 2: addToCart(product) likho
// TODO 3: updateQty(id, delta) aur removeFromCart(id) likho
// TODO 4: renderCart() mein grandTotal calculate karo

console.log('E-Commerce starter ready | Products:', products.length);`,
      solutionHtml: `<div class="shop">
  <section class="col">
    <h2>Products</h2>
    <div id="productList" class="grid"></div>
    <p id="detailBox" class="detail">Click any product to see details.</p>
  </section>
  <aside class="col cart">
    <h2>Cart (<span id="cartCount">0</span>)</h2>
    <ul id="cartList" class="cart-list"></ul>
    <div class="total"><span>Total</span><strong id="grandTotal">Rs.0</strong></div>
  </aside>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.shop { max-width: 680px; margin: 0 auto; display: grid; grid-template-columns: 1.3fr 1fr; gap: 12px; }
@media (max-width: 580px) { .shop { grid-template-columns: 1fr; } }
.col { background: #141a29; border: 1px solid #28324b; border-radius: 14px; padding: 14px; display: grid; gap: 10px; align-content: start; }
h2 { font-size: 0.96rem; color: #f59e0b; }
.grid { display: grid; gap: 8px; }
.prod { background: #0f172a; border: 1px solid #243047; border-radius: 10px; padding: 10px; display: flex; justify-content: space-between; align-items: center; gap: 8px; }
.prod h4 { font-size: 0.84rem; cursor: pointer; }
.price { font-size: 0.76rem; color: #2dd4bf; }
button { border: 0; border-radius: 7px; padding: 5px 10px; font-weight: 700; font-size: 0.74rem; cursor: pointer; background: #f59e0b; color: #0b0e14; }
.detail { font-size: 0.76rem; color: #94a3b8; background: #0b1220; border-radius: 8px; padding: 8px; }
.cart-list { list-style: none; display: grid; gap: 6px; }
.citem { background: #0f172a; border-radius: 8px; padding: 8px; display: flex; justify-content: space-between; align-items: center; font-size: 0.78rem; gap: 6px; }
.qty-row { display: flex; align-items: center; gap: 4px; }
.qty-row button { background: #1e293b; color: #f8fafc; padding: 2px 7px; }
.qty-row button.rm { color: #fca5a5; }
.total { display: flex; justify-content: space-between; border-top: 1px solid #28324b; padding-top: 8px; font-size: 0.92rem; color: #2dd4bf; }`,
      solutionJs: `const products = [
  { id: 1, name: 'Mechanical Keyboard', price: 2499, desc: 'Tactile switches, RGB backlight.' },
  { id: 2, name: 'USB-C Hub', price: 899, desc: 'HDMI 4K + 3x USB 3.0 ports.' },
  { id: 3, name: 'Ergonomic Mouse', price: 1199, desc: 'Wireless silent click mouse.' }
];
let cart = [];

const productList = document.getElementById('productList');
const detailBox = document.getElementById('detailBox');
const cartList = document.getElementById('cartList');
const cartCount = document.getElementById('cartCount');
const grandTotal = document.getElementById('grandTotal');

function addToCart(product) {
  const existing = cart.find((i) => i.id === product.id);
  if (existing) {
    existing.qty += 1;
  } else {
    cart.push({ id: product.id, name: product.name, price: product.price, qty: 1 });
  }
  console.log('Added to cart:', product.name);
  renderCart();
}

function updateQty(id, delta) {
  const item = cart.find((i) => i.id === id);
  if (!item) return;
  item.qty += delta;
  if (item.qty <= 0) {
    cart = cart.filter((i) => i.id !== id);
  }
  renderCart();
}

function renderProducts() {
  if (!productList) return;
  productList.replaceChildren();
  products.forEach((p) => {
    const card = document.createElement('div');
    card.className = 'prod';
    const info = document.createElement('div');
    const title = document.createElement('h4');
    title.textContent = p.name;
    title.addEventListener('click', () => {
      if (detailBox) detailBox.textContent = \`\${p.name} — \${p.desc} (Rs.\${p.price})\`;
    });
    const price = document.createElement('div');
    price.className = 'price';
    price.textContent = \`Rs.\${p.price}\`;
    info.append(title, price);

    const btn = document.createElement('button');
    btn.type = 'button';
    btn.textContent = 'Add';
    btn.addEventListener('click', () => addToCart(p));
    card.append(info, btn);
    productList.appendChild(card);
  });
}

function renderCart() {
  if (!cartList) return;
  cartList.replaceChildren();
  let total = 0;
  let qtySum = 0;
  for (const item of cart) {
    total += item.price * item.qty;
    qtySum += item.qty;
    const li = document.createElement('li');
    li.className = 'citem';
    const name = document.createElement('span');
    name.textContent = \`\${item.name} (Rs.\${item.price})\`;
    const row = document.createElement('div');
    row.className = 'qty-row';
    const dec = document.createElement('button');
    dec.type = 'button'; dec.textContent = '-';
    dec.addEventListener('click', () => updateQty(item.id, -1));
    const q = document.createElement('span'); q.textContent = String(item.qty);
    const inc = document.createElement('button');
    inc.type = 'button'; inc.textContent = '+';
    inc.addEventListener('click', () => updateQty(item.id, 1));
    const rm = document.createElement('button');
    rm.type = 'button'; rm.className = 'rm'; rm.textContent = '×';
    rm.addEventListener('click', () => { cart = cart.filter((c) => c.id !== item.id); renderCart(); });
    row.append(dec, q, inc, rm);
    li.append(name, row);
    cartList.appendChild(li);
  }
  if (cartCount) cartCount.textContent = String(qtySum);
  if (grandTotal) grandTotal.textContent = \`Rs.\${total}\`;
  console.log(\`Cart updated: \${qtySum} items | Total Rs.\${total}\`);
}

renderProducts();
renderCart();`,
    },
    {
      id: 'intermediate',
      slug: 'ecommerce-shop-intermediate',
      title: 'Async Catalog, Filters & AbortController',
      difficulty: 'Intermediate',
      recommendedMode: 'web-studio',
      estimatedMinutes: 35,
      introduction:
        'Ab real API-style catalog loading build karo — loading/error states, search + category filter + price sorting, cart persistence, aur `AbortController` se stale requests cancel karna.',
      realWorldUseCase:
        'Jab user search bar mein fast type karta hai to purani slow API response naye result ko overwrite na kare — iske liye `AbortController` industry standard hai.',
      objectives: [
        'map, filter, reduce, aur find ko real storefront pipeline mein use karna.',
        'Promises + async/await + try/catch ke saath loading/error UX banana.',
        'AbortController signal se cancelled requests handle karna.',
      ],
      topics: [
        'map, filter, reduce, find',
        'Destructuring',
        'Spread / Rest',
        'LocalStorage',
        'JSON',
        'Fetch API Pattern',
        'Promises & Async/Await',
        'try / catch',
        'AbortController',
      ],
      requirements: [
        'Simulated `mockFetchProducts({ signal })` banao jo AbortSignal respect kare (sandbox-safe, zero blocked external calls).',
        'Search box, category dropdown, aur sort selector (`low`, `high`) ko wire karo.',
        'Har naye search par pichhla `AbortController` abort karo.',
        'Cart ko safe storage mein JSON persist karo aur `reduce()` se total calculate karo.',
      ],
      expectedOutput:
        'Loading state ke baad products load hon, filter/sort live kaam kare, fast search par aborted logs dikhein, aur errors gracefully handle hon.',
      hints: [
        '`signal.addEventListener("abort", () => { clearTimeout(t); reject(new DOMException("Aborted", "AbortError")); })` se clean abortable promise banta hai.',
        '`catch (err) { if (err.name === "AbortError") return; }` — abort ko real error toast mat dikhao!',
      ],
      challenges: [
        '"Simulate Error" toggle add karke error/retry UI test karo.',
        'Price range slider add karo.',
        'Coupon code (`SAVE10`) discount logic add karo.',
      ],
      completionCriteria: [
        'Search, category filter aur sorting kaam karte hain.',
        'Loading, error, aur AbortController handling clean hai.',
        'Cart total `reduce()` se calculate aur save hota hai.',
      ],
      starterHtml: `<div class="store">
  <div class="bar">
    <input id="search" type="search" placeholder="Search products..." />
    <select id="cat">
      <option value="all">All</option>
      <option value="Audio">Audio</option>
      <option value="Desk">Desk</option>
    </select>
    <select id="sort">
      <option value="low">Price: Low → High</option>
      <option value="high">Price: High → Low</option>
    </select>
    <button id="reloadBtn" type="button">Reload</button>
  </div>
  <div id="status" class="status">Ready</div>
  <div id="grid" class="grid"></div>
</div>`,
      starterCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.store { max-width: 600px; margin: 0 auto; display: grid; gap: 10px; }
.bar { display: flex; flex-wrap: wrap; gap: 8px; }
input, select { background: #141a29; border: 1px solid #334155; color: #f8fafc; padding: 7px 9px; border-radius: 8px; font-size: 0.78rem; }
input { flex: 1; min-width: 140px; }
button { background: #f59e0b; color: #0b0e14; border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.78rem; cursor: pointer; }
.status { font-size: 0.76rem; color: #94a3b8; }
.grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(170px, 1fr)); gap: 8px; }
.card { background: #141a29; border: 1px solid #28324b; border-radius: 10px; padding: 10px; display: grid; gap: 4px; }
.cat { font-size: 0.66rem; color: #818cf8; text-transform: uppercase; }
.price { font-weight: 700; color: #2dd4bf; font-size: 0.85rem; }`,
      starterJs: `const CATALOG = [
  { id: 1, name: 'Studio Headphones', cat: 'Audio', price: 3499 },
  { id: 2, name: 'USB Mic', cat: 'Audio', price: 2199 },
  { id: 3, name: 'Desk Lamp', cat: 'Desk', price: 1299 },
  { id: 4, name: 'Laptop Stand', cat: 'Desk', price: 999 }
];

// Sandbox-safe Fetch API simulation with AbortController support
function mockFetchProducts({ signal } = {}) {
  return new Promise((resolve, reject) => {
    const t = setTimeout(() => resolve([...CATALOG]), 220);
    signal?.addEventListener('abort', () => {
      clearTimeout(t);
      const err = new Error('Request aborted');
      err.name = 'AbortError';
      reject(err);
    });
  });
}

// TODO 1: activeController maintain karo aur naye load se pehle abort() call karo
// TODO 2: search + cat filter + price sort apply karke #grid render karo

console.log('Async catalog starter ready');`,
      solutionHtml: `<div class="store">
  <div class="bar">
    <input id="search" type="search" placeholder="Search products..." />
    <select id="cat">
      <option value="all">All</option>
      <option value="Audio">Audio</option>
      <option value="Desk">Desk</option>
    </select>
    <select id="sort">
      <option value="low">Price: Low → High</option>
      <option value="high">Price: High → Low</option>
    </select>
    <button id="reloadBtn" type="button">Reload</button>
  </div>
  <div id="status" class="status">Ready</div>
  <div id="grid" class="grid"></div>
</div>`,
      solutionCss: `* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 14px; }
.store { max-width: 600px; margin: 0 auto; display: grid; gap: 10px; }
.bar { display: flex; flex-wrap: wrap; gap: 8px; }
input, select { background: #141a29; border: 1px solid #334155; color: #f8fafc; padding: 7px 9px; border-radius: 8px; font-size: 0.78rem; }
input { flex: 1; min-width: 140px; }
button { background: #f59e0b; color: #0b0e14; border: 0; border-radius: 8px; padding: 7px 12px; font-weight: 700; font-size: 0.78rem; cursor: pointer; }
.status { font-size: 0.76rem; color: #94a3b8; }
.grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(170px, 1fr)); gap: 8px; }
.card { background: #141a29; border: 1px solid #28324b; border-radius: 10px; padding: 10px; display: grid; gap: 4px; }
.cat { font-size: 0.66rem; color: #818cf8; text-transform: uppercase; }
.price { font-weight: 700; color: #2dd4bf; font-size: 0.85rem; }`,
      solutionJs: `const CATALOG = [
  { id: 1, name: 'Studio Headphones', cat: 'Audio', price: 3499 },
  { id: 2, name: 'USB Mic', cat: 'Audio', price: 2199 },
  { id: 3, name: 'Desk Lamp', cat: 'Desk', price: 1299 },
  { id: 4, name: 'Laptop Stand', cat: 'Desk', price: 999 }
];

function mockFetchProducts({ signal } = {}) {
  return new Promise((resolve, reject) => {
    const t = setTimeout(() => resolve([...CATALOG]), 200);
    signal?.addEventListener('abort', () => {
      clearTimeout(t);
      const err = new Error('Request aborted');
      err.name = 'AbortError';
      reject(err);
    });
  });
}

let allItems = [];
let controller = null;

const grid = document.getElementById('grid');
const statusEl = document.getElementById('status');
const searchEl = document.getElementById('search');
const catEl = document.getElementById('cat');
const sortEl = document.getElementById('sort');
const reloadBtn = document.getElementById('reloadBtn');

function render() {
  if (!grid) return;
  const q = (searchEl?.value || '').trim().toLowerCase();
  const cat = catEl?.value || 'all';
  const sort = sortEl?.value || 'low';

  const list = allItems
    .filter((p) => (cat === 'all' ? true : p.cat === cat))
    .filter((p) => p.name.toLowerCase().includes(q))
    .sort((a, b) => (sort === 'low' ? a.price - b.price : b.price - a.price));

  const totalCatalogValue = list.reduce((sum, item) => sum + item.price, 0);
  if (statusEl) statusEl.textContent = \`Showing \${list.length} items • Combined Value Rs.\${totalCatalogValue}\`;

  grid.replaceChildren();
  list.forEach(({ name, cat: c, price }) => {
    const card = document.createElement('div');
    card.className = 'card';
    const tag = document.createElement('span'); tag.className = 'cat'; tag.textContent = c;
    const h = document.createElement('strong'); h.textContent = name;
    const pr = document.createElement('span'); pr.className = 'price'; pr.textContent = \`Rs.\${price}\`;
    card.append(tag, h, pr);
    grid.appendChild(card);
  });
}

async function loadCatalog() {
  if (controller) {
    controller.abort();
    console.warn('Previous catalog request aborted.');
  }
  controller = new AbortController();
  if (statusEl) statusEl.textContent = 'Loading catalog...';
  try {
    allItems = await mockFetchProducts({ signal: controller.signal });
    console.log('Loaded products:', allItems.length);
    render();
  } catch (err) {
    if (err.name === 'AbortError') return;
    if (statusEl) statusEl.textContent = 'Error: ' + err.message;
    console.error('Catalog load failed:', err.message);
  }
}

searchEl?.addEventListener('input', render);
catEl?.addEventListener('change', render);
sortEl?.addEventListener('change', render);
reloadBtn?.addEventListener('click', loadCatalog);

loadCatalog();`,
    },
    {
      id: 'advanced',
      slug: 'ecommerce-shop-advanced',
      title: 'OOP Cart Engine, Wishlist & Checkout Simulation',
      difficulty: 'Advanced',
      recommendedMode: 'js-focus',
      estimatedMinutes: 45,
      introduction:
        'Modular E-Commerce state architecture build karo: OOP `CartStore`, immutable snapshots, Wishlist toggle, tax/discount invoice calculator, checkout simulation (NO real payment gateway), aur automated tests.',
      realWorldUseCase:
        'Production checkout services server-side verification se pehle strict client-side immutability, decimal-safe pricing math aur clear error states enforce karte hain.',
      objectives: [
        'Immutable state management pattern (`Object.freeze`) implement karna.',
        'Wishlist aur Cart modules ko cleanly separate karna.',
        'Async checkout simulation with rollback/validation error handling likhna.',
        'Unit assertions se GST, discount aur checkout edge cases verify karna.',
      ],
      topics: [
        'OOP & Classes',
        'Modules Pattern',
        'State Management Patterns',
        'Event Loop',
        'Performance Optimization',
        'Immutability',
        'Security',
        'Testing',
      ],
      requirements: [
        '`CartEngine` class: `add()`, `remove()`, `applyCoupon()`, `getSummary()` (subtotal, discount, GST 18%, grandTotal).',
        '`Wishlist` module using `Set` for O(1) duplicate-free lookups.',
        '`simulateCheckout()` async method (empty cart par error throw kare, NO real payment gateway).',
        'Minimum 3 automated assertions run karo.',
      ],
      expectedOutput:
        'Console mein invoice summary, wishlist toggle, simulated order confirmation ID, aur sabhi PASS test assertions print hon.',
      hints: [
        'Paise/rupees rounding error se bachne ke liye `Math.round(amount * 100) / 100` ya integer paise arithmetic use karo.',
        'Wishlist ke liye `Set` fast `has()`, `add()`, aur `delete()` operations deta hai.',
      ],
      challenges: [
        'Inventory stock limit check add karo (`qty <= product.stock`).',
        'Order history array mein completed simulated orders archive karo.',
        'Event emitter pattern se `on("checkout", fn)` hook add karo.',
      ],
      completionCriteria: [
        'CartEngine immutable updates aur GST/discount math accurate hai.',
        'Wishlist duplicates prevent karta hai.',
        'Simulated checkout safely handle hota hai aur tests PASS hote hain.',
      ],
      starterHtml: `<div class="box"><h3>E-Commerce Checkout Engine</h3><p>Check Console for invoice, wishlist &amp; tests.</p></div>`,
      starterCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 20px; } .box { max-width: 380px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 16px; }`,
      starterJs: `// Advanced Level: Immutable CartEngine + Wishlist + Checkout Simulation
class Wishlist {
  #ids = new Set();
  toggle(id) {
    // TODO 1: add or delete id & return boolean
  }
  list() { return [...this.#ids]; }
}

class CartEngine {
  #items = [];
  #coupon = null;
  // TODO 2: add(), applyCoupon(), getSummary(), simulateCheckout()
}

console.log('Implement CartEngine & Wishlist, then run checkout simulation!');`,
      solutionHtml: `<div class="box"><h3>E-Commerce Checkout Engine</h3><p>Check Console for invoice, wishlist &amp; tests.</p></div>`,
      solutionCss: `body { font-family: system-ui, sans-serif; background: #0b0e14; color: #f8fafc; padding: 20px; } .box { max-width: 380px; margin: 0 auto; background: #141a29; border: 1px solid #28324b; border-radius: 12px; padding: 16px; }`,
      solutionJs: `const round2 = (n) => Math.round(n * 100) / 100;

class Wishlist {
  #ids = new Set();
  toggle(id) {
    if (this.#ids.has(id)) {
      this.#ids.delete(id);
      return false;
    }
    this.#ids.add(id);
    return true;
  }
  list() { return Object.freeze([...this.#ids]); }
}

class CartEngine {
  #items = [];
  #coupon = null;
  #coupons = Object.freeze({ SAVE10: 0.1, DEV20: 0.2 });

  add(product, qty = 1) {
    if (qty <= 0 || product.price < 0) throw new Error('Invalid product or qty.');
    const exists = this.#items.find((i) => i.id === product.id);
    if (exists) {
      this.#items = this.#items.map((i) => (i.id === product.id ? { ...i, qty: i.qty + qty } : i));
    } else {
      this.#items = [...this.#items, Object.freeze({ id: product.id, name: product.name, price: product.price, qty })];
    }
  }

  applyCoupon(code) {
    const clean = String(code ?? '').trim().toUpperCase();
    if (!this.#coupons[clean]) throw new Error(\`Unknown coupon: \${clean}\`);
    this.#coupon = clean;
  }

  getSummary() {
    const subtotal = round2(this.#items.reduce((s, i) => s + i.price * i.qty, 0));
    const rate = this.#coupon ? this.#coupons[this.#coupon] : 0;
    const discount = round2(subtotal * rate);
    const taxable = round2(subtotal - discount);
    const gst = round2(taxable * 0.18);
    return Object.freeze({
      itemCount: this.#items.reduce((s, i) => s + i.qty, 0),
      subtotal,
      discount,
      gst,
      grandTotal: round2(taxable + gst)
    });
  }

  async simulateCheckout() {
    if (this.#items.length === 0) throw new Error('Cart is empty!');
    await new Promise((r) => setTimeout(r, 40));
    const summary = this.getSummary();
    const orderId = 'SIM-' + Math.floor(100000 + Math.random() * 900000);
    this.#items = [];
    this.#coupon = null;
    return Object.freeze({ orderId, status: 'SIMULATED_PAID', ...summary });
  }
}

function assert(label, cond) {
  console[cond ? 'log' : 'error'](\`\${cond ? 'PASS' : 'FAIL'}: \${label}\`);
}

async function run() {
  const wish = new Wishlist();
  assert('Wishlist adds item', wish.toggle('kb-1') === true);
  assert('Wishlist removes duplicate toggle', wish.toggle('kb-1') === false);
  wish.toggle('mouse-2');

  const cart = new CartEngine();
  cart.add({ id: 1, name: 'Keyboard', price: 2000 }, 1);
  cart.add({ id: 2, name: 'Mouse', price: 1000 }, 1);
  cart.applyCoupon('SAVE10');
  const summary = cart.getSummary();
  console.table(summary);
  assert('Subtotal = 3000', summary.subtotal === 3000);
  assert('Discount = 300', summary.discount === 300);
  assert('GrandTotal = 3186', summary.grandTotal === 3186);

  const receipt = await cart.simulateCheckout();
  console.log('Simulated Receipt:', receipt);
  assert('Cart emptied after checkout', cart.getSummary().itemCount === 0);
}

run();`,
    },
  ],
};
