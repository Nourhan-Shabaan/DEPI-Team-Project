// Live search
document.getElementById('brandSearch')?.addEventListener('input', function () {
    const q = this.value.toLowerCase();
    document.querySelectorAll('#brandsTable tbody tr').forEach(tr => {
        tr.style.display = tr.innerText.toLowerCase().includes(q) ? '' : 'none';
    });
});

// Delete modal
const modalEl = document.getElementById('deleteModal');
if (modalEl) {
    const modal = new bootstrap.Modal(modalEl);
    document.querySelectorAll('.btn-delete').forEach(btn => {
        btn.addEventListener('click', () => {
            document.getElementById('deleteId').value = btn.dataset.id;
            document.getElementById('deleteName').textContent = btn.dataset.name;
            modal.show();
        });
    });
}