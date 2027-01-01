// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Show or hide a password field with its eye button
document.querySelectorAll(".btn-eye").forEach((button) => {
    button.addEventListener("click", () => {
        const input = document.getElementById(button.dataset.target);
        const show = input.type === "password";
        input.type = show ? "text" : "password";
        button.querySelector(".eye-on").classList.toggle("d-none", !show);
        button.querySelector(".eye-off").classList.toggle("d-none", show);
    });
});
