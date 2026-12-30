// Webbläsarfunktioner som WebGUI anropar från .NET (JS interop)
window.restonation = (function () {
    const DB_NAME = "restonation";
    const STORE = "files";
    const KEY = "restonation.db";

    function openDb() {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(DB_NAME, 1);
            request.onupgradeneeded = () => request.result.createObjectStore(STORE);
            request.onsuccess = () => resolve(request.result);
            request.onerror = () => reject(request.error);
        });
    }

    function tx(mode, action) {
        return openDb().then(db => new Promise((resolve, reject) => {
            const t = db.transaction(STORE, mode);
            const result = action(t.objectStore(STORE));
            t.oncomplete = () => resolve(result.result);
            t.onerror = () => reject(t.error);
        }));
    }

    // Sparar senaste databasfilen; skrivningar köas så att de sker i ordning
    let pending = Promise.resolve();

    return {
        db: {
            // Returnerar sparad databasfil, eller null om den saknas, är från en
            // äldre modell eller om adressen innehåller ?reset
            load: async function (version) {
                const params = new URLSearchParams(location.search);
                if (params.has("reset")) {
                    await tx("readwrite", s => s.clear());
                    params.delete("reset");
                    const query = params.toString();
                    history.replaceState(null, "", location.pathname + (query ? "?" + query : "") + location.hash);
                    return null;
                }
                try {
                    const saved = await tx("readonly", s => s.get(KEY));
                    if (!saved || saved.version !== version) return null;
                    return saved.bytes;
                } catch (e) {
                    console.warn("Kunde inte läsa sparad databas", e);
                    return null;
                }
            },
            save: function (version, bytes) {
                const copy = bytes.slice();
                pending = pending
                    .then(() => tx("readwrite", s => s.put({ version: version, bytes: copy }, KEY)))
                    .catch(e => console.warn("Kunde inte spara databasen", e));
            }
        },

        download: function (fileName, contentType, bytes) {
            const url = URL.createObjectURL(new Blob([bytes], { type: contentType }));
            const a = document.createElement("a");
            a.href = url;
            a.download = fileName;
            document.body.appendChild(a);
            a.click();
            a.remove();
            setTimeout(() => URL.revokeObjectURL(url), 10000);
        },

        // Visar ett HTML-dokument (bong, statistikrapport) i en ny flik med utskriftsdialogen,
        // där det kan skrivas ut eller sparas som PDF
        print: function (html) {
            const win = window.open("", "_blank");
            if (win) {
                win.document.open();
                win.document.write(html);
                win.document.close();
                win.addEventListener("load", () => { win.focus(); win.print(); });
                setTimeout(() => { try { win.focus(); win.print(); } catch (e) { } }, 500);
                return;
            }
            // Popup blockerad: skriv ut via en dold iframe
            const frame = document.createElement("iframe");
            frame.style.position = "fixed";
            frame.style.width = "0";
            frame.style.height = "0";
            frame.style.border = "0";
            document.body.appendChild(frame);
            frame.srcdoc = html;
            frame.onload = () => {
                frame.contentWindow.focus();
                frame.contentWindow.print();
                setTimeout(() => frame.remove(), 60000);
            };
        },

        // Flyttar ett fönster med titelraden (som i Windows)
        drag: function (dotnet, startX, startY, dx, dy) {
            function move(e) {
                dotnet.invokeMethod("Move", dx + e.clientX - startX, dy + e.clientY - startY);
            }
            function up() {
                window.removeEventListener("pointermove", move);
                window.removeEventListener("pointerup", up);
            }
            window.addEventListener("pointermove", move);
            window.addEventListener("pointerup", up);
        },

        width: function (el) { return el ? el.getBoundingClientRect().width : 0; },

        // Läser en vald fil (EmailView) som byte[]
        readFile: async function (streamRef) {
            const buffer = await streamRef.arrayBuffer();
            return new Uint8Array(buffer);
        }
    };
})();
