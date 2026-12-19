const select = document.getElementById('ProductID');
const box = document.getElementById('warrantyBox');

async function checkWarranty() {
    const id = select.value;
    box.className = 'warranty-check';
    if (!id || id === '0') return;

    try {
        const res = await fetch('/Claims/CheckWarranty?productId=' + id);
        const data = await res.json();
        box.textContent = data.message;
        box.classList.add(data.isValid ? 'ok' : 'bad');
    } catch (e) {  }
}

select?.addEventListener('change', checkWarranty);
checkWarranty();