// Reemplazo global de window.alert con estilo Rikey Solutions MX
(function () {
    const originalAlert = window.alert;

    function crearModalRikey() {
        if (document.getElementById("rikey-alert-overlay")) return;

        const style = document.createElement("style");
        style.textContent = `
            #rikey-alert-overlay {
                display: none;
                position: fixed;
                inset: 0;
                background: rgba(5, 10, 20, 0.82);
                backdrop-filter: blur(4px);
                z-index: 99999;
                align-items: center;
                justify-content: center;
                font-family: 'Segoe UI', Arial, sans-serif;
            }
            #rikey-alert-box {
                background: linear-gradient(145deg, #0f1626, #162038);
                border: 1.5px solid #00f0ff;
                box-shadow: 0 0 25px rgba(0, 240, 255, 0.25);
                border-radius: 14px;
                padding: 24px 28px;
                width: 90%;
                max-width: 420px;
                color: #e2e8f0;
                text-align: center;
                animation: rikeyPop 0.18s ease-out;
            }
            @keyframes rikeyPop {
                from { transform: scale(0.92); opacity: 0; }
                to { transform: scale(1); opacity: 1; }
            }
            #rikey-alert-badge {
                display: inline-block;
                font-size: 11px;
                font-weight: 700;
                letter-spacing: 1.5px;
                text-transform: uppercase;
                color: #00f0ff;
                background: rgba(0, 240, 255, 0.1);
                border: 1px solid rgba(0, 240, 255, 0.35);
                padding: 4px 10px;
                border-radius: 20px;
                margin-bottom: 12px;
            }
            #rikey-alert-msg {
                font-size: 15px;
                line-height: 1.55;
                margin: 8px 0 22px 0;
                white-space: pre-line;
                color: #f8fafc;
            }
            #rikey-alert-btn {
                background: #00f0ff;
                color: #090e1a;
                border: none;
                padding: 10px 28px;
                border-radius: 8px;
                font-weight: 700;
                font-size: 14px;
                cursor: pointer;
                transition: transform 0.12s, box-shadow 0.12s;
            }
            #rikey-alert-btn:hover {
                transform: translateY(-1px);
                box-shadow: 0 0 14px rgba(0, 240, 255, 0.6);
            }
        `;
        document.head.appendChild(style);

        const overlay = document.createElement("div");
        overlay.id = "rikey-alert-overlay";
        overlay.innerHTML = `
            <div id="rikey-alert-box">
                <div id="rikey-alert-badge">RIKEY SOLUTIONS MX</div>
                <div id="rikey-alert-msg"></div>
                <button id="rikey-alert-btn" type="button">ACEPTAR</button>
            </div>
        `;
        document.body.appendChild(overlay);

        const cerrar = () => { overlay.style.display = "none"; };
        document.getElementById("rikey-alert-btn").addEventListener("click", cerrar);
        overlay.addEventListener("click", (e) => { if (e.target === overlay) cerrar(); });
    }

    window.alert = function (mensaje) {
        if (!document.body) return originalAlert(mensaje);
        crearModalRikey();
        const texto = String(mensaje ?? "");
        const badge = document.getElementById("rikey-alert-badge");
        const box = document.getElementById("rikey-alert-box");
        const btn = document.getElementById("rikey-alert-btn");

        // Cambia a tono rojo si es un mensaje de error o validación
        const esError = /error|inválid|negativo|obligatorio|duplicad|ya está registrado|no se pudo/i.test(texto);
        const color = esError ? "#ff4d6d" : "#00f0ff";

        badge.textContent = esError ? "AVISO DEL SISTEMA" : "RIKEY SOLUTIONS MX";
        badge.style.color = color;
        badge.style.borderColor = color;
        box.style.borderColor = color;
        box.style.boxShadow = `0 0 25px ${esError ? "rgba(255, 77, 109, 0.28)" : "rgba(0, 240, 255, 0.25)"}`;
        btn.style.background = color;

        document.getElementById("rikey-alert-msg").textContent = texto;
        document.getElementById("rikey-alert-overlay").style.display = "flex";
        btn.focus();
    };
})();// La API y el frontend se publican desde el mismo proyecto .NET.
const API_URL = "https://proyectogestordeapliempleados2003-acg4h9bgg3f7bchc.westcentralus-01.azurewebsites.net";
