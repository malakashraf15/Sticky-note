document.addEventListener('DOMContentLoaded', () => {
    const addNoteBtn = document.getElementById('addNoteBtn');
    const noteModal = document.getElementById('noteModal');
    const closeBtn = noteModal.querySelector('.close-btn');
    const noteForm = document.getElementById('noteForm');
    const modalHeader = document.getElementById('modalHeader');
    const submitButton = document.getElementById('submitBtn');
    const toggleSidebarBtn = document.getElementById('toggleSidebar');
    const deleteModal = document.createElement('div');
    deleteModal.className = 'delete-modal3';
    deleteModal.innerHTML = `
        <div class="delete-modal-content3">
            <h2>Confirm Delete</h2>
            <p>Are you sure you want to delete this note?</p>
            <div class="delete-modal-actions">
                <button class="cancel-delete-btn3">Cancel</button>
                <button class="confirm-delete-btn">Delete</button>
            </div>
        </div>
    `;
    document.body.appendChild(deleteModal);

    document.addEventListener('click', (e) => {
        if (e.target.classList.contains('delete-btn')) {
            e.preventDefault();
            const form = e.target.closest('form');
            deleteModal.classList.add('active');
            deleteModal.querySelector('.cancel-delete-btn3').onclick = () => {
                deleteModal.classList.remove('active');
            };
            deleteModal.querySelector('.confirm-delete-btn').onclick = () => {
                form.submit();
                deleteModal.classList.remove('active');
            };
        }
    });

    deleteModal.addEventListener('click', (e) => {
        if (e.target === deleteModal) {
            deleteModal.classList.remove('active');
        }
    });

    toggleSidebarBtn.addEventListener('click', () => {
        document.body.classList.toggle('sidebar-hidden');
    });

    const resetModalToCreateMode = () => {
        noteForm.reset();
        noteForm.querySelector('input[name="IsEdit"]').value = false;
        modalHeader.textContent = "Create New Note";
        submitButton.textContent = "Create Note";
    };

    addNoteBtn.addEventListener('click', () => {
        resetModalToCreateMode();
        noteModal.classList.add('active');
    });

    closeBtn.addEventListener('click', () => {
        noteModal.classList.remove('active');
    });

    window.addEventListener('click', (e) => {
        if (e.target === noteModal) {
            noteModal.classList.remove('active');
        }
    });

    document.querySelectorAll('.edit-btn').forEach(btn => {
        btn.addEventListener('click', async (e) => {
            e.preventDefault();
            const noteId = btn.dataset.id; 

            const response = await fetch(`/Home/Edit/${noteId}`);
            const note = await response.json();

            noteForm.querySelector('input[name="IsEdit"]').value = true; 
            noteForm.querySelector('input[name="NewNote.Id"]').value = note.id;
            noteForm.querySelector('input[name="NewNote.Title"]').value = note.title;
            noteForm.querySelector('textarea[name="NewNote.Description"]').value = note.description;
            noteForm.querySelector(`input[name="NewNote.Color"][value="${note.color}"]`).checked = true;
            noteForm.querySelector(`input[name="NewNote.Shape"][value="${note.shape}"]`).checked = true;
            noteForm.querySelector(`input[name="NewNote.FontType"][value="${note.fontType}"]`).checked = true;
            modalHeader.textContent = "Edit Note";
            submitButton.textContent = "Update Note";

            noteModal.classList.add('active');
        });
    });
});
