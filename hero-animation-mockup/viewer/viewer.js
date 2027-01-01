import * as THREE from 'three';
import { GLTFLoader } from './vendor/GLTFLoader.js';
import { OrbitControls } from './vendor/OrbitControls.js';

const $ = (id) => document.getElementById(id);
const timing = await (await fetch('timing.json')).json();
const { clips, rules } = timing;
const feel = { ...timing.feel };
const TICK = 1 / timing.fps;
const UP = new THREE.Vector3(0, 1, 0);

// --- Stage ---------------------------------------------------------------------

const stage = $('stage');
const renderer = new THREE.WebGLRenderer({ antialias: true });
renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
renderer.shadowMap.enabled = true;
stage.append(renderer.domElement);
const scene = new THREE.Scene();
scene.background = new THREE.Color('#a9b7bd');
scene.fog = new THREE.Fog('#a9b7bd', 12, 34);
const camera = new THREE.PerspectiveCamera(32, 1, 0.1, 80);
const orbit = new OrbitControls(camera, renderer.domElement);
orbit.enablePan = false;
orbit.minDistance = 2;
orbit.maxDistance = 14;
orbit.maxPolarAngle = 1.55;

scene.add(new THREE.HemisphereLight('#f3f7ff', '#77705f', 1.5));
const sun = new THREE.DirectionalLight('#fff3dd', 2.6);
sun.castShadow = true;
sun.shadow.mapSize.set(1024, 1024);
Object.assign(sun.shadow.camera, { left: -3.5, right: 3.5, top: 3.5, bottom: -3.5, near: 1, far: 16 });
sun.shadow.bias = -0.002;
scene.add(sun, sun.target);

const tile = document.createElement('canvas');
tile.width = tile.height = 256;
const ink = tile.getContext('2d');
ink.fillStyle = '#b9c1bd';
ink.fillRect(0, 0, 256, 256);
ink.strokeStyle = '#8f9c9b';
ink.lineWidth = 3;
ink.strokeRect(0, 0, 256, 256);
const floorMap = new THREE.CanvasTexture(tile);
floorMap.wrapS = floorMap.wrapT = THREE.RepeatWrapping;
floorMap.repeat.set(80, 80);
floorMap.anisotropy = 8;
floorMap.colorSpace = THREE.SRGBColorSpace;
const ground = new THREE.Group();
const floor = new THREE.Mesh(new THREE.PlaneGeometry(80, 80), new THREE.MeshLambertMaterial({ map: floorMap }));
floor.rotation.x = -Math.PI / 2;
floor.receiveShadow = true;
ground.add(floor);
// Posts every 4 m give the run something to pass.
const posts = new THREE.InstancedMesh(new THREE.BoxGeometry(0.22, 2.4, 0.22), new THREE.MeshLambertMaterial({ color: '#7d8c90' }), 20);
for (let i = 0; i < 20; i++) posts.setMatrixAt(i, new THREE.Matrix4().makeTranslation((i - 10) * 4 + 2, 1.2, -3.2));
ground.add(posts);
scene.add(ground);

// Greybox backdrops, coloured after concept-art/world/2027-01-01. They test how the fighters and warning glows read.
const plain = (color) => new THREE.MeshLambertMaterial({ color });
const lit = (color) => new THREE.MeshBasicMaterial({ color });
function box(parent, material, size, at) {
  const mesh = new THREE.Mesh(new THREE.BoxGeometry(...size), material);
  mesh.position.set(...at);
  mesh.receiveShadow = true;
  parent.add(mesh);
}
const lane = new THREE.Group();
box(lane, plain('#39333a'), [80, 0.4, 6], [0, -0.2, 0]);
for (const z of [-2.4, 2.4]) box(lane, lit('#39d9e6'), [80, 0.03, 0.12], [0, 0.005, z]);
for (let x = -40; x <= 40; x += 4) {
  box(lane, plain('#c8943c'), [0.05, 0.02, 6], [x, 0.002, 0]);
  if (x % 8 === 0) box(lane, plain('#2b262c'), [2.2, 5 + (x % 16 ? 2 : 0), 1.4], [x, 1.5, -7]);
}
const arena = new THREE.Group();
const disc = new THREE.Mesh(new THREE.CylinderGeometry(9, 9, 0.4, 72), plain('#cfc4b4'));
disc.position.y = -0.2;
disc.receiveShadow = true;
const rim = new THREE.Mesh(new THREE.TorusGeometry(9, 0.07, 8, 96), lit('#39d9e6'));
rim.rotation.x = Math.PI / 2;
arena.add(disc, rim);
for (let i = 0; i < 10; i++) {
  const a = (i / 10) * Math.PI * 2 + 0.3;
  box(arena, plain(i % 2 ? '#b98a3a' : '#2b262c'), [0.9, 6, 0.9], [Math.cos(a) * 11.5, 2.4, Math.sin(a) * 11.5]);
}
scene.add(lane, arena);
const SKIES = { Plain: '#a9b7bd', 'Skybridge lane': '#8d3a30', 'Boss arena': '#8d3a30' };
let backdrop = 'Plain';
function setBackdrop(name) {
  backdrop = name;
  scene.background.set(SKIES[name]);
  scene.fog.color.set(SKIES[name]);
  stage.parentElement.classList.toggle('dark', name !== 'Plain');
}

const ramp = new THREE.DataTexture(new Uint8Array([105, 105, 190, 255]), 4, 1, THREE.RedFormat);
ramp.needsUpdate = true;
function outline(width) {
  const m = new THREE.MeshBasicMaterial({ color: '#0d0f13', side: THREE.BackSide });
  m.onBeforeCompile = (shader) => {
    shader.vertexShader = shader.vertexShader.replace('#include <begin_vertex>', `#include <begin_vertex>\ntransformed += normalize(normal) * ${width};`);
  };
  m.customProgramCacheKey = () => `outline${width}`;
  return m;
}
const bodyOutline = outline('0.0065'), swordOutline = outline('0.0025');

// --- Fighters --------------------------------------------------------------------

class Fighter {
  constructor(gltf, idle, hitSide) {
    this.root = new THREE.Group();
    this.shaker = new THREE.Group();
    this.root.add(this.shaker);
    this.shaker.add(gltf.scene);
    scene.add(this.root);
    this.idle = idle;
    this.hitSide = hitSide;
    this.materials = [];
    const meshes = [];
    gltf.scene.traverse((o) => { if (o.isMesh) meshes.push(o); });
    for (const mesh of meshes) {
      const isSword = mesh.material.name.startsWith('Katana');
      mesh.material = new THREE.MeshToonMaterial({ color: mesh.material.color, gradientMap: ramp });
      this.materials.push(mesh.material);
      mesh.castShadow = true;
      mesh.frustumCulled = false;
      const shell = mesh.clone();
      shell.material = isSword ? swordOutline : bodyOutline;
      shell.castShadow = false;
      if (mesh.isSkinnedMesh) shell.bind(mesh.skeleton, mesh.bindMatrix);
      mesh.parent.add(shell);
    }
    this.bones = Object.fromEntries(['Katana_Hand', 'Katana_Hip', 'Hips', 'Head', 'LeftHand', 'RightHand'].map((n) => [n, gltf.scene.getObjectByName(n)]));
    this.mixer = new THREE.AnimationMixer(gltf.scene);
    this.actions = {};
    for (const clip of gltf.animations) {
      // The swap between the sheathed and drawn katana is a hard cut, so it is never blended.
      clip.tracks = clip.tracks.filter((t) => !t.name.endsWith('.scale'));
      const action = this.mixer.clipAction(clip);
      action.play();
      action.paused = true;
      action.setEffectiveWeight(0);
      this.actions[clip.name] = action;
    }
    this.reset(0, 0, 0);
  }

  reset(x, z, facing) {
    this.x = x; this.z = z; this.facing = facing; this.turnTo = null;
    this.layers = [{ name: this.idle, frame: 0, weight: 1 }];
    this.slow = 0; this.slowScale = 1; this.flash = 0; this.shake = 0;
    this.knock = null; this.armed = false; this.travel = 1;
    this.maxHealth = rules[this.idle === 'Stand' ? 'hero_health' : 'mob_health'];
    this.maxPosture = rules[this.idle === 'Stand' ? 'hero_posture' : 'mob_posture'];
    this.health = this.maxHealth; this.posture = 0; this.postureDelay = 0; this.exposed = 0; this.cracked = false; this.string = false;
  }

  get now() { return this.layers[this.layers.length - 1]; }
  get info() { return clips[this.now.name]; }
  /** Done acting: standing, or lying where it fell. */
  get settled() { return this.info.loop || (this.info.hold && this.now.frame >= this.info.frames); }
  get stunned() { return /Hit_|Parried|Broken|Stagger|Mob_Deathblow|Shutdown/.test(this.now.name); }
  get broken() { return /Mob_Broken|Stagger/.test(this.now.name) && this.now.frame < this.info.free_from; }
  /** Attacks wait for the recovery to end. Dashes and parries can cut in right after the active frames. */
  can(early) { return this.info.loop || this.now.frame >= this.info[early ? 'cancel_from' : 'free_from']; }

  play(name, { blend = feel.blend_seconds, frame = 0, phase } = {}) {
    if (blend <= 0) this.layers = [];
    this.layers.push({ name, frame: phase === undefined ? frame : phase * clips[name].frames, weight: blend <= 0 ? 1 : 0, rate: blend });
    this.travel = 1;
    if (clips[name].armed) this.armed = true;
  }

  /** Move to the other branch of an attack. Both branches share their frames up to contact. */
  branch(name) { this.now.name = name; }

  axes() {
    const forward = new THREE.Vector3(Math.sin(this.facing), 0, Math.cos(this.facing));
    return { forward, left: new THREE.Vector3().crossVectors(UP, forward) };
  }

  push(forwardMetres, leftMetres) {
    const { forward, left } = this.axes();
    this.x += forward.x * forwardMetres + left.x * leftMetres;
    this.z += forward.z * forwardMetres + left.z * leftMetres;
  }

  tick() {
    let rate = 1;
    if (this.slow > 0) { this.slow--; rate = this.slowScale; }
    const layer = this.now, info = this.info, before = layer.frame;
    for (const l of this.layers) {
      const { loop, frames } = clips[l.name];
      if (clips[l.name].speed) l.frame = this.phase * frames;
      else l.frame = loop ? (l.frame + rate) % frames : Math.min(l.frame + rate, frames);
    }
    if (info.move) {
      const [a, b] = info.move.frames;
      const at = (f) => { const u = THREE.MathUtils.clamp((f - a) / (b - a), 0, 1); return 1 - (1 - u) ** 2; };
      const gain = (at(layer.frame) - at(before)) * this.travel;
      this.push(info.move.forward * gain, info.move.left * gain);
    }
    if (this.knock) {
      const k = this.knock, u = (n) => 1 - (1 - Math.min(n / k.frames, 1)) ** 2;
      const gain = (u(k.at + rate) - u(k.at)) * k.metres;
      this.x += k.x * gain; this.z += k.z * gain;
      k.at += rate;
      if (k.at >= k.frames) this.knock = null;
    }
    if (this.turnTo !== null) {
      const gap = Math.atan2(Math.sin(this.turnTo - this.facing), Math.cos(this.turnTo - this.facing));
      this.facing += THREE.MathUtils.clamp(gap, -0.16, 0.16);
    }
    if (layer.weight < 1) {
      layer.weight = layer.rate > 0 ? Math.min(1, layer.weight + TICK / layer.rate) : 1;
      if (layer.weight === 1) this.layers = [layer];
    }
    const { draw, sheathe } = info;
    if (draw !== undefined && layer.frame >= draw) this.armed = true;
    if (sheathe !== undefined && layer.frame >= sheathe) this.armed = false;
    if (!info.loop && !info.hold && layer.frame >= info.frames) this.play(this.armed ? 'Sheathe' : this.idle);
  }

  pose() {
    for (const action of Object.values(this.actions)) action.setEffectiveWeight(0);
    let left = 1;
    for (let i = this.layers.length - 1; i >= 0; i--) {
      const { name, frame, weight } = this.layers[i];
      const action = this.actions[name], share = i === 0 ? left : left * weight;
      left -= share;
      action.time = Math.min(frame / timing.fps, action.getClip().duration - 1e-5);
      action.setEffectiveWeight(Math.max(action.getEffectiveWeight(), share));
    }
    this.mixer.update(0);
    if (this.bones.Katana_Hand) {
      this.bones.Katana_Hand.scale.setScalar(this.armed ? 1 : 0.001);
      this.bones.Katana_Hip.scale.setScalar(this.armed ? 0.001 : 1);
    }
    this.root.position.set(this.x, 0, this.z);
    this.root.rotation.y = this.facing;
    this.shaker.position.set(0, 0, this.shake);
    for (const m of this.materials) m.emissive.setScalar(this.flash > 0 ? 0.55 : 0);
    this.root.updateMatrixWorld(true);
  }

  /** What the frame meter shows. */
  phaseName() {
    const f = this.now.frame, name = this.now.name, { active, invulnerable, telegraph, free_from: free, loop } = this.info;
    // A dash keeps its protection after it is cancelled into a parry.
    if (this === hero && sim.sinceDash + 1 >= clips.Dash_B.invulnerable[0] && sim.sinceDash + 1 <= clips.Dash_B.invulnerable[1]) return 'safe';
    if (name === 'Parry') return sim.parry ?? 'recovery';
    if (name === 'Guard') return 'guard';
    if (loop || name === 'Sheathe') return 'free';
    if (this.stunned) return f < (free ?? Infinity) ? 'stun' : 'free';
    if (invulnerable && f >= invulnerable[0] && f <= invulnerable[1]) return 'safe';
    if (!active) return f < free ? 'recovery' : 'free';
    if (f < active[0]) return telegraph && f <= telegraph[1] ? 'telegraph' : 'startup';
    return f <= active[1] ? 'active' : f < free ? 'recovery' : 'free';
  }
}

const loader = new GLTFLoader();
const [heroFile, mobFile] = await Promise.all(['HeroRobot.glb', 'MobRobot.glb'].map((f) => loader.loadAsync(f)));
const hero = new Fighter(heroFile, 'Stand', -1);
const mob = new Fighter(mobFile, 'Mob_Stand', 1);

// --- Effects ------------------------------------------------------------------------

const TRAIL = 7;
const trail = [];
const trailGeometry = new THREE.BufferGeometry();
trailGeometry.setAttribute('position', new THREE.BufferAttribute(new Float32Array(TRAIL * 6), 3));
trailGeometry.setAttribute('color', new THREE.BufferAttribute(new Float32Array(TRAIL * 8), 4));
trailGeometry.setIndex(Array.from({ length: TRAIL - 1 }, (_, i) => [0, 1, 2, 2, 1, 3].map((k) => k + i * 2)).flat());
const trailMesh = new THREE.Mesh(trailGeometry, new THREE.MeshBasicMaterial({ vertexColors: true, transparent: true, side: THREE.DoubleSide, depthWrite: false }));
trailMesh.frustumCulled = false;
scene.add(trailMesh);

function updateTrail(add) {
  const cut = hero.info.active ?? hero.info.slash;
  const inCut = hero.armed && cut && hero.now.frame >= cut[0] - 2 && hero.now.frame <= cut[1] + 2;
  if (add) {
    if (inCut) {
      const bone = hero.bones.Katana_Hand;
      trail.unshift([0.35, 0.78].map((d) => bone.localToWorld(new THREE.Vector3(0, d, 0))));
    }
    while (trail.length > (inCut ? TRAIL : Math.max(0, trail.length - 1))) trail.pop();
  }
  trailMesh.visible = trail.length > 1;
  if (!trailMesh.visible) return;
  const { position, color } = trailGeometry.attributes;
  for (let i = 0; i < TRAIL; i++) {
    const pair = trail[Math.min(i, trail.length - 1)], fade = Math.max(0, 1 - i / (trail.length - 1));
    pair.forEach((p, j) => {
      position.setXYZ(i * 2 + j, p.x, p.y, p.z);
      color.setXYZW(i * 2 + j, 0.75, 1, 0.96, (j ? 0.85 : 0.1) * fade);
    });
  }
  position.needsUpdate = color.needsUpdate = true;
}

const star = new THREE.Shape();
for (let i = 0; i < 16; i++) {
  const r = i % 2 ? 0.13 : i % 4 ? 0.34 : 0.62, a = (i / 16) * Math.PI * 2 + 0.3;
  star[i ? 'lineTo' : 'moveTo'](Math.cos(a) * r, Math.sin(a) * r);
}
const spark = new THREE.Mesh(new THREE.ShapeGeometry(star), new THREE.MeshBasicMaterial({ color: '#fff6d8', transparent: true, depthTest: false }));
spark.renderOrder = 5;
spark.visible = false;
scene.add(spark);
let sparkAge = 99, sparkSize = 1;

// A warning glow on the attacker: white can be parried, red cannot.
const halo = document.createElement('canvas');
halo.width = halo.height = 64;
const glowInk = halo.getContext('2d');
const fade = glowInk.createRadialGradient(32, 32, 0, 32, 32, 32);
fade.addColorStop(0, 'rgba(255,255,255,1)');
fade.addColorStop(0.35, 'rgba(255,255,255,.75)');
fade.addColorStop(1, 'rgba(255,255,255,0)');
glowInk.fillStyle = fade;
glowInk.fillRect(0, 0, 64, 64);
const glows = ['RightHand', 'LeftHand', 'Head'].map((bone) => {
  const glow = new THREE.Sprite(new THREE.SpriteMaterial({ map: new THREE.CanvasTexture(halo), transparent: true, depthTest: false, depthWrite: false }));
  glow.renderOrder = 4;
  scene.add(glow);
  return { bone, glow };
});

// The warning also has a shape, so it does not rely on colour alone.
function mark(points, colour) {
  const c = document.createElement('canvas'), g = c.getContext('2d');
  c.width = c.height = 64;
  points.forEach(([x, y], i) => g[i ? 'lineTo' : 'moveTo'](x, y));
  g.closePath();
  g.lineJoin = 'round';
  g.lineWidth = 12; g.strokeStyle = '#15181d'; g.stroke();
  g.lineWidth = 5; g.strokeStyle = '#ffffff'; g.stroke();
  g.fillStyle = colour; g.fill();
  const sprite = new THREE.Sprite(new THREE.SpriteMaterial({ map: new THREE.CanvasTexture(c), depthTest: false, depthWrite: false }));
  sprite.material.map.colorSpace = THREE.SRGBColorSpace;
  sprite.scale.setScalar(0.3);
  sprite.renderOrder = 6;
  scene.add(sprite);
  return sprite;
}
const whiteMark = mark([[32, 10], [54, 32], [32, 54], [10, 32]], '#ffffff');
const redMark = mark([[32, 10], [56, 52], [8, 52]], '#ff1020');

function updateGlow() {
  const { telegraph, parryable } = mob.info, f = mob.now.frame;
  const on = mob.root.visible && telegraph && f >= telegraph[0] && f <= telegraph[1];
  whiteMark.visible = !!on && parryable;
  redMark.visible = !!on && !parryable;
  for (const m of [whiteMark, redMark]) { mob.bones.Hips.getWorldPosition(m.position); m.position.y = 2.15; }
  const hand = mob.now.name === 'Mob_Attack2' ? 'LeftHand' : 'RightHand';
  for (const { bone, glow } of glows) {
    glow.visible = !!on && (!parryable || bone === hand);
    if (!glow.visible) continue;
    mob.bones[bone].getWorldPosition(glow.position);
    const u = (f - telegraph[0]) / (telegraph[1] - telegraph[0]);
    glow.material.color.set(parryable ? '#ffffff' : '#ff1020');
    glow.scale.setScalar((parryable ? 0.3 : 0.4) + 0.25 * u + 0.06 * Math.sin(f * 1.1));
  }
}

// --- Sound ------------------------------------------------------------------------------

const SFX = '../../audio/sfx/';
const SOUNDS = {
  hit: ['2027-01-01/katana_hit_', 4, 0.95, 1.05], parry: ['2027-01-01/parry_clang_', 4, 0.95, 1.05],
  whiff: ['2027-01-01/katana_whiff_', 4, 0.94, 1.06], step: ['2027-01-01/footstep_run_', 4, 0.96, 1.04],
  whoosh: ['2027-01-01/sprint_whoosh_', 4, 0.96, 1.04], dash: ['2027-01-01-set2/dash_', 2, 0.96, 1.04],
  thud: ['2027-01-01-set2/robot_enemy_hit_', 3, 0.95, 1.05], shatter: ['2027-01-01-set2/posture_break_', 2, 0.97, 1.03],
  deathblow: ['2027-01-01-set2/deathblow_finisher_', 2, 1, 1], shutdown: ['2027-01-01-set2/robot_enemy_destroy_', 2, 0.97, 1.03],
};
let audio = null, soundState = 'off';
const lastTake = {}, heard = [];

/** Browsers only allow sound after a click or key press, so this runs on the first one. */
async function startSound() {
  if (audio) return;
  audio = { context: new AudioContext(), takes: {} };
  soundState = 'loading';
  let missing = 0;
  await Promise.all(Object.entries(SOUNDS).map(async ([name, [path, count]]) => {
    audio.takes[name] = (await Promise.all(Array.from({ length: count }, async (_, i) => {
      try {
        const file = await fetch(`${SFX}${path}${String(i + 1).padStart(2, '0')}.wav`);
        if (!file.ok) throw new Error(file.status);
        return await audio.context.decodeAudioData(await file.arrayBuffer());
      } catch { missing++; return null; }
    }))).filter(Boolean);
  }));
  soundState = missing ? 'missing' : 'on';
  $('soundNote').textContent = missing ? `${missing} sound files did not load. Serve the repo root and pull Git LFS.` : '';
}

function sound(name, volume = 1) {
  heard.push([sim.t, name]);
  if (heard.length > 200) heard.shift();
  const takes = audio?.takes[name];
  if (!takes?.length || !$('sound').checked) return;
  const [, , low, high] = SOUNDS[name];
  let take = Math.floor(Math.random() * takes.length);
  if (take === lastTake[name]) take = (take + 1) % takes.length;
  lastTake[name] = take;
  const source = audio.context.createBufferSource(), gain = audio.context.createGain();
  source.buffer = takes[take];
  source.playbackRate.value = low + Math.random() * (high - low);
  gain.gain.value = volume * (0.9 + Math.random() * 0.1);
  source.connect(gain).connect(audio.context.destination);
  source.start();
}

// --- Simulation -----------------------------------------------------------------------

const EAST = Math.PI / 2;
const MOVES = { Stand: 0, Jog: clips.Jog.speed, Sprint: clips.Sprint.speed };
// Each entry is a script of [tick, command]. The hero's commands go through the same rules as the practice controls.
const FIGHTS = {
  'Three-hit string': { gap: 1.45, hero: [[20, 'light'], [32, 'light'], [48, 'light']] },
  'Heavy: Rising Cut': { gap: 1.45, hero: [[20, 'heavy']] },
  'Whiff, out of range': { gap: 2.9, hero: [[20, 'light']] },
  'Whiff, mob hops back': { gap: 1.45, hero: [[20, 'light']], mob: [[22, 'Mob_Dodge']] },
  'Mob string hits hero': { gap: 1.45, mob: [[20, 'string']] },
  'Red slam beats a parry': { gap: 1.45, mob: [[20, 'red']], hero: [[65, 'parry'], [72, 'release']] },
  'Dash past red, strike back': { gap: 1.45, mob: [[20, 'red']], hero: [[60, 'dash', 'L'], [76, 'light']], camera: 'Left side' },
  'Perfect parry, then punish': { gap: 1.45, mob: [[20, 'string']], hero: [[49, 'parry'], [54, 'release'], [60, 'light']] },
  'Normal parry, both hits': { gap: 1.45, mob: [[20, 'string']], hero: [[42, 'parry'], [50, 'release'], [78, 'parry'], [86, 'release']] },
  'Held guard': { gap: 1.45, mob: [[20, 'string']], hero: [[30, 'parry'], [110, 'release']] },
  'Guard broken': { gap: 1.45, mob: [[20, 'string']], hero: [[30, 'parry'], [110, 'release']], start: { heroPosture: 82 } },
  'Parry into deathblow': { gap: 1.45, mob: [[20, 'string']], hero: [[49, 'parry'], [54, 'release'], [82, 'deathblow']], start: { mobPosture: 15 }, camera: 'Three-quarter' },
  'Last hit shuts it down': { gap: 1.45, hero: [[20, 'light'], [40, 'light']], start: { mobHealth: 18 } },
};
const sim = { mode: null, move: 'Stand', fight: null, clip: null, t: 0, stop: 0, speed: 0, kick: 0, nearMiss: 0, note: '', rest: 0,
  parry: null, parryHeld: false, parryScale: 1, sinceParry: 999, sinceDash: 999, buffer: null, lightHeld: null, next: 60, down: 0, heading: EAST };
const held = new Set();
let history = [];

function beginBout(mode, gap) {
  Object.assign(sim, { mode, t: 0, stop: 0, speed: 0, kick: 0, nearMiss: 0, note: '', rest: 0, parry: null, parryHeld: false,
    parryScale: 1, sinceParry: 999, sinceDash: 999, buffer: null, lightHeld: null, next: 90, down: 0 });
  hero.reset(-gap / 2, 0, EAST);
  mob.reset(gap / 2, 0, -EAST);
  hero.phase = 0;
  mob.root.visible = true;
  trail.length = heard.length = 0;
  history = [];
}

function startFight(name) {
  const { gap, start = {} } = FIGHTS[name];
  beginBout('fight', gap);
  sim.fight = name;
  hero.posture = start.heroPosture ?? 0;
  mob.posture = start.mobPosture ?? 0;
  mob.health = start.mobHealth ?? mob.maxHealth;
  hero.postureDelay = mob.postureDelay = 240;
  sync();
}

function startPractice() {
  beginBout('practice', 4);
  sync();
}

function startMove(name) {
  if (sim.mode !== 'move') {
    hero.reset(0, 0, EAST);
    hero.phase = 0;
    sim.speed = 0;
    history = [];
  }
  Object.assign(sim, { mode: 'move', stop: 0, note: '' });
  mob.root.visible = false;
  sim.move = name;
  sync();
}

function showClip(name, frame = 0) {
  const isMob = name.startsWith('Mob_');
  Object.assign(sim, { mode: 'clip', clip: name, stop: 0, note: '', parry: null });
  hero.reset(0, 0, EAST);
  mob.reset(0, 0, EAST);
  hero.root.visible = !isMob;
  mob.root.visible = isMob;
  (isMob ? mob : hero).layers = [{ name, frame, weight: 1 }];
  armFromClip();
  $('scrub').max = clips[name].frames;
  history = [];
  trail.length = 0;
  sync();
}

function armFromClip() {
  const { armed, draw = Infinity, sheathe = Infinity } = clips[sim.clip], f = hero.now.frame;
  hero.armed = (!!armed || f >= draw) && f < sheathe;
}

const between = () => Math.hypot(mob.x - hero.x, mob.z - hero.z);
const toward = (from, to) => Math.atan2(to.x - from.x, to.z - from.z);
const turn = (from, to) => Math.atan2(Math.sin(to - from), Math.cos(to - from));

// Commands ------------------------------------------------------------------------------

/** A press is kept for a few frames, so an early input still comes out. */
function press(name, arg) {
  if (name === 'release') { sim.parryHeld = false; return; }
  if (name === 'parry') sim.parryHeld = true;
  // The deathblow needs a fresh press, so it is never kept.
  const kept = { deathblow: 1, parry: rules.action_buffer_frames, dash: rules.action_buffer_frames }[name] ?? rules.combo_buffer_frames;
  sim.buffer = { name, arg, left: kept };
}

function runBuffer() {
  sim.sinceParry++;
  sim.sinceDash++;
  // Holding light adds one heavy after the cut that the press started.
  if (sim.lightHeld !== null && ++sim.lightHeld === rules.heavy_hold_frames) sim.buffer = { name: 'heavy', left: 60 };
  if (!sim.buffer) return;
  if (act(sim.buffer.name, sim.buffer.arg) || --sim.buffer.left <= 0) sim.buffer = null;
}

function act(name, arg) {
  const at = hero.now.name, gap = between(), alive = mob.health > 0;
  if (name === 'parry') {
    if (!hero.can(true) && !(hero.now.frame >= hero.info.parry_from)) return false;
    // Mashing shrinks the window.
    sim.parryScale = sim.sinceParry <= rules.parry_spam_frames ? Math.max(rules.parry_min_frames / rules.parry_normal_frames, sim.parryScale * (1 - rules.parry_spam_shrink))
      : sim.sinceParry >= rules.parry_spam_reset_frames ? 1 : sim.parryScale;
    sim.sinceParry = 0;
    hero.play('Parry', { blend: 0.03 });
    if (alive) hero.facing = toward(hero, mob);
    return true;
  }
  if (name === 'dash') {
    if (!hero.can(true) || sim.sinceDash < rules.dash_cooldown_frames) return false;
    sim.sinceDash = 0;
    hero.play(`Dash_${arg ?? 'B'}`, { blend: 0.03 });
    sound('dash');
    return true;
  }
  if (name === 'deathblow') {
    if (!hero.can(true) || !mob.broken || gap > rules.deathblow_range) return false;
    hero.facing = toward(hero, mob);
    mob.facing = toward(mob, hero);
    hero.play('Deathblow', { blend: 0.04 });
    mob.play('Mob_Deathblow', { blend: 0.06 });
    hero.knock = { x: (mob.x - hero.x) / gap, z: (mob.z - hero.z) / gap, metres: gap - clips.Deathblow.distance, frames: 10, at: 0 };
    return true;
  }
  if (!hero.can(false) && !(name === 'light' && hero.now.frame >= hero.info.chain_from)) return false;
  const chain = { Attack_Light1: 'Attack_Light2', Attack_Light2: 'Attack_Light3' }[at];
  const clip = name === 'heavy' ? 'Attack_Heavy' : at.startsWith('Dash_') ? 'Attack_Dash' : chain ?? 'Attack_Light1';
  hero.play(clip, { blend: 0.05 });
  if (alive && gap < 7) hero.turnTo = toward(hero, mob);
  // The gap closer stops at sword range and never runs through the target.
  if (clip === 'Attack_Dash' && alive && gap < 7) {
    hero.facing = toward(hero, mob);
    hero.travel = THREE.MathUtils.clamp((gap - 1.45) / clips.Attack_Dash.move.forward, 0, 1);
  }
  return true;
}

function mobAct(name) {
  if (!mob.info.loop) return;
  mob.turnTo = toward(mob, hero);
  mob.string = name === 'string';
  mob.play({ string: 'Mob_Attack', red: 'Mob_Attack_Red' }[name] ?? name, { blend: 0.05 });
  mobStep();
}

/** Attacks step in, but never closer than the fist needs. */
function mobStep() {
  if (mob.info.active) mob.travel = THREE.MathUtils.clamp((between() - 1.15) / mob.info.move.forward, 0, 1);
}

// Hits ------------------------------------------------------------------------------------

function freeze(frames, victim) { sim.stop = sim.stopLength = frames; sim.victim = victim; }

function burst(from, to, { size, height = 1.3, colour = '#fff6d8', kick = 1 }) {
  const far = Math.hypot(to.x - from.x, to.z - from.z) || 1, dx = (to.x - from.x) / far, dz = (to.z - from.z) / far;
  sim.kick = feel.camera_kick_metres * kick;
  sim.kickX = dx; sim.kickZ = dz;
  spark.position.set(to.x - dx * 0.2, height, to.z - dz * 0.2);
  spark.material.color.set(colour);
  sparkAge = 0;
  sparkSize = size;
  return { x: dx, z: dz };
}

/** Returns true when the meter is full. The caller plays the break. */
function addPosture(fighter, amount) {
  if (fighter.broken) return false;
  fighter.posture = Math.min(fighter.maxPosture, fighter.posture + amount);
  fighter.postureDelay = rules[fighter === hero ? 'hero_posture_delay' : 'mob_posture_delay'] * timing.fps;
  return fighter.posture >= fighter.maxPosture;
}

function breakPosture(fighter) {
  fighter.play(fighter === hero ? 'Stagger' : 'Mob_Broken', { blend: 0 });
  fighter.posture = fighter.maxPosture;
  fighter.cracked = true;
  if (fighter === hero) fighter.exposed = Infinity;
  sound('shatter');
}

function connect(attacker, victim) {
  const { heavy, damage, posture } = attacker.info, name = attacker.now.name;
  const counter = ['telegraph', 'startup', 'active', 'recovery'].includes(victim.phaseName()) && !!victim.info.active;
  const ender = name === 'Attack_Light3', big = heavy || counter || ender;
  const wasBroken = victim.broken;
  victim.health = Math.max(0, victim.health - damage * (victim.exposed ? rules.stagger_damage_multiplier : 1));
  victim.exposed = 0;
  const full = !wasBroken && addPosture(victim, posture);
  const push = burst(attacker, victim, { size: counter ? 1.5 : heavy ? 1.25 : ender ? 1 : 0.8, height: name === 'Mob_Attack_Red' ? 1.2 : 1.35, kick: big ? 1.6 : 1 });
  victim.facing = toward(victim, attacker);
  victim.turnTo = null;
  sim.note = counter ? 'Punish' : 'Hit';
  sound(attacker === hero ? 'hit' : 'thud');
  if (victim === mob && mob.health <= 0) {
    mob.play('Mob_Shutdown', { blend: 0 });
    sim.note = 'Shut down';
    sound('shutdown');
  } else if (full) {
    breakPosture(victim);
    sim.note = 'Posture broken';
  } else if (!wasBroken) {
    victim.play(`${victim === mob ? 'Mob_' : ''}Hit_${big ? 'Heavy' : 'Light'}`, { blend: 0 });
  }
  if (victim === mob) sound('thud', 0.8);
  const metres = feel[`knockback_${ender && !counter ? 'ender' : big ? 'heavy' : 'light'}_metres`];
  victim.pending = wasBroken ? null : { ...push, metres, frames: big ? 20 : 12, at: 0 };
  victim.flash = 3;
  victim.slow = counter ? feel.counter_slowdown_frames : 0;
  victim.slowScale = feel.counter_slowdown_scale;
  // When several apply, the longest one wins.
  freeze(Math.max(victim === hero ? feel.hitstop_hurt_frames : heavy ? feel.hitstop_heavy_frames : feel.hitstop_light_frames,
    counter ? feel.counter_hitstop_frames : 0, full ? feel.hitstop_break_frames : 0), victim);
}

/** What the hero's blade does to an incoming attack. Null when it does nothing. */
function defence() {
  if (!mob.info.parryable || Math.abs(turn(hero.facing, toward(hero, mob))) > THREE.MathUtils.degToRad(70)) return null;
  return hero.now.name === 'Guard' ? 'guard' : hero.now.name === 'Parry' ? sim.parry : null;
}

function defend(kind) {
  const { posture } = mob.info;
  const push = burst(mob, hero, { size: kind === 'perfect' ? 1.3 : 0.7, height: 1.4, colour: kind === 'perfect' ? '#9ffcff' : '#ffe9b0', kick: kind === 'perfect' ? 1.4 : 0.8 });
  spark.position.set((hero.x + mob.x) / 2, 1.4, (hero.z + mob.z) / 2);
  sim.parry = null;
  if (kind === 'perfect') {
    hero.play('Parry_Perfect', { blend: 0.02 });
    mob.string = false;
    if (addPosture(mob, posture * rules.perfect_posture_multiplier)) breakPosture(mob);
    else mob.play('Mob_Parried', { blend: 0 });
    mob.pending = { x: -push.x, z: -push.z, metres: feel.knockback_parry_metres, frames: 14, at: 0 };
    sim.note = mob.broken ? 'Perfect parry, posture broken' : 'Perfect parry';
    sound('parry');
    freeze(Math.max(feel.hitstop_parry_frames, mob.broken ? feel.hitstop_break_frames : 0), mob);
    return;
  }
  const guard = kind === 'guard';
  const broke = addPosture(hero, posture * (guard ? rules.guard_posture_fraction : rules.normal_parry_posture_fraction));
  sim.note = broke ? 'Guard broken' : guard ? 'Guarded' : 'Parry';
  if (broke) { sim.parryHeld = false; breakPosture(hero); } else hero.play(guard ? 'Guard_Hit' : 'Parry_Normal', { blend: 0.02 });
  hero.pending = { ...push, metres: feel.knockback_light_metres * (guard ? 1.6 : 1), frames: 12, at: 0 };
  if (!guard && addPosture(mob, posture)) { breakPosture(mob); mob.string = false; sim.note = 'Parry, posture broken'; }
  sound('parry', guard ? 0.45 : 0.7);
  freeze(Math.max(guard ? feel.hitstop_guard_frames : feel.hitstop_normal_parry_frames, broke || mob.broken ? feel.hitstop_break_frames : 0), hero);
}

function resolve(attacker, victim) {
  const layer = attacker.now, { active, contact } = attacker.info;
  if (layer.name === 'Deathblow' && layer.frame >= contact && !layer.done) {
    layer.done = true;
    mob.health = 0;
    mob.flash = 4;
    mob.pending = null;
    sim.note = 'Deathblow';
    burst(hero, mob, { size: 1.7, height: 1.06, kick: 1.8 });
    sound('deathblow');
    freeze(feel.hitstop_deathblow_frames, mob);
    return;
  }
  if (!active || layer.done || layer.frame < contact) return;
  if (layer.frame > active[1] + 0.999) {
    layer.done = true;
    sim.note = layer.dodged ? 'Dodged' : 'Whiff';
    return;
  }
  const inFront = Math.abs(turn(attacker.facing, toward(attacker, victim))) < 1;
  const touching = victim.health > 0 && between() <= attacker.info.reach && inFront;
  if (touching && victim.phaseName() !== 'safe') {
    layer.done = true;
    if (layer.name.endsWith('_Whiff')) attacker.branch(layer.name.replace('_Whiff', ''));
    const kind = victim === hero ? defence() : null;
    if (kind) defend(kind); else connect(attacker, victim);
    return;
  }
  if (touching && !layer.dodged) {
    layer.dodged = true;
    sim.nearMiss = feel.near_miss_slowdown_frames;
  }
  if (attacker === hero && !layer.swung) { layer.swung = true; sound('whiff'); }
  if (clips[`${layer.name}_Whiff`]) attacker.branch(`${layer.name}_Whiff`);
}

// Per-frame rules ---------------------------------------------------------------------------

function heroRules() {
  if (hero.now.name === 'Parry') {
    const f = hero.now.frame + 1;
    sim.parry = f <= rules.parry_perfect_frames * sim.parryScale ? 'perfect' : f <= rules.parry_normal_frames * sim.parryScale ? 'normal' : null;
    if (sim.parryHeld && hero.now.frame >= rules.parry_normal_frames) hero.play('Guard', { blend: 0.02 });
  } else sim.parry = null;
  if (sim.parryHeld && /Guard_Hit|Parry_Normal/.test(hero.now.name) && hero.now.frame >= 12) hero.play('Guard', { blend: 0.05 });
  if (hero.now.name === 'Guard' && !sim.parryHeld) hero.play('Sheathe');
  if (hero.exposed > 0) hero.exposed--;
  if (hero.health <= 0 && hero.settled) { hero.health = hero.maxHealth; sim.note = 'Health refilled'; }
}

function mobRules() {
  if (mob.string && /^Mob_Attack(_Whiff)?$/.test(mob.now.name) && mob.now.frame >= 44) {
    mob.string = false;
    mob.turnTo = toward(mob, hero);
    mob.play('Mob_Attack2', { blend: mob.now.name.endsWith('Whiff') ? 0.1 : 0.02 });
    mobStep();
  }
  if (sim.mode !== 'practice') return;
  if (mob.health <= 0) {
    if (mob.settled && ++sim.down > 60) {
      sim.down = 0;
      sim.next = sim.t + 90;
      mob.reset(mob.x, mob.z, toward(mob, hero));
    }
  } else if (mob.info.loop) {
    mob.turnTo = toward(mob, hero);
    if (sim.t >= sim.next && between() < 1.75) {
      mobAct(Math.random() < 0.3 ? 'red' : 'string');
      sim.next = sim.t + 150 + Math.random() * 70;
    }
  }
}

/** The meter stays full during a break and empties when it ends. */
function recoverPosture(fighter, rate) {
  if (fighter.broken) return;
  if (fighter.cracked) {
    fighter.cracked = false;
    fighter.posture = 0;
    if (fighter.exposed) fighter.exposed = rules.stagger_vulnerable_frames;
  }
  if (fighter.postureDelay > 0) fighter.postureDelay--;
  else fighter.posture = Math.max(0, fighter.posture - rate * TICK);
}

const stride = (n) => clips[n].speed * clips[n].frames / timing.fps;

/** Speed up or slow down toward a target, keeping the feet matched to the ground. */
function locomote(target) {
  const before = sim.speed, step = TICK * (target > before ? rules.run_acceleration : rules.run_deceleration);
  sim.speed = before + THREE.MathUtils.clamp(target - before, -step, step);
  const clip = target === 0 ? (hero.armed ? 'Sheathe' : 'Stand') : target <= MOVES.Jog ? 'Jog' : 'Sprint';
  const standing = target === 0 && /Stand|Sheathe/.test(hero.now.name);
  if (hero.now.name !== clip && !standing) hero.play(clip, clips[clip].speed ? { phase: hero.phase } : {});
  const sprintShare = THREE.MathUtils.clamp((sim.speed - MOVES.Jog) / (MOVES.Sprint - MOVES.Jog), 0, 1);
  const old = hero.phase;
  hero.phase = (old + sim.speed * TICK / THREE.MathUtils.lerp(stride('Jog'), stride('Sprint'), sprintShare)) % 1;
  // The left foot lands at phase 0 and the right at 0.5.
  if (sim.speed > 1 && target > 0 && (hero.phase < old || (old < 0.5 && hero.phase >= 0.5))) sound('step', sim.speed > 6 ? 1 : 0.7);
  if (before <= 6 && sim.speed > 6) sound('whoosh', 0.8);
}

function practiceMove() {
  const x = held.has('KeyD') - held.has('KeyA'), y = held.has('KeyW') - held.has('KeyS');
  const moving = x !== 0 || y !== 0;
  if (moving) sim.heading = lookYaw() - Math.atan2(x, y);
  const free = /Stand|Jog|Sprint|Sheathe/.test(hero.now.name) || (moving && hero.can(false) && !hero.info.loop && !(hero.now.name.startsWith('Parry') && hero.now.frame < 10));
  if (!free) { sim.speed = 0; return; }
  if (moving) { hero.turnTo = null; hero.facing += THREE.MathUtils.clamp(turn(hero.facing, sim.heading), -0.3, 0.3); }
  locomote(moving ? (held.has('KeyC') ? MOVES.Jog : MOVES.Sprint) : 0);
  hero.push(sim.speed * TICK, 0);
}

/** Close to the mob, dashes keep facing it. Further out they go where the hero is heading. */
function practiceDash() {
  const x = held.has('KeyD') - held.has('KeyA'), y = held.has('KeyW') - held.has('KeyS');
  if (x === 0 && y === 0) return press('dash', 'B');
  const heading = lookYaw() - Math.atan2(x, y);
  if (between() > 4 || mob.health <= 0) { hero.facing = heading; return press('dash', 'F'); }
  const side = turn(toward(hero, mob), heading);
  hero.facing = toward(hero, mob);
  press('dash', Math.abs(side) < 0.8 ? 'F' : Math.abs(side) > 2.35 ? 'B' : side > 0 ? 'L' : 'R');
}

function separate() {
  const gap = between(), least = 0.75;
  if (gap >= least || mob.health <= 0 || hero.now.name.startsWith('Dash_')) return;
  const yaw = gap > 0.01 ? toward(mob, hero) : hero.facing + Math.PI;
  hero.x = mob.x + Math.sin(yaw) * least;
  hero.z = mob.z + Math.cos(yaw) * least;
}

function record() {
  history.push(sim.stop > 0 ? ['stop', 'stop'] : [hero.phaseName(), mob.phaseName()]);
  if (history.length > 150) history.shift();
}

function bout() {
  record();
  if (sim.stop > 0) {
    sim.victim.shake = feel.victim_shake_metres * (sim.stop / sim.stopLength) * (sim.stop % 2 ? 1 : -1);
    if (--sim.stop === 0) {
      sim.victim.shake = 0;
      for (const f of [hero, mob]) if (f.pending) { f.knock = f.pending; f.pending = null; }
    }
    return;
  }
  sim.t++;
  const plan = sim.mode === 'fight' ? FIGHTS[sim.fight] : {};
  for (const [at, name, arg] of plan.hero ?? []) if (at === sim.t) press(name, arg);
  for (const [at, name] of plan.mob ?? []) if (at === sim.t) mobAct(name);
  runBuffer();
  if (sim.mode === 'practice') practiceMove();
  hero.tick();
  mob.tick();
  separate();
  heroRules();
  mobRules();
  resolve(hero, mob);
  if (sim.stop === 0) resolve(mob, hero);
  recoverPosture(hero, rules.hero_posture_recovery);
  recoverPosture(mob, rules.mob_posture_recovery);
  if (sim.mode !== 'fight') return;
  const last = Math.max(...[...(plan.hero ?? []), ...(plan.mob ?? [])].map(([at]) => at));
  sim.rest = sim.t > last && hero.settled && mob.settled ? sim.rest + 1 : 0;
  if (sim.rest === 40) stage.style.opacity = 0;
  if (sim.rest === 50) startFight(sim.fight);
}

function tick() {
  if (sparkAge < 99) sparkAge++;
  for (const f of [hero, mob]) if (f.flash > 0) f.flash--;
  sim.kick *= 0.82;
  if (sim.mode === 'move') {
    sim.t++;
    locomote(MOVES[sim.move]);
    hero.push(sim.speed * TICK, 0);
    hero.tick();
  } else if (sim.mode === 'clip') {
    const layer = (sim.clip.startsWith('Mob_') ? mob : hero).now;
    layer.frame = (layer.frame + 1) % (clips[sim.clip].frames + (clips[sim.clip].loop ? 0 : 1));
    armFromClip();
  } else bout();
  hero.pose();
  mob.pose();
  updateTrail(sim.mode !== 'clip' && sim.stop === 0);
}

// --- Cameras, drawing and controls --------------------------------------------------------

const CAMERAS = { Side: [0.3, 0.17, 4.9], 'Three-quarter': [0.85, 0.16, 4.9], Front: [1.3, 0.12, 4.9], Behind: [-1.4, 0.30, 4.9], 'Left side': [2.9, 0.17, 4.9], Game: [0, 0.262, 4.5] };
const focus = new THREE.Vector3(0, 0.95, 0), goal = new THREE.Vector3(), shift = new THREE.Vector3();
let cameraName = 'Side', gameYaw = EAST, gameSwing = 0, gameFar = 4.5, stretch = 1;
const inBout = () => sim.mode === 'fight' || sim.mode === 'practice';
/** The way the game camera looks: along the run, or at the mob. */
const lookYaw = () => gameYaw;

function aim(name) {
  const [yaw, pitch, far] = CAMERAS[name];
  cameraName = name;
  orbit.enabled = name !== 'Game';
  stretch = 1;
  camera.fov = name === 'Game' ? 70 : 32;
  camera.updateProjectionMatrix();
  if (name === 'Game') { gameYaw = gameTarget(); placeGameCamera(0); sync(); return; }
  camera.position.set(Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)).multiplyScalar(far).add(focus);
  orbit.target.copy(focus);
  orbit.update();
  sync();
}

const gameTarget = () => (inBout() && mob.health > 0 && between() > 0.4 ? toward(hero, mob) : inBout() ? gameYaw : hero.facing);

/** docs/design/player-controller-tuning.md, section 8. Near the mob it also swings to one side, or the hero would hide every wind-up. */
function placeGameCamera(ease) {
  const swing = inBout() && mob.health > 0 && between() < 4 ? 0.42 : 0;
  gameSwing += (swing - gameSwing) * (ease ? 0.06 * ease : 1);
  gameYaw += turn(gameYaw, gameTarget()) * 0.1 * ease;
  goal.set(hero.x, 1.5, hero.z);
  focus.lerp(goal, ease ? 0.3 : focus.distanceTo(goal) > 3 ? 1 : 0);
  const [, pitch, far] = CAMERAS.Game, side = 0.35, yaw = gameYaw + gameSwing;
  const dashing = hero.now.name.startsWith('Dash_') && hero.now.frame < 12;
  gameFar += (far + (dashing ? 0.5 : 0) - gameFar) * (dashing ? 0.4 : 0.1) * ease;
  const ahead = new THREE.Vector3(Math.sin(yaw) * Math.cos(pitch), -Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch));
  camera.position.copy(focus).addScaledVector(ahead, -gameFar).add(new THREE.Vector3(-Math.cos(yaw) * side, 0, Math.sin(yaw) * side));
  camera.lookAt(ahead.add(camera.position));
  camera.fov += ((dashing ? 82 : 70 + 8 * Math.min(1, sim.speed / MOVES.Sprint)) - camera.fov) * (dashing ? 0.4 : 0.12) * ease;
  camera.updateProjectionMatrix();
}

function follow(ease) {
  if (cameraName === 'Game') { placeGameCamera(ease); return; }
  const lead = sim.mode === 'move' ? sim.speed * 0.045 : 0;
  goal.set(inBout() ? (hero.x + mob.x) / 2 : hero.x + lead, 0.95, inBout() ? (hero.z + mob.z) / 2 : hero.z);
  // Keep pace with the run exactly; ease only the lead and the fight framing.
  const travelled = new THREE.Vector3(sim.mode === 'move' ? sim.speed * TICK * ease : 0, 0, 0);
  shift.copy(goal).sub(focus).sub(travelled);
  shift.multiplyScalar(shift.length() > 3 ? 1 : 0.12 * ease).add(travelled);
  focus.add(shift);
  camera.position.add(shift);
  // Back off as the fighters separate, so both stay in frame.
  const wanted = inBout() ? THREE.MathUtils.clamp((between() + 2.6) / 4.2, 1, 2.4) : 1, next = stretch + (wanted - stretch) * 0.15 * ease;
  camera.position.sub(focus).multiplyScalar(next / stretch).add(focus);
  stretch = next;
  orbit.target.copy(focus);
  orbit.update();
}

const COLOURS = { free: '#d9d5ca', telegraph: '#e0b04a', startup: '#56a86b', active: '#cf3b38', recovery: '#3f6fb5', stun: '#8a4fa3', safe: '#ffffff', perfect: '#12c4d6', normal: '#7fb9c2', guard: '#a8bfae', stop: '#15181d' };
const LABELS = { telegraph: 'Wind-up', startup: 'Startup', active: 'Active', recovery: 'Recovery', stun: 'Hit-stun', safe: 'Cannot be hit', perfect: 'Perfect parry', normal: 'Parry', guard: 'Guard', stop: 'Hit-stop', free: 'Free to act' };
$('key').innerHTML = Object.entries(LABELS).map(([k, v]) => `<span><i style="background:${COLOURS[k]};border:1px solid #8d897d"></i>${v}</span>`).join('');
const meter = document.querySelector('#meter canvas');

function drawMeter() {
  const w = meter.clientWidth * devicePixelRatio, h = 50 * devicePixelRatio;
  if (meter.width !== w) { meter.width = w; meter.height = h; }
  const g = meter.getContext('2d'), gutter = 44 * devicePixelRatio, cell = (w - gutter) / 150, row = h / 2;
  g.clearRect(0, 0, w, h);
  g.font = `${13 * devicePixelRatio}px system-ui`;
  g.textBaseline = 'middle';
  ['Hero', 'Mob'].forEach((name, r) => {
    g.fillStyle = '#15181d';
    g.fillText(name, 0, row * (r + 0.5));
    for (let i = 0; i < 150; i++) {
      g.fillStyle = history[i] ? COLOURS[history[i][r]] : '#e7e4db';
      g.fillRect(gutter + i * cell, row * r + 2, cell - devicePixelRatio, row - 4);
    }
  });
}

function draw() {
  // The arena is a fixed place, so running uses the lane instead.
  const shown = backdrop === 'Boss arena' && sim.mode === 'move' ? 'Skybridge lane' : backdrop;
  ground.visible = shown === 'Plain';
  lane.visible = shown === 'Skybridge lane';
  arena.visible = shown === 'Boss arena';
  ground.position.set(Math.round(focus.x / 4) * 4, 0, Math.round(focus.z / 4) * 4);
  lane.position.x = Math.round(focus.x / 16) * 16;
  updateGlow();
  sun.position.set(focus.x - 2.5, 7, focus.z + 4);
  sun.target.position.set(focus.x, 0, focus.z);
  spark.visible = inBout() && sparkAge < 7;
  if (spark.visible) {
    spark.quaternion.copy(camera.quaternion);
    spark.scale.setScalar(sparkSize * (0.7 + 0.5 * Math.min(1, sparkAge / 3)));
    spark.material.opacity = 1 - sparkAge / 7;
  }
  const kick = new THREE.Vector3(sim.kickX ?? 0, 0, sim.kickZ ?? 0).multiplyScalar(sim.kick * (sim.stop % 2 ? -1 : 1));
  camera.position.add(kick);
  renderer.render(scene, camera);
  camera.position.sub(kick);
  drawMeter();
  const actor = sim.mode === 'clip' && sim.clip.startsWith('Mob_') ? mob : hero;
  const at = `${actor.now.name}, frame ${Math.floor(actor.now.frame)} of ${actor.info.frames}`;
  const title = sim.mode === 'move' ? `${sim.move}` : sim.mode === 'clip' ? sim.clip : sim.note || (sim.mode === 'practice' ? 'Practice' : sim.fight);
  const line = sim.mode === 'move' ? `${sim.speed.toFixed(1)} m/s` : at;
  $('status').innerHTML = `<b>${title}</b>${line}`;
  $('bars').hidden = !inBout();
  for (const [id, f] of [['hero', hero], ['mob', mob]]) {
    $(`${id}Health`).style.width = `${100 * f.health / f.maxHealth}%`;
    $(`${id}Posture`).style.width = `${100 * f.posture / f.maxPosture}%`;
  }
  $('prompt').hidden = !(inBout() && mob.broken && between() <= rules.deathblow_range);
  if (sim.mode === 'clip') { $('scrub').value = actor.now.frame; $('scrubOut').textContent = Math.floor(actor.now.frame); }
}

const buttons = [];
function addButton(parent, label, key, isOn, run) {
  const b = document.createElement('button');
  b.textContent = label;
  if (key) b.insertAdjacentHTML('beforeend', `<kbd>${key}</kbd>`);
  b.onclick = run;
  $(parent).append(b);
  buttons.push({ b, isOn, key, run });
}
function sync() {
  stage.style.opacity = 1;
  for (const { b, isOn } of buttons) b.setAttribute('aria-pressed', isOn());
  if (sim.mode !== 'clip') { $('clip').value = ''; hero.root.visible = true; }
  $('scrub').disabled = sim.mode !== 'clip';
  $('pad').hidden = sim.mode !== 'practice';
}
Object.keys(MOVES).forEach((m, i) => addButton('moves', m, `${i + 1}`, () => sim.mode === 'move' && sim.move === m, () => startMove(m)));
Object.keys(FIGHTS).forEach((f, i) => addButton('fights', f, i < 6 ? `${i + 4}` : '', () => sim.mode === 'fight' && sim.fight === f, () => {
  startFight(f);
  if (cameraName !== 'Game') aim(FIGHTS[f].camera ?? 'Side');
}));
addButton('practice', 'Practise against the mob', '0', () => sim.mode === 'practice', () => { startPractice(); aim('Game'); });
Object.keys(CAMERAS).forEach((c) => addButton('cameras', c, '', () => cameraName === c, () => aim(c)));
orbit.addEventListener('start', () => { cameraName = ''; sync(); });

$('backdrop').innerHTML = Object.keys(SKIES).map((c) => `<option>${c}</option>`).join('');
$('backdrop').onchange = (e) => setBackdrop(e.target.value);

$('clip').innerHTML = '<option value="">Choose a clip to scrub</option>' + Object.keys(clips).map((c) => `<option>${c}</option>`).join('');
$('clip').onchange = (e) => { if (e.target.value) { showClip(e.target.value); setPaused(true); } };
$('scrub').oninput = (e) => {
  (sim.clip.startsWith('Mob_') ? mob : hero).now.frame = +e.target.value;
  armFromClip();
  setPaused(true);
  hero.pose();
  mob.pose();
};

let paused = false;
function setPaused(on) { paused = on; $('pause').setAttribute('aria-pressed', on); }
$('pause').onclick = () => setPaused(!paused);
$('step').onclick = () => { setPaused(true); tick(); follow(1); };
const speedLabel = () => { $('speed').previousElementSibling.textContent = `${Math.round($('speed').value * 100)}%`; };
$('speed').oninput = speedLabel;
speedLabel();

const SLIDERS = [
  ['hitstop_light_frames', 'Hit-stop, light', 0, 20, 1], ['hitstop_heavy_frames', 'Hit-stop, heavy', 0, 24, 1],
  ['hitstop_parry_frames', 'Hit-stop, perfect parry', 0, 24, 1], ['hitstop_normal_parry_frames', 'Hit-stop, parry', 0, 24, 1],
  ['hitstop_guard_frames', 'Hit-stop, guard', 0, 24, 1], ['hitstop_hurt_frames', 'Hit-stop, hero is hit', 0, 24, 1],
  ['hitstop_break_frames', 'Hit-stop, posture break', 0, 31, 1], ['hitstop_deathblow_frames', 'Hit-stop, deathblow', 0, 31, 1],
  ['counter_hitstop_frames', 'Hit-stop, punish', 0, 31, 1], ['counter_slowdown_frames', 'Punish slow motion', 0, 40, 1],
  ['near_miss_slowdown_frames', 'Dodge slow motion', 0, 40, 1], ['victim_shake_metres', 'Victim shake', 0, 0.1, 0.005],
  ['knockback_light_metres', 'Knockback, light', 0, 1.5, 0.05], ['knockback_ender_metres', 'Knockback, third hit', 0, 2, 0.05], ['knockback_heavy_metres', 'Knockback, heavy', 0, 2.5, 0.05],
  ['camera_kick_metres', 'Camera kick', 0, 0.2, 0.01], ['blend_seconds', 'Blend time', 0, 0.4, 0.01],
];
for (const [key, label, min, max, step] of SLIDERS) {
  const unit = key.endsWith('frames') ? 'f' : key.endsWith('metres') ? 'm' : 's';
  const box = document.createElement('label');
  box.innerHTML = `${label} <output></output><input type="range" min="${min}" max="${max}" step="${step}">`;
  const input = box.querySelector('input'), out = box.querySelector('output');
  const show = () => { input.value = feel[key]; out.textContent = `${feel[key]} ${unit}`; };
  input.oninput = () => { feel[key] = +input.value; show(); };
  box.refresh = show;
  show();
  $('feel').append(box);
}
$('reset').onclick = () => { Object.assign(feel, timing.feel); for (const box of $('feel').children) box.refresh(); };
$('copy').onclick = async () => {
  let done = true;
  try { await navigator.clipboard.writeText(JSON.stringify(feel, null, 2)); } catch { done = false; }
  $('copy').textContent = done ? 'Copied' : 'Copy blocked';
  setTimeout(() => { $('copy').textContent = 'Copy values'; }, 1200);
};
addEventListener('keydown', (e) => {
  if (e.ctrlKey || e.metaKey || e.altKey || e.target.matches('select, input[type=range]')) return;
  const hit = buttons.find((x) => x.key && x.key === e.key);
  if (sim.mode === 'practice' && control(e.code, e.repeat)) e.preventDefault();
  else if (hit) hit.run();
  else if (e.key === ' ') { e.preventDefault(); setPaused(!paused); }
  else if (e.key === '.') $('step').click();
});

// Practice controls. Keys follow docs/GDD.md, with J and K doubling for the mouse buttons.
const CONTROLS = {
  KeyJ: startLight, KeyK: () => press('heavy'), KeyQ: () => press('parry'), KeyE: () => press('deathblow'),
  ShiftLeft: practiceDash, ShiftRight: practiceDash,
};
function startLight() { press('light'); sim.lightHeld = 0; }
function control(code, repeat) {
  if (/^Key[WASDC]$/.test(code)) { held.add(code); return true; }
  if (!CONTROLS[code]) return false;
  if (!repeat) CONTROLS[code]();
  return true;
}
addEventListener('keyup', (e) => { held.delete(e.code); if (e.code === 'KeyQ') press('release'); if (e.code === 'KeyJ') sim.lightHeld = null; });
addEventListener('pointerup', () => { sim.lightHeld = null; });
addEventListener('blur', () => { held.clear(); sim.lightHeld = null; press('release'); });
renderer.domElement.addEventListener('pointerdown', (e) => {
  if (sim.mode === 'practice' && cameraName === 'Game') e.button === 2 ? press('heavy') : startLight();
});
renderer.domElement.addEventListener('contextmenu', (e) => e.preventDefault());
for (const b of document.querySelectorAll('#pad button')) {
  b.addEventListener('pointerdown', (e) => { e.preventDefault(); CONTROLS[b.dataset.key](); });
  for (const end of ['pointerup', 'pointerleave', 'pointercancel']) b.addEventListener(end, () => { if (b.dataset.key === 'KeyQ') press('release'); });
  // Keyboard users reach these with Enter or Space, which send a click without a pointer.
  b.addEventListener('click', (e) => { if (e.detail === 0) { CONTROLS[b.dataset.key](); sim.lightHeld = null; if (b.dataset.key === 'KeyQ') setTimeout(() => press('release'), 100); } });
}
for (const type of ['pointerdown', 'keydown']) addEventListener(type, startSound);

new ResizeObserver(() => {
  const { clientWidth: w, clientHeight: h } = stage;
  renderer.setSize(w, h);
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
}).observe(stage);

let last = performance.now(), owed = 0;
function loop(now) {
  if (!paused) {
    // Near-miss slow motion slows the whole scene, so it lives here and not in the clips.
    owed += Math.min(0.1, (now - last) / 1000) * $('speed').value * (sim.nearMiss > 0 ? feel.near_miss_slowdown_scale : 1);
    while (owed >= TICK) { owed -= TICK; if (sim.nearMiss > 0) sim.nearMiss--; tick(); follow(1); }
  }
  last = now;
  follow(0);
  draw();
  requestAnimationFrame(loop);
}

hero.phase = 0;
startMove('Stand');
aim('Three-quarter');
hero.pose();
// Lets a test drive the viewer one exact frame at a time.
window.mockup = { camera, focus, sim, hero, mob, feel, rules, heard, held, control, press, between, FIGHTS, setBackdrop, soundState: () => soundState, startMove, startFight, startPractice, showClip, aim, setPaused, clips, draw, step: (n = 1) => { for (let i = 0; i < n; i++) { tick(); follow(1); } draw(); } };
requestAnimationFrame(loop);
