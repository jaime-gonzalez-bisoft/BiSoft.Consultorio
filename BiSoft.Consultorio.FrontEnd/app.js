const API_URL = "https://localhost:7034/api";
const currentPage = window.location.pathname.split("/").pop();
const publicPages = ["login.html", "register.html"];
const protectedPages = ["index.html", "usuarios.html", "doctores.html", "pacientes.html", "salas.html", "citas.html"];

function getToken() {
    return localStorage.getItem("token") || ""
}

function isProtectedPage() {
    return protectedPages.includes(currentPage)
}

function redirectToLoginIfNeeded() {
    if (!getToken() && isProtectedPage()) {
        window.location.href = "login.html"
        return true
    }

    if (getToken() && publicPages.includes(currentPage)) {
        window.location.href = "index.html"
        return true
    }

    return false
}

function logout() {
    localStorage.removeItem("token")
    window.location.href = "login.html"
}

const originalFetch = window.fetch.bind(window)
window.fetch = async function (resource, options = {}) {
    const headers = new Headers(options.headers || {})
    const token = getToken()

    if (token && !headers.has("Authorization")) {
        headers.set("Authorization", `Bearer ${token}`)
    }

    if (options.body !== undefined && !headers.has("Content-Type") && !(options.body instanceof FormData)) {
        headers.set("Content-Type", "application/json")
    }

    const response = await originalFetch(resource, {
        ...options,
        headers
    })

    if (response.status === 401) {
        localStorage.removeItem("token")
        if (isProtectedPage()) {
            window.location.href = "login.html"
        }
    }

    return response
}

redirectToLoginIfNeeded()

const usuarioOutput = document.getElementById("usuario-output")
const doctorOutput = document.getElementById("doctor-output")
const pacienteOutput = document.getElementById("paciente-output")
const salaOutput = document.getElementById("sala-output")
const citaOutput = document.getElementById("cita-output")
const loginOutput = document.getElementById("login-output")
const registerOutput = document.getElementById("register-output")

const usuarioForm = document.getElementById("usuario-form")
const usuarioId = document.getElementById("usuario-id")
const usuarioName = document.getElementById("usuario-name")
const usuarioUsername = document.getElementById("usuario-username")
const usuarioPassword = document.getElementById("usuario-password")

const loginForm = document.getElementById("login-form")
const loginUsuario = document.getElementById("login-usuario")
const loginPassword = document.getElementById("login-password")

const registerForm = document.getElementById("register-form")
const registerNombre = document.getElementById("register-nombre")
const registerUsername = document.getElementById("register-username")
const registerPassword = document.getElementById("register-password")

const doctorForm = document.getElementById("doctor-form")
const doctorId = document.getElementById("doctor-id")
const doctorName = document.getElementById("doctor-name")
const doctorSpecialty = document.getElementById("doctor-specialty")

const pacienteForm = document.getElementById("paciente-form")
const pacienteId = document.getElementById("paciente-id")
const pacienteName = document.getElementById("paciente-name")

const salaForm = document.getElementById("sala-form")
const salaId = document.getElementById("sala-id")
const salaName = document.getElementById("sala-name")

const citaForm = document.getElementById("cita-form")
const citaId = document.getElementById("cita-id")
const citaPacienteId = document.getElementById("cita-paciente-id")
const citaDoctorId = document.getElementById("cita-doctor-id")
const citaSalaId = document.getElementById("cita-sala-id")
const citaFecha = document.getElementById("cita-fecha")
const citaMotivo = document.getElementById("cita-motivo")
const citaDiagnostico = document.getElementById("cita-diagnostico")

async function loginUser() {
    console.log("Entró a loginUser");
    const body = {
        usuario: loginUsuario.value,
        password: loginPassword.value
    }
    console.log("Enviando:", body);
    const response = await fetch(`${API_URL}/auth/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    })
    console.log("Status:", response.status);
    const data = await response.json().catch(() => ({}))
    console.log("Respuesta API:", data);
    loginOutput.textContent = JSON.stringify(data, null, 2)
    if (response.ok && data.token) {
        localStorage.setItem("token", data.token)
        window.location.href = "index.html"
    }
}

async function registerUser() {
    const body = {
        nombre: registerNombre.value,
        username: registerUsername.value,
        password: registerPassword.value
    }

    const response = await fetch(`${API_URL}/usuarios`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    })

    const data = await response.json().catch(() => ({}))
    registerOutput.textContent = JSON.stringify(data, null, 2)

    if (response.ok) {
        registerNombre.value = ""
        registerUsername.value = ""
        registerPassword.value = ""
        window.location.href = "login.html"
    }
}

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

async function registerUsuario() {
    const body = {
        nombre: usuarioName.value,
        username: usuarioUsername.value,
        password: usuarioPassword.value
    };
    const response = await fetch(`${API_URL}/usuarios`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function getUsuario() {
    const response = await fetch(`${API_URL}/usuarios/${usuarioId.value}`);
    const data = await response.json();
    usuarioId.value = data.usuarioId;
    usuarioName.value = data.nombre;
    usuarioUsername.value = data.username;
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteUsuario() {
    const response = await fetch(`${API_URL}/usuarios/${usuarioId.value}`, {
        method: "DELETE"
    });

    const data = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);

    usuarioId.value = "";
    usuarioName.value = "";
    usuarioUsername.value = "";
    usuarioPassword.value = ""; 
}

async function updateNombreUsuario() {
    const body = {
        nombre: usuarioName.value
    };
    const response = await fetch(`${API_URL}/usuarios/${usuarioId.value}/nombre`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateUsernameUsuario() {
    const body = {
        username: usuarioUsername.value
    };
    const response = await fetch(`${API_URL}/usuarios/${usuarioId.value}/username`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function updatePasswordUsuario() {
    const body = {
        password: usuarioPassword.value
    };
    const response = await fetch(`${API_URL}/usuarios/${usuarioId.value}/password`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    const data = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

if (loginForm) {
    loginForm.addEventListener("submit", async (event) => {
        event.preventDefault()
        await loginUser()
    })
}

if (registerForm) {
    registerForm.addEventListener("submit", async (event) => {
        event.preventDefault()
        await registerUser()
    })
}

if (usuarioForm) {
    usuarioForm.querySelector('[data-action="register"]').addEventListener("click", registerUsuario)
    usuarioForm.querySelector('[data-action="get"]').addEventListener("click", getUsuario)
    usuarioForm.querySelector('[data-action="delete"]').addEventListener("click", deleteUsuario)
    usuarioForm.querySelector('[data-action="update-nombre"]').addEventListener("click", updateNombreUsuario)
    usuarioForm.querySelector('[data-action="update-username"]').addEventListener("click", updateUsernameUsuario)
    usuarioForm.querySelector('[data-action="update-password"]').addEventListener("click", updatePasswordUsuario)
}

if (doctorForm) {
    doctorForm.querySelector('[data-action="register"]').addEventListener("click", registerDoctor)
    doctorForm.querySelector('[data-action="get"]').addEventListener("click", getDoctor)
    doctorForm.querySelector('[data-action="update"]').addEventListener("click", updateDoctor)
    doctorForm.querySelector('[data-action="delete"]').addEventListener("click", deleteDoctor)
}

if (pacienteForm) {
    pacienteForm.querySelector('[data-action="register"]').addEventListener("click", registerPaciente)
    pacienteForm.querySelector('[data-action="get"]').addEventListener("click", getPaciente)
    pacienteForm.querySelector('[data-action="update"]').addEventListener("click", updatePaciente)
    pacienteForm.querySelector('[data-action="delete"]').addEventListener("click", deletePaciente)
}

if (salaForm) {
    salaForm.querySelector('[data-action="register"]').addEventListener("click", registerSala)
    salaForm.querySelector('[data-action="get"]').addEventListener("click", getSala)
    salaForm.querySelector('[data-action="update"]').addEventListener("click", updateSala)
    salaForm.querySelector('[data-action="delete"]').addEventListener("click", deleteSala)
}

if (citaForm) {
    citaForm.querySelector('[data-action="register"]').addEventListener("click", registerCita)
    citaForm.querySelector('[data-action="get"]').addEventListener("click", getCita)
    citaForm.querySelector('[data-action="delete"]').addEventListener("click", deleteCita)
    citaForm.querySelector('[data-action="update-fecha"]').addEventListener("click", updateFechaCita)
    citaForm.querySelector('[data-action="update-doctor"]').addEventListener("click", updateDoctorCita)
    citaForm.querySelector('[data-action="update-diagnostico"]').addEventListener("click", updateDiagnosticoCita)
    citaForm.querySelector('[data-action="update-sala"]').addEventListener("click", updateSalaCita)
}