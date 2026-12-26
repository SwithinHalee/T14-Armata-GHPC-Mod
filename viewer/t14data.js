// Exact geometric constants, armor plates, X-Ray interior modules, crew capsule bounds,
// and weapon/optic mounts extracted 1:1 from T14Armata.cs v1.5.1 and turret/hull.t14mesh (Unity LH meters: +X right, +Y up, +Z forward).
(function () {
  var PIVOTS = {
    turretRingY: 1.4767,
    gunLocalY: 0.5029,
    gunLocalZ: 0.8719,
    muzzleLocalZ: 5.3712,
    rwsRigLocal: [0.395, 1.42, -1.152],
    rwsGunPivotInRig: [-0.2825, 0.0685, -0.344],
    rwsOpticInRig: [0.00, -0.01, 0.18],
    rwsMuzzleInPitch: [-0.2825, 0.0685, 0.294],
    rwsMuzzleInGunPivot: [0.0, 0.0, 0.638],
    gunnerSightLocal: [-0.66, 0.69, 1.05],
    afghanitArcHalfDeg: 115
  };

  var XRAY_COLORS = {
    bulkhead: "#4794ad",
    autoloader: "#f2b824",
    engine: "#f26b1f",
    radiator: "#d1572e",
    trans: "#f59e29",
    fuel: "#a88f2e",
    tdrive: "#59a8d9",
    fcs: "#2ed9f2",
    afghanit: "#29eb6b",
    smoke: "#5eead4",
    breech: "#73c273",
    bustle: "#6b8ac7"
  };

  var ARMOR_COLORS = {
    composite: "#5b9bd5",
    era: "#f59e0b",
    steel: "#94a3b8",
    slat: "#14b8a6"
  };

  // 34 exact T-14 X-Ray Interior Modules (9 hull + 24 turret [incl. 3 smoke clusters] + 1 gun; coax removed)
  var xrayModules = [
    // Hull (9 — strictly fitted inside inner hull tub width [-0.965, +0.976] upper / [-0.881, +0.893] lower rear)
    { name: "Crew Capsule Rear Firewall", id: "T14_Xray_CrewBulkhead", frame: "hull", shape: "cube", pos: [0.006, 1.06, 1.12], size: [1.84, 1.04, 0.08], euler: [0, 0, 0], mat: "bulkhead", note: "Sekat lapis baja dimajukan ke Z=1.12m, lebar 1.84m (muat di dalam hull side sebelum track)." },
    { name: "32-rd Autoloader Carousel", id: "T14_Xray_AutoloaderCarousel", frame: "hull", shape: "cylinder", pos: [0.006, 0.92, -0.05], size: [1.50, 0.36, 1.50], euler: [0, 0, 0], mat: "autoloader", note: "Carousel vertikal terisolasi (diam 1.50m) memberi ruang untuk tangki BBM di dalam tub." },
    { name: "Ammo Hoist", id: "T14_Xray_AmmoHoist", frame: "hull", shape: "cylinder", pos: [0.006, 1.38, -0.25], size: [0.46, 0.32, 0.46], euler: [0, 0, 0], mat: "autoloader", note: "Elevator pengumpan proyektil ke breech 2A82-1M." },
    { name: "A-85-3A X-12 Engine (1500 hp)", id: "T14_Xray_X12Engine", frame: "hull", shape: "cube", pos: [0.006, 1.04, -2.38], size: [1.10, 0.84, 1.64], euler: [0, 0, 0], mat: "engine", note: "Blok mesin X-12 diesel 1.119 kW + EngineHitZone (0, 1.04, -2.38)." },
    { name: "Radiator Kiri", id: "T14_Xray_Radiator_L", frame: "hull", shape: "cube", pos: [-0.720, 1.12, -2.45], size: [0.24, 0.62, 1.56], euler: [0, 0, 0], mat: "radiator", note: "Pendingin mesin kiri (sisi luar -0.840m, muat di dalam hull side belakang)." },
    { name: "Radiator Kanan", id: "T14_Xray_Radiator_R", frame: "hull", shape: "cube", pos: [0.732, 1.12, -2.45], size: [0.24, 0.62, 1.56], euler: [0, 0, 0], mat: "radiator", note: "Pendingin mesin kanan (sisi luar +0.852m, muat di dalam hull side belakang)." },
    { name: "Cross-Drive Transmission", id: "T14_Xray_Transmission", frame: "hull", shape: "cube", pos: [0.006, 1.04, -3.52], size: [1.68, 0.54, 0.50], euler: [0, 0, 0], mat: "trans", note: "Transmisi bidirectional (78 km/h) dikunci dalam hull miring (lebar 1.68m)." },
    { name: "Tangki Bahan Bakar Kiri", id: "T14_Xray_Fuel_L", frame: "hull", shape: "cube", pos: [-0.845, 1.08, -0.35], size: [0.14, 0.54, 1.44], euler: [0, 0, 0], mat: "fuel", note: "Sel bahan bakar lambung kiri (sisi luar -0.915m, strictly di dalam hull side)." },
    { name: "Tangki Bahan Bakar Kanan", id: "T14_Xray_Fuel_R", frame: "hull", shape: "cube", pos: [0.857, 1.08, -0.35], size: [0.14, 0.54, 1.44], euler: [0, 0, 0], mat: "fuel", note: "Sel bahan bakar lambung kanan (sisi luar +0.927m, strictly di dalam hull side)." },

    // Turret (21)
    { name: "Unmanned Turret Ring", id: "T14_Xray_TurretRing", frame: "turret", shape: "cylinder", pos: [0, 0.14, 0], size: [1.68, 0.10, 1.68], euler: [0, 0, 0], mat: "tdrive", note: "Cincin penggerak elektrik turret tak berawak (40 deg/s)." },
    { name: "Automated Shell Rammer", id: "T14_Xray_TurretLoader", frame: "turret", shape: "cube", pos: [0, 0.48, -0.62], size: [0.54, 0.46, 1.06], euler: [0, 0, 0], mat: "autoloader", note: "Pendorong amunisi otomatis siklus 5.5 detik." },
    { name: "Digital FCS Core", id: "T14_Xray_DigitalFCS", frame: "turret", shape: "cube", pos: [-0.74, 0.50, -0.35], size: [0.46, 0.40, 0.78], euler: [0, 0, 0], mat: "fcs", note: "Komputer balistik, lead dinamis, dan tracker target." },
    { name: "Optik Irbis-K Gunner", id: "T14_Xray_IrbisK_Optic", frame: "turret", shape: "cube", pos: [-0.66, 0.69, 0.44], size: [0.30, 0.26, 0.48], euler: [0, 0, 0], mat: "fcs", note: "Optik thermal B&W 960x540 zoom 6x-52.2x tepat di belakang kaca depan (tex=3)." },
    { name: "CITV / RWS Panoramic Pod", id: "T14_Xray_CITV_RWS_Pod", frame: "turret", shape: "cylinder", pos: [0.395, 1.41, -1.152], size: [0.38, 0.16, 0.38], euler: [0, 0, 0], mat: "fcs", note: "Pedestal & optik panoramik 360 deg (tepat pada sumbu drum CITV Z=-1.152)." },
    { name: "12.7mm Kord RWS Receiver", id: "T14_Xray_KordRWS", frame: "turret", shape: "cube", pos: [0.113, 1.45, -1.41], size: [0.18, 0.22, 0.64], euler: [0, 0, 0], mat: "breech", note: "Cradle, receiver & laras Kord (diluruskan +21.62 deg sejajar modul 0 deg)." },
    { name: "Turret Rear Electronics Bustle", id: "T14_Xray_TurretBustle", frame: "turret", shape: "cube", pos: [0, 0.76, -2.04], size: [1.38, 0.38, 1.02], euler: [0, 0, 0], mat: "bustle", note: "Elektronik belakang dan APU turret." },

    // Afghanit AESA Radars (4 — flush with dark recessed boxes in turret.t14mesh)
    { name: "Afghanit Radar Depan Kiri", id: "T14_Xray_AfghanitRadar_FL", frame: "turret", shape: "cube", pos: [-1.097, 0.966, 0.098], size: [0.295, 0.168, 0.036], euler: [-26.9, -43.0, 0], mat: "afghanit", note: "Panel radar AESA Afghanit depan kiri (pas kotak turret.t14mesh)." },
    { name: "Afghanit Radar Depan Kanan", id: "T14_Xray_AfghanitRadar_FR", frame: "turret", shape: "cube", pos: [1.091, 0.961, 0.135], size: [0.295, 0.172, 0.036], euler: [-31.4, 46.1, 0], mat: "afghanit", note: "Panel radar AESA Afghanit depan kanan (pas kotak turret.t14mesh)." },
    { name: "Afghanit Radar Samping Kiri", id: "T14_Xray_AfghanitRadar_SL", frame: "turret", shape: "cube", pos: [-1.178, 0.754, -1.072], size: [0.295, 0.166, 0.036], euler: [-24.7, -134.8, 0], mat: "afghanit", note: "Panel radar AESA Afghanit belakang kiri (pas kotak turret.t14mesh)." },
    { name: "Afghanit Radar Samping Kanan", id: "T14_Xray_AfghanitRadar_SR", frame: "turret", shape: "cube", pos: [1.115, 0.749, -1.064], size: [0.290, 0.164, 0.036], euler: [-25.3, 135.0, 0], mat: "afghanit", note: "Panel radar AESA Afghanit belakang kanan (pas kotak turret.t14mesh)." },

    // Smoke/Aerosol Grenade Launchers (3 exact clusters = 48 grenades total from turret.t14mesh)
    { name: "Smoke Pod 3x4 Kiri (12 rd)", id: "T14_Xray_SmokePod_L", frame: "turret", shape: "cube", pos: [-1.045, 1.062, -0.805], size: [0.330, 0.245, 0.323], euler: [0, -125.0, 0], mat: "smoke", note: "Pod granat asap 12-tabung putar kiri (yaw -125 deg, 3x4)." },
    { name: "Smoke Pod 3x4 Kanan (12 rd)", id: "T14_Xray_SmokePod_R", frame: "turret", shape: "cube", pos: [0.999, 1.062, -0.803], size: [0.332, 0.245, 0.332], euler: [0, 135.0, 0], mat: "smoke", note: "Pod granat asap 12-tabung putar kanan (yaw +135 deg, 3x4)." },
    { name: "Smoke Mortar Atap 3x8 Kiri (24 rd)", id: "T14_Xray_SmokeMortar_L", frame: "turret", shape: "cube", pos: [-0.762, 0.805, -1.191], size: [0.191, 0.227, 0.506], euler: [0, -33.02, 0], mat: "smoke", note: "Mortar asap/aerosol atap 24-tabung kiri (3x8 vertikal, Y=0.69..0.92, yaw -33.02 deg)." },

    // Gun (1 — Coax PKTM removed in v1.4.5)
    { name: "Breech 125mm 2A82-1M", id: "T14_Xray_2A82_Breech", frame: "gun", shape: "cube", pos: [0, 0.02, -0.45], size: [0.40, 0.38, 1.02], euler: [0, 0, 0], mat: "breech", note: "Breech & silinder rekoil meriam smoothbore 2A82-1M." }
  ];

  // Append exact 10 Afghanit Launcher Tubes (PCA axes measured directly from turret.t14mesh)
  var leftTubePos = [
    [-0.920, 0.413,  0.566],
    [-1.073, 0.396,  0.250],
    [-1.135, 0.412, -0.085],
    [-1.058, 0.412, -0.404],
    [-0.969, 0.427, -0.703]
  ];
  var rightTubePos = [
    [ 0.936, 0.413,  0.566],
    [ 1.089, 0.396,  0.250],
    [ 1.151, 0.412, -0.086],
    [ 1.074, 0.412, -0.404],
    [ 0.956, 0.427, -0.701]
  ];
  var tubeHalfLen = [0.223, 0.224, 0.202, 0.202, 0.214];
  var tubeYawAbs = [2.0, 10.9, 29.3, 48.4, 71.3];
  for (var i = 0; i < leftTubePos.length; i++) {
    xrayModules.push({
      name: "Afghanit Tube L" + (i + 1),
      id: "T14_Xray_AfghanitTube_L" + (i + 1),
      frame: "turret",
      shape: "cylinder",
      pos: leftTubePos[i],
      size: [0.156, tubeHalfLen[i], 0.156],
      euler: [88.7, -tubeYawAbs[i], 0],
      mat: "afghanit",
      note: "Tabung interceptor Afghanit kiri (yaw -" + tubeYawAbs[i] + " deg, elev +1.3 deg)."
    });
    xrayModules.push({
      name: "Afghanit Tube R" + (i + 1),
      id: "T14_Xray_AfghanitTube_R" + (i + 1),
      frame: "turret",
      shape: "cylinder",
      pos: rightTubePos[i],
      size: [0.156, tubeHalfLen[i], 0.156],
      euler: [88.7, tubeYawAbs[i], 0],
      mat: "afghanit",
      note: "Tabung interceptor Afghanit kanan (yaw +" + tubeYawAbs[i] + " deg, elev +1.3 deg)."
    });
  }

  // 83 exact CAD-fitted Armor & Malachit ERA Plates (59 hull [incl. 1-piece triangle Front Bow wedges] + 23 turret [NO turret ERA] + 1 gun)
  var armorPlates = [
    // Front hull composite deck, recessed cheek wings & matched-width upper sponsons
    { name: "T-14 Composite Upper Deck", frame: "hull", kind: "composite", pos: [0.006, 1.474, 2.377], size: [2.050, 0.080, 1.045], euler: [9.0, 0, 0], ke: 680, ce: 860 },
    { name: "T-14 Front Left Upper Sponson", frame: "hull", kind: "composite", pos: [-1.245, 1.370, 3.200], size: [0.600, 0.085, 0.520], euler: [9.9, 0, 0], ke: 190, ce: 320 },
    { name: "T-14 Front Right Upper Sponson", frame: "hull", kind: "composite", pos: [1.260, 1.370, 3.200], size: [0.600, 0.085, 0.520], euler: [9.9, 0, 0], ke: 190, ce: 320 },
    { name: "T-14 Composite Upper Glacis", frame: "hull", kind: "composite", pos: [0.006, 1.155, 3.410], size: [1.940, 0.160, 0.860], euler: [23.7, 0, 0], ke: 750, ce: 950 },
    { name: "T-14 Front Nose Beak Lip", frame: "hull", kind: "steel", pos: [0.006, 1.045, 3.868], size: [1.940, 0.080, 0.130], euler: [24.0, 0, 0], ke: 450, ce: 600 },
    { name: "T-14 Composite Lower Glacis", frame: "hull", kind: "composite", pos: [0.006, 0.825, 3.550], size: [1.940, 0.160, 0.820], euler: [-30.7, 0, 0], ke: 420, ce: 580 },
    { name: "T-14 Composite Belly Nose", frame: "hull", kind: "composite", pos: [0.006, 0.595, 3.140], size: [1.880, 0.100, 0.540], euler: [-31.5, 0, 0], ke: 160, ce: 220 },
    { name: "T-14 Front Left Cheek Wing", frame: "hull", kind: "composite", pos: [-1.245, 1.202, 3.660], size: [0.600, 0.120, 0.420], euler: [25.4, 0, 0], ke: 520, ce: 720 },
    { name: "T-14 Front Right Cheek Wing", frame: "hull", kind: "composite", pos: [1.260, 1.202, 3.660], size: [0.600, 0.120, 0.420], euler: [25.4, 0, 0], ke: 520, ce: 720 },

    // Contoured inner hull tub sides (strictly INSIDE before the tracks at |X|=1.032..1.053!)
    { name: "T-14 Left Hull Side (Main Upper)", frame: "hull", kind: "composite", pos: [-1.000, 1.274, -0.128], size: [0.070, 0.650, 4.286], euler: [0, 0, 0], ke: 140, ce: 220 },
    { name: "T-14 Right Hull Side (Main Upper)", frame: "hull", kind: "composite", pos: [1.011, 1.274, -0.128], size: [0.070, 0.650, 4.286], euler: [0, 0, 0], ke: 140, ce: 220 },
    { name: "T-14 Left Hull Side (Main Lower Sloped)", frame: "hull", kind: "composite", pos: [-0.960, 0.703, -0.128], size: [0.070, 0.496, 4.286], euler: [0, 0, -10.1], ke: 120, ce: 180 },
    { name: "T-14 Right Hull Side (Main Lower Sloped)", frame: "hull", kind: "composite", pos: [0.971, 0.703, -0.128], size: [0.070, 0.496, 4.286], euler: [0, 0, 10.1], ke: 120, ce: 180 },
    { name: "T-14 Left Hull Side (Rear Upper)", frame: "hull", kind: "composite", pos: [-1.000, 1.312, -3.190], size: [0.070, 0.576, 1.840], euler: [0, 0, 0], ke: 100, ce: 160 },
    { name: "T-14 Right Hull Side (Rear Upper)", frame: "hull", kind: "composite", pos: [1.011, 1.312, -3.190], size: [0.070, 0.576, 1.840], euler: [0, 0, 0], ke: 100, ce: 160 },
    { name: "T-14 Left Hull Side (Rear Lower)", frame: "hull", kind: "composite", pos: [-0.922, 0.751, -3.095], size: [0.070, 0.546, 1.650], euler: [0, 0, 0], ke: 90, ce: 140 },
    { name: "T-14 Right Hull Side (Rear Lower)", frame: "hull", kind: "composite", pos: [0.934, 0.751, -3.095], size: [0.070, 0.546, 1.650], euler: [0, 0, 0], ke: 90, ce: 140 },
    { name: "T-14 Left Hull Side (Front Upper)", frame: "hull", kind: "composite", pos: [-1.000, 1.195, 2.570], size: [0.070, 0.495, 1.110], euler: [0, 0, 0], ke: 140, ce: 220 },
    { name: "T-14 Right Hull Side (Front Upper)", frame: "hull", kind: "composite", pos: [1.011, 1.195, 2.570], size: [0.070, 0.495, 1.110], euler: [0, 0, 0], ke: 140, ce: 220 },
    { name: "T-14 Left Hull Side (Front Lower Sloped)", frame: "hull", kind: "composite", pos: [-0.960, 0.703, 2.545], size: [0.070, 0.496, 1.070], euler: [0, 0, -10.1], ke: 120, ce: 180 },
    { name: "T-14 Right Hull Side (Front Lower Sloped)", frame: "hull", kind: "composite", pos: [0.971, 0.703, 2.545], size: [0.070, 0.496, 1.070], euler: [0, 0, 10.1], ke: 120, ce: 180 },
    { name: "T-14 Left Hull Side (Front Bow)", frame: "hull", kind: "composite", pos: [-1.000, 0.981, 3.317], size: [0.070, 0.988, 0.880], euler: [0, 0, 0], wedgeYZ: [[3.000, 0.455], [3.880, 1.045], [3.070, 1.443]], ke: 140, ce: 220 },
    { name: "T-14 Right Hull Side (Front Bow)", frame: "hull", kind: "composite", pos: [1.011, 0.981, 3.317], size: [0.070, 0.988, 0.880], euler: [0, 0, 0], wedgeYZ: [[3.000, 0.455], [3.880, 1.045], [3.070, 1.443]], ke: 140, ce: 220 },

    // Outer rear slat armor cages (matched to hull.t14mesh)
    { name: "T-14 Left Rear Slat Armor", frame: "hull", kind: "slat", pos: [-1.82, 1.32, -2.90], size: [0.12, 0.68, 2.75], euler: [0, 0, 0], ke: 25, ce: 280 },
    { name: "T-14 Right Rear Slat Armor", frame: "hull", kind: "slat", pos: [1.82, 1.32, -2.90], size: [0.12, 0.68, 2.75], euler: [0, 0, 0], ke: 25, ce: 280 },

    // Roofs, curved 3-segment rear hull, belly & bulkhead (matched to inner hull body width 1.90..2.06m before tracks!)
    { name: "T-14 Crew Capsule Roof (Malachit)", frame: "hull", kind: "composite", pos: [0.006, 1.560, 1.232], size: [2.055, 0.080, 1.248], euler: [0, 0, 0], ke: 120, ce: 220 },
    { name: "T-14 Engine Deck Roof", frame: "hull", kind: "steel", pos: [0.006, 1.560, -1.764], size: [2.055, 0.080, 4.744], euler: [0, 0, 0], ke: 60, ce: 90 },
    { name: "T-14 Hull Rear Upper Lip", frame: "hull", kind: "steel", pos: [0.006, 1.638, -4.092], size: [2.050, 0.110, 0.080], euler: [0, 0, 0], ke: 70, ce: 100 },
    { name: "T-14 Hull Rear Main Slope", frame: "hull", kind: "steel", pos: [0.006, 1.195, -3.950], size: [2.050, 0.880, 0.100], euler: [-17.5, 0, 0], ke: 70, ce: 100 },
    { name: "T-14 Hull Rear Lower Ramp", frame: "hull", kind: "steel", pos: [0.006, 0.672, -3.628], size: [1.930, 0.620, 0.080], euler: [-55.3, 0, 0], ke: 60, ce: 90 },
    { name: "T-14 Hull Belly", frame: "hull", kind: "steel", pos: [0.006, 0.490, -0.250], size: [1.900, 0.080, 6.320], euler: [0, 0, 0], ke: 50, ce: 80 },
    { name: "T-14 Crew Capsule Rear Bulkhead", frame: "hull", kind: "composite", pos: [0.006, 1.045, 1.120], size: [1.980, 1.120, 0.120], euler: [0, 0, 0], ke: 180, ce: 250 },

    // Turret (23 CAD-fitted faceted stealth shell & bustle plates; NO turret ERA, zero protruding corners)
    { name: "Unmanned Turret Front Glacis Shield", frame: "turret", kind: "composite", pos: [0.005, 0.725, 0.840], size: [0.740, 0.360, 0.055], euler: [-34.6, 0.5, 0.0], ke: 280, ce: 480 },
    { name: "Unmanned Turret Left Cheek (Upper)", frame: "turret", kind: "composite", pos: [-0.590, 0.675, 0.835], size: [0.440, 0.380, 0.055], euler: [-32.5, -28.3, 0.0], ke: 260, ce: 450 },
    { name: "Unmanned Turret Right Cheek (Upper)", frame: "turret", kind: "composite", pos: [0.560, 0.660, 0.815], size: [0.420, 0.360, 0.055], euler: [-32.5, 28.3, 0.0], ke: 260, ce: 450 },
    { name: "Unmanned Turret Left Cheek Flank", frame: "turret", kind: "composite", pos: [-0.840, 0.680, 0.595], size: [0.460, 0.400, 0.055], euler: [-31.2, -38.0, 0.0], ke: 220, ce: 380 },
    { name: "Unmanned Turret Right Cheek Flank", frame: "turret", kind: "composite", pos: [0.815, 0.665, 0.585], size: [0.450, 0.390, 0.055], euler: [-31.2, 38.0, 0.0], ke: 220, ce: 380 },
    { name: "Unmanned Turret Left Front Chin", frame: "turret", kind: "composite", pos: [-0.630, 0.395, 0.960], size: [0.400, 0.190, 0.050], euler: [18.1, -28.0, 0.0], ke: 200, ce: 340 },
    { name: "Unmanned Turret Right Front Chin", frame: "turret", kind: "composite", pos: [0.640, 0.395, 0.960], size: [0.400, 0.190, 0.050], euler: [18.1, 28.0, 0.0], ke: 200, ce: 340 },
    { name: "Unmanned Turret Left Side Fwd Shroud", frame: "turret", kind: "composite", pos: [-1.060, 0.675, 0.330], size: [0.420, 0.300, 0.050], euler: [-22.6, -73.5, 0.0], ke: 120, ce: 200 },
    { name: "Unmanned Turret Right Side Fwd Shroud", frame: "turret", kind: "composite", pos: [1.035, 0.670, 0.320], size: [0.420, 0.300, 0.050], euler: [-22.6, 73.5, 0.0], ke: 120, ce: 200 },
    { name: "Unmanned Turret Left Side Main Shroud", frame: "turret", kind: "composite", pos: [-1.295, 0.745, -0.430], size: [0.920, 0.340, 0.050], euler: [-4.0, -91.5, 0.0], ke: 110, ce: 180 },
    { name: "Unmanned Turret Right Side Main Shroud", frame: "turret", kind: "composite", pos: [1.265, 0.745, -0.400], size: [0.960, 0.340, 0.050], euler: [-5.1, 92.6, 0.0], ke: 110, ce: 180 },
    { name: "Unmanned Turret Left Lower Rear Flank", frame: "turret", kind: "steel", pos: [-0.985, 0.460, -0.965], size: [0.600, 0.380, 0.050], euler: [46.4, -129.4, 0.0], ke: 90, ce: 140 },
    { name: "Unmanned Turret Right Lower Rear Flank", frame: "turret", kind: "steel", pos: [0.925, 0.460, -0.965], size: [0.580, 0.360, 0.050], euler: [46.4, 129.4, 0.0], ke: 90, ce: 140 },
    { name: "Unmanned Turret Left Rear Taper", frame: "turret", kind: "steel", pos: [-0.990, 0.765, -1.275], size: [0.380, 0.230, 0.050], euler: [-0.3, -105.0, 0.0], ke: 85, ce: 130 },
    { name: "Unmanned Turret Right Rear Taper", frame: "turret", kind: "steel", pos: [0.900, 0.765, -1.305], size: [0.320, 0.210, 0.050], euler: [-2.9, 99.0, 0.0], ke: 85, ce: 130 },
    { name: "Unmanned Turret Main Roof", frame: "turret", kind: "steel", pos: [-0.025, 0.920, -0.680], size: [1.460, 0.055, 1.400], euler: [0, 0, 0], ke: 65, ce: 100 },
    { name: "Unmanned Turret Forward Sloped Roof", frame: "turret", kind: "steel", pos: [-0.010, 0.895, 0.340], size: [1.140, 0.055, 0.620], euler: [6.0, 0, 0], ke: 65, ce: 100 },
    { name: "Unmanned Turret Bustle Roof", frame: "turret", kind: "steel", pos: [-0.040, 0.975, -2.060], size: [1.680, 0.055, 1.180], euler: [0, 0, 0], ke: 55, ce: 90 },
    { name: "Unmanned Turret Bustle Floor", frame: "turret", kind: "steel", pos: [-0.040, 0.625, -1.940], size: [1.600, 0.045, 0.880], euler: [0, 0, 0], ke: 45, ce: 75 },
    { name: "Unmanned Turret Bustle Side L", frame: "turret", kind: "steel", pos: [-0.915, 0.840, -2.060], size: [1.020, 0.280, 0.050], euler: [-4.5, -92.0, 0.0], ke: 50, ce: 80 },
    { name: "Unmanned Turret Bustle Side R", frame: "turret", kind: "steel", pos: [0.830, 0.840, -2.060], size: [1.020, 0.280, 0.050], euler: [-4.0, 92.0, 0.0], ke: 50, ce: 80 },
    { name: "Unmanned Turret Bustle Rear Upper", frame: "turret", kind: "steel", pos: [-0.035, 0.925, -2.775], size: [1.580, 0.160, 0.050], euler: [8.9, 179.4, 0.0], ke: 50, ce: 80 },
    { name: "Unmanned Turret Bustle Rear Lower Bevel", frame: "turret", kind: "steel", pos: [-0.035, 0.770, -2.695], size: [1.580, 0.230, 0.050], euler: [37.3, 179.0, 0.0], ke: 50, ce: 80 },

    // Gun (1)
    { name: "2A82-1M Gun Mantlet", frame: "gun", kind: "composite", pos: [0, 0.00, 0.16], size: [0.56, 0.36, 0.58], euler: [0, 0, 0], ke: 320, ce: 480 }
  ];

  // 7 exact Malachit Front ERA blocks matched to hull.t14mesh seams
  var frontEraX = [-0.782, -0.514, -0.251, 0.011, 0.271, 0.533, 0.799];
  var frontEraW = [0.256, 0.252, 0.252, 0.252, 0.252, 0.252, 0.256];
  for (var f = 0; f < frontEraX.length; f++) {
    armorPlates.push({
      name: "Malachit Front ERA #" + (f + 1),
      frame: "hull",
      kind: "era",
      pos: [frontEraX[f], 1.267, 3.457],
      size: [frontEraW[f], 0.06, 0.835],
      euler: [23.7, 0, 0],
      ke: 260,
      ce: 550
    });
  }

  // Front-most corner side ERA block (#0 Left & #0 Right, upright flush with vertical nose/back seams Z=[3.40..3.90])
  armorPlates.push({
    name: "Malachit Left Side ERA #0 (Front Corner)",
    frame: "hull",
    kind: "era",
    pos: [-1.718, 1.09, 3.648],
    size: [0.216, 0.44, 0.50],
    euler: [0, 0, 0],
    ke: 200,
    ce: 600
  });
  armorPlates.push({
    name: "Malachit Right Side ERA #0 (Front Corner)",
    frame: "hull",
    kind: "era",
    pos: [1.718, 1.09, 3.648],
    size: [0.216, 0.44, 0.50],
    euler: [0, 0, 0],
    ke: 200,
    ce: 600
  });

  // 9 precision-fitted Malachit Side ERA tiles per side (exact tex=5 seams from hull.t14mesh)
  var sideEraCZ = [3.139, 2.613, 2.094, 1.588, 1.074, 0.556, 0.034, -0.488, -1.009];
  var sideEraLZ = [0.522, 0.526, 0.506, 0.503, 0.514, 0.522, 0.521, 0.523, 0.520];
  var sideEraCY = [1.183, 1.186, 1.186, 1.187, 1.160, 1.160, 1.160, 1.160, 1.160];
  var sideEraHY = [0.648, 0.655, 0.656, 0.658, 0.624, 0.624, 0.624, 0.624, 0.624];
  var sideEraX  = [1.754, 1.718, 1.718, 1.718, 1.718, 1.718, 1.718, 1.718, 1.718];
  var sideEraTX = [0.120, 0.192, 0.192, 0.192, 0.192, 0.192, 0.192, 0.192, 0.192];
  for (var s = 0; s < sideEraCZ.length; s++) {
    var lbl = (s === 0) ? "#1 (Front)" : ("#" + (s + 1));
    armorPlates.push({
      name: "Malachit Left Side ERA " + lbl,
      frame: "hull",
      kind: "era",
      pos: [-sideEraX[s], sideEraCY[s], sideEraCZ[s]],
      size: [sideEraTX[s], sideEraHY[s], sideEraLZ[s]],
      euler: [0, 0, 0],
      ke: 200,
      ce: 600
    });
    armorPlates.push({
      name: "Malachit Right Side ERA " + lbl,
      frame: "hull",
      kind: "era",
      pos: [sideEraX[s], sideEraCY[s], sideEraCZ[s]],
      size: [sideEraTX[s], sideEraHY[s], sideEraLZ[s]],
      euler: [0, 0, 0],
      ke: 200,
      ce: 600
    });
  }

  // v1.5.4 crew capsule seats moved forward +0.32m, Gunner/Commander feet-aligned & scaled to match Driver
  var crewMembers = [
    {
      name: "Driver (Kapsul Tengah)",
      frame: "hull",
      target: [0.00, 0.54, 1.94],
      min: [-0.26, 0.54, 1.54],
      max: [0.26, 1.48, 2.34],
      color: "#38bdf8",
      note: "Posisi v1.5.4 maju +0.32m di belakang glacis depan (tengah)."
    },
    {
      name: "Gunner (Kapsul Kiri)",
      frame: "hull",
      target: [-0.60, 0.58, 1.80],
      min: [-0.86, 0.58, 1.44],
      max: [-0.34, 1.52, 2.16],
      color: "#60a5fa",
      note: "Posisi v1.5.4 maju +0.32m, sejajar tinggi kaki & ukuran Driver."
    },
    {
      name: "Commander (Kapsul Kanan)",
      frame: "hull",
      target: [0.60, 0.58, 1.80],
      min: [0.34, 0.58, 1.44],
      max: [0.86, 1.52, 2.16],
      color: "#818cf8",
      note: "Posisi v1.5.4 maju +0.32m, sejajar tinggi kaki & ukuran Driver."
    }
  ];

  // Key functional weapons, muzzles, optics & hitzone markers
  var markers = [
    {
      name: "Muzzle 125mm 2A82-1M",
      frame: "gun",
      pos: [0, 0, PIVOTS.muzzleLocalZ],
      color: "#ef4444",
      rayLen: 1.6,
      note: "Titik keluar peluru utama 3BM69 Vacuum-1 (2050 m/s, 900mm pen)."
    },
    {
      name: "Muzzle RWS 12.7mm Kord",
      frame: "rwsGunPitch",
      pos: PIVOTS.rwsMuzzleInGunPivot,
      color: "#facc15",
      rayLen: 1.2,
      note: "Senjata atap terpisah Role=RoofGun (elevasi di trunnion #6 Z=-1.496), 300-rd B-32 AP-I."
    },
    {
      name: "Optik Gunner Irbis-K",
      frame: "turret",
      pos: PIVOTS.gunnerSightLocal,
      color: "#22d3ee",
      rayLen: 0.9,
      note: "Saluran TVD B&W 960x540, zoom 6.0x / 13.3x / 26.7x / 52.2x."
    },
    {
      name: "Kamera PKP RWS Day/TVD",
      frame: "rwsPitch",
      pos: PIVOTS.rwsOpticInRig,
      color: "#38c172",
      rayLen: 0.8,
      note: "Tepat di depan kaca optik CITV (turret local: 0.395, 1.41, -0.972)."
    },
    {
      name: "Commander Hatch Pop-Up",
      frame: "hull",
      pos: [0.78, 2.08, 1.80],
      color: "#a78bfa",
      rayLen: 0.9,
      note: "Kamera turned-out komandan dipindah ke palka kanan hull (lepas dari turret)."
    }
  ];

  window.T14_DATA = {
    pivots: PIVOTS,
    xrayColors: XRAY_COLORS,
    armorColors: ARMOR_COLORS,
    xrayModules: xrayModules,
    armorPlates: armorPlates,
    crewMembers: crewMembers,
    markers: markers
  };
})();
