const $ = id => document.getElementById(id);
const isNewProvider = p => p === 'NewPay' || p === 'GlobalPay';
const chip = (isNew, text) => `<span class="chip ${isNew ? 'new' : 'old'}">${text}</span>`;
const money = v => (Math.round(v * 100) / 100).toLocaleString('tr-TR') + ' ₺';
const shippingText = fee => fee > 0 ? money(fee) : '<span class="chip new">Ücretsiz</span>';
const amount = () => Number($('amount').value) || 100;
const planChip = plan => `<span class="chip ${plan === 'pro' ? 'pro' : 'std'}">${plan}</span>`;
let previous = {};
let lastPreviewHtml = '', lastOrdersHtml = '';
// Tablo sadece veri değişince yeniden çizilir; böylece "Sipariş ver" tıklamaları kaybolmaz.
function render(id, html, last) { if (html !== last) $(id).innerHTML = html; return html; }

function setCard(key, count, total) {
  $('v-' + key).innerHTML = `${count}<small> / ${total}</small>`;
  $('b-' + key).style.width = (total ? count / total * 100 : 0) + '%';
}

async function refreshPreview() {
  try {
    const previews = await (await fetch('/dashboard/customers')).json();
    const total = previews.length;
    const next = {};

    lastPreviewHtml = render('preview-rows', previews.map(p => {
      const cells = {
        checkout: chip(p.checkoutFlow === 'New', p.checkoutFlow),
        shipping: shippingText(p.shippingFee),
        total: money(amount() + p.shippingFee),
        service: chip(p.paymentServiceName === 'BillingService', p.paymentServiceName),
        provider: chip(isNewProvider(p.paymentProvider), p.paymentProvider),
        rate: '%' + p.commissionRate,
      };
      const flash = col => {
        const id = p.customerId + ':' + col;
        next[id] = cells[col];
        return previous[id] !== undefined && previous[id] !== cells[col] ? ' class="flash"' : '';
      };
      return `<tr>
        <td class="cust">${p.customerId}<small>${p.customerName}</small></td><td>${planChip(p.customerPlan)}</td>
        <td${flash('checkout')}>${cells.checkout}</td>
        <td class="num"${flash('shipping')}>${cells.shipping}</td>
        <td class="num"${flash('total')}>${cells.total}</td>
        <td${flash('service')}>${cells.service}</td>
        <td${flash('provider')}>${cells.provider}</td>
        <td class="num"${flash('rate')}>${cells.rate}</td>
        <td class="action"><button onclick="placeOrder('${p.customerId}','${p.customerPlan}')">Sipariş ver</button></td>
      </tr>`;
    }).join(''), lastPreviewHtml);
    previous = next;

    const billing = previews.filter(p => p.paymentServiceName === 'BillingService').length;
    setCard('checkout', previews.filter(p => p.checkoutFlow === 'New').length, total);
    setCard('billing', billing, total);
    setCard('newpay', previews.filter(p => p.paymentProvider === 'NewPay').length, total);
    const avg = total ? previews.reduce((s, p) => s + p.commissionRate, 0) / total : 0;
    $('v-rate').innerHTML = `%${avg.toFixed(2)}`;
    $('b-rate').style.width = Math.min(avg / 5 * 100, 100) + '%';

    $('node-payment-count').textContent = `:5002 · ${total - billing} müşteri`;
    $('node-billing-count').textContent = `:5003 · ${billing} müşteri`;
    $('node-payment').classList.toggle('active', total - billing > 0);
    $('node-billing').classList.toggle('active', billing > 0);

    $('live').classList.remove('error');
    $('status').textContent = 'Canlı · ' + new Date().toLocaleTimeString('tr-TR');
  } catch (e) {
    $('live').classList.add('error');
    $('status').textContent = 'Bağlantı hatası';
  }
}

async function refreshOrders() {
  try {
    const orders = await (await fetch('/orders')).json();
    $('order-count').textContent = orders.length ? orders.length + ' sipariş' : '';
    if (!orders.length) return;
    lastOrdersHtml = render('order-rows', orders.map(o => `<tr>
      <td class="num">${new Date(o.placedAt).toLocaleTimeString('tr-TR')}</td>
      <td class="cust">${o.customerId}</td>
      <td class="num">${money(o.amount)}</td>
      <td>${chip(o.checkoutFlow === 'New', o.checkoutFlow)}</td>
      <td class="num">${shippingText(o.shippingFee)}</td>
      <td class="num"><b>${money(o.total)}</b></td>
      <td>${chip(o.paymentServiceName === 'BillingService', o.paymentServiceName)}</td>
      <td>${chip(isNewProvider(o.paymentProvider), o.paymentProvider)}</td>
      <td class="num">${money(o.commission)}</td>
    </tr>`).join(''), lastOrdersHtml);
  } catch (e) { /* bir sonraki yenilemede tekrar denenir */ }
}

function toast(text) {
  const t = $('toast');
  t.textContent = text;
  t.classList.add('show');
  clearTimeout(t.timer);
  t.timer = setTimeout(() => t.classList.remove('show'), 3500);
}

async function placeOrder(customerId, customerPlan) {
  const value = amount();
  const response = await fetch('/orders', { method: 'POST', headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ customerId, customerPlan, amount: value }) });
  if (!response.ok) { toast('Sipariş alınamadı'); return; }

  // Sipariş query store'a event ile, birkaç milisaniye sonra düşer; kargo dahil toplamı oradan okuyoruz.
  const { orderId } = await response.json();
  for (let i = 0; i < 10; i++) {
    const order = await fetch(`/orders/${orderId}`);
    if (order.ok) {
      const o = await order.json();
      const shipping = o.shippingFee > 0 ? `${money(o.shippingFee)} kargo` : 'kargo ücretsiz';
      toast(`${customerId}: ${money(o.amount)} + ${shipping} = ${money(o.total)} sipariş alındı`);
      return;
    }
    await new Promise(r => setTimeout(r, 100));
  }
  toast(`${customerId} için ${money(value)} sipariş alındı`);
}

refreshPreview(); refreshOrders();
setInterval(refreshPreview, 2000);
setInterval(refreshOrders, 1000);
