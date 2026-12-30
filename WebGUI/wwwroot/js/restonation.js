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

    // ---- SHA-256 / HMAC / PBKDF2 (för lösenordskontroll, se Employee.DeriveKey) ----
    const K = new Uint32Array([
        0x428a2f98, 0x71374491, 0xb5c0fbcf, 0xe9b5dba5, 0x3956c25b, 0x59f111f1, 0x923f82a4, 0xab1c5ed5,
        0xd807aa98, 0x12835b01, 0x243185be, 0x550c7dc3, 0x72be5d74, 0x80deb1fe, 0x9bdc06a7, 0xc19bf174,
        0xe49b69c1, 0xefbe4786, 0x0fc19dc6, 0x240ca1cc, 0x2de92c6f, 0x4a7484aa, 0x5cb0a9dc, 0x76f988da,
        0x983e5152, 0xa831c66d, 0xb00327c8, 0xbf597fc7, 0xc6e00bf3, 0xd5a79147, 0x06ca6351, 0x14292967,
        0x27b70a85, 0x2e1b2138, 0x4d2c6dfc, 0x53380d13, 0x650a7354, 0x766a0abb, 0x81c2c92e, 0x92722c85,
        0xa2bfe8a1, 0xa81a664b, 0xc24b8b70, 0xc76c51a3, 0xd192e819, 0xd6990624, 0xf40e3585, 0x106aa070,
        0x19a4c116, 0x1e376c08, 0x2748774c, 0x34b0bcb5, 0x391c0cb3, 0x4ed8aa4a, 0x5b9cca4f, 0x682e6ff3,
        0x748f82ee, 0x78a5636f, 0x84c87814, 0x8cc70208, 0x90befffa, 0xa4506ceb, 0xbef9a3f7, 0xc67178f2]);
    const H0 = [0x6a09e667, 0xbb67ae85, 0x3c6ef372, 0xa54ff53a, 0x510e527f, 0x9b05688c, 0x1f83d9ab, 0x5be0cd19];
    const W = new Uint32Array(64);

    // Komprimerar ett 64-byteblock (16 ord i w) in i state (8 ord)
    function compress(state, w) {
        for (let i = 0; i < 16; i++) W[i] = w[i];
        for (let i = 16; i < 64; i++) {
            const a = W[i - 15], b = W[i - 2];
            const s0 = ((a >>> 7) | (a << 25)) ^ ((a >>> 18) | (a << 14)) ^ (a >>> 3);
            const s1 = ((b >>> 17) | (b << 15)) ^ ((b >>> 19) | (b << 13)) ^ (b >>> 10);
            W[i] = (W[i - 16] + s0 + W[i - 7] + s1) | 0;
        }
        let a = state[0], b = state[1], c = state[2], d = state[3], e = state[4], f = state[5], g = state[6], h = state[7];
        for (let i = 0; i < 64; i++) {
            const S1 = ((e >>> 6) | (e << 26)) ^ ((e >>> 11) | (e << 21)) ^ ((e >>> 25) | (e << 7));
            const t1 = (h + S1 + ((e & f) ^ (~e & g)) + K[i] + W[i]) | 0;
            const S0 = ((a >>> 2) | (a << 30)) ^ ((a >>> 13) | (a << 19)) ^ ((a >>> 22) | (a << 10));
            const t2 = (S0 + ((a & b) ^ (a & c) ^ (b & c))) | 0;
            h = g; g = f; f = e; e = (d + t1) | 0; d = c; c = b; b = a; a = (t1 + t2) | 0;
        }
        state[0] = (state[0] + a) | 0; state[1] = (state[1] + b) | 0; state[2] = (state[2] + c) | 0; state[3] = (state[3] + d) | 0;
        state[4] = (state[4] + e) | 0; state[5] = (state[5] + f) | 0; state[6] = (state[6] + g) | 0; state[7] = (state[7] + h) | 0;
    }

    // SHA-256 av data, med startläge och antal redan hashade byte (för HMAC:s förkomprimerade nycklar)
    function sha256(data, init, prefixLen) {
        const state = Int32Array.from(init || H0);
        const total = (prefixLen || 0) + data.length;
        const padded = new Uint8Array(((data.length + 9 + 63) >> 6) << 6);
        padded.set(data);
        padded[data.length] = 0x80;
        const view = new DataView(padded.buffer);
        view.setUint32(padded.length - 8, Math.floor(total / 0x20000000));
        view.setUint32(padded.length - 4, (total << 3) >>> 0);
        const w = new Int32Array(16);
        for (let off = 0; off < padded.length; off += 64) {
            for (let i = 0; i < 16; i++) w[i] = view.getInt32(off + i * 4);
            compress(state, w);
        }
        return state;
    }

    function wordsToBytes(words) {
        const out = new Uint8Array(words.length * 4);
        const view = new DataView(out.buffer);
        for (let i = 0; i < words.length; i++) view.setInt32(i * 4, words[i]);
        return out;
    }

    function pbkdf2Sha256(password, salt, iterations, length) {
        let key = password.length > 64 ? wordsToBytes(sha256(password)) : password;
        const ipad = new Uint8Array(64).fill(0x36), opad = new Uint8Array(64).fill(0x5c);
        for (let i = 0; i < key.length; i++) { ipad[i] ^= key[i]; opad[i] ^= key[i]; }
        // Lägena efter ipad/opad räknas en gång; varje iteration blir då två komprimeringar
        const innerInit = sha256Block(ipad), outerInit = sha256Block(opad);

        const out = new Uint8Array(length);
        const w = new Int32Array(16);
        const inner = new Int32Array(8), outer = new Int32Array(8);
        for (let block = 1, pos = 0; pos < length; block++) {
            const msg = new Uint8Array(salt.length + 4);
            msg.set(salt);
            new DataView(msg.buffer).setUint32(salt.length, block);
            let u = sha256(wordsToBytes(sha256(msg, innerInit, 64)), outerInit, 64);
            const t = Int32Array.from(u);
            for (let iter = 1; iter < iterations; iter++) {
                // U_i = HMAC(P, U_{i-1}); U är 32 byte, så hela meddelandet ryms i ett block
                inner.set(innerInit);
                for (let i = 0; i < 8; i++) w[i] = u[i];
                w[8] = 0x80000000 | 0; w[9] = w[10] = w[11] = w[12] = w[13] = w[14] = 0; w[15] = (64 + 32) * 8;
                compress(inner, w);
                outer.set(outerInit);
                for (let i = 0; i < 8; i++) w[i] = inner[i];
                compress(outer, w);
                u = outer;
                for (let i = 0; i < 8; i++) t[i] ^= u[i];
            }
            const bytes = wordsToBytes(t);
            const n = Math.min(32, length - pos);
            out.set(bytes.subarray(0, n), pos);
            pos += n;
        }
        return out;
    }

    // Läget efter ett enda 64-byteblock (utan utfyllnad)
    function sha256Block(block) {
        const state = Int32Array.from(H0);
        const view = new DataView(block.buffer, block.byteOffset, 64);
        const w = new Int32Array(16);
        for (let i = 0; i < 16; i++) w[i] = view.getInt32(i * 4);
        compress(state, w);
        return state;
    }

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

        // PBKDF2-HMAC-SHA256, synkront. Ger samma resultat som .NET:s Rfc2898DeriveBytes
        // men körs JIT-kompilerat (~0,2 s i stället för ~40 s i tolkad WebAssembly).
        pbkdf2: function (password, salt, iterations, length) {
            return pbkdf2Sha256(new TextEncoder().encode(password), salt, iterations, length);
        },

        // Rapporterar mus-, tangentbords- och touchaktivitet till InactivityService.
        // Högst en gång per sekund, så att musrörelser inte väcker .NET för varje pixel.
        trackActivity: function () {
            let last = 0;
            const report = () => {
                const now = Date.now();
                if (now - last < 1000) return;
                last = now;
                DotNet.invokeMethod("WebGUI", "ReportActivity");
            };
            for (const type of ["pointermove", "pointerdown", "keydown", "wheel", "touchstart"]) {
                window.addEventListener(type, report, { passive: true, capture: true });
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
