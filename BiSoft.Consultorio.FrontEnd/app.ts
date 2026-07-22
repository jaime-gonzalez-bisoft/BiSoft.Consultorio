const API_URL: string = "https://localhost:7034/api";
const currentPage: string = window.location.pathname.split("/").pop() || "";
const publicPages: string[] = ["login.html", "register.html"];
const protectedPages: string[] = ["index.html", "usuarios.html", "doctores.html", "pacientes.html", "salas.html", "citas.html"];

function getToken(): string {
    return localStorage.getItem("token") || "";
}

function isProtectedPage(): boolean {
    return protectedPages.includes(currentPage);
}

function redirectToLoginIfNeeded(): boolean {
    if (!getToken() && isProtectedPage()) {
        window.location.href = "login.html";
        return true;
    }

    if (getToken() && publicPages.includes(currentPage)) {
        window.location.href = "index.html";
        return true;
    }

    return false;
}

function logout(): void {
    localStorage.removeItem("token");
    window.location.href = "login.html";
}

const originalFetch = window.fetch.bind(window);
window.fetch = async function (resource: RequestInfo | URL, options: RequestInit = {}): Promise<Response> {
    const headers = new Headers(options.headers || {});
    const token = getToken();

    if (token && !headers.has("Authorization")) {
        headers.set("Authorization", `Bearer ${token}`);
    }

    if (options.body !== undefined && !headers.has("Content-Type") && !(options.body instanceof FormData)) {
        headers.set("Content-Type", "application/json");
    }

    const response = await originalFetch(resource, {
        ...options,
        headers
    });

    if (response.status === 401) {
        localStorage.removeItem("token");
        if (isProtectedPage()) {
            window.location.href = "login.html";
        }
    }

    return response;
};

redirectToLoginIfNeeded();

const usuarioOutput = document.getElementById("usuario-output") as HTMLElement;
const doctorOutput = document.getElementById("doctor-output") as HTMLElement;
const pacienteOutput = document.getElementById("paciente-output") as HTMLElement;
const salaOutput = document.getElementById("sala-output") as HTMLElement;
const citaOutput = document.getElementById("cita-output") as HTMLElement;
const loginOutput = document.getElementById("login-output") as HTMLElement;
const registerOutput = document.getElementById("register-output") as HTMLElement;

const usuarioForm = document.getElementById("usuario-form") as HTMLFormElement;
const usuarioId = document.getElementById("usuario-id") as HTMLInputElement;
const usuarioName = document.getElementById("usuario-name") as HTMLInputElement;
const usuarioUsername = document.getElementById("usuario-username") as HTMLInputElement;
const usuarioPassword = document.getElementById("usuario-password") as HTMLInputElement;

const loginForm = document.getElementById("login-form") as HTMLFormElement;
const loginUsuario = document.getElementById("login-usuario") as HTMLInputElement;
const loginPassword = document.getElementById("login-password") as HTMLInputElement;

const registerForm = document.getElementById("register-form") as HTMLFormElement;
const registerNombre = document.getElementById("register-nombre") as HTMLInputElement;
const registerUsername = document.getElementById("register-username") as HTMLInputElement;
const registerPassword = document.getElementById("register-password") as HTMLInputElement;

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

async function loginUser(): Promise<void> {
    console.log("Entró a loginUser");
    const body = {
        usuario: loginUsuario.value,
        password: loginPassword.value
    };
    console.log("Enviando:", body);
    const response = await fetch(`${API_URL}/auth/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });
    console.log("Status:", response.status);
    const data: any = await response.json().catch(() => ({}));
    console.log("Respuesta API:", data);
    loginOutput.textContent = JSON.stringify(data, null, 2);
    if (response.ok && data.token) {
        localStorage.setItem("token", data.token);
        window.location.href = "index.html";
    }
}

async function registerUser(): Promise<void> {
    const body = {
        nombre: registerNombre.value,
        username: registerUsername.value,
        password: registerPassword.value
    };

    const response = await fetch(`${API_URL}/usuarios`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(body)
    });

    const data: any = await response.json().catch(() => ({}));
    registerOutput.textContent = JSON.stringify(data, null, 2);

    if (response.ok) {
        registerNombre.value = "";
        registerUsername.value = "";
        registerPassword.value = "";
        window.location.href = "login.html";
    }
}

async function registerDoctor(): Promise<void> {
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
    const data: any = await response.json();
    doctorOutput.textContent = JSON.stringify(data, null, 2);
}

async function getDoctor(): Promise<void> {
    const response = await fetch(`${API_URL}/doctores/${doctorId.value}`);
    const data: any = await response.json();
    doctorName.value = data.nombre;
    doctorSpecialty.value = data.especialidad;
    doctorOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateDoctor(): Promise<void> {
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
    const data: any = await response.json();
    doctorOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteDoctor(): Promise<void> {
    const response = await fetch(`${API_URL}/doctores/${doctorId.value}`, {
        method: "DELETE"
    });

    const data: any = await response.json();
    doctorOutput.textContent = JSON.stringify(data, null, 2);

    doctorId.value = "";
    doctorName.value = "";
    doctorSpecialty.value = "";
}

async function registerPaciente(): Promise<void> {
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
    const data: any = await response.json();
    pacienteOutput.textContent = JSON.stringify(data, null, 2);
}

async function getPaciente(): Promise<void> {
    const response = await fetch(`${API_URL}/pacientes/${pacienteId.value}`);
    const data: any = await response.json();
    pacienteName.value = data.nombre;
    pacienteOutput.textContent = JSON.stringify(data, null, 2);
}

async function updatePaciente(): Promise<void> {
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
    const data: any = await response.json();
    pacienteOutput.textContent = JSON.stringify(data, null, 2);
}

async function deletePaciente(): Promise<void> {
    const response = await fetch(`${API_URL}/pacientes/${pacienteId.value}`, {
        method: "DELETE"
    });

    const data: any = await response.json();
    pacienteOutput.textContent = JSON.stringify(data, null, 2);

    pacienteId.value = "";
    pacienteName.value = "";
}

async function registerSala(): Promise<void> {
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
    const data: any = await response.json();
    salaOutput.textContent = JSON.stringify(data, null, 2);
}

async function getSala(): Promise<void> {
    const response = await fetch(`${API_URL}/salas/${salaId.value}`);
    const data: any = await response.json();
    salaName.value = data.nombre;
    salaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateSala(): Promise<void> {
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
    const data: any = await response.json();
    salaOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteSala(): Promise<void> {
    const response = await fetch(`${API_URL}/salas/${salaId.value}`, {
        method: "DELETE"
    });

    const data: any = await response.json();
    salaOutput.textContent = JSON.stringify(data, null, 2);

    salaId.value = "";
    salaName.value = "";
}

async function registerCita(): Promise<void> {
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
    const data: any = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function getCita(): Promise<void> {
    const response = await fetch(`${API_URL}/citas/${citaId.value}`);
    const data: any = await response.json();
    citaPacienteId.value = data.pacienteId;
    citaDoctorId.value = data.doctorId;
    citaSalaId.value = data.salaId;
    citaFecha.value = data.fecha.substring(0, 16);
    citaMotivo.value = data.motivo;
    citaDiagnostico.value = data.diagnostico;
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteCita(): Promise<void> {
    const response = await fetch(`${API_URL}/citas/${citaId.value}`, {
        method: "DELETE"
    });

    const data: any = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);

    citaId.value = "";
    citaPacienteId.value = "";
    citaDoctorId.value = "";
    citaSalaId.value = "";
    citaFecha.value = "";
    citaMotivo.value = "";
    citaDiagnostico.value = "";
}

async function updateFechaCita(): Promise<void> {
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
    const data: any = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateDoctorCita(): Promise<void> {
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
    const data: any = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateDiagnosticoCita(): Promise<void> {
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
    const data: any = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateSalaCita(): Promise<void> {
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
    const data: any = await response.json();
    citaOutput.textContent = JSON.stringify(data, null, 2);
}

async function registerUsuario(): Promise<void> {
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
    const data: any = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function getUsuario(): Promise<void> {
    const response = await fetch(`${API_URL}/usuarios/${usuarioId.value}`);
    const data: any = await response.json();
    usuarioId.value = data.usuarioId;
    usuarioName.value = data.nombre;
    usuarioUsername.value = data.username;
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function deleteUsuario(): Promise<void> {
    const response = await fetch(`${API_URL}/usuarios/${usuarioId.value}`, {
        method: "DELETE"
    });

    const data: any = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);

    usuarioId.value = "";
    usuarioName.value = "";
    usuarioUsername.value = "";
    usuarioPassword.value = "";
}

async function updateNombreUsuario(): Promise<void> {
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
    const data: any = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function updateUsernameUsuario(): Promise<void> {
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
    const data: any = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

async function updatePasswordUsuario(): Promise<void> {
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
    const data: any = await response.json();
    usuarioOutput.textContent = JSON.stringify(data, null, 2);
}

if (loginForm) {
    loginForm.addEventListener("submit", async (event: Event) => {
        event.preventDefault();
        await loginUser();
    });
}

if (registerForm) {
    registerForm.addEventListener("submit", async (event: Event) => {
        event.preventDefault();
        await registerUser();
    });
}

if (usuarioForm) {
    usuarioForm.querySelector('[data-action="register"]')!.addEventListener("click", registerUsuario);
    usuarioForm.querySelector('[data-action="get"]')!.addEventListener("click", getUsuario);
    usuarioForm.querySelector('[data-action="delete"]')!.addEventListener("click", deleteUsuario);
    usuarioForm.querySelector('[data-action="update-nombre"]')!.addEventListener("click", updateNombreUsuario);
    usuarioForm.querySelector('[data-action="update-username"]')!.addEventListener("click", updateUsernameUsuario);
    usuarioForm.querySelector('[data-action="update-password"]')!.addEventListener("click", updatePasswordUsuario);
}

if (doctorForm) {
    doctorForm.querySelector('[data-action="register"]')!.addEventListener("click", registerDoctor);
    doctorForm.querySelector('[data-action="get"]')!.addEventListener("click", getDoctor);
    doctorForm.querySelector('[data-action="update"]')!.addEventListener("click", updateDoctor);
    doctorForm.querySelector('[data-action="delete"]')!.addEventListener("click", deleteDoctor);
}

if (pacienteForm) {
    pacienteForm.querySelector('[data-action="register"]')!.addEventListener("click", registerPaciente);
    pacienteForm.querySelector('[data-action="get"]')!.addEventListener("click", getPaciente);
    pacienteForm.querySelector('[data-action="update"]')!.addEventListener("click", updatePaciente);
    pacienteForm.querySelector('[data-action="delete"]')!.addEventListener("click", deletePaciente);
}

if (salaForm) {
    salaForm.querySelector('[data-action="register"]')!.addEventListener("click", registerSala);
    salaForm.querySelector('[data-action="get"]')!.addEventListener("click", getSala);
    salaForm.querySelector('[data-action="update"]')!.addEventListener("click", updateSala);
    salaForm.querySelector('[data-action="delete"]')!.addEventListener("click", deleteSala);
}

if (citaForm) {
    citaForm.querySelector('[data-action="register"]')!.addEventListener("click", registerCita);
    citaForm.querySelector('[data-action="get"]')!.addEventListener("click", getCita);
    citaForm.querySelector('[data-action="delete"]')!.addEventListener("click", deleteCita);
    citaForm.querySelector('[data-action="update-fecha"]')!.addEventListener("click", updateFechaCita);
    citaForm.querySelector('[data-action="update-doctor"]')!.addEventListener("click", updateDoctorCita);
    citaForm.querySelector('[data-action="update-diagnostico"]')!.addEventListener("click", updateDiagnosticoCita);
    citaForm.querySelector('[data-action="update-sala"]')!.addEventListener("click", updateSalaCita);
}