import * as THREE from 'three';
import { GLTFLoader } from './vendor/GLTFLoader.js';
import { OrbitControls } from './vendor/OrbitControls.js';

const $ = (id) => document.getElementById(id);
const timing = await (await fetch('timing.json')).json();
const { clips } = timing;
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
    this.bones = Object.fromEntries(['Katana_Hand', 'Katana_Hip', 'Hips', 'Head'].map((n) => [n, gltf.scene.getObjectByName(n)]));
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
    this.knock = null; this.stunned = false; this.countered = false; this.carry = 0;
  }

  get now() { return this.layers[this.layers.length - 1]; }
  get info() { return clips[this.now.name]; }
  get busy() { return !this.info.loop; }

  play(name, { blend = feel.blend_seconds, frame = 0, phase } = {}) {
    if (blend <= 0) this.layers = [];
    this.layers.push({ name, frame: phase === undefined ? frame : phase * clips[name].frames, weight: blend <= 0 ? 1 : 0, rate: blend });
    this.stunned = name.includes('Hit_');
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
      const gain = at(layer.frame) - at(before);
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
    if (!info.loop && layer.frame >= info.frames) this.play(this.idle);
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
      const { draw, sheathe } = this.info, f = this.now.frame;
      this.drawn = draw !== undefined && f >= draw && f < sheathe;
      this.bones.Katana_Hand.scale.setScalar(this.drawn ? 1 : 0.001);
      this.bones.Katana_Hip.scale.setScalar(this.drawn ? 0.001 : 1);
    }
    this.root.position.set(this.x, 0, this.z);
    this.root.rotation.y = this.facing;
    this.shaker.position.set(0, 0, this.shake);
    for (const m of this.materials) m.emissive.setScalar(this.flash > 0 ? 0.55 : 0);
    this.root.updateMatrixWorld(true);
  }

  /** What the frame meter shows. */
  phaseName() {
    const f = this.now.frame, { active, invulnerable, telegraph, cancel_from: free, loop } = this.info;
    if (loop) return 'free';
    if (this.stunned) return f < free ? 'stun' : 'free';
    if (invulnerable) return f >= invulnerable[0] && f <= invulnerable[1] ? 'safe' : f < free ? 'recovery' : 'free';
    if (f < active[0]) return telegraph && f < telegraph[1] ? 'telegraph' : 'startup';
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
  const inCut = hero.drawn && hero.now.frame >= 8 && hero.now.frame <= 19;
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

// --- Simulation -----------------------------------------------------------------------

const EAST = Math.PI / 2;
const MOVES = { Stand: 0, Jog: clips.Jog.speed, Sprint: clips.Sprint.speed };
const FIGHTS = {
  'Hero hits': { gap: 1.45, hero: [[20, 'Attack_Light1']] },
  'Hero whiffs, out of range': { gap: 2.7, hero: [[20, 'Attack_Light1']] },
  'Hero whiffs, mob dodges': { gap: 1.45, hero: [[20, 'Attack_Light1']], mob: [[27, 'Mob_Dodge']] },
  'Mob hits hero': { gap: 1.45, mob: [[20, 'Mob_Attack']], heavy: true },
  'Hero dodges': { gap: 1.45, mob: [[20, 'Mob_Attack']], hero: [[46, 'Dodge']], camera: 'Left side' },
  'Hero dodges, then punishes': { gap: 1.45, mob: [[20, 'Mob_Attack']], hero: [[46, 'Dodge'], [66, 'Attack_Light1']], camera: 'Left side' },
};
const sim = { mode: null, move: 'Stand', fight: null, clip: null, t: 0, stop: 0, speed: 0, kick: 0, nearMiss: 0, note: '', rest: 0, resolved: new Set() };
let history = [];

function startFight(name) {
  const gap = FIGHTS[name].gap;
  Object.assign(sim, { mode: 'fight', fight: name, t: 0, stop: 0, speed: 0, kick: 0, nearMiss: 0, note: '', rest: 0 });
  sim.resolved.clear();
  hero.reset(-gap / 2, 0, EAST);
  mob.reset(gap / 2, 0, -EAST);
  hero.shake = mob.shake = 0;
  mob.root.visible = true;
  trail.length = 0;
  history = [];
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
  if (sim.move !== name || hero.now.name !== name) hero.play(name, name === 'Stand' ? {} : { phase: hero.phase });
  sim.move = name;
  sync();
}

function showClip(name, frame = 0) {
  const isMob = name.startsWith('Mob_');
  Object.assign(sim, { mode: 'clip', clip: name, stop: 0, note: '' });
  hero.reset(0, 0, EAST);
  mob.reset(0, 0, EAST);
  const actor = isMob ? mob : hero;
  hero.root.visible = !isMob;
  mob.root.visible = isMob;
  actor.layers = [{ name, frame, weight: 1 }];
  $('scrub').max = clips[name].frames;
  history = [];
  trail.length = 0;
  sync();
}

function connect(attacker, victim, { heavy, counter }) {
  const dx = victim.x - attacker.x, dz = victim.z - attacker.z, far = Math.hypot(dx, dz);
  victim.facing = Math.atan2(-dx, -dz);
  victim.turnTo = null;
  victim.play(`${victim === mob ? 'Mob_' : ''}Hit_${heavy ? 'Heavy' : 'Light'}`, { blend: 0 });
  victim.pending = { x: dx / far, z: dz / far, metres: heavy ? feel.knockback_heavy_metres : feel.knockback_light_metres, frames: heavy ? 20 : 12, at: 0 };
  victim.flash = 3;
  victim.slow = counter ? feel.counter_slowdown_frames : 0;
  victim.slowScale = feel.counter_slowdown_scale;
  sim.stop = sim.stopLength = counter ? feel.counter_hitstop_frames : heavy ? feel.hitstop_heavy_frames : feel.hitstop_light_frames;
  sim.victim = victim;
  sim.kick = feel.camera_kick_metres * (heavy ? 1.6 : 1);
  sim.kickX = dx / far; sim.kickZ = dz / far;
  sim.note = counter ? 'Punish counter' : 'Hit';
  const height = attacker === mob ? 1.5 : 1.3;
  spark.position.set(victim.x - (dx / far) * 0.2, height, victim.z - (dz / far) * 0.2);
  sparkAge = 0;
  sparkSize = counter ? 1.5 : heavy ? 1.15 : 0.8;
}

function resolve(attacker, victim) {
  const { contact } = attacker.info, layer = attacker.now;
  if (contact === undefined || layer.frame < contact || sim.resolved.has(layer)) return;
  sim.resolved.add(layer);
  const reach = attacker === hero ? 1.75 : 1.2;
  const invulnerable = victim.phaseName() === 'safe';
  const dist = Math.hypot(victim.x - attacker.x, victim.z - attacker.z);
  if (invulnerable || dist > reach) {
    attacker.branch(attacker === hero ? 'Attack_Light1_Whiff' : 'Mob_Attack_Whiff');
    sim.note = invulnerable ? 'Dodged' : 'Whiff';
    if (invulnerable) sim.nearMiss = feel.near_miss_slowdown_frames;
    return;
  }
  const counter = ['telegraph', 'startup', 'active', 'recovery'].includes(victim.phaseName());
  connect(attacker, victim, { counter, heavy: counter || $('heavy').checked });
}

function record() {
  if (sim.mode !== 'fight') return;
  const cell = sim.stop > 0 ? ['stop', 'stop'] : [hero.phaseName(), mob.phaseName()];
  history.push(cell);
  if (history.length > 150) history.shift();
}

function tick() {
  if (sparkAge < 99) sparkAge++;
  for (const f of [hero, mob]) if (f.flash > 0) f.flash--;
  sim.kick *= 0.82;
  if (sim.mode === 'move') {
    const target = MOVES[sim.move];
    sim.speed = target > sim.speed ? Math.min(target, sim.speed + 8 * TICK / 0.12) : Math.max(target, sim.speed - 8 * TICK / 0.16);
    const stride = (n) => clips[n].speed * clips[n].frames / timing.fps;
    const sprintShare = THREE.MathUtils.clamp((sim.speed - MOVES.Jog) / (MOVES.Sprint - MOVES.Jog), 0, 1);
    hero.phase = ((hero.phase ?? 0) + sim.speed * TICK / THREE.MathUtils.lerp(stride('Jog'), stride('Sprint'), sprintShare)) % 1;
    hero.push(sim.speed * TICK, 0);
    hero.tick();
  } else if (sim.mode === 'clip') {
    const actor = sim.clip.startsWith('Mob_') ? mob : hero, layer = actor.now;
    layer.frame = (layer.frame + 1) % (clips[sim.clip].frames + (clips[sim.clip].loop ? 0 : 1));
  } else {
    record();
    if (sim.stop > 0) {
      const left = sim.stop / sim.stopLength;
      sim.victim.shake = feel.victim_shake_metres * left * (sim.stop % 2 ? 1 : -1);
      if (--sim.stop === 0) { sim.victim.shake = 0; sim.victim.knock = sim.victim.pending; }
    } else {
      sim.t++;
      const plan = FIGHTS[sim.fight];
      for (const [fighter, list] of [[hero, plan.hero], [mob, plan.mob]])
        for (const [at, name] of list ?? []) if (at === sim.t) {
          const foe = fighter === hero ? mob : hero;
          fighter.turnTo = Math.atan2(foe.x - fighter.x, foe.z - fighter.z);
          fighter.play(name, { blend: name.includes('Attack') ? 0.05 : 0.03 });
        }
      hero.tick();
      mob.tick();
      resolve(hero, mob);
      if (sim.stop === 0) resolve(mob, hero);
      const last = Math.max(...[...(plan.hero ?? []), ...(plan.mob ?? [])].map(([at]) => at));
      sim.rest = sim.t > last && !hero.busy && !mob.busy ? sim.rest + 1 : 0;
      if (sim.rest === 40) stage.style.opacity = 0;
      if (sim.rest === 50) startFight(sim.fight);
    }
  }
  hero.pose();
  mob.pose();
  updateTrail(sim.mode !== 'clip' && sim.stop === 0);
}

// --- Cameras, drawing and controls --------------------------------------------------------

const CAMERAS = { Side: [0.3, 0.17, 4.9], 'Three-quarter': [0.85, 0.16, 4.9], Front: [1.3, 0.12, 4.9], Behind: [-1.4, 0.30, 4.9], 'Left side': [2.9, 0.17, 4.9] };
const focus = new THREE.Vector3(0, 0.95, 0), goal = new THREE.Vector3(), shift = new THREE.Vector3();
let cameraName = 'Side';

function aim(name) {
  const [yaw, pitch, far] = CAMERAS[name];
  cameraName = name;
  camera.position.set(Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)).multiplyScalar(far).add(focus);
  orbit.target.copy(focus);
  orbit.update();
  sync();
}

function follow(ease) {
  const lead = sim.mode === 'move' ? sim.speed * 0.045 : 0;
  goal.set(sim.mode === 'fight' ? (hero.x + mob.x) / 2 : hero.x + lead, 0.95, sim.mode === 'fight' ? (hero.z + mob.z) / 2 : hero.z);
  // Keep pace with the run exactly; ease only the lead and the fight framing.
  const travelled = new THREE.Vector3(sim.mode === 'move' ? sim.speed * TICK * ease : 0, 0, 0);
  shift.copy(goal).sub(focus).sub(travelled);
  shift.multiplyScalar(shift.length() > 3 ? 1 : 0.12 * ease).add(travelled);
  focus.add(shift);
  camera.position.add(shift);
  orbit.target.copy(focus);
  orbit.update();
}

const COLOURS = { free: '#d9d5ca', telegraph: '#e0b04a', startup: '#56a86b', active: '#cf3b38', recovery: '#3f6fb5', stun: '#8a4fa3', safe: '#ffffff', stop: '#15181d' };
const LABELS = { telegraph: 'Wind-up', startup: 'Startup', active: 'Active', recovery: 'Recovery', stun: 'Hit-stun', safe: 'Cannot be hit', stop: 'Hit-stop', free: 'Free to act' };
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
  ground.position.set(Math.round(focus.x / 4) * 4, 0, Math.round(focus.z / 4) * 4);
  sun.position.set(focus.x - 2.5, 7, focus.z + 4);
  sun.target.position.set(focus.x, 0, focus.z);
  spark.visible = sim.mode === 'fight' && sparkAge < 7;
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
  const title = sim.mode === 'move' ? `${sim.move}` : sim.mode === 'clip' ? sim.clip : sim.note || sim.fight;
  const line = sim.mode === 'move' ? `${sim.speed.toFixed(1)} m/s` : at;
  $('status').innerHTML = `<b>${title}</b>${line}`;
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
}
Object.keys(MOVES).forEach((m, i) => addButton('moves', m, `${i + 1}`, () => sim.mode === 'move' && sim.move === m, () => startMove(m)));
Object.keys(FIGHTS).forEach((f, i) => addButton('fights', f, `${i + 4}`, () => sim.mode === 'fight' && sim.fight === f, () => {
  startFight(f);
  $('heavy').checked = !!FIGHTS[f].heavy;
  aim(FIGHTS[f].camera ?? 'Side');
}));
Object.keys(CAMERAS).forEach((c) => addButton('cameras', c, '', () => cameraName === c, () => aim(c)));
orbit.addEventListener('start', () => { cameraName = ''; sync(); });

$('clip').innerHTML = '<option value="">Choose a clip to scrub</option>' + Object.keys(clips).map((c) => `<option>${c}</option>`).join('');
$('clip').onchange = (e) => { if (e.target.value) { showClip(e.target.value); setPaused(true); } };
$('scrub').oninput = (e) => {
  (sim.clip.startsWith('Mob_') ? mob : hero).now.frame = +e.target.value;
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
  ['counter_hitstop_frames', 'Hit-stop, punish', 0, 31, 1], ['counter_slowdown_frames', 'Punish slow motion', 0, 40, 1],
  ['near_miss_slowdown_frames', 'Dodge slow motion', 0, 40, 1], ['victim_shake_metres', 'Victim shake', 0, 0.1, 0.005],
  ['knockback_light_metres', 'Knockback, light', 0, 1.5, 0.05], ['knockback_heavy_metres', 'Knockback, heavy', 0, 2.5, 0.05],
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
  if (hit) hit.run();
  else if (e.key === ' ') { e.preventDefault(); setPaused(!paused); }
  else if (e.key === '.') $('step').click();
});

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
window.mockup = { camera, focus, sim, hero, mob, feel, startMove, startFight, showClip, aim, setPaused, clips, draw, step: (n = 1) => { for (let i = 0; i < n; i++) { tick(); follow(1); } draw(); } };
requestAnimationFrame(loop);
