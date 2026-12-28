// Exact geometric constants, armor plates, X-Ray interior modules, crew capsule bounds,
// and weapon/optic mounts synced 1:1 from T14Armata.cs v1.9.14 and hull/turret/gun.t14mesh (Unity LH meters: +X right, +Y up, +Z forward).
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
    al_frame: "#8c7038",
    al_inner: "#e69e1f",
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

  // 73 exact T-14 X-Ray Interior Modules synced 1:1 from T14Armata.cs v1.9.12 (BuildT14XrayInteriorModules)
  var xrayModules = [
    // Hull Crew Bulkhead, Powerpack & Fuel
    { name: "Crew Capsule Rear Firewall", id: "T14_Xray_CrewBulkhead", frame: "hull", shape: "cube", pos: [0.006, 1.06, 1.12], size: [1.84, 1.04, 0.08], euler: [0, 0, 0], mat: "bulkhead", note: "Sekat lapis baja di Z=1.12m (bebas di antara kru Z<=1.58m & carousel Z<=0.67m)." },
    { name: "Carousel Baseplate", id: "T14_Xray_CarouselBaseplate", frame: "hull", shape: "cylinder", pos: [0.006, 0.60, -0.05], size: [1.44, 0.03, 1.44], euler: [0, 0, 0], mat: "al_frame", note: "Pelat dasar carousel vertikal kustom T-14 2A82-1M (bukan T-80B MZ)." },
    { name: "Carousel Spindle", id: "T14_Xray_CarouselSpindle", frame: "hull", shape: "cylinder", pos: [0.006, 0.91, -0.05], size: [0.24, 0.31, 0.24], euler: [0, 0, 0], mat: "tdrive", note: "Poros motor elektrik carousel vertikal 32 butir." },
    { name: "Carousel Top Ring", id: "T14_Xray_CarouselTopRing", frame: "hull", shape: "cylinder", pos: [0.006, 1.21, -0.05], size: [1.40, 0.025, 1.40], euler: [0, 0, 0], mat: "al_frame", note: "Cincin pengunci atas 32 kaset amunisi." },
    { name: "Hoist Rail Kiri", id: "T14_Xray_HoistRail_L", frame: "hull", shape: "cube", pos: [-0.140, 1.30, -0.34], size: [0.055, 0.50, 0.08], euler: [0, 0, 0], mat: "al_frame", note: "Rel vertikal kembar elevator pengumpan proyektil." },
    { name: "Hoist Rail Kanan", id: "T14_Xray_HoistRail_R", frame: "hull", shape: "cube", pos: [0.152, 1.30, -0.34], size: [0.055, 0.50, 0.08], euler: [0, 0, 0], mat: "al_frame", note: "Rel vertikal kembar elevator pengumpan proyektil." },
    { name: "Ammo Hoist Carriage", id: "T14_Xray_AmmoHoistCarriage", frame: "hull", shape: "cube", pos: [0.006, 1.24, -0.34], size: [0.26, 0.16, 0.18], euler: [0, 0, 0], mat: "autoloader", note: "Kereta lift pengangkat kaset ke breech 2A82-1M." },
    { name: "A-85-3A X-12 Engine (1500 hp)", id: "T14_Xray_X12Engine", frame: "hull", shape: "cube", pos: [0.006, 1.04, -2.38], size: [1.10, 0.84, 1.64], euler: [0, 0, 0], mat: "engine", note: "Blok mesin X-12 diesel 1.500 hp." },
    { name: "Radiator Kiri", id: "T14_Xray_Radiator_L", frame: "hull", shape: "cube", pos: [-0.720, 1.12, -2.45], size: [0.24, 0.62, 1.56], euler: [0, 0, 0], mat: "radiator", note: "Pendingin mesin kiri (bersih di dalam dinding rear lower -0.885m)." },
    { name: "Radiator Kanan", id: "T14_Xray_Radiator_R", frame: "hull", shape: "cube", pos: [0.732, 1.12, -2.45], size: [0.24, 0.62, 1.56], euler: [0, 0, 0], mat: "radiator", note: "Pendingin mesin kanan (bersih di dalam dinding rear lower +0.897m)." },
    { name: "Cross-Drive Transmission", id: "T14_Xray_Transmission", frame: "hull", shape: "cube", pos: [0.006, 1.04, -3.52], size: [1.68, 0.54, 0.50], euler: [0, 0, 0], mat: "trans", note: "Transmisi bidirectional 78 km/h maju & mundur." },
    { name: "Tangki Bahan Bakar Kiri", id: "T14_Xray_Fuel_L", frame: "hull", shape: "cube", pos: [-0.845, 1.08, -0.35], size: [0.14, 0.54, 1.44], euler: [0, 0, 0], mat: "fuel", note: "Tangki BBM lambung kiri (sisi luar -0.915m < -0.963m dinding dalam)." },
    { name: "Tangki Bahan Bakar Kanan", id: "T14_Xray_Fuel_R", frame: "hull", shape: "cube", pos: [0.857, 1.08, -0.35], size: [0.14, 0.54, 1.44], euler: [0, 0, 0], mat: "fuel", note: "Tangki BBM lambung kanan (sisi luar +0.927m < +0.979m dinding dalam)." },

    // Turret Ring, Chain Rammer & Optics
    { name: "Unmanned Turret Ring", id: "T14_Xray_TurretRing", frame: "turret", shape: "cylinder", pos: [0, 0.14, 0], size: [1.68, 0.10, 1.68], euler: [0, 0, 0], mat: "tdrive", note: "Cincin penggerak elektrik turret tak berawak." },
    { name: "2A82-1M Chain Rammer", id: "T14_Xray_ChainRammer", frame: "turret", shape: "cube", pos: [0, 0.50, -0.78], size: [0.34, 0.22, 0.96], euler: [0, 0, 0], mat: "autoloader", note: "Pendorong rantai linear otomatis siklus 5.5 detik." },
    { name: "Feed Rail Kiri", id: "T14_Xray_FeedRail_L", frame: "turret", shape: "cube", pos: [-0.20, 0.44, -0.58], size: [0.045, 0.10, 0.88], euler: [0, 0, 0], mat: "al_frame", note: "Rel pemandu amunisi kiri di turret." },
    { name: "Feed Rail Kanan", id: "T14_Xray_FeedRail_R", frame: "turret", shape: "cube", pos: [0.20, 0.44, -0.58], size: [0.045, 0.10, 0.88], euler: [0, 0, 0], mat: "al_frame", note: "Rel pemandu amunisi kanan di turret." },
    { name: "Rammer Servo Motor", id: "T14_Xray_RammerMotor", frame: "turret", shape: "cylinder", pos: [0, 0.62, -1.04], size: [0.18, 0.18, 0.18], euler: [90, 0, 0], mat: "tdrive", note: "Motor servo penggerak chain rammer." },
    { name: "Digital FCS Core", id: "T14_Xray_DigitalFCS", frame: "turret", shape: "cube", pos: [-0.74, 0.50, -0.35], size: [0.46, 0.40, 0.78], euler: [0, 0, 0], mat: "fcs", note: "Komputer balistik, lead dinamis, & pelacak target." },
    { name: "Optik Irbis-K Gunner", id: "T14_Xray_IrbisK_Optic", frame: "turret", shape: "cube", pos: [-0.66, 0.69, 0.44], size: [0.30, 0.26, 0.48], euler: [0, 0, 0], mat: "fcs", note: "TVD HD 1920x1080 gaya Puma VJTF (WHOT/BHOT, _FLIR_Polarity)." },
    { name: "CITV / RWS Panoramic Pod", id: "T14_Xray_CITV_RWS_Pod", frame: "turret", shape: "cylinder", pos: [0.395, 1.41, -1.152], size: [0.38, 0.16, 0.38], euler: [0, 0, 0], mat: "fcs", note: "Pedestal & optik panoramik 360 deg gyro-stabilized + LRF." },
    { name: "12.7mm Kord RWS Receiver", id: "T14_Xray_KordRWS", frame: "turret", shape: "cube", pos: [0.113, 1.45, -1.41], size: [0.18, 0.22, 0.64], euler: [0, 0, 0], mat: "breech", note: "Cradle, receiver & laras Kord (trunnion #6)." },
    { name: "Turret Rear Electronics Bustle", id: "T14_Xray_TurretBustle", frame: "turret", shape: "cube", pos: [0, 0.76, -2.04], size: [1.38, 0.38, 1.02], euler: [0, 0, 0], mat: "bustle", note: "Elektronik belakang & APU turret." },

    // 4 Afghanit AESA Radars
    { name: "Afghanit Radar Depan Kiri", id: "T14_Xray_AfghanitRadar_FL", frame: "turret", shape: "cube", pos: [-1.097, 0.966, 0.098], size: [0.295, 0.168, 0.036], euler: [-26.9, -43.0, 0], mat: "afghanit", note: "Panel radar AESA Afghanit depan kiri." },
    { name: "Afghanit Radar Depan Kanan", id: "T14_Xray_AfghanitRadar_FR", frame: "turret", shape: "cube", pos: [1.091, 0.961, 0.135], size: [0.295, 0.172, 0.036], euler: [-31.4, 46.1, 0], mat: "afghanit", note: "Panel radar AESA Afghanit depan kanan." },
    { name: "Afghanit Radar Samping Kiri", id: "T14_Xray_AfghanitRadar_SL", frame: "turret", shape: "cube", pos: [-1.178, 0.754, -1.072], size: [0.295, 0.166, 0.036], euler: [-24.7, -134.8, 0], mat: "afghanit", note: "Panel radar AESA Afghanit belakang kiri." },
    { name: "Afghanit Radar Samping Kanan", id: "T14_Xray_AfghanitRadar_SR", frame: "turret", shape: "cube", pos: [1.115, 0.749, -1.064], size: [0.290, 0.164, 0.036], euler: [-25.3, 135.0, 0], mat: "afghanit", note: "Panel radar AESA Afghanit belakang kanan." },

    // 3 Smoke/Aerosol Grenade Launchers (48 grenades total)
    { name: "Smoke Pod 3x4 Kiri (12 rd)", id: "T14_Xray_SmokePod_L", frame: "turret", shape: "cube", pos: [-1.045, 1.062, -0.805], size: [0.330, 0.245, 0.323], euler: [0, -125.0, 0], mat: "smoke", note: "Pod granat asap 12-tabung kiri." },
    { name: "Smoke Pod 3x4 Kanan (12 rd)", id: "T14_Xray_SmokePod_R", frame: "turret", shape: "cube", pos: [0.999, 1.062, -0.803], size: [0.332, 0.245, 0.332], euler: [0, 135.0, 0], mat: "smoke", note: "Pod granat asap 12-tabung kanan." },
    { name: "Smoke Mortar Atap 3x8 Kiri (24 rd)", id: "T14_Xray_SmokeMortar_L", frame: "turret", shape: "cube", pos: [-0.762, 0.805, -1.191], size: [0.191, 0.227, 0.506], euler: [0, -33.02, 0], mat: "smoke", note: "Mortar asap atap 24-tabung kiri." },

    // Gun Breech
    { name: "Breech 125mm 2A82-1M", id: "T14_Xray_2A82_Breech", frame: "gun", shape: "cube", pos: [0, 0.02, -0.45], size: [0.40, 0.38, 1.02], euler: [0, 0, 0], mat: "breech", note: "Breech & silinder rekoil meriam smoothbore 2A82-1M (tanpa coax)." }
  ];

  // Append 32 upright cassette tubes matching GetT14CarouselSlotLocalPos (20 outer r=0.60 + 12 inner r=0.42)
  for (var ci = 0; ci < 32; ci++) {
    var rad, rr, matKey;
    if (ci < 20) {
      rad = (ci * (360 / 20)) * Math.PI / 180;
      rr = 0.60;
      matKey = "autoloader";
    } else {
      rad = ((ci - 20 + 0.5) * (360 / 12)) * Math.PI / 180;
      rr = 0.42;
      matKey = "al_inner";
    }
    xrayModules.push({
      name: "Kaset Carousel #" + (ci + 1),
      id: "T14_Xray_Cassette_" + (ci + 1 < 10 ? "0" : "") + (ci + 1),
      frame: "hull",
      shape: "cylinder",
      pos: [0.006 + Math.sin(rad) * rr, 0.57 + 0.33, -0.05 + Math.cos(rad) * rr],
      size: [0.118, 0.295, 0.118],
      euler: [0, 0, 0],
      mat: matKey,
      note: (ci < 20 ? "Cincin luar carousel kustom (20 kaset)." : "Cincin dalam carousel kustom (12 kaset).")
    });
  }

  // Append exact 10 Afghanit Launcher Tubes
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
      note: "Tabung interceptor Afghanit kiri (hanya APFSDS/kaliber >=70mm & ATGM)."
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
      note: "Tabung interceptor Afghanit kanan (hanya APFSDS/kaliber >=70mm & ATGM)."
    });
  }

  // 92 exact CAD-raycasted Armor & Malachit ERA Plates synced 1:1 from T14Armata.cs v1.9.13 (incl. Nose Pike Composite Core!)
  var armorPlates = [
    // Front hull composite deck, cheek wings, upper/lower glacis, nose beak & belly nose
    { name: "T-14 Composite Upper Deck", frame: "hull", kind: "composite", pos: [0.006, 1.495, 2.600], size: [2.010, 0.080, 0.920], euler: [10.7, 0, 0], ke: 680, ce: 860 },
    { name: "T-14 Front Left Upper Sponson", frame: "hull", kind: "composite", pos: [-1.295, 1.415, 3.130], size: [0.580, 0.075, 0.640], euler: [9.9, 0, 0], ke: 190, ce: 320 },
    { name: "T-14 Front Right Upper Sponson", frame: "hull", kind: "composite", pos: [1.310, 1.415, 3.130], size: [0.580, 0.075, 0.640], euler: [9.9, 0, 0], ke: 190, ce: 320 },
    { name: "T-14 Composite Upper Glacis", frame: "hull", kind: "composite", pos: [0.006, 1.131, 3.398], size: [1.900, 0.150, 0.860], euler: [23.7, 0, 0], ke: 780, ce: 980 },
    { name: "T-14 Front Nose Beak Lip", frame: "hull", kind: "steel", pos: [0.006, 1.042, 3.852], size: [1.920, 0.072, 0.110], euler: [23.7, 0, 0], ke: 480, ce: 620 },
    { name: "T-14 Composite Lower Glacis", frame: "hull", kind: "composite", pos: [0.006, 0.834, 3.401], size: [1.920, 0.150, 0.960], euler: [-31.5, 0, 0], ke: 460, ce: 620 },
    { name: "T-14 Nose Pike Composite Core", frame: "hull", kind: "composite", pos: [0.008, 0.964, 3.160], size: [1.920, 0.569, 0.541], euler: [0, 0, 0], wedgeYZ: [[2.980, 0.664], [3.521, 0.995], [2.980, 1.233]], ke: 520, ce: 720 },
    { name: "T-14 Composite Belly Nose", frame: "hull", kind: "composite", pos: [0.006, 0.528, 2.915], size: [1.900, 0.080, 0.280], euler: [-12.5, 0, 0], ke: 180, ce: 240 },
    { name: "T-14 Front Left Cheek Wing", frame: "hull", kind: "composite", pos: [-1.260, 1.244, 3.665], size: [0.610, 0.120, 0.440], euler: [25.4, 0, 0], ke: 520, ce: 720 },
    { name: "T-14 Front Right Cheek Wing", frame: "hull", kind: "composite", pos: [1.275, 1.244, 3.665], size: [0.610, 0.120, 0.440], euler: [25.4, 0, 0], ke: 520, ce: 720 },

    // Inner hull tub sides strictly inside track corridor (L track -1.032, R track +1.053)
    { name: "T-14 Left Hull Side (Turret Well Upper)", frame: "hull", kind: "composite", pos: [-0.996, 1.273, -0.125], size: [0.065, 0.645, 2.250], euler: [0, 0, 0], ke: 150, ce: 240 },
    { name: "T-14 Right Hull Side (Turret Well Upper)", frame: "hull", kind: "composite", pos: [1.012, 1.273, -0.125], size: [0.065, 0.645, 2.250], euler: [0, 0, 0], ke: 150, ce: 240 },
    { name: "T-14 Left Hull Side (Turret Well Lower Sloped)", frame: "hull", kind: "composite", pos: [-0.955, 0.710, -0.125], size: [0.065, 0.505, 2.250], euler: [0, 0, -9.8], ke: 130, ce: 190 },
    { name: "T-14 Right Hull Side (Turret Well Lower Sloped)", frame: "hull", kind: "composite", pos: [0.971, 0.710, -0.125], size: [0.065, 0.505, 2.250], euler: [0, 0, 9.8], ke: 130, ce: 190 },
    { name: "T-14 Left Hull Side (Capsule Upper)", frame: "hull", kind: "composite", pos: [-0.996, 1.303, 1.575], size: [0.065, 0.705, 1.150], euler: [0, 0, 0], ke: 180, ce: 290 },
    { name: "T-14 Right Hull Side (Capsule Upper)", frame: "hull", kind: "composite", pos: [1.012, 1.303, 1.575], size: [0.065, 0.705, 1.150], euler: [0, 0, 0], ke: 180, ce: 290 },
    { name: "T-14 Left Hull Side (Capsule Lower Sloped)", frame: "hull", kind: "composite", pos: [-0.955, 0.710, 1.575], size: [0.065, 0.505, 1.150], euler: [0, 0, -9.8], ke: 160, ce: 240 },
    { name: "T-14 Right Hull Side (Capsule Lower Sloped)", frame: "hull", kind: "composite", pos: [0.971, 0.710, 1.575], size: [0.065, 0.505, 1.150], euler: [0, 0, 9.8], ke: 160, ce: 240 },
    { name: "T-14 Left Hull Side (Engine Rear Upper)", frame: "hull", kind: "composite", pos: [-0.996, 1.373, -2.650], size: [0.065, 0.705, 2.800], euler: [0, 0, 0], ke: 105, ce: 165 },
    { name: "T-14 Right Hull Side (Engine Rear Upper)", frame: "hull", kind: "composite", pos: [1.012, 1.373, -2.650], size: [0.065, 0.705, 2.800], euler: [0, 0, 0], ke: 105, ce: 165 },
    { name: "T-14 Left Hull Side (Engine Rear Lower)", frame: "hull", kind: "composite", pos: [-0.918, 0.745, -2.475], size: [0.065, 0.570, 2.450], euler: [0, 0, 0], ke: 95, ce: 145 },
    { name: "T-14 Right Hull Side (Engine Rear Lower)", frame: "hull", kind: "composite", pos: [0.930, 0.745, -2.475], size: [0.065, 0.570, 2.450], euler: [0, 0, 0], ke: 95, ce: 145 },
    { name: "T-14 Left Hull Side (Front Upper)", frame: "hull", kind: "composite", pos: [-0.996, 1.215, 2.575], size: [0.065, 0.530, 0.850], euler: [0, 0, 0], ke: 160, ce: 250 },
    { name: "T-14 Right Hull Side (Front Upper)", frame: "hull", kind: "composite", pos: [1.012, 1.215, 2.575], size: [0.065, 0.530, 0.850], euler: [0, 0, 0], ke: 160, ce: 250 },
    { name: "T-14 Left Hull Side (Front Lower Sloped)", frame: "hull", kind: "composite", pos: [-0.955, 0.710, 2.575], size: [0.065, 0.505, 0.850], euler: [0, 0, -9.8], ke: 140, ce: 210 },
    { name: "T-14 Right Hull Side (Front Lower Sloped)", frame: "hull", kind: "composite", pos: [0.971, 0.710, 2.575], size: [0.065, 0.505, 0.850], euler: [0, 0, 9.8], ke: 140, ce: 210 },
    { name: "T-14 Left Hull Side (Front Bow)", frame: "hull", kind: "composite", pos: [-0.996, 0.981, 3.317], size: [0.065, 0.988, 0.890], euler: [0, 0, 0], wedgeYZ: [[3.000, 0.459], [3.890, 1.041], [3.020, 1.435]], ke: 160, ce: 250 },
    { name: "T-14 Right Hull Side (Front Bow)", frame: "hull", kind: "composite", pos: [1.012, 0.981, 3.317], size: [0.065, 0.988, 0.890], euler: [0, 0, 0], wedgeYZ: [[3.000, 0.459], [3.890, 1.041], [3.020, 1.435]], ke: 160, ce: 250 },

    // Lower Composite Side Skirt backing strips
    { name: "T-14 Left Lower Track Skirt", frame: "hull", kind: "composite", pos: [-1.695, 0.689, 0.790], size: [0.045, 0.372, 4.120], euler: [0, 0, 0], ke: 45, ce: 90 },
    { name: "T-14 Right Lower Track Skirt", frame: "hull", kind: "composite", pos: [1.716, 0.689, 0.790], size: [0.045, 0.372, 4.120], euler: [0, 0, 0], ke: 45, ce: 90 },

    // Outer rear slat armor cages (asymmetry-matched L=-1.892, R=+1.919)
    { name: "T-14 Left Rear Slat Armor", frame: "hull", kind: "slat", pos: [-1.832, 1.265, -2.820], size: [0.120, 0.770, 3.040], euler: [0, 0, 0], ke: 30, ce: 320 },
    { name: "T-14 Right Rear Slat Armor", frame: "hull", kind: "slat", pos: [1.859, 1.265, -2.820], size: [0.120, 0.770, 3.040], euler: [0, 0, 0], ke: 30, ce: 320 },

    // Stepped Roofs, Rear Slope, Belly & Bulkhead
    { name: "T-14 Crew Capsule Roof (Malachit)", frame: "hull", kind: "composite", pos: [0.006, 1.615, 1.575], size: [2.040, 0.080, 1.150], euler: [0, 0, 0], ke: 120, ce: 220 },
    { name: "T-14 Turret Well Deck Roof", frame: "hull", kind: "composite", pos: [0.006, 1.561, -0.125], size: [2.040, 0.080, 2.250], euler: [0, 0, 0], ke: 85, ce: 140 },
    { name: "T-14 Engine Deck Roof", frame: "hull", kind: "steel", pos: [0.006, 1.695, -2.635], size: [2.040, 0.080, 2.770], euler: [0, 0, 0], ke: 65, ce: 100 },
    { name: "T-14 Hull Rear Upper Lip", frame: "hull", kind: "steel", pos: [0.006, 1.595, -4.160], size: [2.020, 0.240, 0.140], euler: [-15.0, 0, 0], ke: 75, ce: 110 },
    { name: "T-14 Hull Rear Main Slope", frame: "hull", kind: "steel", pos: [0.006, 1.150, -4.030], size: [2.000, 0.860, 0.100], euler: [-18.0, 0, 0], ke: 75, ce: 110 },
    { name: "T-14 Hull Rear Lower Ramp", frame: "hull", kind: "steel", pos: [0.006, 0.635, -3.590], size: [1.900, 0.560, 0.080], euler: [-55.0, 0, 0], ke: 65, ce: 95 },
    { name: "T-14 Hull Belly", frame: "hull", kind: "steel", pos: [0.006, 0.494, -0.275], size: [1.900, 0.070, 6.250], euler: [0, 0, 0], ke: 55, ce: 90 },
    { name: "T-14 Crew Capsule Rear Bulkhead", frame: "hull", kind: "composite", pos: [0.006, 1.075, 1.120], size: [1.920, 1.100, 0.120], euler: [0, 0, 0], ke: 190, ce: 270 },

    // Turret (24 thin unmanned turret shell & bustle plates matching turret.t14mesh; authentic splinter/autocannon-proof shell, NO turret ERA)
    { name: "Unmanned Turret Front Glacis Shield", frame: "turret", kind: "composite", pos: [0.005, 0.770, 0.855], size: [0.760, 0.390, 0.070], euler: [-34.6, 0.5, 0.0], ke: 80, ce: 110 },
    { name: "Unmanned Turret Left Cheek (Upper)", frame: "turret", kind: "composite", pos: [-0.590, 0.710, 0.840], size: [0.440, 0.400, 0.065], euler: [-32.5, -28.3, 0.0], ke: 65, ce: 95 },
    { name: "Unmanned Turret Right Cheek (Upper)", frame: "turret", kind: "composite", pos: [0.560, 0.695, 0.825], size: [0.420, 0.380, 0.065], euler: [-32.5, 28.3, 0.0], ke: 65, ce: 95 },
    { name: "Unmanned Turret Left Cheek Flank", frame: "turret", kind: "composite", pos: [-0.845, 0.700, 0.595], size: [0.460, 0.420, 0.060], euler: [-31.2, -38.0, 0.0], ke: 50, ce: 75 },
    { name: "Unmanned Turret Right Cheek Flank", frame: "turret", kind: "composite", pos: [0.820, 0.685, 0.585], size: [0.450, 0.410, 0.060], euler: [-31.2, 38.0, 0.0], ke: 50, ce: 75 },
    { name: "Unmanned Turret Left Front Chin", frame: "turret", kind: "composite", pos: [-0.630, 0.405, 0.960], size: [0.410, 0.210, 0.055], euler: [18.1, -28.0, 0.0], ke: 45, ce: 65 },
    { name: "Unmanned Turret Right Front Chin", frame: "turret", kind: "composite", pos: [0.640, 0.405, 0.960], size: [0.410, 0.210, 0.055], euler: [18.1, 28.0, 0.0], ke: 45, ce: 65 },
    { name: "Unmanned Turret Left Side Fwd Shroud", frame: "turret", kind: "composite", pos: [-1.075, 0.695, 0.330], size: [0.440, 0.360, 0.055], euler: [-22.6, -73.5, 0.0], ke: 30, ce: 45 },
    { name: "Unmanned Turret Right Side Fwd Shroud", frame: "turret", kind: "composite", pos: [1.050, 0.690, 0.320], size: [0.440, 0.360, 0.055], euler: [-22.6, 73.5, 0.0], ke: 30, ce: 45 },
    { name: "Unmanned Turret Left Side Main Shroud", frame: "turret", kind: "composite", pos: [-1.335, 0.750, -0.425], size: [1.050, 0.560, 0.055], euler: [-4.0, -91.5, 0.0], ke: 25, ce: 40 },
    { name: "Unmanned Turret Right Side Main Shroud", frame: "turret", kind: "composite", pos: [1.315, 0.750, -0.415], size: [1.050, 0.560, 0.055], euler: [-5.1, 92.6, 0.0], ke: 25, ce: 40 },
    { name: "Unmanned Turret Left Lower Rear Flank", frame: "turret", kind: "steel", pos: [-0.985, 0.460, -0.965], size: [0.600, 0.380, 0.055], euler: [46.4, -129.4, 0.0], ke: 22, ce: 32 },
    { name: "Unmanned Turret Right Lower Rear Flank", frame: "turret", kind: "steel", pos: [0.925, 0.460, -0.965], size: [0.580, 0.360, 0.055], euler: [46.4, 129.4, 0.0], ke: 22, ce: 32 },
    { name: "Unmanned Turret Left Rear Taper", frame: "turret", kind: "steel", pos: [-0.990, 0.785, -1.275], size: [0.380, 0.280, 0.050], euler: [-0.3, -105.0, 0.0], ke: 20, ce: 30 },
    { name: "Unmanned Turret Right Rear Taper", frame: "turret", kind: "steel", pos: [0.900, 0.785, -1.305], size: [0.320, 0.260, 0.050], euler: [-2.9, 99.0, 0.0], ke: 20, ce: 30 },
    { name: "Unmanned Turret Main Roof", frame: "turret", kind: "steel", pos: [-0.015, 1.050, -0.575], size: [1.640, 0.060, 1.350], euler: [0, 0, 0], ke: 18, ce: 25 },
    { name: "Unmanned Turret Forward Sloped Roof", frame: "turret", kind: "steel", pos: [-0.010, 0.975, 0.510], size: [1.060, 0.055, 0.820], euler: [7.5, 0, 0], ke: 18, ce: 25 },
    { name: "Unmanned Turret Bustle Roof", frame: "turret", kind: "steel", pos: [-0.045, 1.005, -1.900], size: [1.760, 0.055, 1.300], euler: [0, 0, 0], ke: 15, ce: 22 },
    { name: "Unmanned Turret Bustle Floor", frame: "turret", kind: "steel", pos: [-0.045, 0.610, -1.950], size: [1.720, 0.045, 1.200], euler: [0, 0, 0], ke: 15, ce: 20 },
    { name: "Unmanned Turret Bustle Side L", frame: "turret", kind: "steel", pos: [-0.925, 0.825, -1.950], size: [1.220, 0.380, 0.050], euler: [-4.5, -92.0, 0.0], ke: 18, ce: 25 },
    { name: "Unmanned Turret Bustle Side R", frame: "turret", kind: "steel", pos: [0.840, 0.825, -1.950], size: [1.220, 0.380, 0.050], euler: [-4.0, 92.0, 0.0], ke: 18, ce: 25 },
    { name: "Unmanned Turret Bustle Rear Upper", frame: "turret", kind: "steel", pos: [-0.045, 0.925, -2.740], size: [1.660, 0.180, 0.050], euler: [8.9, 179.4, 0.0], ke: 18, ce: 25 },
    { name: "Unmanned Turret Bustle Rear Lower Bevel", frame: "turret", kind: "steel", pos: [-0.045, 0.770, -2.660], size: [1.660, 0.240, 0.050], euler: [37.3, 179.0, 0.0], ke: 18, ce: 25 },
    { name: "Unmanned Turret Base Ring Collar", frame: "turret", kind: "steel", pos: [0.000, 0.240, -0.050], size: [1.700, 0.220, 1.700], euler: [0, 0, 0], ke: 35, ce: 50 },

    // Gun Mantlet
    { name: "2A82-1M Gun Mantlet", frame: "gun", kind: "composite", pos: [0, 0.02, 0.18], size: [0.58, 0.38, 0.60], euler: [0, 0, 0], ke: 95, ce: 130 }
  ];

  // 7 exact Malachit Front ERA blocks (54mm thick flush with hull.t14mesh)
  var frontEraX = [-0.782, -0.514, -0.251, 0.011, 0.271, 0.533, 0.799];
  var frontEraW = [0.256, 0.252, 0.252, 0.252, 0.252, 0.252, 0.256];
  for (var f = 0; f < frontEraX.length; f++) {
    armorPlates.push({
      name: "Malachit Front ERA #" + (f + 1),
      frame: "hull",
      kind: "era",
      pos: [frontEraX[f], 1.225, 3.439],
      size: [frontEraW[f], 0.054, 0.835],
      euler: [23.7, 0, 0],
      ke: 260,
      ce: 580
    });
  }

  // Front-most corner side ERA #0 (L=[-1.813,-1.622], R=[+1.643,+1.834])
  armorPlates.push({
    name: "Malachit Left Side ERA #0 (Front Corner)",
    frame: "hull",
    kind: "era",
    pos: [-1.718, 1.091, 3.645],
    size: [0.192, 0.438, 0.490],
    euler: [0, 0, 0],
    ke: 220,
    ce: 620
  });
  armorPlates.push({
    name: "Malachit Right Side ERA #0 (Front Corner)",
    frame: "hull",
    kind: "era",
    pos: [1.739, 1.091, 3.645],
    size: [0.192, 0.438, 0.490],
    euler: [0, 0, 0],
    ke: 220,
    ce: 620
  });

  // 9 precision-fitted Malachit Side ERA tiles per side (asymmetric L=-1.814, R=+1.835)
  var sideEraCZ = [3.139, 2.613, 2.094, 1.588, 1.074, 0.556, 0.034, -0.488, -1.009];
  var sideEraLZ = [0.522, 0.526, 0.506, 0.503, 0.514, 0.522, 0.521, 0.523, 0.520];
  var sideEraCY = [1.158, 1.186, 1.186, 1.187, 1.187, 1.187, 1.187, 1.187, 1.187];
  var sideEraHY = [0.550, 0.618, 0.620, 0.622, 0.622, 0.622, 0.622, 0.622, 0.622];
  var sideEraXL = [1.754, 1.718, 1.718, 1.718, 1.718, 1.718, 1.718, 1.718, 1.718];
  var sideEraXR = [1.775, 1.739, 1.739, 1.739, 1.739, 1.739, 1.739, 1.739, 1.739];
  var sideEraTX = [0.120, 0.192, 0.192, 0.192, 0.192, 0.192, 0.192, 0.192, 0.192];
  for (var s = 0; s < sideEraCZ.length; s++) {
    var lbl = (s === 0) ? "#1 (Front)" : ("#" + (s + 1));
    armorPlates.push({
      name: "Malachit Left Side ERA " + lbl,
      frame: "hull",
      kind: "era",
      pos: [-sideEraXL[s], sideEraCY[s], sideEraCZ[s]],
      size: [sideEraTX[s], sideEraHY[s], sideEraLZ[s]],
      euler: [0, 0, 0],
      ke: 220,
      ce: 620
    });
    armorPlates.push({
      name: "Malachit Right Side ERA " + lbl,
      frame: "hull",
      kind: "era",
      pos: [sideEraXR[s], sideEraCY[s], sideEraCZ[s]],
      size: [sideEraTX[s], sideEraHY[s], sideEraLZ[s]],
      euler: [0, 0, 0],
      ke: 220,
      ce: 620
    });
  }

  // v1.9.12 crew capsule seats (scale=0.85x, headY=1.22m dead-level, pulled back clear of front glacis & roof!)
  var crewMembers = [
    {
      name: "Driver (Kapsul Tengah)",
      frame: "hull",
      target: [0.00, 0.54, 1.58],
      min: [-0.24, 0.54, 1.34],
      max: [0.24, 1.34, 2.22],
      color: "#38bdf8",
      note: "v1.9.12: scale 0.85x, headY=1.22m (crown ~1.34m, bebas 23cm dari atap kapsul & 50cm+ dari glacis)."
    },
    {
      name: "Gunner (Kapsul Kiri)",
      frame: "hull",
      target: [-0.56, 0.54, 1.56],
      min: [-0.80, 0.54, 1.32],
      max: [-0.32, 1.34, 2.20],
      color: "#60a5fa",
      note: "v1.9.12: scale 0.85x, headY=1.22m sejajar Driver & Commander."
    },
    {
      name: "Commander (Kapsul Kanan)",
      frame: "hull",
      target: [0.56, 0.54, 1.56],
      min: [0.32, 0.54, 1.32],
      max: [0.80, 1.34, 2.20],
      color: "#818cf8",
      note: "v1.9.12: scale 0.85x, headY=1.22m sejajar Driver & Gunner."
    }
  ];

  var markers = [
    {
      name: "Muzzle 125mm 2A82-1M",
      frame: "gun",
      pos: [0, 0, PIVOTS.muzzleLocalZ],
      color: "#ef4444",
      rayLen: 1.6,
      note: "Titik keluar 3BM70 Vacuum-2 (2050 m/s, 1000mm pen) & 3UBK25 Sokol-V ATGM."
    },
    {
      name: "Muzzle RWS 12.7mm Kord",
      frame: "rwsGunPitch",
      pos: PIVOTS.rwsMuzzleInGunPivot,
      color: "#facc15",
      rayLen: 1.2,
      note: "Role=RoofGun, LRF superelevation, audio diredam di mode sight."
    },
    {
      name: "Optik Gunner Irbis-K",
      frame: "turret",
      pos: PIVOTS.gunnerSightLocal,
      color: "#22d3ee",
      rayLen: 0.9,
      note: "TVD HD 1920x1080 gaya Puma VJTF, WHOT/BHOT [LCtrl+T], zoom 6x-52.2x."
    },
    {
      name: "Kamera PKP RWS Day/TVD",
      frame: "rwsPitch",
      pos: PIVOTS.rwsOpticInRig,
      color: "#38c172",
      rayLen: 0.8,
      note: "Gyro-stabilized 2-axis di atas CITV (turret local: 0.395, 1.41, -0.972)."
    },
    {
      name: "Commander Hatch Pop-Up",
      frame: "hull",
      pos: [0.78, 2.08, 1.80],
      color: "#a78bfa",
      rayLen: 0.9,
      note: "Palka kanan hull (tekan T dari hatch -> langsung masuk CITV 12.7mm RWS)."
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
