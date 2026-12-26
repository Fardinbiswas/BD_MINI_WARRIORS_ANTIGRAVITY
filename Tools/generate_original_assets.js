// Generates original modular game-ready PNG sprites (portraits, weapons, 8 map backdrops)
// and procedural offline WAV audio assets (SFX, menu theme, 8 map ambiences) using Node built-ins only.
// Never copies or crops Assets/BDMiniWarriors/Art/ReferenceOnly/.

const fs = require('fs');
const path = require('path');
const zlib = require('zlib');

const ROOT = path.resolve(__dirname, '..');
const RES = path.join(ROOT, 'Assets', 'BDMiniWarriors', 'Resources');

function ensureDir(dir) {
  fs.mkdirSync(dir, { recursive: true });
}

// --- Pure PNG Encoder (RGBA 8-bit) ---
const CRC_TABLE = new Uint32Array(256);
for (let n = 0; n < 256; n++) {
  let c = n;
  for (let k = 0; k < 8; k++) c = (c & 1) ? (0xedb88320 ^ (c >>> 1)) : (c >>> 1);
  CRC_TABLE[n] = c >>> 0;
}
function crc32(buf) {
  let c = 0xffffffff;
  for (let i = 0; i < buf.length; i++) c = CRC_TABLE[(c ^ buf[i]) & 0xff] ^ (c >>> 8);
  return (c ^ 0xffffffff) >>> 0;
}
function pngChunk(type, data) {
  const len = Buffer.alloc(4); len.writeUInt32BE(data.length, 0);
  const tBuf = Buffer.from(type, 'ascii');
  const cBuf = Buffer.alloc(4); cBuf.writeUInt32BE(crc32(Buffer.concat([tBuf, data])), 0);
  return Buffer.concat([len, tBuf, data, cBuf]);
}
function writePng(filePath, w, h, pixels) {
  ensureDir(path.dirname(filePath));
  const raw = Buffer.alloc((w * 4 + 1) * h);
  for (let y = 0; y < h; y++) {
    raw[y * (w * 4 + 1)] = 0;
    pixels.copy(raw, y * (w * 4 + 1) + 1, y * w * 4, (y + 1) * w * 4);
  }
  const ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(w, 0); ihdr.writeUInt32BE(h, 4);
  ihdr[8] = 8; ihdr[9] = 6; ihdr[10] = 0; ihdr[11] = 0; ihdr[12] = 0;
  const sig = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]);
  const out = Buffer.concat([sig, pngChunk('IHDR', ihdr), pngChunk('IDAT', zlib.deflateSync(raw)), pngChunk('IEND', Buffer.alloc(0))]);
  fs.writeFileSync(filePath, out);
}

// --- Canvas Drawing Helpers ---
function hexToRgba(hex, a = 255) {
  const s = hex.replace('#', '');
  return [parseInt(s.slice(0, 2), 16), parseInt(s.slice(2, 4), 16), parseInt(s.slice(4, 6), 16), a];
}
function lerpColor(c1, c2, t) {
  const k = Math.max(0, Math.min(1, t));
  return [
    Math.round(c1[0] + (c2[0] - c1[0]) * k),
    Math.round(c1[1] + (c2[1] - c1[1]) * k),
    Math.round(c1[2] + (c2[2] - c1[2]) * k),
    Math.round(c1[3] + (c2[3] - c1[3]) * k)
  ];
}
function makeCanvas(w, h) {
  const buf = Buffer.alloc(w * h * 4);
  const setPx = (x, y, c) => {
    x = Math.floor(x); y = Math.floor(y);
    if (x < 0 || x >= w || y < 0 || y >= h) return;
    const i = (y * w + x) * 4;
    const sa = c[3] / 255;
    if (sa >= 0.999) {
      buf[i] = c[0]; buf[i + 1] = c[1]; buf[i + 2] = c[2]; buf[i + 3] = 255;
    } else if (sa > 0) {
      const da = buf[i + 3] / 255;
      const oa = sa + da * (1 - sa);
      buf[i] = Math.round((c[0] * sa + buf[i] * da * (1 - sa)) / oa);
      buf[i + 1] = Math.round((c[1] * sa + buf[i + 1] * da * (1 - sa)) / oa);
      buf[i + 2] = Math.round((c[2] * sa + buf[i + 2] * da * (1 - sa)) / oa);
      buf[i + 3] = Math.round(oa * 255);
    }
  };
  const rect = (x0, y0, rw, rh, fill, outline = null, bw = 2) => {
    for (let y = y0; y < y0 + rh; y++) {
      for (let x = x0; x < x0 + rw; x++) {
        const isB = outline && (x < x0 + bw || x >= x0 + rw - bw || y < y0 + bw || y >= y0 + rh - bw);
        setPx(x, y, isB ? outline : fill);
      }
    }
  };
  const ellipse = (cx, cy, rx, ry, fill, outline = null, bw = 2) => {
    for (let y = Math.floor(cy - ry - 1); y <= Math.ceil(cy + ry + 1); y++) {
      for (let x = Math.floor(cx - rx - 1); x <= Math.ceil(cx + rx + 1); x++) {
        const nx = (x - cx) / rx, ny = (y - cy) / ry;
        const d = nx * nx + ny * ny;
        if (d <= 1) {
          const inner = 1 - bw / Math.max(rx, ry, 4);
          setPx(x, y, (outline && d >= inner * inner) ? outline : fill);
        }
      }
    }
  };
  return { w, h, buf, setPx, rect, ellipse };
}

// --- 1. Nine Character Portraits (128x128 original stylized vector-look cards) ---
const INK = [18, 22, 34, 255];
const CHARACTERS = [
  { id: 'Fardin', f: false, p: '#C92A2A', s: '#1E293B', a: '#F4A261', sk: '#C9936D', hr: '#18181B', hair: 'waves', acc: 'none' },
  { id: 'Nakib', f: false, p: '#1D4ED8', s: '#E2E8F0', a: '#38BDF8', sk: '#C28A65', hr: '#141418', hair: 'fringe', acc: 'shades' },
  { id: 'Apurba', f: false, p: '#4D7C0F', s: '#334155', a: '#A3E635', sk: '#C68F68', hr: '#1C1917', hair: 'crop', acc: 'strap' },
  { id: 'Riddhi', f: false, p: '#3F6212', s: '#111827', a: '#F59E0B', sk: '#B9805C', hr: '#0F172A', hair: 'spike', acc: 'goggles' },
  { id: 'Afifa', f: true, p: '#E0F2FE', s: '#0369A1', a: '#38BDF8', sk: '#D29B75', hr: '#18181B', hair: 'long', acc: 'scarf' },
  { id: 'Riya', f: true, p: '#BE185D', s: '#4C1D95', a: '#F472B6', sk: '#CD9772', hr: '#1A1216', hair: 'side', acc: 'none' },
  { id: 'Raka', f: true, p: '#6D28D9', s: '#1E1B4B', a: '#FBBF24', sk: '#C8916B', hr: '#111827', hair: 'layered', acc: 'glasses' },
  { id: 'Sharmila', f: true, p: '#D97706', s: '#1F2937', a: '#FEF08A', sk: '#C48D67', hr: '#18181B', hair: 'halfup', acc: 'scarf' },
  { id: 'Arisha', f: true, p: '#15803D', s: '#292524', a: '#86EFAC', sk: '#C9926C', hr: '#1C1917', hair: 'ponytail', acc: 'strap' }
];

for (const ch of CHARACTERS) {
  const cv = makeCanvas(128, 128);
  const p = hexToRgba(ch.p), s = hexToRgba(ch.s), a = hexToRgba(ch.a), sk = hexToRgba(ch.sk), hr = hexToRgba(ch.hr);
  const bgTop = lerpColor(s, [16, 26, 52, 255], 0.45);
  const bgBot = lerpColor(p, [18, 14, 30, 255], 0.55);
  for (let y = 0; y < 128; y++) {
    const c = lerpColor(bgTop, bgBot, y / 127);
    for (let x = 0; x < 128; x++) cv.setPx(x, y, c);
  }
  // Subtle frame accent corner glow
  cv.ellipse(98, 28, 42, 42, [a[0], a[1], a[2], 38], null, 0);
  // Long female hair back layer
  if (ch.f && ch.hair !== 'ponytail') cv.rect(32, 34, 64, 72, hr, INK, 2);
  if (ch.hair === 'ponytail') cv.ellipse(94, 46, 15, 28, hr, INK, 2);
  // Shoulders & torso
  cv.ellipse(64, 124, 44, 36, p, INK, 3);
  cv.rect(54, 90, 20, 38, a, INK, 2);
  if (ch.acc === 'scarf') cv.rect(32, 86, 64, 14, a, INK, 2);
  if (ch.acc === 'strap') cv.rect(40, 88, 10, 40, s, INK, 1);
  // Neck & head
  cv.rect(54, 74, 20, 20, sk, INK, 2);
  cv.ellipse(64, 54, 25, 29, sk, INK, 3);
  // Hair crown
  cv.ellipse(64, 34, 27, 15, hr, INK, 2);
  if (ch.hair === 'spike') {
    cv.rect(42, 18, 11, 14, hr, INK, 1);
    cv.rect(58, 14, 12, 16, hr, INK, 1);
    cv.rect(74, 19, 11, 13, hr, INK, 1);
  } else if (ch.hair === 'waves') {
    cv.rect(38, 28, 52, 12, hr, INK, 1);
    cv.ellipse(54, 25, 14, 8, hr, null, 0);
    cv.ellipse(72, 27, 12, 7, hr, null, 0);
  }
  // Eyewear / Eyes
  if (ch.acc === 'shades') {
    cv.rect(42, 48, 19, 11, [14, 18, 28, 255], a, 2);
    cv.rect(67, 48, 19, 11, [14, 18, 28, 255], a, 2);
    cv.rect(61, 51, 6, 3, INK, null, 0);
  } else if (ch.acc === 'glasses') {
    cv.ellipse(52, 54, 10, 10, [215, 240, 255, 190], INK, 2);
    cv.ellipse(76, 54, 10, 10, [215, 240, 255, 190], INK, 2);
    cv.rect(50, 52, 4, 5, INK, null, 0);
    cv.rect(74, 52, 4, 5, INK, null, 0);
  } else {
    cv.ellipse(52, 54, 4, 5, [255, 255, 255, 255], INK, 1);
    cv.ellipse(76, 54, 4, 5, [255, 255, 255, 255], INK, 1);
    cv.rect(51, 53, 3, 4, INK, null, 0);
    cv.rect(75, 53, 3, 4, INK, null, 0);
  }
  if (ch.acc === 'goggles') cv.rect(40, 32, 48, 10, a, INK, 2);
  // Eyebrows + resolute mouth
  cv.rect(46, 44, 13, 3, hr, null, 0);
  cv.rect(69, 44, 13, 3, hr, null, 0);
  cv.rect(56, 68, 16, 3, INK, null, 0);
  // Crisp outer portrait border
  cv.rect(0, 0, 128, 4, a, null, 0);
  cv.rect(0, 124, 128, 4, a, null, 0);
  cv.rect(0, 0, 4, 128, a, null, 0);
  cv.rect(124, 0, 4, 128, a, null, 0);
  writePng(path.join(RES, 'Portraits', `CHR_${ch.id}_Portrait.png`), 128, 128, cv.buf);
}

// --- 2. Six Original Weapon Sprites (128x56 transparent) ---
const metal = [66, 78, 96, 255], dark = [28, 33, 44, 255], wood = [142, 86, 42, 255], gold = [232, 168, 48, 255], olive = [74, 118, 56, 255];
const weapons = ['Pistol', 'AssaultRifle', 'Shotgun', 'SniperRifle', 'MachineGun', 'Grenade'];
for (const wName of weapons) {
  const cv = makeCanvas(128, 56);
  switch (wName) {
    case 'Pistol':
      cv.rect(36, 14, 52, 18, metal, dark, 2);
      cv.rect(36, 28, 16, 22, dark, INK, 2);
      break;
    case 'AssaultRifle':
      cv.rect(10, 18, 28, 14, dark, INK, 2);
      cv.rect(36, 14, 56, 18, metal, INK, 2);
      cv.rect(92, 18, 28, 8, metal, INK, 2);
      cv.rect(58, 30, 14, 20, gold, INK, 2);
      cv.rect(42, 8, 26, 7, dark, INK, 1);
      break;
    case 'Shotgun':
      cv.rect(8, 20, 34, 16, wood, INK, 2);
      cv.rect(40, 16, 76, 14, metal, INK, 2);
      cv.rect(64, 29, 28, 9, wood, INK, 2);
      break;
    case 'SniperRifle':
      cv.rect(8, 22, 32, 15, wood, INK, 2);
      cv.rect(38, 20, 84, 10, metal, INK, 2);
      cv.rect(50, 8, 32, 11, dark, gold, 2);
      cv.rect(58, 30, 12, 16, dark, INK, 2);
      break;
    case 'MachineGun':
      cv.rect(8, 18, 26, 18, dark, INK, 2);
      cv.rect(32, 14, 62, 22, metal, INK, 2);
      cv.rect(94, 20, 28, 10, dark, INK, 2);
      cv.rect(50, 34, 24, 18, gold, INK, 2);
      break;
    case 'Grenade':
      cv.ellipse(64, 32, 18, 20, olive, INK, 3);
      cv.rect(56, 8, 16, 9, metal, INK, 2);
      cv.rect(44, 12, 12, 4, gold, INK, 1);
      cv.rect(46, 28, 36, 4, INK, null, 0);
      cv.rect(46, 36, 36, 4, INK, null, 0);
      break;
  }
  writePng(path.join(RES, 'Weapons', `WPN_${wName}.png`), 128, 56, cv.buf);
}

// --- 3. Eight Distinct Bangladesh Map Skyline Backdrops (512x256) ---
const MAPS = [
  { id: 'Dhaka', top: '#1E2A5E', mid: '#6B4E8A', bot: '#F4A261', sil: '#1E2540', kind: 'city' },
  { id: 'Faridpur', top: '#2563EB', mid: '#60A5FA', bot: '#FEF3C7', sil: '#2D5A3E', kind: 'rural' },
  { id: 'Rajbari', top: '#0E7490', mid: '#67E8F9', bot: '#FDE68A', sil: '#244A5C', kind: 'river' },
  { id: 'Rangamati', top: '#0F766E', mid: '#5EEAD4', bot: '#CCFBF1', sil: '#134E4A', kind: 'hills' },
  { id: 'Gazipur', top: '#334155', mid: '#64748B', bot: '#CBD5E1', sil: '#1E293B', kind: 'factory' },
  { id: 'Chittagong', top: '#1E3A8A', mid: '#3B82F6', bot: '#FDBA74', sil: '#172554', kind: 'port' },
  { id: 'Rangpur', top: '#0284C7', mid: '#7DD3FC', bot: '#FDE68A', sil: '#3B6E3A', kind: 'plain' },
  { id: 'Noakhali', top: '#155E75', mid: '#0891B2', bot: '#BAE6FD', sil: '#164E63', kind: 'coast' }
];

for (const m of MAPS) {
  const cv = makeCanvas(512, 256);
  const top = hexToRgba(m.top), mid = hexToRgba(m.mid), bot = hexToRgba(m.bot), sil = hexToRgba(m.sil);
  for (let y = 0; y < 256; y++) {
    const t = y / 255;
    const c = t < 0.5 ? lerpColor(top, mid, t * 2) : lerpColor(mid, bot, (t - 0.5) * 2);
    for (let x = 0; x < 512; x++) cv.setPx(x, y, c);
  }
  cv.ellipse(390, 96, 26, 26, [255, 244, 198, 230], null, 0);

  if (m.kind === 'city') {
    for (let bx = 0; bx < 512; bx += 26) {
      const h = 48 + ((bx * 37) % 86);
      cv.rect(bx, 256 - h, 22, h, sil, null, 0);
      cv.rect(bx + 5, 256 - h + 10, 4, 4, [255, 210, 120, 180], null, 0);
    }
    // Stylized suspension bridge/launch silhouette across river strip
    cv.rect(0, 226, 512, 30, [24, 52, 92, 255], null, 0);
    cv.rect(120, 200, 180, 6, [44, 52, 74, 255], null, 0);
  } else if (m.kind === 'hills') {
    for (let x = 0; x < 512; x++) {
      const h1 = Math.floor(88 + Math.sin(x * 0.018) * 38 + Math.sin(x * 0.05) * 16);
      for (let y = 256 - h1; y < 256; y++) cv.setPx(x, y, sil);
    }
    cv.rect(0, 222, 512, 34, [15, 118, 110, 255], null, 0);
  } else if (m.kind === 'port') {
    for (let cx = 20; cx < 500; cx += 95) {
      cv.rect(cx, 128, 12, 108, [175, 52, 42, 255], null, 0);
      cv.rect(cx - 18, 128, 72, 8, [195, 68, 52, 255], null, 0);
    }
    cv.rect(0, 220, 512, 36, sil, null, 0);
  } else if (m.kind === 'factory') {
    for (let fx = 0; fx < 512; fx += 72) {
      cv.rect(fx, 182, 56, 74, sil, null, 0);
      cv.rect(fx + 38, 118, 10, 74, sil, null, 0);
    }
  } else if (m.kind === 'river' || m.kind === 'coast') {
    for (let x = 0; x < 512; x++) {
      const h = Math.floor(38 + Math.sin(x * 0.025 + m.id.length) * 12);
      for (let y = 208 - h; y < 214; y++) cv.setPx(x, y, sil);
    }
    cv.rect(0, 206, 512, 50, [14, 96, 132, 255], null, 0);
    // Boat silhouettes
    cv.rect(90, 200, 48, 10, [48, 32, 22, 255], null, 0);
    cv.rect(280, 198, 64, 12, [48, 32, 22, 255], null, 0);
  } else {
    // Rural / plain crop fields + huts
    cv.rect(0, 206, 512, 50, sil, null, 0);
    for (let hx = 40; hx < 490; hx += 120) {
      cv.rect(hx, 186, 44, 22, [108, 72, 42, 255], null, 0);
      cv.rect(hx - 4, 180, 52, 8, [64, 82, 92, 255], null, 0);
    }
  }
  writePng(path.join(RES, 'Maps', m.id, `MAP_${m.id}_BG_Far.png`), 512, 256, cv.buf);
}

// --- 4. Procedural Offline WAV Audio Generator (Mono 16-bit PCM 22050 Hz) ---
function writeWav(filePath, sampleRate, samples) {
  ensureDir(path.dirname(filePath));
  const dataLen = samples.length * 2;
  const buf = Buffer.alloc(44 + dataLen);
  buf.write('RIFF', 0); buf.writeUInt32LE(36 + dataLen, 4); buf.write('WAVE', 8);
  buf.write('fmt ', 12); buf.writeUInt32LE(16, 16); buf.writeUInt16LE(1, 20);
  buf.writeUInt16LE(1, 22); buf.writeUInt32LE(sampleRate, 24);
  buf.writeUInt32LE(sampleRate * 2, 28); buf.writeUInt16LE(2, 32); buf.writeUInt16LE(16, 34);
  buf.write('data', 36); buf.writeUInt32LE(dataLen, 40);
  for (let i = 0; i < samples.length; i++) {
    const s = Math.max(-1, Math.min(1, samples[i]));
    buf.writeInt16LE(Math.round(s * 32767), 44 + i * 2);
  }
  fs.writeFileSync(filePath, buf);
}
const SR = 22050;
function makeNoiseBurst(dur, decay, freqStart, freqEnd, gain = 0.65) {
  const n = Math.floor(SR * dur);
  const out = new Float32Array(n);
  let phase = 0;
  for (let i = 0; i < n; i++) {
    const t = i / n;
    const env = Math.pow(1 - t, decay);
    const freq = freqStart + (freqEnd - freqStart) * t;
    phase += (2 * Math.PI * freq) / SR;
    const noise = Math.sin(i * 12.9898) * 43758.5453;
    const w = ((noise - Math.floor(noise)) * 2 - 1);
    out[i] = (w * 0.55 + Math.sin(phase) * 0.45) * env * gain;
  }
  return out;
}
function makeChime(dur, f1, f2) {
  const n = Math.floor(SR * dur);
  const out = new Float32Array(n);
  for (let i = 0; i < n; i++) {
    const t = i / n;
    const f = t < 0.5 ? f1 : f2;
    const env = Math.sin(t * Math.PI) * 0.4;
    out[i] = Math.sin(2 * Math.PI * f * i / SR) * env;
  }
  return out;
}

writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Weapon_Pistol_Fire.wav'), SR, makeNoiseBurst(0.11, 2.8, 620, 140, 0.7));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Weapon_Rifle_Fire.wav'), SR, makeNoiseBurst(0.10, 3.2, 540, 120, 0.72));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Weapon_Shotgun_Fire.wav'), SR, makeNoiseBurst(0.24, 2.0, 290, 58, 0.85));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Weapon_Sniper_Fire.wav'), SR, makeNoiseBurst(0.32, 2.2, 780, 75, 0.88));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Weapon_MG_Fire.wav'), SR, makeNoiseBurst(0.08, 3.4, 460, 100, 0.70));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Weapon_Reload.wav'), SR, makeChime(0.18, 420, 680));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Grenade_Throw.wav'), SR, makeNoiseBurst(0.14, 1.5, 220, 480, 0.42));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Grenade_Explosion.wav'), SR, makeNoiseBurst(0.65, 1.6, 160, 36, 0.92));
writeWav(path.join(RES, 'Audio', 'SFX', 'SFX_Pickup.wav'), SR, makeChime(0.20, 587, 880));

// Subtle looping ambient menu theme (warm original rhythmic motif, 4s loop).
const mLen = SR * 4;
const music = new Float32Array(mLen);
const notes = [220, 261.63, 293.66, 329.63, 293.66, 261.63, 246.94, 196];
for (let i = 0; i < mLen; i++) {
  const sec = i / SR;
  const step = Math.floor(sec * 2) % notes.length;
  const localT = (sec * 2) % 1;
  const env = Math.pow(1 - localT, 1.8) * 0.20;
  music[i] = (Math.sin(2 * Math.PI * notes[step] * sec) + 0.3 * Math.sin(2 * Math.PI * (notes[step] * 0.5) * sec)) * env;
}
writeWav(path.join(RES, 'Audio', 'Music', 'MUS_MainMenu_Theme.wav'), SR, music);

console.log('Generated 9 portraits, 6 weapon sprites, 8 map backdrops, 9 SFX WAVs, and 1 menu theme WAV.');
