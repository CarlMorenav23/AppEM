// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

let comienzo = null;
let intervalo = null;

function startBreak() {
    if (intervalo !== null) return; // Ya está corriendo

    comienzo = new Date();
    intervalo = setInterval(updateCronometro, 1000);

    const btnStart = document.getElementById("btnStart");
    const btnStop = document.getElementById("btnStop");

    if (btnStart) btnStart.disabled = true;
    if (btnStop) btnStop.disabled = false;
}

function updateCronometro() {
    const now = new Date();
    const difMs = now - comienzo;
    const dif = new Date(difMs);

    const horas = String(dif.getUTCHours()).padStart(2, '0');
    const minutos = String(dif.getUTCMinutes()).padStart(2, '0');
    const segundos = String(dif.getUTCSeconds()).padStart(2, '0');

    const cronometro = document.getElementById("cronometro");
    if (cronometro) cronometro.textContent = `${horas}:${minutos}:${segundos}`;
}

function stopBreak() {
    if (intervalo !== null) {
        clearInterval(intervalo);
        intervalo = null;
    }

    const cronometro = document.getElementById("cronometro");
    const tiempo = cronometro ? cronometro.textContent : "00:00:00";

    const input = document.getElementById("tiempoDescanso");
    const form = document.getElementById("formDescanso");

    if (input) input.value = tiempo;
    if (form) form.submit();
}

//let startTime;
//let interval;

//function startBreak() {
//    startTime = new Date();
//    interval = setInterval(updateCronometro, 1000);
//    document.getElementById("btnStart").disabled = true;
//    document.getElementById("btnStop").disabled = false;
//}

//function updateCronometro() {
//    const now = new Date();
//    const diff = new Date(now - startTime);

//    const horas = String(diff.getUTCHours()).padStart(2, '0');
//    const minutos = String(diff.getUTCMinutes()).padStart(2, '0');
//    const segundos = String(diff.getUTCSeconds()).padStart(2, '0');

//    document.getElementById("cronometro").textContent = `${horas}:${minutos}:${segundos}`;
//}

//function stopBreak() {
//    clearInterval(interval);
//    const tiempo = document.getElementById("cronometro").textContent;
//    document.getElementById("tiempoDescanso").value = tiempo;
//    document.getElementById("formDescanso").submit();
//}