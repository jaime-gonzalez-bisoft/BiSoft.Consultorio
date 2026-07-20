const API_URL = "http://localhost:7034/api";

const doctorOutput = document.getElementById("doctor-output") as HTMLPreElement;
const pacienteOutput = document.getElementById("paciente-output") as HTMLPreElement;
const salaOutput = document.getElementById("sala-output") as HTMLPreElement;
const citaOutput = document.getElementById("cita-output") as HTMLPreElement;

const doctorForm = document.getElementById("doctor-form") as HTMLFormElement;
const doctorId = document.getElementById("doctor-id") as HTMLInputElement;
const doctorName = document.getElementById("doctor-name") as HTMLInputElement;
const doctorSpecialty = document.getElementById("doctor-specialty") as HTMLInputElement;

const pacienteForm = document.getElementById("paciente-form") as HTMLFormElement;
const pacienteId = document.getElementById("paciente-id") as HTMLInputElement;
const pacienteName = document.getElementById("paciente-name") as HTMLInputElement;

const salaForm = document.getElementById("sala-form") as HTMLFormElement;
const salaId = document.getElementById("sala-id") as HTMLInputElement;
const salaName = document.getElementById("sala-name") as HTMLInputElement;

const citaForm = document.getElementById("cita-form") as HTMLFormElement;
const citaId = document.getElementById("cita-id") as HTMLInputElement;
const citaPacienteId = document.getElementById("cita-paciente-id") as HTMLInputElement;
const citaDoctorId = document.getElementById("cita-doctor-id") as HTMLInputElement;
const citaSalaId = document.getElementById("cita-sala-id") as HTMLInputElement;
const citaFecha = document.getElementById("cita-fecha") as HTMLInputElement;
const citaMotivo = document.getElementById("cita-motivo") as HTMLInputElement;
const citaDiagnostico = document.getElementById("cita-diagnostico") as HTMLInputElement;

async function registerDoctor() {
    const body = {
        nombre: doctorName.value,
        especialidad: doctorSpecialty.value
    };
    const response = await fetch(`${API_URL}/doctores`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    doctorOutput.textContent = JSON.stringify(data, null, 2);
}

async function getDoctor() {
    const response = await fetch(`${API_URL}/doctores/${doctorId.value}`);
    const data = await response.json();
    doctorName.value = data.nombre;
    doctorSpecialty.value = data.especialidad;
    doctorOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateDoctor() {
    const body = {
        nombre: doctorName.value,
        especialidad: doctorSpecialty.value
    };
    const response = await fetch(`${API_URL}/doctores/${doctorId.value}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    doctorOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteDoctor() {
    const response = await fetch(`${API_URL}/doctores/${doctorId.value}`, {
        method: "DELETE"
    });

    const data = await response.json();
    doctorOutput.textContent = JSON.stringify(data, null, 2);

    doctorId.value = "";
    doctorName.value = "";
    doctorSpecialty.value = "";
}


async function registerPaciente() {
    const body = {
        nombre: pacienteName.value
    };
    const response = await fetch(`${API_URL}/pacientes`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    pacienteOutput.textContent = JSON.stringify(data, null, 2);
}

async function getPaciente() {
    const response = await fetch(`${API_URL}/pacientes/${pacienteId.value}`);
    const data = await response.json();
    pacienteName.value = data.nombre;
    pacienteOutput.textContent = JSON.stringify(data, null, 2);
}

async function updatePaciente() {
    const body = {
        nombre: pacienteName.value
    };
    const response = await fetch(`${API_URL}/pacientes/${pacienteId.value}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    pacienteOutput.textContent = JSON.stringify(data, null, 2);
}

async function deletePaciente() {
    const response = await fetch(`${API_URL}/pacientes/${pacienteId.value}`, {
        method: "DELETE"
    });

    const data = await response.json();
    pacienteOutput.textContent = JSON.stringify(data, null, 2);

    pacienteId.value = "";
    pacienteName.value = "";
}

async function registerSala() {
    const body = {
        nombre: salaName.value
    };
    const response = await fetch(`${API_URL}/salas`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    salaOutput.textContent = JSON.stringify(data, null, 2);
}

async function getSala() {
    const response = await fetch(`${API_URL}/salas/${salaId.value}`);
    const data = await response.json();
    salaName.value = data.nombre;
    salaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateSala() {
    const body = {
        nombre: salaName.value
    };
    const response = await fetch(`${API_URL}/salas/${salaId.value}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    salaOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteSala() {
    const response = await fetch(`${API_URL}/salas/${salaId.value}`, {
        method: "DELETE"
    });

    const data = await response.json();
    salaOutput.textContent = JSON.stringify(data, null, 2);

    salaId.value = "";
    salaName.value = "";
}

async function registerCita() {
    const body = {
        pacienteId: citaPacienteId.value,
        doctorId: citaDoctorId.value,
        salaId: citaSalaId.value,
        fecha: new Date(citaFecha.value).toISOString(),
        motivo: citaMotivo.value,
        diagnostico: citaDiagnostico.value
    };
    const response = await fetch(`${API_URL}/citas`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function getCita() {
    const response = await fetch(`${API_URL}/citas/${citaId.value}`);
    const data = await response.json();
    citaPacienteId.value = data.pacienteId;
    citaDoctorId.value = data.doctorId;
    citaSalaId.value = data.salaId;
    citaFecha.value = data.fecha.substring(0,16);
    citaMotivo.value = data.motivo;
    citaDiagnostico.value = data.diagnostico;
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteCita() {
    const response = await fetch(`${API_URL}/citas/${citaId.value}`, {
        method: "DELETE"
    });

    const data = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);

    citaId.value = "";
    citaPacienteId.value = "";
    citaDoctorId.value = "";
    citaSalaId.value = "";
    citaFecha.value = "";
    citaMotivo.value = "";
    citaDiagnostico.value = "";
}

async function updateFechaCita() {
    const body = {
        fecha: new Date(citaFecha.value).toISOString()
    };
    const response = await fetch(`${API_URL}/citas/${citaId.value}/fecha`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateDoctorCita() {
    const body = {
        doctorId: citaDoctorId.value
    };
    const response = await fetch(`${API_URL}/citas/${citaId.value}/doctor`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateDiagnosticoCita() {
    const body = {
        diagnostico: citaDiagnostico.value
    };
    const response = await fetch(`${API_URL}/citas/${citaId.value}/diagnostico`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateSalaCita() {
    const body = {
        salaId: citaSalaId.value
    };
    const response = await fetch(`${API_URL}/citas/${citaId.value}/sala`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

doctorForm.querySelector('[data-action="register"]')!
    .addEventListener("click", registerDoctor);
doctorForm.querySelector('[data-action="get"]')!
    .addEventListener("click", getDoctor);
doctorForm.querySelector('[data-action="update"]')!
    .addEventListener("click", updateDoctor);
doctorForm.querySelector('[data-action="delete"]')!
    .addEventListener("click", deleteDoctor);    
pacienteForm.querySelector('[data-action="register"]')!
    .addEventListener("click", registerPaciente);
pacienteForm.querySelector('[data-action="get"]')!
    .addEventListener("click", getPaciente);
pacienteForm.querySelector('[data-action="update"]')!
    .addEventListener("click", updatePaciente);
pacienteForm.querySelector('[data-action="delete"]')!
    .addEventListener("click", deletePaciente);
salaForm.querySelector('[data-action="register"]')!
    .addEventListener("click", registerSala);
salaForm.querySelector('[data-action="get"]')!
    .addEventListener("click", getSala);
salaForm.querySelector('[data-action="update"]')!
    .addEventListener("click", updateSala);
salaForm.querySelector('[data-action="delete"]')!
    .addEventListener("click", deleteSala);
citaForm.querySelector('[data-action="register"]')!
    .addEventListener("click", registerCita);
citaForm.querySelector('[data-action="get"]')!
    .addEventListener("click", getCita);
citaForm.querySelector('[data-action="delete"]')!
    .addEventListener("click", deleteCita);
citaForm.querySelector('[data-action="update-fecha"]')!
    .addEventListener("click", updateFechaCita);
citaForm.querySelector('[data-action="update-doctor"]')!
    .addEventListener("click", updateDoctorCita);
citaForm.querySelector('[data-action="update-diagnostico"]')!
    .addEventListener("click", updateDiagnosticoCita);
citaForm.querySelector('[data-action="update-sala"]')!
    .addEventListener("click", updateSalaCita);