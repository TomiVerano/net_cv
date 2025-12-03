// // // Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// // // for details on configuring this project to bundle and minify static web assets.
// //
// // // Write your JavaScript code.
// // // Theme toggle
// // document.getElementById('toggleTheme').addEventListener('click', () => {
// //     document.body.classList.toggle('light');
// //     document.body.classList.toggle('dark');
// // });
// //
// // // Print PDF
// // document.getElementById('printBtn').addEventListener('click', () => {
// //     window.print();
// // });
// // Collapsible sections
// document.addEventListener("DOMContentLoaded", function () {
//     // Collapsible sections
//     const collapsibles = document.querySelectorAll(".collapsible");
//     collapsibles.forEach(item => {
//         item.addEventListener("click", () => {
//             item.classList.toggle("active");
//             const content = item.nextElementSibling;
//             if (content.style.maxHeight) {
//                 content.style.maxHeight = null;
//             } else {
//                 content.style.maxHeight = content.scrollHeight + "px";
//             }
//         });
//     });
//
//     // Print button
//     const printBtn = document.getElementById("printBtn");
//     printBtn.addEventListener("click", () => {
//         window.print();
//     });
// });
//
