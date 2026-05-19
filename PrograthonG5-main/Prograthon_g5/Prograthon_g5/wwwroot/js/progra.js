window.progra = {
    loadReservations: async function() {
        const res = await fetch('/Reservations/List');
        const data = await res.json();
        const container = document.getElementById('reservationsList');
        if (!container) return;
        if (!Array.isArray(data) || data.length === 0) {
            container.innerHTML = '<p>No hay reservas.</p>';
            return;
        }
        let html = '<table border="1"><tr><th>ID</th><th>Usuario</th><th>Laboratorio</th><th>Fecha</th><th>Hora inicio</th><th>Hora fin</th><th>Estado</th><th>Acciones</th></tr>';
        data.forEach(r => {
            html += `<tr>
                <td>${r.id}</td>
                <td>${r.userId}</td>
                <td>${r.laboratoryId}</td>
                <td>${r.fecha ? new Date(r.fecha).toLocaleDateString() : ''}</td>
                <td>${r.horaInicio}</td>
                <td>${r.horaFin}</td>
                <td>${r.estado}</td>
                <td>${r.estado === 'activa' ? `<button class="btn-cancel" data-id="${r.id}">Cancelar</button>` : ''}</td>
            </tr>`;
        });
        html += '</table>';
        container.innerHTML = html;
    },

    createReservation: async function(data) {
        // normalize keys to PascalCase expected by model binder
        const payload = {
            UserId: data.userId || data.UserId,
            LaboratoryId: data.laboratoryId || data.LaboratoryId,
            Fecha: data.fecha,
            HoraInicio: data.horaInicio,
            HoraFin: data.horaFin
        };
        const res = await fetch('/Reservations/Create', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });
        return await res.json();
    },

    cancelReservation: async function(id) {
        const res = await fetch('/Reservations/Cancel', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ id: id })
        });
        const json = await res.json();
        if (json.success) {
            this.loadReservations();
        }
        return json;
    }
};
