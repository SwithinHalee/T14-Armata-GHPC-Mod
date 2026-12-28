(function () {
  "use strict";

  var D2R = Math.PI / 180;
  var DATA = window.T14_DATA;
  var PIV = DATA.pivots;

  // Convert Unity LH (x, y, z forward) -> Three.js RH (x, y, -z forward)
  function uPos(x, y, z) {
    return new THREE.Vector3(x, y, -z);
  }

  function uEuler(rx, ry, rz) {
    // Matches Unity Z-X-Y extrinsic order (yaw CW from top, pitch nose down) in RH -Z-forward space
    return new THREE.Euler(-rx * D2R, -ry * D2R, -rz * D2R, "YXZ");
  }

  function fmtVec(arr) {
    return "(" + arr[0].toFixed(2) + ", " + arr[1].toFixed(2) + ", " + arr[2].toFixed(2) + ") m";
  }

  // UI refs
  var canvasHost = document.getElementById("canvasHost");
  var loadingOverlay = document.getElementById("loadingOverlay");
  var loadingTitle = document.getElementById("loadingTitle");
  var loadingFill = document.getElementById("loadingFill");
  var loadingSub = document.getElementById("loadingSub");
  var errorBanner = document.getElementById("errorBanner");
  var errorMessage = document.getElementById("errorMessage");
  var appShell = document.getElementById("app");
  var togglePanelBtn = document.getElementById("togglePanelBtn");
  var partListEl = document.getElementById("partList");
  var partSearchEl = document.getElementById("partSearch");
  var partFilterEl = document.getElementById("partFilter");
  var selectedCard = document.getElementById("selectedCard");
  var selDot = document.getElementById("selDot");
  var selName = document.getElementById("selName");
  var selDetails = document.getElementById("selDetails");
  var closeSelBtn = document.getElementById("closeSelBtn");

  // Guard Three.js loaded
  if (!window.THREE || !window.THREE.OrbitControls) {
    showError("Library Three.js lokal gagal dimuat dari ./vendor/.");
    return;
  }

  // Renderer, scene, camera, controls
  var renderer = new THREE.WebGLRenderer({ antialias: true, alpha: false, powerPreference: "high-performance" });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
  renderer.outputEncoding = THREE.sRGBEncoding;
  renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.toneMappingExposure = 1.65;
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFSoftShadowMap;
  canvasHost.appendChild(renderer.domElement);

  var scene = new THREE.Scene();
  scene.background = new THREE.Color(0x141b22);
  scene.fog = new THREE.FogExp2(0x141b22, 0.018);

  // Offline procedural softbox environment map so PBR metalness & armor bevels never reflect pure black
  (function buildStudioEnv() {
    var envScene = new THREE.Scene();
    envScene.background = new THREE.Color(0x3a434f);

    var skyPanel = new THREE.Mesh(
      new THREE.PlaneGeometry(36, 36),
      new THREE.MeshBasicMaterial({ color: 0xf4f7fc, side: THREE.DoubleSide })
    );
    skyPanel.position.set(0, 14, 0);
    skyPanel.rotation.x = Math.PI / 2;
    envScene.add(skyPanel);

    var frontStrip = new THREE.Mesh(
      new THREE.PlaneGeometry(28, 12),
      new THREE.MeshBasicMaterial({ color: 0xfff5e6, side: THREE.DoubleSide })
    );
    frontStrip.position.set(8, 7, -15);
    frontStrip.lookAt(0, 0, 0);
    envScene.add(frontStrip);

    var leftStrip = new THREE.Mesh(
      new THREE.PlaneGeometry(24, 10),
      new THREE.MeshBasicMaterial({ color: 0xd8e8fa, side: THREE.DoubleSide })
    );
    leftStrip.position.set(-15, 6, -4);
    leftStrip.lookAt(0, 0, 0);
    envScene.add(leftStrip);

    var rearStrip = new THREE.Mesh(
      new THREE.PlaneGeometry(26, 10),
      new THREE.MeshBasicMaterial({ color: 0xc5daf2, side: THREE.DoubleSide })
    );
    rearStrip.position.set(0, 8, 16);
    rearStrip.lookAt(0, 0, 0);
    envScene.add(rearStrip);

    var groundBounce = new THREE.Mesh(
      new THREE.PlaneGeometry(40, 40),
      new THREE.MeshBasicMaterial({ color: 0x5c6672, side: THREE.DoubleSide })
    );
    groundBounce.position.set(0, -10, 0);
    groundBounce.rotation.x = -Math.PI / 2;
    envScene.add(groundBounce);

    var pmrem = new THREE.PMREMGenerator(renderer);
    pmrem.compileEquirectangularShader();
    scene.environment = pmrem.fromScene(envScene, 0.04).texture;
    pmrem.dispose();
  })();

  var camera = new THREE.PerspectiveCamera(40, 1, 0.1, 160);
  var controls = new THREE.OrbitControls(camera, renderer.domElement);
  controls.enableDamping = true;
  controls.dampingFactor = 0.07;
  controls.minDistance = 2.0;
  controls.maxDistance = 30.0;
  controls.maxPolarAngle = Math.PI * 0.495;

  // Bright multi-directional studio lighting aligned with tank front (-Z in Three.js)
  var hemiLight = new THREE.HemisphereLight(0xf2f6ff, 0x7d8896, 1.75);
  scene.add(hemiLight);

  var keyLight = new THREE.DirectionalLight(0xfff8ec, 2.55);
  keyLight.position.set(9, 13, -10);
  keyLight.castShadow = true;
  keyLight.shadow.mapSize.set(2048, 2048);
  keyLight.shadow.camera.near = 2;
  keyLight.shadow.camera.far = 40;
  keyLight.shadow.camera.left = -8;
  keyLight.shadow.camera.right = 8;
  keyLight.shadow.camera.top = 8;
  keyLight.shadow.camera.bottom = -8;
  keyLight.shadow.bias = -0.0005;
  scene.add(keyLight);

  var fillLight = new THREE.DirectionalLight(0xeaf2fb, 1.45);
  fillLight.position.set(-10, 9, -9);
  scene.add(fillLight);

  var rimLight = new THREE.DirectionalLight(0xd6e6ff, 1.2);
  rimLight.position.set(-8, 10, 11);
  scene.add(rimLight);

  var backFill = new THREE.DirectionalLight(0xe3ebf5, 0.95);
  backFill.position.set(9, 6, 10);
  scene.add(backFill);

  // Subtle floor disc & grid helper
  var floorGeo = new THREE.CircleGeometry(28, 64);
  var floorMat = new THREE.MeshStandardMaterial({ color: 0x141b22, roughness: 0.98, metalness: 0.02, envMapIntensity: 0.15 });
  var floorMesh = new THREE.Mesh(floorGeo, floorMat);
  floorMesh.rotation.x = -Math.PI / 2;
  floorMesh.receiveShadow = true;
  scene.add(floorMesh);

  var helpersGroup = new THREE.Group();
  var grid = new THREE.GridHelper(24, 24, 0x3b4b5c, 0x26323e);
  grid.position.y = 0.004;
  helpersGroup.add(grid);

  // Forward direction arrow along Three.js -Z (Unity +Z)
  var fwdArrow = new THREE.ArrowHelper(new THREE.Vector3(0, 0, -1), new THREE.Vector3(0, 0.03, 0), 5.6, 0x38c172, 0.45, 0.25);
  helpersGroup.add(fwdArrow);
  var rightArrow = new THREE.ArrowHelper(new THREE.Vector3(1, 0, 0), new THREE.Vector3(0, 0.03, 0), 2.8, 0xef4444, 0.3, 0.18);
  helpersGroup.add(rightArrow);
  var upArrow = new THREE.ArrowHelper(new THREE.Vector3(0, 1, 0), new THREE.Vector3(0, 0.03, 0), 2.8, 0x60a5fa, 0.3, 0.18);
  helpersGroup.add(upArrow);
  scene.add(helpersGroup);

  // Hierarchy matching GHPC T-14 Rig exactly
  var tankRoot = new THREE.Group();
  scene.add(tankRoot);

  var hullAnchor = new THREE.Group();
  tankRoot.add(hullAnchor);

  var turretAnchor = new THREE.Group();
  turretAnchor.position.copy(uPos(0, PIV.turretRingY, 0));
  hullAnchor.add(turretAnchor);

  var gunAnchor = new THREE.Group();
  gunAnchor.position.copy(uPos(0, PIV.gunLocalY, PIV.gunLocalZ));
  turretAnchor.add(gunAnchor);

  var rwsYawPivot = new THREE.Group();
  rwsYawPivot.position.copy(uPos(PIV.rwsRigLocal[0], PIV.rwsRigLocal[1], PIV.rwsRigLocal[2]));
  turretAnchor.add(rwsYawPivot);

  var rwsPitchPivot = new THREE.Group();
  rwsYawPivot.add(rwsPitchPivot);

  var rwsGunPitchPivot = new THREE.Group();
  rwsGunPitchPivot.position.copy(uPos(PIV.rwsGunPivotInRig[0], PIV.rwsGunPivotInRig[1], PIV.rwsGunPivotInRig[2]));
  rwsYawPivot.add(rwsGunPitchPivot);

  // Layer groups
  var hullMeshGroup = new THREE.Group();
  hullAnchor.add(hullMeshGroup);
  var turretMeshGroup = new THREE.Group();
  turretAnchor.add(turretMeshGroup);
  var gunMeshGroup = new THREE.Group();
  gunAnchor.add(gunMeshGroup);

  var xrayGroups = { hull: new THREE.Group(), turret: new THREE.Group(), gun: new THREE.Group() };
  hullAnchor.add(xrayGroups.hull);
  turretAnchor.add(xrayGroups.turret);
  gunAnchor.add(xrayGroups.gun);

  var armorGroups = { hull: new THREE.Group(), turret: new THREE.Group(), gun: new THREE.Group() };
  hullAnchor.add(armorGroups.hull);
  turretAnchor.add(armorGroups.turret);
  gunAnchor.add(armorGroups.gun);

  var crewGroup = new THREE.Group();
  hullAnchor.add(crewGroup);

  var markerGroups = {
    hull: new THREE.Group(),
    turret: new THREE.Group(),
    gun: new THREE.Group(),
    rwsPitch: new THREE.Group(),
    rwsGunPitch: new THREE.Group()
  };
  hullAnchor.add(markerGroups.hull);
  turretAnchor.add(markerGroups.turret);
  gunAnchor.add(markerGroups.gun);
  rwsPitchPivot.add(markerGroups.rwsPitch);
  rwsGunPitchPivot.add(markerGroups.rwsGunPitch);

  // Keep references for shell ghosting, selection highlighting, and UI list
  var shellRecords = []; // { mesh, normalMats, ghostMats }
  var crwsShellMeshes = [];
  var crwsXrayMeshes = [];
  var wheelAnimList = []; // { pivot, radius }
  var trackAnimTex = null;
  var driveSpeedMs = 0;
  var WHEEL_DEFS = [
    { name: "RW_L0", x0: -1.55, x1: -1.07, cy: 0.393, cz:  2.520, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_L1", x0: -1.55, x1: -1.07, cy: 0.393, cz:  1.630, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_L2", x0: -1.55, x1: -1.07, cy: 0.393, cz:  0.757, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_L3", x0: -1.55, x1: -1.07, cy: 0.393, cz:  0.004, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_L4", x0: -1.55, x1: -1.07, cy: 0.393, cz: -0.755, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_L5", x0: -1.55, x1: -1.07, cy: 0.393, cz: -1.514, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_L6", x0: -1.55, x1: -1.07, cy: 0.393, cz: -2.284, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_R0", x0:  1.09, x1:  1.57, cy: 0.392, cz:  2.520, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_R1", x0:  1.09, x1:  1.57, cy: 0.392, cz:  1.629, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_R2", x0:  1.09, x1:  1.57, cy: 0.392, cz:  0.756, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_R3", x0:  1.09, x1:  1.57, cy: 0.392, cz:  0.003, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_R4", x0:  1.09, x1:  1.57, cy: 0.392, cz: -0.756, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_R5", x0:  1.09, x1:  1.57, cy: 0.392, cz: -1.514, maxR: 0.355, spinR: 0.3285 },
    { name: "RW_R6", x0:  1.09, x1:  1.57, cy: 0.392, cz: -2.285, maxR: 0.355, spinR: 0.3285 },
    { name: "IDL_L", x0: -1.54, x1: -1.15, cy: 0.888, cz:  3.395, maxR: 0.305, spinR: 0.278 },
    { name: "IDL_R", x0:  1.17, x1:  1.56, cy: 0.889, cz:  3.395, maxR: 0.305, spinR: 0.278 },
    { name: "SPR_L", x0: -1.63, x1: -0.96, cy: 0.873, cz: -3.264, maxR: 0.385, spinR: 0.325 },
    { name: "SPR_R", x0:  0.97, x1:  1.65, cy: 0.873, cz: -3.264, maxR: 0.385, spinR: 0.325 }
  ];
  var ghostMat = new THREE.MeshStandardMaterial({
    color: 0x526478,
    metalness: 0.05,
    roughness: 0.55,
    envMapIntensity: 0.22,
    transparent: true,
    opacity: 0.16,
    depthWrite: false,
    side: THREE.DoubleSide
  });

  var inspectables = []; // { id, category, frame, name, color, mesh, infoRows, buttonEl, baseColor, baseOpacity, baseEmissive }
  var pickableMeshes = [];
  var selectedRecord = null;
  var shellMode = "ghost";
  var autoRotateTurret = false;
  var lastTime = performance.now();

  // Helper: create solid + edge wireframe box or cylinder matching Unity scale
  function makeEdgeLines(geo, colorHex, opacity) {
    var edges = new THREE.EdgesGeometry(geo);
    var mat = new THREE.LineBasicMaterial({ color: colorHex, transparent: true, opacity: opacity });
    return new THREE.LineSegments(edges, mat);
  }

  function registerInspectable(rec) {
    inspectables.push(rec);
    if (rec.mesh) {
      rec.mesh.userData.inspectRec = rec;
      pickableMeshes.push(rec.mesh);
    }
  }

  // 1. Build 32 exact X-Ray Interior Modules
  DATA.xrayModules.forEach(function (mod) {
    var geo;
    if (mod.shape === "cylinder") {
      // Unity primitive Cylinder is radius 0.5, height 2.0 -> scale (d, h/2, d) gives radius d/2, height h
      geo = new THREE.CylinderGeometry(mod.size[0] * 0.5, mod.size[2] * 0.5, mod.size[1] * 2.0, 24);
    } else {
      geo = new THREE.BoxGeometry(mod.size[0], mod.size[1], mod.size[2]);
    }
    var hex = DATA.xrayColors[mod.mat] || "#94a3b8";
    var color = new THREE.Color(hex);
    var mat = new THREE.MeshStandardMaterial({
      color: color.clone().multiplyScalar(0.68),
      emissive: color.clone().multiplyScalar(0.11),
      metalness: 0.1,
      roughness: 0.65,
      envMapIntensity: 0.1,
      transparent: true,
      opacity: 0.88
    });
    var mesh = new THREE.Mesh(geo, mat);
    if (mod.id === "T14_Xray_CITV_RWS_Pod") {
      mesh.position.copy(uPos(mod.pos[0] - PIV.rwsRigLocal[0], mod.pos[1] - PIV.rwsRigLocal[1], mod.pos[2] - PIV.rwsRigLocal[2]));
      mesh.rotation.copy(uEuler(mod.euler[0], mod.euler[1], mod.euler[2]));
      mesh.add(makeEdgeLines(geo, 0xffffff, 0.32));
      rwsYawPivot.add(mesh);
      crwsXrayMeshes.push(mesh);
    } else if (mod.id === "T14_Xray_KordRWS") {
      mesh.position.copy(uPos(
        mod.pos[0] - (PIV.rwsRigLocal[0] + PIV.rwsGunPivotInRig[0]),
        mod.pos[1] - (PIV.rwsRigLocal[1] + PIV.rwsGunPivotInRig[1]),
        mod.pos[2] - (PIV.rwsRigLocal[2] + PIV.rwsGunPivotInRig[2])
      ));
      mesh.rotation.copy(uEuler(mod.euler[0], mod.euler[1], mod.euler[2]));
      mesh.add(makeEdgeLines(geo, 0xffffff, 0.32));
      rwsGunPitchPivot.add(mesh);
      crwsXrayMeshes.push(mesh);
    } else {
      mesh.position.copy(uPos(mod.pos[0], mod.pos[1], mod.pos[2]));
      mesh.rotation.copy(uEuler(mod.euler[0], mod.euler[1], mod.euler[2]));
      mesh.add(makeEdgeLines(geo, 0xffffff, 0.32));
      xrayGroups[mod.frame].add(mesh);
    }

    registerInspectable({
      id: mod.id,
      category: "xray",
      frame: mod.frame,
      name: mod.name,
      color: hex,
      mesh: mesh,
      baseColor: mat.color.clone(),
      baseOpacity: mat.opacity,
      baseEmissive: mat.emissive.clone(),
      infoRows: [
        ["Kategori", "Interior X-Ray"],
        ["Frame", mod.frame],
        ["Unity ID", mod.id],
        ["Posisi", fmtVec(mod.pos)],
        ["Ukuran", fmtVec(mod.size)],
        ["Euler", "(" + mod.euler.join(", ") + ") deg"],
        ["Catatan", mod.note]
      ]
    });
  });

  // 2. Build 32 exact Armor & Malachit ERA Hitboxes (default hidden to keep internals super crisp)
  DATA.armorPlates.forEach(function (pl, idx) {
    var geo;
    var isWedge = Array.isArray(pl.wedgeYZ) && pl.wedgeYZ.length === 3;
    if (isWedge) {
      var hx = pl.size[0] * 0.5;
      var cx = pl.pos[0], cy = pl.pos[1], cz = pl.pos[2];
      var p0 = pl.wedgeYZ[0], p1 = pl.wedgeYZ[1], p2 = pl.wedgeYZ[2];
      // Build local RH vertices relative to (cx, cy, -cz) so click/pivot/outline work identically
      var v = [
        -hx, p0[1] - cy, -(p0[0] - cz),
        -hx, p1[1] - cy, -(p1[0] - cz),
        -hx, p2[1] - cy, -(p2[0] - cz),
         hx, p0[1] - cy, -(p0[0] - cz),
         hx, p1[1] - cy, -(p1[0] - cz),
         hx, p2[1] - cy, -(p2[0] - cz)
      ];
      var inds = [
        0, 2, 1,  3, 4, 5,
        0, 4, 3,  0, 1, 4,
        1, 5, 4,  1, 2, 5,
        2, 3, 5,  2, 0, 3
      ];
      geo = new THREE.BufferGeometry();
      geo.setAttribute("position", new THREE.Float32BufferAttribute(v, 3));
      geo.setIndex(inds);
      geo.computeVertexNormals();
    } else {
      geo = new THREE.BoxGeometry(pl.size[0], pl.size[1], pl.size[2]);
    }
    var hex = DATA.armorColors[pl.kind] || "#94a3b8";
    var color = new THREE.Color(hex);
    var mat = new THREE.MeshStandardMaterial({
      color: color,
      emissive: color.clone().multiplyScalar(0.08),
      metalness: 0.15,
      roughness: 0.6,
      transparent: true,
      opacity: pl.kind === "era" ? 0.36 : (pl.kind === "slat" ? 0.32 : 0.24),
      depthWrite: false,
      side: isWedge ? THREE.DoubleSide : THREE.FrontSide
    });
    var mesh = new THREE.Mesh(geo, mat);
    mesh.position.copy(uPos(pl.pos[0], pl.pos[1], pl.pos[2]));
    mesh.rotation.copy(uEuler(pl.euler[0], pl.euler[1], pl.euler[2]));
    mesh.add(makeEdgeLines(geo, color.getHex(), 0.72));
    armorGroups[pl.frame].add(mesh);

    registerInspectable({
      id: "armor_" + idx,
      category: "armor",
      frame: pl.frame,
      name: pl.name,
      color: hex,
      mesh: mesh,
      baseColor: mat.color.clone(),
      baseOpacity: mat.opacity,
      baseEmissive: mat.emissive.clone(),
      infoRows: [
        ["Kategori", "Armor / " + pl.kind.toUpperCase()],
        ["Frame", pl.frame],
        ["KE / CE RHA", pl.ke + " mm / " + pl.ce + " mm"],
        ["Posisi", fmtVec(pl.pos)],
        ["Ukuran", fmtVec(pl.size)],
        ["Euler", "(" + pl.euler.join(", ") + ") deg"]
      ]
    });
  });
  Object.keys(armorGroups).forEach(function (k) { armorGroups[k].visible = false; });

  // 3. Build 3 Crew Capsule Members using EXACT bounds from Latest.log
  DATA.crewMembers.forEach(function (cm, idx) {
    var w = cm.max[0] - cm.min[0];
    var h = cm.max[1] - cm.min[1];
    var d = cm.max[2] - cm.min[2];
    var cx = 0.5 * (cm.min[0] + cm.max[0]);
    var cy = 0.5 * (cm.min[1] + cm.max[1]);
    var cz = 0.5 * (cm.min[2] + cm.max[2]);

    // Exact bounding box wireframe (so user can verify side hull clearance)
    var boxGeo = new THREE.BoxGeometry(w, h, d);
    var color = new THREE.Color(cm.color);
    var boxMat = new THREE.MeshStandardMaterial({
      color: color,
      emissive: color.clone().multiplyScalar(0.28),
      transparent: true,
      opacity: 0.24,
      depthWrite: false
    });
    var boxMesh = new THREE.Mesh(boxGeo, boxMat);
    boxMesh.position.copy(uPos(cx, cy, cz));
    boxMesh.add(makeEdgeLines(boxGeo, color.getHex(), 0.85));

    // Simple seated crew figure centered at target seat (head + torso)
    var figMat = new THREE.MeshStandardMaterial({
      color: color,
      emissive: color.clone().multiplyScalar(0.45),
      roughness: 0.4,
      metalness: 0.1
    });
    var torso = new THREE.Mesh(new THREE.CylinderGeometry(0.18, 0.20, 0.62, 16), figMat);
    torso.position.copy(uPos(cm.target[0] - cx, 1.04 - cy, cm.target[2] - cz));
    boxMesh.add(torso);
    var head = new THREE.Mesh(new THREE.SphereGeometry(0.145, 16, 12), figMat);
    head.position.copy(uPos(cm.target[0] - cx, 1.44 - cy, cm.target[2] - cz));
    boxMesh.add(head);

    crewGroup.add(boxMesh);

    registerInspectable({
      id: "crew_" + idx,
      category: "crew",
      frame: "hull",
      name: cm.name,
      color: cm.color,
      mesh: boxMesh,
      baseColor: boxMat.color.clone(),
      baseOpacity: boxMat.opacity,
      baseEmissive: boxMat.emissive.clone(),
      infoRows: [
        ["Kategori", "Kru Kapsul Depan"],
        ["Target Seat", fmtVec(cm.target)],
        ["Bounds X", "[" + cm.min[0].toFixed(2) + ", " + cm.max[0].toFixed(2) + "] m"],
        ["Bounds Y", "[" + cm.min[1].toFixed(2) + ", " + cm.max[1].toFixed(2) + "] m"],
        ["Bounds Z", "[" + cm.min[2].toFixed(2) + ", " + cm.max[2].toFixed(2) + "] m"],
        ["Catatan", cm.note]
      ]
    });
  });

  // 4. Build Weapon Muzzles, Optics & Afghanit 115-deg Coverage Arc
  DATA.markers.forEach(function (mk, idx) {
    var col = new THREE.Color(mk.color);
    var sphereGeo = new THREE.SphereGeometry(0.085, 16, 12);
    var mat = new THREE.MeshStandardMaterial({
      color: col,
      emissive: col.clone().multiplyScalar(0.65),
      roughness: 0.25,
      metalness: 0.2
    });
    var sphere = new THREE.Mesh(sphereGeo, mat);
    sphere.position.copy(uPos(mk.pos[0], mk.pos[1], mk.pos[2]));

    var ray = new THREE.ArrowHelper(new THREE.Vector3(0, 0, -1), new THREE.Vector3(0, 0, 0), mk.rayLen, col.getHex(), 0.22, 0.11);
    sphere.add(ray);
    markerGroups[mk.frame].add(sphere);

    registerInspectable({
      id: "marker_" + idx,
      category: "marker",
      frame: mk.frame,
      name: mk.name,
      color: mk.color,
      mesh: sphere,
      baseColor: mat.color.clone(),
      baseOpacity: 1.0,
      baseEmissive: mat.emissive.clone(),
      infoRows: [
        ["Kategori", "Muzzle / Optik"],
        ["Frame", mk.frame],
        ["Posisi Lokal", fmtVec(mk.pos)],
        ["Catatan", mk.note]
      ]
    });
  });

  // Afghanit APS 115-deg forward horizontal sector arc around turret
  var arcPts = [];
  var arcR = 2.65;
  var halfRad = PIV.afghanitArcHalfDeg * D2R;
  var segs = 48;
  arcPts.push(new THREE.Vector3(0, 0.36, 0));
  for (var ai = 0; ai <= segs; ai++) {
    var ang = -halfRad + (ai / segs) * halfRad * 2;
    arcPts.push(new THREE.Vector3(Math.sin(ang) * arcR, 0.36, -Math.cos(ang) * arcR));
  }
  arcPts.push(new THREE.Vector3(0, 0.36, 0));
  var arcLineGeo = new THREE.BufferGeometry().setFromPoints(arcPts);
  var arcLine = new THREE.Line(arcLineGeo, new THREE.LineBasicMaterial({ color: 0x29eb6b, transparent: true, opacity: 0.72 }));
  markerGroups.turret.add(arcLine);

  // RWS slim barrel axis marker aligned to the straightened 12.7mm Kord barrel tip inside rwsGunPitchPivot
  var rwsBoxGeo = new THREE.BoxGeometry(0.045, 0.045, 0.44);
  var rwsVisualMat = new THREE.MeshStandardMaterial({ color: 0x1e293b, metalness: 0.25, roughness: 0.65, transparent: true, opacity: 0.50 });
  var rwsGunVis = new THREE.Mesh(rwsBoxGeo, rwsVisualMat);
  rwsGunVis.position.copy(uPos(0, 0, PIV.rwsMuzzleInGunPivot[2] - 0.22));
  markerGroups.rwsGunPitch.add(rwsGunVis);

  // Build searchable component list UI
  function renderPartList() {
    var q = (partSearchEl.value || "").trim().toLowerCase();
    var cat = partFilterEl.value;
    partListEl.innerHTML = "";
    var shown = 0;

    inspectables.forEach(function (rec) {
      if (cat !== "all" && rec.category !== cat) return;
      if (q && rec.name.toLowerCase().indexOf(q) < 0 && rec.id.toLowerCase().indexOf(q) < 0 && rec.frame.toLowerCase().indexOf(q) < 0) return;
      var li = document.createElement("li");
      var btn = document.createElement("button");
      btn.type = "button";
      btn.className = "part-btn" + (selectedRecord === rec ? " is-selected" : "");
      btn.innerHTML = '<span class="swatch" style="background:' + rec.color + '"></span>' +
        '<span class="part-name"></span>' +
        '<span class="part-frame">' + rec.frame + '</span>';
      btn.querySelector(".part-name").textContent = rec.name;
      btn.addEventListener("click", function () {
        selectComponent(rec, true);
      });
      li.appendChild(btn);
      partListEl.appendChild(li);
      rec.buttonEl = btn;
      shown++;
    });

    if (shown === 0) {
      var empty = document.createElement("li");
      empty.className = "part-empty";
      empty.textContent = "Tidak ada komponen yang cocok.";
      partListEl.appendChild(empty);
    }
  }

  function clearSelection() {
    if (selectedRecord && selectedRecord.mesh && selectedRecord.mesh.material) {
      var m = selectedRecord.mesh.material;
      m.color.copy(selectedRecord.baseColor);
      m.opacity = selectedRecord.baseOpacity;
      if (m.emissive && selectedRecord.baseEmissive) m.emissive.copy(selectedRecord.baseEmissive);
    }
    selectedRecord = null;
    selectedCard.hidden = true;
    renderPartList();
  }

  function selectComponent(rec, ensureVisible) {
    if (selectedRecord === rec) {
      clearSelection();
      return;
    }
    if (selectedRecord && selectedRecord.mesh && selectedRecord.mesh.material) {
      var pm = selectedRecord.mesh.material;
      pm.color.copy(selectedRecord.baseColor);
      pm.opacity = selectedRecord.baseOpacity;
      if (pm.emissive && selectedRecord.baseEmissive) pm.emissive.copy(selectedRecord.baseEmissive);
    }
    selectedRecord = rec;

    if (ensureVisible) {
      if (rec.category === "armor") {
        document.getElementById("chkArmor").checked = true;
        applyLayerVisibility();
      } else if (rec.category === "xray") {
        document.getElementById("chkXray").checked = true;
        applyLayerVisibility();
      } else if (rec.category === "crew") {
        document.getElementById("chkCrew").checked = true;
        applyLayerVisibility();
      } else if (rec.category === "marker") {
        document.getElementById("chkWeapons").checked = true;
        applyLayerVisibility();
      }
    }

    if (rec.mesh && rec.mesh.material) {
      var sm = rec.mesh.material;
      sm.opacity = Math.max(rec.baseOpacity, 0.78);
      if (sm.emissive) sm.emissive.set(0x38c172);
    }

    selDot.style.background = rec.color;
    selName.textContent = rec.name;
    selDetails.innerHTML = "";
    rec.infoRows.forEach(function (pair) {
      var dt = document.createElement("dt");
      dt.textContent = pair[0];
      var dd = document.createElement("dd");
      dd.textContent = pair[1];
      selDetails.appendChild(dt);
      selDetails.appendChild(dd);
    });
    selectedCard.hidden = false;
    renderPartList();
  }

  // Binary .t14mesh parser (matches T14Armata.cs LoadMeshFile 1:1)
  function parseT14Mesh(arrayBuffer, meshName, textures) {
    var dv = new DataView(arrayBuffer);
    var magic = String.fromCharCode(dv.getUint8(0), dv.getUint8(1), dv.getUint8(2), dv.getUint8(3));
    if (magic !== "T14M") {
      throw new Error("Header mesh tidak valid pada " + meshName + ": " + magic);
    }
    var off = 4;
    var version = dv.getInt32(off, true); off += 4;
    var subCount = dv.getInt32(off, true); off += 4;

    var grp = new THREE.Group();
    grp.name = meshName;
    var totalTris = 0;

    for (var s = 0; s < subCount; s++) {
      var texIdx = dv.getInt32(off, true); off += 4;
      var r = dv.getFloat32(off, true); off += 4;
      var g = dv.getFloat32(off, true); off += 4;
      var b = dv.getFloat32(off, true); off += 4;
      var a = dv.getFloat32(off, true); off += 4;
      var metallic = dv.getFloat32(off, true); off += 4;
      var smoothness = dv.getFloat32(off, true); off += 4;

      var vCount = dv.getInt32(off, true); off += 4;
      var pos = new Float32Array(vCount * 3);
      var norm = new Float32Array(vCount * 3);
      var uv = new Float32Array(vCount * 2);

      for (var i = 0; i < vCount; i++) {
        pos[i * 3] = dv.getFloat32(off, true); off += 4;
        pos[i * 3 + 1] = dv.getFloat32(off, true); off += 4;
        pos[i * 3 + 2] = -dv.getFloat32(off, true); off += 4; // Unity +Z fwd -> Three.js -Z fwd
      }
      for (var j = 0; j < vCount; j++) {
        norm[j * 3] = dv.getFloat32(off, true); off += 4;
        norm[j * 3 + 1] = dv.getFloat32(off, true); off += 4;
        norm[j * 3 + 2] = -dv.getFloat32(off, true); off += 4;
      }
      for (var k = 0; k < vCount; k++) {
        uv[k * 2] = dv.getFloat32(off, true); off += 4;
        uv[k * 2 + 1] = dv.getFloat32(off, true); off += 4;
      }

      var iCount = dv.getInt32(off, true); off += 4;
      var inds = new Uint32Array(iCount);
      for (var ii = 0; ii < iCount; ii++) {
        inds[ii] = dv.getInt32(off, true); off += 4;
      }
      totalTris += Math.floor(iCount / 3);

      var geo = new THREE.BufferGeometry();
      geo.setAttribute("position", new THREE.BufferAttribute(pos, 3));
      geo.setAttribute("normal", new THREE.BufferAttribute(norm, 3));
      geo.setAttribute("uv", new THREE.BufferAttribute(uv, 2));
      geo.setIndex(new THREE.BufferAttribute(inds, 1));
      geo.computeBoundingSphere();

      var tex = (texIdx >= 0 && texIdx < textures.length) ? textures[texIdx] : null;
      var matOpts = {
        color: new THREE.Color(r * 1.45, g * 1.45, b * 1.45),
        map: tex || null,
        emissive: tex ? new THREE.Color(0.85, 0.88, 0.80) : new THREE.Color(0.08, 0.09, 0.08),
        emissiveMap: tex || null,
        emissiveIntensity: tex ? 0.42 : 0.25,
        metalness: Math.min(metallic, 0.25),
        roughness: Math.max(0.28, 1.0 - smoothness),
        side: THREE.DoubleSide
      };
      // Tracks (tex_7.png): cutout transparency removes cyan/white gaps between track links cleanly!
      if (texIdx === 7 && tex) {
        matOpts.alphaTest = 0.45;
        trackAnimTex = tex;
      }
      var normalMat = new THREE.MeshStandardMaterial(matOpts);

      // Split hull submesh 6 into 18 independently spinning roadwheels, idlers & sprockets (exact 1:1 parity with T14Armata.cs!)
      if (meshName === "Hull" && s === 6) {
        var staticTris = [];
        var wTris = WHEEL_DEFS.map(function () { return []; });
        for (var ti = 0; ti < inds.length; ti += 3) {
          var a0 = inds[ti], a1 = inds[ti + 1], a2 = inds[ti + 2];
          var hitW = -1;
          for (var wi = 0; wi < WHEEL_DEFS.length; wi++) {
            var wd = WHEEL_DEFS[wi];
            var x0 = pos[a0 * 3], y0 = pos[a0 * 3 + 1], uz0 = -pos[a0 * 3 + 2];
            var x1 = pos[a1 * 3], y1 = pos[a1 * 3 + 1], uz1 = -pos[a1 * 3 + 2];
            var x2 = pos[a2 * 3], y2 = pos[a2 * 3 + 1], uz2 = -pos[a2 * 3 + 2];
            if (x0 < wd.x0 || x0 > wd.x1 || x1 < wd.x0 || x1 > wd.x1 || x2 < wd.x0 || x2 > wd.x1) continue;
            var r2 = wd.maxR * wd.maxR;
            var d0 = (y0 - wd.cy) * (y0 - wd.cy) + (uz0 - wd.cz) * (uz0 - wd.cz);
            var d1 = (y1 - wd.cy) * (y1 - wd.cy) + (uz1 - wd.cz) * (uz1 - wd.cz);
            var d2 = (y2 - wd.cy) * (y2 - wd.cy) + (uz2 - wd.cz) * (uz2 - wd.cz);
            if (d0 <= r2 && d1 <= r2 && d2 <= r2) { hitW = wi; break; }
          }
          if (hitW >= 0) wTris[hitW].push(a0, a1, a2);
          else staticTris.push(a0, a1, a2);
        }

        function buildSplitGeo(triList, px, py, pz) {
          var rmap = Object.create(null);
          var op = [], on = [], ou = [], oi = [];
          for (var m = 0; m < triList.length; m++) {
            var oldI = triList[m];
            var ni = rmap[oldI];
            if (ni === undefined) {
              ni = op.length / 3;
              rmap[oldI] = ni;
              op.push(pos[oldI * 3] - px, pos[oldI * 3 + 1] - py, pos[oldI * 3 + 2] - pz);
              on.push(norm[oldI * 3], norm[oldI * 3 + 1], norm[oldI * 3 + 2]);
              ou.push(uv[oldI * 2], uv[oldI * 2 + 1]);
            }
            oi.push(ni);
          }
          var sg = new THREE.BufferGeometry();
          sg.setAttribute("position", new THREE.BufferAttribute(new Float32Array(op), 3));
          sg.setAttribute("normal", new THREE.BufferAttribute(new Float32Array(on), 3));
          sg.setAttribute("uv", new THREE.BufferAttribute(new Float32Array(ou), 2));
          sg.setIndex(new THREE.BufferAttribute(new Uint32Array(oi), 1));
          sg.computeBoundingSphere();
          return sg;
        }

        var staticMesh = new THREE.Mesh(buildSplitGeo(staticTris, 0, 0, 0), normalMat);
        staticMesh.castShadow = true;
        staticMesh.receiveShadow = true;
        staticMesh.name = meshName + "_sub" + s + "_static";
        grp.add(staticMesh);
        shellRecords.push({ mesh: staticMesh, normalMat: normalMat, ghostMat: ghostMat });

        WHEEL_DEFS.forEach(function (wd, idx) {
          if (wTris[idx].length === 0) return;
          var px = 0.5 * (wd.x0 + wd.x1), py = wd.cy, pz = -wd.cz;
          var wm = new THREE.Mesh(buildSplitGeo(wTris[idx], px, py, pz), normalMat);
          wm.position.set(px, py, pz);
          wm.castShadow = true;
          wm.receiveShadow = true;
          wm.name = "Wheel_" + wd.name;
          grp.add(wm);
          shellRecords.push({ mesh: wm, normalMat: normalMat, ghostMat: ghostMat });
          wheelAnimList.push({ pivot: wm, radius: wd.spinR });
        });
      } else if (meshName === "Turret" && (s === 0 || s === 2)) {
        // Split rotating CRWS 3D model + un-skew the -21.62 deg pre-posed Kord mount/barrel around CITV axis (0.395, -1.152) (1:1 parity with T14Armata.cs v1.5.9!)
        var tStaticTris = [];
        var candTris = [];
        for (var ci = 0; ci < inds.length; ci += 3) {
          var b0 = inds[ci], b1 = inds[ci + 1], b2 = inds[ci + 2];
          var cx0 = pos[b0 * 3], cy0 = pos[b0 * 3 + 1], cu0 = -pos[b0 * 3 + 2];
          var cx1 = pos[b1 * 3], cy1 = pos[b1 * 3 + 1], cu1 = -pos[b1 * 3 + 2];
          var cx2 = pos[b2 * 3], cy2 = pos[b2 * 3 + 1], cu2 = -pos[b2 * 3 + 2];
          var inCrws =
            cx0 >= -0.03 && cx0 <= 0.76 && cy0 >= 1.09 && cy0 <= 1.59 && cu0 >= -1.82 && cu0 <= -0.93 &&
            cx1 >= -0.03 && cx1 <= 0.76 && cy1 >= 1.09 && cy1 <= 1.59 && cu1 >= -1.82 && cu1 <= -0.93 &&
            cx2 >= -0.03 && cx2 <= 0.76 && cy2 >= 1.09 && cy2 <= 1.59 && cu2 >= -1.82 && cu2 <= -0.93;
          if (inCrws) candTris.push([b0, b1, b2]);
          else tStaticTris.push(b0, b1, b2);
        }

        // Connected-component classification matching T14Armata.cs exactly
        var pivX = PIV.rwsRigLocal[0], pivY = PIV.rwsRigLocal[1], pivUz = PIV.rwsRigLocal[2];
        var uf = new Array(candTris.length);
        for (var ui = 0; ui < candTris.length; ui++) uf[ui] = ui;
        function ufFind(x) { while (uf[x] !== x) { uf[x] = uf[uf[x]]; x = uf[x]; } return x; }
        var vOwner = Object.create(null);
        for (var ti2 = 0; ti2 < candTris.length; ti2++) {
          var triIdx = candTris[ti2];
          for (var tk = 0; tk < 3; tk++) {
            var vi = triIdx[tk];
            var vk = Math.round(pos[vi * 3] * 1000) + "," + Math.round(pos[vi * 3 + 1] * 1000) + "," + Math.round(-pos[vi * 3 + 2] * 1000);
            if (vOwner[vk] !== undefined) {
              var ra = ufFind(ti2), rb = ufFind(vOwner[vk]);
              if (ra !== rb) uf[ra] = rb;
            } else {
              vOwner[vk] = ti2;
            }
          }
        }
        var unrotRadAll = 21.62 * D2R;
        var uCosAll = Math.cos(unrotRadAll), uSinAll = Math.sin(unrotRadAll);
        var compStats = Object.create(null);
        for (var ci2 = 0; ci2 < candTris.length; ci2++) {
          var rr = ufFind(ci2);
          if (!compStats[rr]) compStats[rr] = { maxY: -999, minY: 999, maxXStr: -999, sumY: 0, cnt: 0, maxR: 0 };
          var cs = compStats[rr];
          var tri2 = candTris[ci2];
          for (var tk2 = 0; tk2 < 3; tk2++) {
            var vi2 = tri2[tk2];
            var vx = pos[vi2 * 3], vy = pos[vi2 * 3 + 1], vuz = -pos[vi2 * 3 + 2];
            if (vy > cs.maxY) cs.maxY = vy;
            if (vy < cs.minY) cs.minY = vy;
            cs.sumY += vy;
            cs.cnt++;
            var rdx = vx - pivX, rdz = vuz - pivUz;
            var strX = pivX + rdx * uCosAll + rdz * uSinAll;
            if (strX > cs.maxXStr) cs.maxXStr = strX;
            var rad = Math.hypot(rdx, rdz);
            if (rad > cs.maxR) cs.maxR = rad;
          }
        }
        var tCrwsTris = [];
        var tCrwsUnrot = [];
        var tGunTris = [];
        var tGunUnrot = [];
        for (var ci3 = 0; ci3 < candTris.length; ci3++) {
          var rr3 = ufFind(ci3);
          var st3 = compStats[rr3];
          var tr3 = candTris[ci3];
          if (st3.maxY <= 1.095) {
            tStaticTris.push(tr3[0], tr3[1], tr3[2]);
          } else {
            var isCitv = (s === 0) || (st3.maxR <= 0.235 && (st3.sumY / st3.cnt) >= 1.26);
            var doUnrot = !isCitv;
            var isGunPitch = doUnrot && st3.maxXStr <= 0.21 && st3.minY >= 1.35;
            if (isGunPitch) {
              tGunTris.push(tr3[0], tr3[1], tr3[2]);
              tGunUnrot.push(true);
            } else {
              tCrwsTris.push(tr3[0], tr3[1], tr3[2]);
              tCrwsUnrot.push(doUnrot);
            }
          }
        }

        function buildTurretSplitGeo(triList, unrotFlags, px, py, puz, ox, oy, ouz) {
          var rmap = Object.create(null);
          var op = [], on = [], ou = [], oi = [];
          for (var m = 0; m < triList.length; m++) {
            var oldI = triList[m];
            var doUnrot = unrotFlags ? unrotFlags[Math.floor(m / 3)] : false;
            var rk = oldI + (doUnrot ? "_u" : "_c");
            var ni = rmap[rk];
            if (ni === undefined) {
              ni = op.length / 3;
              rmap[rk] = ni;
              var vx = pos[oldI * 3], vy = pos[oldI * 3 + 1], vuz = -pos[oldI * 3 + 2];
              var nx = norm[oldI * 3], ny = norm[oldI * 3 + 1], nuz = -norm[oldI * 3 + 2];
              var dx = vx - px, duz = vuz - puz;
              if (doUnrot) {
                var rx = dx * uCosAll + duz * uSinAll;
                var ruz = -dx * uSinAll + duz * uCosAll;
                op.push(rx - ox, (vy - py) - oy, -(ruz - ouz));
                var rnx = nx * uCosAll + nuz * uSinAll;
                var rnuz = -nx * uSinAll + nuz * uCosAll;
                var nlen = Math.hypot(rnx, ny, rnuz) || 1;
                on.push(rnx / nlen, ny / nlen, -rnuz / nlen);
              } else {
                op.push(dx - ox, (vy - py) - oy, -(duz - ouz));
                on.push(nx, ny, -nuz);
              }
              ou.push(uv[oldI * 2], uv[oldI * 2 + 1]);
            }
            oi.push(ni);
          }
          var sg = new THREE.BufferGeometry();
          sg.setAttribute("position", new THREE.BufferAttribute(new Float32Array(op), 3));
          sg.setAttribute("normal", new THREE.BufferAttribute(new Float32Array(on), 3));
          sg.setAttribute("uv", new THREE.BufferAttribute(new Float32Array(ou), 2));
          sg.setIndex(new THREE.BufferAttribute(new Uint32Array(oi), 1));
          sg.computeBoundingSphere();
          return sg;
        }

        var stMesh = new THREE.Mesh(buildTurretSplitGeo(tStaticTris, null, 0, 0, 0, 0, 0, 0), normalMat);
        stMesh.castShadow = true;
        stMesh.receiveShadow = true;
        stMesh.name = meshName + "_sub" + s + "_static";
        grp.add(stMesh);
        shellRecords.push({ mesh: stMesh, normalMat: normalMat, ghostMat: ghostMat });

        if (tCrwsTris.length > 0) {
          var cm = new THREE.Mesh(
            buildTurretSplitGeo(tCrwsTris, tCrwsUnrot, pivX, pivY, pivUz, 0, 0, 0),
            normalMat
          );
          cm.castShadow = true;
          cm.receiveShadow = true;
          cm.name = "CRWS_sub" + s;
          rwsYawPivot.add(cm);
          shellRecords.push({ mesh: cm, normalMat: normalMat, ghostMat: ghostMat });
          crwsShellMeshes.push(cm);
        }

        if (tGunTris.length > 0) {
          var gp = PIV.rwsGunPivotInRig;
          var gm = new THREE.Mesh(
            buildTurretSplitGeo(tGunTris, tGunUnrot, pivX, pivY, pivUz, gp[0], gp[1], gp[2]),
            normalMat
          );
          gm.castShadow = true;
          gm.receiveShadow = true;
          gm.name = "CRWS_Gun_sub" + s;
          rwsGunPitchPivot.add(gm);
          shellRecords.push({ mesh: gm, normalMat: normalMat, ghostMat: ghostMat });
          crwsShellMeshes.push(gm);
        }
      } else {
        var mesh = new THREE.Mesh(geo, normalMat);
        mesh.castShadow = true;
        mesh.receiveShadow = true;
        mesh.name = meshName + "_sub" + s + "_v" + version;
        grp.add(mesh);
        shellRecords.push({ mesh: mesh, normalMat: normalMat, ghostMat: ghostMat });
      }
    }

    return { group: grp, tris: totalTris };
  }

  function applyShellMode(mode) {
    shellMode = mode;
    var isSolid = (mode === "solid");
    renderer.toneMappingExposure = isSolid ? 1.65 : 1.0;
    hemiLight.intensity = isSolid ? 1.75 : 0.72;
    keyLight.intensity = isSolid ? 2.55 : 1.15;
    fillLight.intensity = isSolid ? 1.45 : 0.45;
    rimLight.intensity = isSolid ? 1.2 : 0.55;
    backFill.intensity = isSolid ? 0.95 : 0.3;
    floorMat.color.setHex(isSolid ? 0x161d24 : 0x0f1419);
    document.querySelectorAll("[data-shell-mode]").forEach(function (btn) {
      btn.classList.toggle("is-active", btn.getAttribute("data-shell-mode") === mode);
    });
    shellRecords.forEach(function (rec) {
      if (mode === "hidden") {
        rec.mesh.visible = false;
      } else if (mode === "ghost") {
        rec.mesh.visible = true;
        rec.mesh.material = rec.ghostMat;
        rec.mesh.castShadow = false;
        rec.mesh.renderOrder = 2;
      } else {
        rec.mesh.visible = true;
        rec.mesh.material = rec.normalMat;
        rec.mesh.castShadow = true;
        rec.mesh.renderOrder = 0;
      }
    });
    applyLayerVisibility();
  }

  function applyLayerVisibility() {
    var showHull = document.getElementById("chkHullMesh").checked;
    var showTurret = document.getElementById("chkTurretMesh").checked;
    var showGun = document.getElementById("chkGunMesh").checked;
    var showXray = document.getElementById("chkXray").checked;
    var showCrew = document.getElementById("chkCrew").checked;
    var showArmor = document.getElementById("chkArmor").checked;
    var showWeapons = document.getElementById("chkWeapons").checked;
    var showGrid = document.getElementById("chkGrid").checked;

    hullMeshGroup.visible = showHull && shellMode !== "hidden";
    turretMeshGroup.visible = showTurret && shellMode !== "hidden";
    crwsShellMeshes.forEach(function (cm) { cm.visible = showTurret && shellMode !== "hidden"; });
    crwsXrayMeshes.forEach(function (xm) { xm.visible = showXray; });
    gunMeshGroup.visible = showGun && shellMode !== "hidden";

    Object.keys(xrayGroups).forEach(function (k) { xrayGroups[k].visible = showXray; });
    crewGroup.visible = showCrew;
    Object.keys(armorGroups).forEach(function (k) { armorGroups[k].visible = showArmor; });
    Object.keys(markerGroups).forEach(function (k) { markerGroups[k].visible = showWeapons; });
    helpersGroup.visible = showGrid;
  }

  // Camera presets (Three.js coordinates, -Z is tank front)
  var CAM_PRESETS = {
    hero: { pos: [9.0, 4.7, -9.6], target: [0, 1.3, -0.35] },
    front: { pos: [0, 2.0, -10.8], target: [0, 1.25, 0] },
    side: { pos: [11.6, 2.1, -0.2], target: [0, 1.25, -0.2] },
    top: { pos: [0, 14.4, 0.01], target: [0, 1.0, 0.3] },
    rear: { pos: [0, 2.6, 10.8], target: [0, 1.25, 0.5] },
    crew: { pos: [3.4, 2.5, -4.8], target: [0, 1.05, -1.55] },
    rws: { pos: [2.5, 3.65, -0.15], target: [0.28, 2.86, 1.25] }
  };

  function setCameraPreset(key) {
    var p = CAM_PRESETS[key];
    if (!p) return;
    camera.position.set(p.pos[0], p.pos[1], p.pos[2]);
    controls.target.set(p.target[0], p.target[1], p.target[2]);
    controls.update();
    document.querySelectorAll("[data-cam]").forEach(function (b) {
      b.classList.toggle("is-active", b.getAttribute("data-cam") === key);
    });
  }

  // Articulation & exploded view (with live rear-deck depression clamp matching T14Armata.cs v1.9.10!)
  function applyArticulation() {
    var tYaw = parseFloat(document.getElementById("sldTurretYaw").value);
    var gPitch = parseFloat(document.getElementById("sldGunPitch").value);
    var rYaw = parseFloat(document.getElementById("sldRwsYaw").value);
    var rPitch = parseFloat(document.getElementById("sldRwsPitch").value);
    var explode = parseFloat(document.getElementById("sldExplode").value) / 100.0;

    var absYaw = Math.abs(((tYaw + 540) % 360) - 180);
    var minElev;
    if (absYaw <= 112) minElev = -7.0;
    else if (absYaw <= 130) minElev = -7.0 + (-2.5 - -7.0) * ((absYaw - 112) / 18);
    else if (absYaw <= 148) minElev = -2.5 + (0.2 - -2.5) * ((absYaw - 130) / 18);
    else minElev = 0.8;
    if (gPitch < minElev) gPitch = minElev;

    document.getElementById("outTurretYaw").textContent = tYaw.toFixed(0) + "\u00B0";
    document.getElementById("outGunPitch").textContent = gPitch.toFixed(1) + "\u00B0";
    document.getElementById("outRwsYaw").textContent = rYaw.toFixed(0) + "\u00B0";
    document.getElementById("outRwsPitch").textContent = rPitch.toFixed(0) + "\u00B0";
    document.getElementById("outExplode").textContent = Math.round(explode * 100) + "%";

    turretAnchor.rotation.y = -tYaw * D2R; // +yaw right
    gunAnchor.rotation.x = gPitch * D2R;   // +pitch up toward +Y
    rwsYawPivot.rotation.y = -rYaw * D2R;
    rwsPitchPivot.rotation.x = rPitch * D2R;
    rwsGunPitchPivot.rotation.x = rPitch * D2R;

    // Smooth exploded separation
    turretAnchor.position.set(0, PIV.turretRingY + explode * 1.95, 0);
    gunAnchor.position.set(0, PIV.gunLocalY + explode * 0.35, -PIV.gunLocalZ - explode * 1.25);
    rwsYawPivot.position.set(PIV.rwsRigLocal[0], PIV.rwsRigLocal[1] + explode * 1.05, -PIV.rwsRigLocal[2]);
    hullMeshGroup.position.set(0, explode * 0.0, 0);
    crewGroup.position.set(0, explode * 0.55, -explode * 0.75);
  }

  function showError(msg) {
    loadingOverlay.hidden = true;
    errorBanner.hidden = false;
    errorMessage.textContent = msg;
  }

  // Wire UI events
  document.querySelectorAll("[data-shell-mode]").forEach(function (btn) {
    btn.addEventListener("click", function () {
      applyShellMode(btn.getAttribute("data-shell-mode"));
    });
  });

  document.querySelectorAll("[data-cam]").forEach(function (btn) {
    btn.addEventListener("click", function () {
      setCameraPreset(btn.getAttribute("data-cam"));
    });
  });

  [
    "chkHullMesh", "chkTurretMesh", "chkGunMesh",
    "chkXray", "chkCrew", "chkArmor", "chkWeapons", "chkGrid"
  ].forEach(function (id) {
    document.getElementById(id).addEventListener("change", applyLayerVisibility);
  });

  ["sldTurretYaw", "sldGunPitch", "sldRwsYaw", "sldRwsPitch", "sldExplode"].forEach(function (id) {
    document.getElementById(id).addEventListener("input", applyArticulation);
  });

  var sldDrive = document.getElementById("sldDriveSpeed");
  if (sldDrive) {
    sldDrive.addEventListener("input", function () {
      driveSpeedMs = parseFloat(sldDrive.value) || 0;
      var out = document.getElementById("outDriveSpeed");
      if (out) out.textContent = (driveSpeedMs * 3.6).toFixed(0) + " km/h";
    });
  }

  var btnAutoRotate = document.getElementById("btnAutoRotate");
  btnAutoRotate.addEventListener("click", function () {
    autoRotateTurret = !autoRotateTurret;
    btnAutoRotate.setAttribute("aria-pressed", String(autoRotateTurret));
    btnAutoRotate.textContent = autoRotateTurret ? "Hentikan" : "Putar Turret";
  });

  document.getElementById("btnResetPose").addEventListener("click", function () {
    autoRotateTurret = false;
    btnAutoRotate.setAttribute("aria-pressed", "false");
    btnAutoRotate.textContent = "Putar Turret";
    document.getElementById("sldTurretYaw").value = "0";
    document.getElementById("sldGunPitch").value = "0";
    document.getElementById("sldRwsYaw").value = "0";
    document.getElementById("sldRwsPitch").value = "0";
    document.getElementById("sldExplode").value = "0";
    driveSpeedMs = 0;
    if (sldDrive) sldDrive.value = "0";
    var outDr = document.getElementById("outDriveSpeed");
    if (outDr) outDr.textContent = "0 km/h";
    wheelAnimList.forEach(function (w) { w.pivot.rotation.x = 0; });
    if (trackAnimTex) trackAnimTex.offset.x = 0;
    applyArticulation();
    setCameraPreset("hero");
  });

  document.getElementById("btnResetArmorOp").addEventListener("click", function () {
    document.getElementById("chkArmor").checked = true;
    document.getElementById("chkXray").checked = true;
    document.getElementById("chkCrew").checked = true;
    applyShellMode("hidden");
  });

  togglePanelBtn.addEventListener("click", function () {
    var collapsed = appShell.classList.toggle("panel-collapsed");
    togglePanelBtn.setAttribute("aria-expanded", String(!collapsed));
    setTimeout(handleResize, 20);
  });

  partSearchEl.addEventListener("input", renderPartList);
  partFilterEl.addEventListener("change", renderPartList);
  closeSelBtn.addEventListener("click", clearSelection);

  window.addEventListener("keydown", function (ev) {
    if (ev.key === "Escape" && selectedRecord) {
      clearSelection();
    }
  });

  // Pointer click raycasting (ignore drags)
  var raycaster = new THREE.Raycaster();
  var pointer = new THREE.Vector2();
  var downPos = null;
  renderer.domElement.addEventListener("pointerdown", function (ev) {
    downPos = { x: ev.clientX, y: ev.clientY };
  });
  renderer.domElement.addEventListener("pointerup", function (ev) {
    if (!downPos) return;
    var dx = ev.clientX - downPos.x;
    var dy = ev.clientY - downPos.y;
    downPos = null;
    if (dx * dx + dy * dy > 25) return;

    var rect = renderer.domElement.getBoundingClientRect();
    pointer.x = ((ev.clientX - rect.left) / rect.width) * 2 - 1;
    pointer.y = -((ev.clientY - rect.top) / rect.height) * 2 + 1;
    raycaster.setFromCamera(pointer, camera);

    var visibleTargets = pickableMeshes.filter(function (m) {
      var p = m;
      while (p) {
        if (!p.visible) return false;
        p = p.parent;
      }
      return true;
    });
    var hits = raycaster.intersectObjects(visibleTargets, false);
    if (hits.length > 0 && hits[0].object.userData.inspectRec) {
      selectComponent(hits[0].object.userData.inspectRec, false);
    }
  });

  function handleResize() {
    var w = Math.max(1, canvasHost.clientWidth);
    var h = Math.max(1, canvasHost.clientHeight);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
    renderer.setSize(w, h, false);
  }
  window.addEventListener("resize", handleResize);

  // Set honest counts in UI
  document.getElementById("metaXrayCount").textContent = String(DATA.xrayModules.length);
  document.getElementById("metaArmorCount").textContent = String(DATA.armorPlates.length);

  renderPartList();
  applyArticulation();
  setCameraPreset("hero");
  handleResize();

  // Start async asset load
  function loadAssets() {
    var texLoader = new THREE.TextureLoader();
    var totalSteps = 13;
    var doneSteps = 0;

    function bump(label) {
      doneSteps++;
      loadingFill.style.width = Math.round((doneSteps / totalSteps) * 100) + "%";
      loadingSub.textContent = label + " (" + doneSteps + "/" + totalSteps + ")";
    }

    loadingTitle.textContent = "Memuat 10 tekstur & 3 mesh T-14 Armata...";
    var texPromises = [];
    for (var i = 0; i < 10; i++) {
      (function (idx) {
        texPromises.push(new Promise(function (resolve) {
          texLoader.load(
            "./assets/tex_" + idx + ".png",
            function (t) {
              t.encoding = THREE.sRGBEncoding;
              t.wrapS = THREE.RepeatWrapping;
              t.wrapT = THREE.RepeatWrapping;
              t.anisotropy = Math.min(8, renderer.capabilities.getMaxAnisotropy());
              bump("Tekstur tex_" + idx + ".png");
              resolve(t);
            },
            undefined,
            function () {
              bump("Lewati tex_" + idx + ".png");
              resolve(null);
            }
          );
        }));
      })(i);
    }

    Promise.all(texPromises).then(function (textures) {
      var meshFiles = [
        { file: "hull.t14mesh", label: "Hull", target: hullMeshGroup, meta: "metaHullTris" },
        { file: "turret.t14mesh", label: "Turret", target: turretMeshGroup, meta: "metaTurretTris" },
        { file: "gun.t14mesh", label: "Gun", target: gunMeshGroup, meta: "metaGunTris" }
      ];

      return Promise.all(meshFiles.map(function (mf) {
        return fetch("./assets/" + mf.file).then(function (res) {
          if (!res.ok) throw new Error("HTTP " + res.status + " saat memuat " + mf.file);
          return res.arrayBuffer();
        }).then(function (buf) {
          var parsed = parseT14Mesh(buf, mf.label, textures);
          mf.target.add(parsed.group);
          document.getElementById(mf.meta).textContent = parsed.tris.toLocaleString("id-ID") + " tris";
          bump("Mesh " + mf.file);
        });
      }));
    }).then(function () {
      applyShellMode("ghost");
      loadingOverlay.hidden = true;
    }).catch(function (err) {
      showError(err && err.message ? err.message : String(err));
    });
  }

  // Animation loop
  function animate(now) {
    requestAnimationFrame(animate);
    var dt = Math.min(0.05, (now - lastTime) * 0.001);
    lastTime = now;

    if (autoRotateTurret) {
      var sld = document.getElementById("sldTurretYaw");
      var v = parseFloat(sld.value) + dt * 28.0;
      if (v > 180) v -= 360;
      sld.value = String(v);
      applyArticulation();
    }

    if (Math.abs(driveSpeedMs) > 0.01) {
      for (var wi = 0; wi < wheelAnimList.length; wi++) {
        var wa = wheelAnimList[wi];
        wa.pivot.rotation.x -= (driveSpeedMs / wa.radius) * dt;
      }
      if (trackAnimTex) {
        trackAnimTex.offset.x = ((trackAnimTex.offset.x - 1.32 * driveSpeedMs * dt) % 1 + 1) % 1;
      }
    }

    controls.update();
    renderer.render(scene, camera);
  }

  loadAssets();
  requestAnimationFrame(animate);
})();
