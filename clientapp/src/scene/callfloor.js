// Rooftop call floor at rose dusk. One desk = one agent; the speech bubble over it grows with the open requests of that agent.
// data: [{ label, value, late }]  (late = overdue part of value)
import {
  BoxGeometry, Color, CylinderGeometry, ExtrudeGeometry, Fog, Group, InstancedMesh, LatheGeometry, Mesh, MeshBasicMaterial, MeshStandardMaterial, Object3D, PlaneGeometry, Shape, SphereGeometry, TorusGeometry, Vector2,
} from 'three';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';
import { RoundedBoxGeometry } from 'three/examples/jsm/geometries/RoundedBoxGeometry.js';
import { box, clamp, noise, normalsOf, paint, pick, pixels, rnd, tint } from './stage.js';

const SEATS = 7;
const FACE = '"Lexend Variable", "Be Vietnam Pro", sans-serif';
const flat = (list) => mergeGeometries(list.map((g) => (g.index ? g.toNonIndexed() : g)));
const round = (w, h, d, r, x, y, z) => new RoundedBoxGeometry(w, h, d, 3, r).translate(x, y, z);

/* ---------- textures ---------- */
function oak() { // plank top: long grain, darker joints
  const n = noise(512, 4, 6);
  return pixels(512, (i, x, y) => {
    const plank = (y / 128) | 0; const wave = Math.sin((y + n[(y * 512 + ((x >> 3) + plank * 71) % 512) % 262144] * 90) * 0.55 + plank * 2) * 9; const seam = y % 128 < 2 ? 0.55 : 1;
    const k = (196 + wave + (n[i] - 0.5) * 70 + ((plank * 37) % 19)) * seam; return [k, k * 0.76, k * 0.56];
  }, { repeat: [1, 1] });
}
function carpet() { // square tiles laid in two directions
  const n = noise(512, 64, 3); const wide = noise(512, 4, 3);
  return pixels(512, (i, x, y) => {
    const a = ((x >> 7) + (y >> 7)) & 1; const thread = ((a ? x : y) % 5 < 2 ? 1 : 0.84); const edge = x % 128 < 2 || y % 128 < 2 ? 0.7 : 1; const k = (74 + (n[i] - 0.5) * 64 + wide[i] * 30 + a * 10) * thread * edge;
    return [k * 1.12, k * 0.9, k * 1.24];
  }, { repeat: [9, 5] });
}
const cloth = () => { const h = new Float32Array(16384); for (let i = 0; i < 16384; i++) h[i] = (((i % 128) >> 2) + ((i / 128) >> 2)) & 1 ? 1 : 0.35; return normalsOf(h, 128, 1.1, { repeat: [7, 3] }); };
function screenArt(k) { // ticket inbox / live call / chart
  return paint(512, 288, (g, w, h) => {
    g.fillStyle = '#fbf8ff'; g.fillRect(0, 0, w, h); g.fillStyle = '#8e53b0'; g.fillRect(0, 0, w, 30); g.fillStyle = 'rgba(255,255,255,.85)'; g.fillRect(12, 11, 70, 8); g.fillRect(w - 90, 11, 60, 8);
    g.fillStyle = '#efe4f6'; g.fillRect(0, 30, 92, h); for (let i = 0; i < 8; i++) { g.fillStyle = i === 1 ? '#8e53b0' : '#cdb6dc'; g.fillRect(14, 48 + i * 27, 44 + ((i * 17) % 22), 7); }
    if (k === 0) for (let i = 0; i < 8; i++) { const y = 42 + i * 30; g.fillStyle = i % 2 ? '#fff' : '#f7f1fb'; g.fillRect(100, y, w - 112, 26); g.fillStyle = '#5b4569'; g.fillRect(110, y + 9, 60, 7); g.fillStyle = '#b8a5c6'; g.fillRect(186, y + 9, 90 + ((i * 41) % 70), 7); g.fillStyle = ['#8e53b0', '#d9809f', '#6f8fd0'][i % 3]; g.beginPath(); g.roundRect(w - 76, y + 5, 50, 15, 7); g.fill(); }
    if (k === 1) { for (let i = 0; i < 5; i++) { const me = i % 2; const tw = 150 + ((i * 53) % 90); g.fillStyle = me ? '#8e53b0' : '#ebdff3'; g.beginPath(); g.roundRect(me ? w - 24 - tw : 112, 44 + i * 46, tw, 36, 12); g.fill(); g.fillStyle = me ? 'rgba(255,255,255,.8)' : '#7d668c'; g.fillRect((me ? w - 24 - tw : 112) + 14, 56 + i * 46, tw * 0.7, 5); g.fillRect((me ? w - 24 - tw : 112) + 14, 67 + i * 46, tw * 0.45, 5); } }
    if (k === 2) { g.strokeStyle = '#e4d7ec'; for (let y = 60; y < h; y += 40) { g.beginPath(); g.moveTo(104, y); g.lineTo(w - 12, y); g.stroke(); } for (let i = 0; i < 12; i++) { const v = 60 + ((i * 67) % 140); g.fillStyle = i === 8 ? '#d9809f' : '#a877c5'; g.fillRect(112 + i * 32, h - 14 - v, 20, v); } }
  });
}
function facade(k) { // windows of the city, some lit
  return paint(256, 512, (g, w, h) => {
    g.fillStyle = ['#8d6f98', '#a37f9f', '#7f6b99'][k]; g.fillRect(0, 0, w, h);
    const cw = [20, 26, 16][k]; const ch = [22, 18, 30][k];
    for (let y = 8; y < h - 8; y += ch) for (let x = 6; x < w - 8; x += cw) { const lit = rnd() < 0.36; g.fillStyle = lit ? pick(['#ffe2b8', '#ffd0c4', '#fff0d6']) : `rgba(52,38,78,${0.35 + rnd() * 0.3})`; g.fillRect(x, y, cw - 6, ch - 8); }
    g.fillStyle = 'rgba(255,255,255,.12)'; for (let y = 0; y < h; y += ch * 4) g.fillRect(0, y, w, 3);
  });
}

/* ---------- shapes ---------- */
function speech(w, h, r) { // rounded card with a tail
  const s = new Shape(); const x = -w / 2; const y = -h / 2;
  s.moveTo(x + r, y); s.lineTo(-0.2, y); s.lineTo(-0.02, y - 0.3); s.lineTo(0.2, y); s.lineTo(x + w - r, y); s.quadraticCurveTo(x + w, y, x + w, y + r); s.lineTo(x + w, y + h - r); s.quadraticCurveTo(x + w, y + h, x + w - r, y + h); s.lineTo(x + r, y + h); s.quadraticCurveTo(x, y + h, x, y + h - r); s.lineTo(x, y + r); s.quadraticCurveTo(x, y, x + r, y);
  return new ExtrudeGeometry(s, { depth: 0.16, bevelEnabled: true, bevelThickness: 0.07, bevelSize: 0.07, bevelSegments: 6, curveSegments: 14 }).translate(0, 0, -0.08);
}
function headset() {
  const band = new TorusGeometry(0.17, 0.018, 12, 44, Math.PI * 1.06).rotateZ(-0.09); const pad = [];
  for (const s of [-1, 1]) pad.push(new CylinderGeometry(0.075, 0.075, 0.05, 28).rotateZ(Math.PI / 2).translate(s * 0.165, -0.03, 0), new TorusGeometry(0.058, 0.024, 12, 28).rotateY(Math.PI / 2).translate(s * 0.138, -0.03, 0));
  const boom = new TorusGeometry(0.13, 0.008, 8, 24, 1.5).rotateY(Math.PI / 2).rotateX(2.6).translate(-0.17, 0.0, 0.02);
  return flat([band, ...pad, boom]);
}
const plantLeaf = (a, tilt, l) => new SphereGeometry(0.5, 10, 8).scale(0.075, l, 0.022).translate(0, l * 0.5, 0).rotateX(tilt).rotateY(a);

export function build({ scene, key, lamp, redraw }) {
  scene.fog = new Fog('#f3c9d8', 17, 74); scene.environmentIntensity = 0.55;
  key.color.set('#ffc9b4'); key.intensity = 3.1; key.position.set(-11, 9, 7); Object.assign(key.shadow.camera, { left: -14, right: 14, top: 9, bottom: -9 }); key.shadow.mapSize.set(2048, 2048);

  const wood = new MeshStandardMaterial({ map: oak(), roughness: 0.48 }); const weave = cloth();
  const dark = new MeshStandardMaterial({ color: '#34283f', roughness: 0.42, metalness: 0.45 }); const steel = new MeshStandardMaterial({ color: '#d8cfdf', roughness: 0.3, metalness: 0.8 });
  const paintMat = new MeshStandardMaterial({ vertexColors: true, roughness: 0.62 }); const chairMat = new MeshStandardMaterial({ color: '#74508c', roughness: 0.92, normalMap: weave }); const wallMat = new MeshStandardMaterial({ color: '#caa6cf', roughness: 0.95, normalMap: weave });
  const arts = [0, 1, 2].map(screenArt); const show = arts.map((map) => new MeshStandardMaterial({ color: '#000', emissive: '#ffffff', emissiveMap: map, emissiveIntensity: 0.92, roughness: 0.25 }));
  const mesh = (geo, mat, parent, cast = true) => { const m = new Mesh(geo, mat); m.castShadow = cast; m.receiveShadow = true; parent.add(m); return m; };

  // terrace: carpet, a wooden rim and a glass rail, then the city
  mesh(new PlaneGeometry(46, 13).rotateX(-Math.PI / 2).translate(0, 0.004, 1.5), new MeshStandardMaterial({ map: carpet(), roughness: 1 }), scene, false);
  mesh(flat([box(46, 0.16, 0.5, 0, 0.08, -5), box(46, 0.05, 0.62, 0, 0.18, -5)]), wood, scene);
  const posts = []; for (let x = -22; x <= 22; x += 2.2) posts.push(box(0.05, 1.15, 0.05, x, 0.75, -5), box(0.12, 0.05, 0.12, x, 0.2, -5)); posts.push(box(46, 0.06, 0.09, 0, 1.34, -5)); mesh(flat(posts), steel, scene);
  const glass = mesh(new PlaneGeometry(46, 1.06).translate(0, 0.79, -5), new MeshStandardMaterial({ color: '#ffe3ee', transparent: true, opacity: 0.22, roughness: 0.05, metalness: 0.3, depthWrite: false }), scene, false); glass.receiveShadow = false;
  const o = new Object3D();
  [0, 1, 2].forEach((k) => {
    const n = 34; const m = new InstancedMesh(new BoxGeometry(1, 1, 1).translate(0, 0.5, 0), new MeshStandardMaterial({ map: facade(k), emissiveMap: null, roughness: 0.8 }), n); const c = new Color();
    for (let i = 0; i < n; i++) { const deep = rnd(); const h = 3 + rnd() * rnd() * 13 + deep * 6; o.position.set((rnd() - 0.5) * 92, -7 - deep * 2, -16 - deep * 40); o.scale.set(2 + rnd() * 3.4, h + 4, 2 + rnd() * 3); o.rotation.set(0, (rnd() - 0.5) * 0.5, 0); o.updateMatrix(); m.setMatrixAt(i, o.matrix); m.setColorAt(i, c.setHSL(0.86 + rnd() * 0.08, 0.35, 0.72 + rnd() * 0.2)); }
    scene.add(m);
  });
  const beacons = Array.from({ length: 6 }, (_, i) => lamp(-30 + i * 12.5 + rnd() * 5, 6 + rnd() * 3.4, -24 - rnd() * 6, 0.9, '#ff7d92'));

  // string of bulbs over the desks
  const wire = []; const bulbs = []; for (let i = 0; i < 40; i++) { const x = -13 + i * 0.667; const y = 4.5 + Math.abs((((x + 13) / 6.5) % 1) - 0.5) ** 2 * 3; if (i) { const [px, py] = bulbs[i - 1]; const l = Math.hypot(x - px, y - py); wire.push(box(l, 0.012, 0.012, (x + px) / 2, (y + py) / 2, -4.6, Math.atan2(y - py, x - px))); } bulbs.push([x, y]); }
  mesh(flat(wire), dark, scene, false); const bulbMat = new MeshBasicMaterial({ color: '#ffe9c9' }); const bulb = new InstancedMesh(new SphereGeometry(0.055, 12, 8), bulbMat, bulbs.length); bulbs.forEach(([x, y], i) => { o.position.set(x, y - 0.07, -4.6); o.scale.setScalar(1); o.rotation.set(0, 0, 0); o.updateMatrix(); bulb.setMatrixAt(i, o.matrix); }); scene.add(bulb);
  for (let i = 1; i < 40; i += 3) lamp(bulbs[i][0], bulbs[i][1] - 0.07, -4.6, 0.55, '#ffcf9e');

  // shared desk parts
  const top = round(2.15, 0.07, 1.02, 0.03, 0, 0.77, 0);
  const frame = flat([box(0.06, 0.74, 0.8, -0.98, 0.37, 0), box(0.06, 0.74, 0.8, 0.98, 0.37, 0), box(1.9, 0.05, 0.05, 0, 0.16, -0.3), round(0.42, 0.02, 0.22, 0.01, 0, 0.815, -0.28), box(0.06, 0.34, 0.05, 0, 0.97, -0.32), round(0.98, 0.58, 0.04, 0.02, 0, 1.3, -0.27), round(0.5, 0.36, 0.03, 0.02, -0.79, 1.12, -0.22), box(0.05, 0.18, 0.04, -0.79, 0.88, -0.24)]);
  const keys = [round(0.62, 0.022, 0.2, 0.01, 0, 0.817, 0.18)].map((g) => tint(g.toNonIndexed(), '#e9e1ee')); for (let r = 0; r < 4; r++) for (let k = 0; k < 14; k++) keys.push(tint(round(0.034, 0.016, 0.034, 0.005, -0.273 + k * 0.042, 0.836, 0.11 + r * 0.044).toNonIndexed(), k === 13 || (r === 3 && k > 3 && k < 9) ? '#c39ad8' : '#ffffff'));
  keys.push(tint(new SphereGeometry(0.05, 16, 10).scale(0.8, 0.5, 1.25).translate(0.46, 0.82, 0.2).toNonIndexed(), '#4b3a58'));
  keys.push(tint(new LatheGeometry([[0.001, 0], [0.05, 0], [0.055, 0.12], [0.048, 0.12], [0.044, 0.02], [0.001, 0.02]].map((p) => new Vector2(...p)), 28).translate(0.78, 0.81, 0.16).toNonIndexed(), '#f7e6ee'), tint(new TorusGeometry(0.035, 0.009, 8, 18).translate(0.845, 0.87, 0.16).toNonIndexed(), '#f7e6ee'), tint(new CylinderGeometry(0.044, 0.044, 0.004, 20).translate(0.78, 0.915, 0.16).toNonIndexed(), '#6b4024'));
  for (let i = 0; i < 4; i++) keys.push(tint(box(0.2, 0.004, 0.26, -0.66 + i * 0.008, 0.808 + i * 0.004, 0.2, 0).rotateY(0).toNonIndexed(), i % 2 ? '#fff7fb' : '#f1e4f5')); keys.push(tint(new CylinderGeometry(0.007, 0.007, 0.2, 8).rotateX(Math.PI / 2).rotateY(0.5).translate(-0.62, 0.832, 0.2).toNonIndexed(), '#d9809f'));
  for (let i = 0; i < 5; i++) keys.push(tint(box(0.1, 0.1, 0.004, -0.92 + i * 0.13, 1.42 + (i % 2) * 0.03, -0.462, (i % 3 - 1) * 0.06).toNonIndexed(), ['#ffd98f', '#f7b3c6', '#cdb0e6', '#ffe9b8', '#b8d4f2'][i]));
  const small = mergeGeometries(keys);
  const divider = flat([round(2.2, 0.82, 0.06, 0.03, 0, 1.17, -0.5)]);
  const seat = flat([round(0.52, 0.1, 0.5, 0.045, 0, 0.5, 0.95), round(0.5, 0.62, 0.09, 0.045, 0, 0.93, 1.2)]);
  const legs = [new CylinderGeometry(0.03, 0.03, 0.3, 12).translate(0, 0.31, 0.95), box(0.06, 0.4, 0.04, 0, 0.7, 1.24)]; for (let i = 0; i < 5; i++) legs.push(box(0.27, 0.035, 0.045, 0.14, 0.11, 0).rotateY(i * 1.2566).translate(0, 0, 0.95), new SphereGeometry(0.036, 10, 8).translate(0.27, 0.05, 0).rotateY(i * 1.2566).translate(0, 0, 0.95)); for (const s of [-1, 1]) legs.push(box(0.05, 0.03, 0.26, s * 0.29, 0.72, 0.95), box(0.03, 0.2, 0.04, s * 0.29, 0.62, 0.98)); const chairLegs = flat(legs);
  const wide = new PlaneGeometry(0.94, 0.53).translate(0, 1.3, -0.247); const second = new PlaneGeometry(0.46, 0.31).translate(-0.79, 1.12, -0.203);
  const lampArm = flat([new CylinderGeometry(0.08, 0.09, 0.025, 24).translate(0.88, 0.82, -0.28), box(0.018, 0.42, 0.018, 0.83, 1.02, -0.28, 0.24), box(0.34, 0.018, 0.018, 0.64, 1.24, -0.28, 0.12), new CylinderGeometry(0.03, 0.085, 0.09, 24, 1, true).translate(0.47, 1.2, -0.28)]);
  const pot = tint(new CylinderGeometry(0.075, 0.055, 0.12, 20).translate(0, 0.06, 0).toNonIndexed(), '#f4dfe8'); const leaves = [pot]; for (let i = 0; i < 13; i++) leaves.push(tint(plantLeaf(i * 2.4, 0.25 + (i % 4) * 0.2, 0.26 + (i % 3) * 0.05).translate(0, 0.1, 0).toNonIndexed(), ['#4f8a63', '#6aa676', '#3e7658'][i % 3])); const plant = mergeGeometries(leaves);
  const phones = headset(); const stand = flat([new CylinderGeometry(0.075, 0.085, 0.02, 24).translate(0, 0.01, 0), new CylinderGeometry(0.011, 0.011, 0.36, 12).translate(0, 0.19, 0), new SphereGeometry(0.03, 14, 10).scale(1.6, 0.5, 1).translate(0, 0.375, 0)]);
  const card = speech(1.5, 1.02, 0.26); const hitGeo = box(2.1, 2.2, 1.6, 0, 1, 0.3); const hidden = new MeshBasicMaterial({ visible: false });

  const seats = Array.from({ length: SEATS }, (_, i) => {
    const g = new Group(); g.userData.i = i; scene.add(g);
    mesh(top, wood, g); mesh(frame, dark, g); mesh(small, paintMat, g); mesh(divider, wallMat, g); mesh(chairLegs, dark, g); mesh(lampArm, steel, g);
    const chair = mesh(seat, chairMat, g); chair.rotation.y = 0; mesh(wide, show[i % 3], g, false); mesh(second, show[(i + 1) % 3], g, false); mesh(hitGeo, hidden, g, false);
    if (i % 2 === 0) { const p = mesh(plant, paintMat, g); p.position.set(-0.93, 0.8, -0.3); p.scale.setScalar(0.85 + rnd() * 0.3); p.rotation.y = i; }
    const set = new Group(); set.position.set(0.62, 0.805, -0.02); set.scale.setScalar(1.25); g.add(set); mesh(stand, steel, set); const ears = mesh(phones, dark, set); ears.position.y = 0.21;
    const ringMat = new MeshBasicMaterial({ color: '#e9a4ff' }); const ring = [-1, 1].map((s) => { const r = new Mesh(new TorusGeometry(0.052, 0.008, 8, 30).rotateY(Math.PI / 2), ringMat); r.position.set(s * 0.193, 0.18, 0); set.add(r); return r; }); const halo = lamp(0.62, 1.03, 0.1, 0.8, '#d68cff', g); const warm = lamp(0.47, 1.14, -0.24, 0.7, '#ffd2a0', g);
    const talk = new Group(); talk.position.set(0, 2.5, -0.1); g.add(talk); const skin = new MeshStandardMaterial({ color: '#ffffff', roughness: 0.16, metalness: 0.05, emissive: '#f3d9ff', emissiveIntensity: 0.16 }); const bubble = mesh(card, skin, talk);
    const print = paint(512, 360, () => {}); const faceMat = new MeshBasicMaterial({ map: print, transparent: true, depthWrite: false }); const face = new Mesh(new PlaneGeometry(1.46, 1.026), faceMat); face.position.z = 0.165; talk.add(face);
    const dots = [0, 1, 2].map((k) => { const d = new Mesh(new SphereGeometry(0.045, 14, 10), new MeshStandardMaterial({ color: '#8e53b0', roughness: 0.3 })); d.position.set((k - 1) * 0.15, -0.36, 0.2); talk.add(d); return d; });
    return { g, talk, bubble, skin, print, dots, ringMat, halo, warm, ears, chair, size: 0, want: 0, pop: 0, value: 0, phase: rnd() * 6 };
  });

  // small bubbles that keep rising from busy desks
  const RISE = 90; const air = new InstancedMesh(new SphereGeometry(1, 16, 12), new MeshStandardMaterial({ color: '#ffffff', roughness: 0.06, metalness: 0.1, transparent: true, opacity: 0.62, emissive: '#f1c6ff', emissiveIntensity: 0.25 }), RISE); air.frustumCulled = false; scene.add(air);
  const drops = Array.from({ length: RISE }, (_, k) => ({ at: k % SEATS, x: (rnd() - 0.5) * 1.7, z: (rnd() - 0.5) * 0.6, s: 0.03 + rnd() * rnd() * 0.1, v: 0.05 + rnd() * 0.07, p: rnd(), w: rnd() * 6 }));
  let used = 0; let total = 0;

  const write = (s, d) => { // name, number and the overdue part, on the bubble itself
    const g = s.print.image.getContext('2d'); const w = 512; g.clearRect(0, 0, w, 360); g.textAlign = 'center'; g.fillStyle = '#6d4a80'; let px = 50; do { g.font = `500 ${px}px ${FACE}`; px -= 2; } while (g.measureText(d.label).width > 430 && px > 26); g.fillText(d.label, w / 2, 84);
    g.fillStyle = '#4a1d66'; g.font = `600 150px ${FACE}`; g.fillText(String(d.value), w / 2, 222);
    if (d.late > 0) { const t = `${d.late} quá hạn`; g.font = `500 34px ${FACE}`; const tw = g.measureText(t).width + 44; g.fillStyle = '#c23a4b'; g.beginPath(); g.roundRect(w / 2 - tw / 2, 252, tw, 54, 27); g.fill(); g.fillStyle = '#fff'; g.fillText(t, w / 2, 291); }
    s.dots.forEach((q) => { q.visible = !(d.late > 0); }); s.print.needsUpdate = true;
  };

  return {
    eye: [0, 2.75, 14.2], look: [0, 2.28, 0], fov: 21, aspect: 2.5, sway: 1.5, hot: seats.map((s) => s.g),
    setData(list = []) {
      const rows = (list || []).slice(0, SEATS); used = rows.length; total = rows.reduce((n, r) => n + r.value, 0); const max = Math.max(1, ...rows.map((r) => r.value));
      seats.forEach((s, i) => { s.g.visible = i < used; if (i >= used) return; const a = i - (used - 1) / 2; const big = used < 5 ? 1.2 : 1; s.g.scale.setScalar(big); s.g.position.set(a * 2.42 * big, 0, Math.abs(a) * 0.42 - 0.9); s.g.rotation.y = -a * 0.075; s.value = rows[i].value; s.want = 0.62 + 0.5 * Math.sqrt(rows[i].value / max); write(s, rows[i]); });
    },
    update(t, dt, { open, mouse, live }) {
      const e = (r) => 1 - Math.pow(1 - r, dt);
      seats.forEach((s, i) => {
        if (i >= used) return; const on = open === i; s.pop += ((on ? 1 : 0) - s.pop) * e(0.13); s.size += (clamp((t - i * 0.14) * 1.4, 0, 1) * s.want - s.size) * e(0.09);
        s.talk.scale.setScalar(Math.max(0.001, s.size * (1 + s.pop * 0.16))); s.talk.position.set(mouse.x * 0.1, 1.98 + s.size * 0.62 + Math.sin(t * 0.9 + s.phase) * 0.07 + s.pop * 0.1, -0.1 + s.pop * 0.5); s.talk.rotation.set(-mouse.y * 0.1, mouse.x * 0.22, Math.sin(t * 0.7 + s.phase) * 0.035);
        s.skin.emissiveIntensity = 0.14 + s.pop * 0.3; s.dots.forEach((d, k) => { d.position.y = -0.36 + Math.max(0, Math.sin(t * 4 - k * 0.7 + s.phase)) * 0.06; });
        const ring = 0.45 + 0.55 * Math.max(0, Math.sin(t * (1.5 + (s.value % 4) * 0.4) + s.phase)); s.ringMat.color.setRGB(0.75 * ring + 0.2, 0.36 * ring + 0.1, 0.95 * ring + 0.1); s.halo.scale.setScalar(0.12 + ring * 0.2 + s.pop * 0.5); s.warm.scale.setScalar(0.22 + s.pop * 0.3); s.ears.rotation.y = 0.35 + s.pop * Math.sin(t * 5) * 0.3; s.chair.rotation.y = Math.sin(t * 0.35 + s.phase) * 0.06;
      });
      drops.forEach((d, k) => { const s = seats[d.at]; const busy = d.at < used && (k / RISE) * 1.2 < s.value / Math.max(1, total) * used; d.p += d.v * 0.016 * dt; if (d.p > 1) d.p = 0; const y = 1 + d.p * 4.4; const near = live ? 0.35 : 0.12; o.position.set(s.g.position.x + d.x + Math.sin(t * 0.8 + d.w) * 0.16 + mouse.x * near * d.p * 3, y, s.g.position.z + d.z - 0.2); o.rotation.set(0, 0, 0); o.scale.setScalar(busy ? d.s * clamp(d.p * 6, 0, 1) * clamp((1 - d.p) * 4, 0, 1) + 1e-4 : 1e-4); o.updateMatrix(); air.setMatrixAt(k, o.matrix); }); air.instanceMatrix.needsUpdate = true;
      beacons.forEach((b, i) => { b.material.opacity = 0.35 + 0.65 * Math.max(0, Math.sin(t * 1.4 + i)); }); redraw();
    },
  };
}
