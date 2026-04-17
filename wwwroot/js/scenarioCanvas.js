window.scenarioCanvas = (() => {
  let host = null;
  let canvas = null;
  let ctx = null;
  let dotNetRef = null;

  let img = new Image();
  let imageLoaded = false;
  let displayScale = 1;

  let currentTool = "hazard";
  let currentHazardType = "BlindDriveway";

  let actions = [];
  let drawing = false;
  let startPoint = null;
  let previewAction = null;

  const styles = {
    BlindDriveway: { label: "Blind Driveway", color: "#ff4d4f", icon: "D" },
    Pedestrian: { label: "Pedestrian Risk", color: "#ff7a45", icon: "P" },
    HiddenVehicle: { label: "Hidden Vehicle", color: "#f759ab", icon: "V" },
    VisibilityObstruction: { label: "Visibility Obstruction", color: "#d29922", icon: "O" },
    MailboxStop: { label: "Mailbox / Stop Position", color: "#36cfc9", icon: "M" },
    OncomingDrift: { label: "Oncoming Vehicle Drift", color: "#597ef7", icon: "C" },
    NarrowRoad: { label: "Narrow Road / No Shoulder", color: "#9254de", icon: "N" },
    BackingRisk: { label: "Backing Risk", color: "#eb2f96", icon: "B" },
    SurfaceHazard: { label: "Surface / Pothole", color: "#13c2c2", icon: "S" }
  };

  function ensureCanvas(hostId) {
    host = document.getElementById(hostId);
    if (!host) {
      return;
    }

    host.innerHTML = "";
    canvas = document.createElement("canvas");
    canvas.width = 900;
    canvas.height = 550;
    host.appendChild(canvas);
    ctx = canvas.getContext("2d");

    attachEvents();
    drawPlaceholder();
  }

  function drawPlaceholder() {
    if (!ctx || !canvas) return;
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    ctx.fillStyle = "#0c1118";
    ctx.fillRect(0, 0, canvas.width, canvas.height);
    ctx.fillStyle = "#95a2b3";
    ctx.font = "20px Arial";
    ctx.fillText("Upload an image to begin.", 30, 40);
  }

  function refit() {
    if (!imageLoaded || !host || !canvas) return;

    const hostWidth = Math.max((host.clientWidth || 1100) - 24, 400);
    displayScale = Math.min(hostWidth / img.naturalWidth, 1);

    canvas.width = Math.round(img.naturalWidth * displayScale);
    canvas.height = Math.round(img.naturalHeight * displayScale);

    redraw();
  }

  function toNaturalPoint(clientX, clientY) {
    const rect = canvas.getBoundingClientRect();
    const x = (clientX - rect.left) / displayScale;
    const y = (clientY - rect.top) / displayScale;
    return { x, y };
  }

  function toDisplayPoint(x, y) {
    return {
      x: x * displayScale,
      y: y * displayScale
    };
  }

  function drawBaseImage() {
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    if (!imageLoaded) {
      drawPlaceholder();
      return;
    }

    ctx.drawImage(img, 0, 0, canvas.width, canvas.height);
  }

  function drawHazard(action) {
    const style = styles[action.hazardType] || styles.BlindDriveway;
    const point = toDisplayPoint(action.x1, action.y1);

    ctx.save();

    ctx.beginPath();
    ctx.arc(point.x, point.y, 16, 0, Math.PI * 2);
    ctx.fillStyle = style.color;
    ctx.fill();
    ctx.lineWidth = 3;
    ctx.strokeStyle = "#ffffff";
    ctx.stroke();

    ctx.fillStyle = "#ffffff";
    ctx.font = "bold 14px Arial";
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    ctx.fillText(style.icon, point.x, point.y);

    ctx.font = "bold 15px Arial";
    ctx.textAlign = "left";
    ctx.lineWidth = 4;
    ctx.strokeStyle = "rgba(0,0,0,0.78)";
    ctx.strokeText(style.label, point.x + 24, point.y);
    ctx.fillStyle = "#ffffff";
    ctx.fillText(style.label, point.x + 24, point.y);

    ctx.restore();
  }

  function drawArrow(action) {
    const a = toDisplayPoint(action.x1, action.y1);
    const b = toDisplayPoint(action.x2, action.y2);
    const angle = Math.atan2(b.y - a.y, b.x - a.x);
    const headLength = 18;

    ctx.save();
    ctx.strokeStyle = "#4ea1ff";
    ctx.fillStyle = "#4ea1ff";
    ctx.lineWidth = 5;
    ctx.lineCap = "round";

    ctx.beginPath();
    ctx.moveTo(a.x, a.y);
    ctx.lineTo(b.x, b.y);
    ctx.stroke();

    ctx.beginPath();
    ctx.moveTo(b.x, b.y);
    ctx.lineTo(
      b.x - headLength * Math.cos(angle - Math.PI / 6),
      b.y - headLength * Math.sin(angle - Math.PI / 6)
    );
    ctx.lineTo(
      b.x - headLength * Math.cos(angle + Math.PI / 6),
      b.y - headLength * Math.sin(angle + Math.PI / 6)
    );
    ctx.closePath();
    ctx.fill();

    ctx.restore();
  }

  function drawZone(action) {
    const a = toDisplayPoint(action.x1, action.y1);
    const b = toDisplayPoint(action.x2, action.y2);

    const x = Math.min(a.x, b.x);
    const y = Math.min(a.y, b.y);
    const w = Math.abs(b.x - a.x);
    const h = Math.abs(b.y - a.y);

    ctx.save();
    ctx.fillStyle = "rgba(255, 176, 32, 0.20)";
    ctx.strokeStyle = "#ffb020";
    ctx.lineWidth = 4;
    ctx.setLineDash([10, 6]);
    ctx.fillRect(x, y, w, h);
    ctx.strokeRect(x, y, w, h);
    ctx.setLineDash([]);
    ctx.font = "bold 16px Arial";
    ctx.fillStyle = "#ffb020";
    ctx.fillText("Danger Zone", x + 8, y + 22);
    ctx.restore();
  }

  function drawText(action) {
    const p = toDisplayPoint(action.x1, action.y1);

    ctx.save();
    ctx.font = "bold 18px Arial";
    ctx.lineWidth = 5;
    ctx.strokeStyle = "rgba(0,0,0,0.78)";
    ctx.strokeText(action.text || "", p.x, p.y);
    ctx.fillStyle = "#ffffff";
    ctx.fillText(action.text || "", p.x, p.y);
    ctx.restore();
  }

  function drawAction(action) {
    if (action.type === "hazard") drawHazard(action);
    if (action.type === "arrow") drawArrow(action);
    if (action.type === "zone") drawZone(action);
    if (action.type === "text") drawText(action);
  }

  function redraw() {
    if (!ctx) return;
    drawBaseImage();
    actions.forEach(drawAction);
    if (previewAction) {
      drawAction(previewAction);
    }
  }

  function syncActions() {
    if (!dotNetRef) return;
    dotNetRef.invokeMethodAsync("SyncActionsJson", JSON.stringify(actions));
  }

  function getPointerPosition(event) {
    if (event.touches && event.touches[0]) {
      return toNaturalPoint(event.touches[0].clientX, event.touches[0].clientY);
    }

    if (event.changedTouches && event.changedTouches[0]) {
      return toNaturalPoint(event.changedTouches[0].clientX, event.changedTouches[0].clientY);
    }

    return toNaturalPoint(event.clientX, event.clientY);
  }

  function hitTestAction(x, y) {
    const tolerance = 22 / displayScale;

    for (let i = actions.length - 1; i >= 0; i--) {
      const action = actions[i];

      if (action.type === "hazard") {
        const dx = x - action.x1;
        const dy = y - action.y1;
        if (Math.sqrt(dx * dx + dy * dy) <= tolerance) return i;
      }

      if (action.type === "text") {
        const width = Math.max((action.text || "").length * 12, 30) / displayScale;
        const height = 22 / displayScale;
        if (
          x >= action.x1 &&
          x <= action.x1 + width &&
          y >= action.y1 - height &&
          y <= action.y1 + 4 / displayScale
        ) return i;
      }

      if (action.type === "zone") {
        const zx = Math.min(action.x1, action.x2);
        const zy = Math.min(action.y1, action.y2);
        const zw = Math.abs(action.x2 - action.x1);
        const zh = Math.abs(action.y2 - action.y1);
        if (x >= zx && x <= zx + zw && y >= zy && y <= zy + zh) return i;
      }

      if (action.type === "arrow") {
        const minX = Math.min(action.x1, action.x2) - tolerance;
        const maxX = Math.max(action.x1, action.x2) + tolerance;
        const minY = Math.min(action.y1, action.y2) - tolerance;
        const maxY = Math.max(action.y1, action.y2) + tolerance;

        if (x >= minX && x <= maxX && y >= minY && y <= maxY) return i;
      }
    }

    return -1;
  }

  function onPointerDown(event) {
    if (!imageLoaded) return;
    event.preventDefault();

    const { x, y } = getPointerPosition(event);

    if (currentTool === "hazard") {
      actions.push({
        type: "hazard",
        x1: x,
        y1: y,
        x2: 0,
        y2: 0,
        text: "",
        hazardType: currentHazardType
      });

      redraw();
      syncActions();
      return;
    }

    if (currentTool === "text") {
      const text = window.prompt("Enter note text:");
      if (!text) return;

      actions.push({
        type: "text",
        x1: x,
        y1: y,
        x2: 0,
        y2: 0,
        text: text.trim(),
        hazardType: null
      });

      redraw();
      syncActions();
      return;
    }

    if (currentTool === "delete") {
      const index = hitTestAction(x, y);
      if (index !== -1) {
        actions.splice(index, 1);
        redraw();
        syncActions();
      }
      return;
    }

    if (currentTool === "arrow" || currentTool === "zone") {
      drawing = true;
      startPoint = { x, y };
      previewAction = null;
    }
  }

  function onPointerMove(event) {
    if (!drawing || !startPoint) return;
    event.preventDefault();

    const { x, y } = getPointerPosition(event);

    if (currentTool === "arrow") {
      previewAction = {
        type: "arrow",
        x1: startPoint.x,
        y1: startPoint.y,
        x2: x,
        y2: y,
        text: "",
        hazardType: null
      };
    }

    if (currentTool === "zone") {
      previewAction = {
        type: "zone",
        x1: startPoint.x,
        y1: startPoint.y,
        x2: x,
        y2: y,
        text: "",
        hazardType: null
      };
    }

    redraw();
  }

  function onPointerUp(event) {
    if (!drawing || !startPoint) return;
    event.preventDefault();

    const { x, y } = getPointerPosition(event);

    if (currentTool === "arrow" || currentTool === "zone") {
      actions.push({
        type: currentTool,
        x1: startPoint.x,
        y1: startPoint.y,
        x2: x,
        y2: y,
        text: "",
        hazardType: null
      });
    }

    drawing = false;
    startPoint = null;
    previewAction = null;

    redraw();
    syncActions();
  }

  function attachEvents() {
    if (!canvas) return;

    canvas.addEventListener("mousedown", onPointerDown);
    canvas.addEventListener("mousemove", onPointerMove);
    canvas.addEventListener("mouseup", onPointerUp);
    canvas.addEventListener("mouseleave", onPointerUp);

    canvas.addEventListener("touchstart", onPointerDown, { passive: false });
    canvas.addEventListener("touchmove", onPointerMove, { passive: false });
    canvas.addEventListener("touchend", onPointerUp, { passive: false });

    window.addEventListener("resize", refit);
  }

  return {
    init(hostId, ref) {
      dotNetRef = ref;
      ensureCanvas(hostId);
    },

    async loadImage(imageUrl, incomingActions) {
      actions = Array.isArray(incomingActions) ? JSON.parse(JSON.stringify(incomingActions)) : [];
      imageLoaded = false;

      await new Promise((resolve, reject) => {
        img = new Image();
        img.onload = () => {
          imageLoaded = true;
          refit();
          resolve();
        };
        img.onerror = reject;
        img.src = imageUrl;
      });

      redraw();
      syncActions();
    },

    setTool(tool) {
      currentTool = tool;
    },

    setHazardType(hazardType) {
      currentHazardType = hazardType;
    },

    setActions(incomingActions) {
      actions = Array.isArray(incomingActions) ? JSON.parse(JSON.stringify(incomingActions)) : [];
      previewAction = null;
      drawing = false;
      redraw();
      syncActions();
    },

    clear() {
      actions = [];
      previewAction = null;
      drawing = false;
      redraw();
      syncActions();
    },

    refit() {
      refit();
    },

    exportPng() {
      if (!canvas) return;
      redraw();

      const link = document.createElement("a");
      link.href = canvas.toDataURL("image/png");
      link.download = `safety-scenario-${Date.now()}.png`;
      link.click();
    },

    saveScenarioLocal(key, payload) {
      localStorage.setItem(key, payload);
    },

    loadScenarioLocal(key) {
      return localStorage.getItem(key);
    }
  };
})();