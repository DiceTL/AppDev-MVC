document.querySelectorAll(".qblock").forEach((block) => {
    block.addEventListener("click", () => {
        block.classList.remove("bump");
        void block.offsetWidth;
        block.classList.add("bump", "used");

        const coin = document.createElement("i");
        coin.className = "coin";
        block.appendChild(coin);
        setTimeout(() => coin.remove(), 600);
    });
});
