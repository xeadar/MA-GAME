const SAVE_KEY = "moonarrow.webpreview.slot1";

const DEFAULT_ENTRY = {
  "v1.ch000": { sceneId: "scene.ch000.wedge", currentPlaceId: "place.ch000.wedge", beatId: "v1.ch000.beat.wedge" },
  "v1.ch001": { sceneId: "scene.ch001.cocoon", currentPlaceId: "place.ch001.void", beatId: "v1.ch001.beat.start" },
  "v1.ch002": { sceneId: "scene.ch002.dust", currentPlaceId: "place.ch002.crystalCave", beatId: "v1.ch002.beat.start" },
  "v1.ch003": { sceneId: "scene.ch003.edge", currentPlaceId: "place.ch003.mirrorEdge", beatId: "v1.ch003.beat.start" },
  "v1.ch004": { sceneId: "scene.ch004.mouth", currentPlaceId: "place.ch004.caveMouth", beatId: "v1.ch004.beat.start" },
  "v1.ch005": { sceneId: "scene.ch005.afterFruit", currentPlaceId: "place.ch005.gearShade", beatId: "v1.ch005.beat.start" },
  "v1.ch006": { sceneId: "scene.ch006.villageStart", currentPlaceId: "place.ch006.village", beatId: "v1.ch006.beat.start" },
  "v1.ch007": { sceneId: "scene.ch007.plaza", currentPlaceId: "place.ch007.plaza", beatId: "v1.ch007.beat.start" },
  "v1.ch008": { sceneId: "scene.ch008.towerApproach", currentPlaceId: "place.ch008.towerApproach", beatId: "v1.ch008.beat.start" },
  "v1.ch009": { sceneId: "scene.ch009.rooftop", currentPlaceId: "place.ch009.rooftop", beatId: "v1.ch009.beat.start" },
  "v1.ch010": { sceneId: "scene.ch010.controlAfter", currentPlaceId: "place.ch010.controlRoom", beatId: "v1.ch010.beat.start" },
  "v1.ch011": { sceneId: "scene.ch011.standbyBreak", currentPlaceId: "place.ch011.standby", beatId: "v1.ch011.beat.start" },
  "v1.ch012": { sceneId: "scene.ch012.breakMirror", currentPlaceId: "place.ch012.mirrorCliff", beatId: "v1.ch012.beat.start" },
  "v1.ch013": { sceneId: "scene.ch013.recessMorning", currentPlaceId: "place.ch013.rockRecess", beatId: "v1.ch013.beat.start" },
  "v1.ch014": { sceneId: "scene.ch014.platformDawn", currentPlaceId: "place.ch014.highPlatform", beatId: "v1.ch014.beat.start" },
  "v1.ch015": { sceneId: "scene.ch015.leavePavilion", currentPlaceId: "place.ch015.oldRoad", beatId: "v1.ch015.beat.start" },
  "v1.ch016": { sceneId: "scene.ch016.collapsedGate", currentPlaceId: "place.ch016.collapsedGate", beatId: "v1.ch016.beat.start" },
  "v1.ch017": { sceneId: "scene.ch017.followFigure", currentPlaceId: "place.ch017.wallFoot", beatId: "v1.ch017.beat.start" },
  "v1.ch018": { sceneId: "scene.ch018.meetScavengers", currentPlaceId: "place.ch018.observeRoom", beatId: "v1.ch018.beat.start" },
  "v1.ch019": { sceneId: "scene.ch019.handSeen", currentPlaceId: "place.ch019.observeRoom", beatId: "v1.ch019.beat.start" },
  "v1.ch020": { sceneId: "scene.ch020.cityRoad", currentPlaceId: "place.ch020.cityRoad", beatId: "v1.ch020.beat.start" },
  "v1.ch021": { sceneId: "scene.ch021.southGate", currentPlaceId: "place.ch021.southGate", beatId: "v1.ch021.beat.start" },
  "v1.ch022": { sceneId: "scene.ch022.afterCup", currentPlaceId: "place.ch022.crackedCup", beatId: "v1.ch022.beat.start" },
  "v1.ch023": { sceneId: "scene.ch023.morningHouse", currentPlaceId: "place.ch023.morningHouse", beatId: "v1.ch023.beat.start" },
  "v1.ch024": { sceneId: "scene.ch024.leaveGuild", currentPlaceId: "place.ch024.valzanStreet", beatId: "v1.ch024.beat.start" },
  "v1.ch025": { sceneId: "scene.ch025.canalAlley", currentPlaceId: "place.ch025.canalAlley", beatId: "v1.ch025.beat.start" },
};

function pad3(n) {
  return String(n).padStart(3, "0");
}

function chapterIdFor(index) {
  return `v1.ch${pad3(index)}`;
}

function newGame() {
  return {
    saveSchemaVersion: 1,
    engineVersion: "0.1.0",
    contentPackVersions: { "v1.core": "0.1.0" },
    volumeId: "v1",
    chapterId: "v1.ch000",
    sceneId: "scene.ch000.wedge",
    beatId: "v1.ch000.beat.wedge",
    flags: { "pov.shirada": true, "lulu.present": false },
    party: ["char.unknownTraveler"],
    inventory: [],
    records: [],
    experiencedHotspotIds: [],
    experiencedFactIds: [],
    erosionState: {
      metalizedFingers: [],
      wrappedInCloth: false,
      detectedRateText: null,
      notes: [],
    },
    weaponFormsUnlocked: [],
    jobState: null,
    guildState: null,
    encounterOutcomes: {},
    completedChapterIds: [],
    currentPlaceId: "place.ch000.wedge",
    settings: {},
    legacy: {},
  };
}

function clone(value) {
  return JSON.parse(JSON.stringify(value));
}

function isPlayable(chapter) {
  return chapter && chapter.playableState === "playable" && chapter.playableScriptPackId;
}

function applyDefaultEntry(save) {
  const entry = DEFAULT_ENTRY[save.chapterId];
  if (entry) {
    save.sceneId = entry.sceneId;
    save.currentPlaceId = entry.currentPlaceId;
    save.beatId = entry.beatId;
    return;
  }
  if (
    (save.sceneId || "").startsWith("scene.ch000") ||
    (save.currentPlaceId || "").startsWith("place.ch000")
  ) {
    save.sceneId = "";
    save.currentPlaceId = null;
    save.beatId = null;
  }
}

function nextPlayableChapterId(afterChapterId, content) {
  const chapter = content.chapter(afterChapterId);
  if (!chapter) return null;
  const next = content.catalog.chapters.find((item) => item.index === chapter.index + 1);
  if (!next || !isPlayable(next)) return null;
  return next.id;
}

function syncParty(save) {
  if (save.flags["ch03.rememberedName"] === true) {
    save.party = save.party.filter((id) => id !== "char.unknownTraveler");
    if (!save.party.includes("char.shirada")) {
      save.party.unshift("char.shirada");
    }
  }
  if (save.flags["lulu.present"] === true && !save.party.includes("char.lulunarde")) {
    save.party.push("char.lulunarde");
  }
}

function normalize(save, content, advanceCompleted = true) {
  if (advanceCompleted && save.completedChapterIds.includes(save.chapterId)) {
    const nextId = nextPlayableChapterId(save.chapterId, content);
    if (nextId) {
      save.chapterId = nextId;
      applyDefaultEntry(save);
    }
  }
  const chapter = content.chapter(save.chapterId);
  if (!chapter) return;
  const script = content.script(chapter);
  if (!script) return;
  const sceneExists = script.scenes.some((scene) => scene.id === save.sceneId);
  if (!sceneExists) {
    save.sceneId = script.startSceneId;
  }
  const scene = script.scenes.find((item) => item.id === save.sceneId);
  if (scene) {
    save.currentPlaceId = scene.locationId;
  }
  syncParty(save);
}

function applyErosion(event, state) {
  const next = clone(state);
  switch (event) {
    case "ch01.indexFingerMetalized":
      if (!next.metalizedFingers.includes("右手食指")) next.metalizedFingers.push("右手食指");
      next.notes.push("右手食指已被銀白結構取代。");
      break;
    case "ch11.cliffReact":
      next.notes.push("峭壁下方有窄縫。右手食指對岩壁起了反應。灼熱停在指尖。");
      break;
    case "ch12.middleFingerMetalized":
      if (!next.metalizedFingers.includes("右手中指")) next.metalizedFingers.push("右手中指");
      next.notes.push("破開鏡界後，右手中指也已金屬化。短刃尚未現形。");
      break;
    case "ch12.gripRock":
      next.notes.push("兩根金屬手指扣入黑岩，留下兩道細白裂痕。");
      break;
    case "ch17.potteryTouch":
      next.notes.push("金屬雙指碰上陶面後，指根傳來細微割裂痛。痛感停了數息才散去。");
      break;
    case "ch19.coverHand":
      next.notes.push("依對方要求，重新用披風遮住右手。");
      break;
    case "ch20.wrapCloth":
      next.wrappedInCloth = true;
      next.notes.push("右手食指與中指已用灰布纏住。");
      break;
    case "ch24.rewrapCloth":
      next.wrappedInCloth = true;
      next.notes.push("出門前重新纏緊右手灰布。");
      break;
    case "ch24.redLight":
      next.wrappedInCloth = true;
      next.notes.push("右手抵住木箱時，指根灼痛。赤紅細光穿過灰布。指尖灰布碎裂。");
      break;
    case "ch25.rewrapFingers":
      next.wrappedInCloth = true;
      next.notes.push("指尖灰布只剩焦捲線頭。已用備用布條重新纏上。");
      break;
    case "ch06.detect.1.1":
      next.detectedRateText = "1.1%";
      next.notes.push("石碑亮起時，掌骨深處湧起灼熱。終端顯示「侵蝕反應：1.1%」。");
      break;
    case "ch04.fruitContact":
      next.notes.push("觸碰藍色果實後，右手食指劇烈發熱。赤紅紋路亮了數次。食指與掌骨相接的皮膚下，一道細小暗紅緩慢向上延伸。");
      break;
    case "ch05.mechResonance":
      next.notes.push("靠近駕駛位時，右手再次發熱。掌骨下方那圈赤紋又向手腕推進了少許。");
      break;
    case "ch08.badgeContact":
      next.notes.push("銀白食指碰到徽章邊緣後，掌骨深處灼熱。赤紅紋路亮起，隨後黯淡。");
      break;
    case "ch08.observatoryHandle":
      next.notes.push("靠近觀測裝置時，右手食指灼熱，赤紅紋路亮起。碰觸黑色把手後，眼前只剩無月的天空。");
      break;
    case "ch09.inspectorPass":
      next.notes.push("那道身影經過身旁時，右手食指灼熱，赤紅紋路隨胸口搏動明滅。");
      break;
    case "ch10.standbySync":
      next.notes.push("靠近待命艙時，右手食指灼熱。待命艙晶體與胸口赤紅物質依序明滅。");
      break;
    default:
      break;
  }
  return next;
}

function erosionSummary(state) {
  if (!state.metalizedFingers.length) {
    return "尚未見金屬化。";
  }
  const fingers = state.metalizedFingers.join("、");
  let summary = state.wrappedInCloth
    ? `${fingers}已金屬化，並以灰布遮掩。`
    : `${fingers}已金屬化。`;
  const last = state.notes[state.notes.length - 1];
  if (last) summary += last;
  return summary;
}

function missingDisplay(text) {
  if (!String(text || "").trim()) return "……";
  return text;
}

function interruptedFragments(definition) {
  if (!definition.fragments.length) return ["……"];
  const first = definition.fragments[0];
  const head = first.missing ? missingDisplay(first.text) : first.text;
  return [head, "……"];
}

function interruptionReason(placeMatched, anchorHeld, moonStoneOK) {
  if (!moonStoneOK) return "缺少可對應的記錄媒介，讀取中斷。";
  if (!placeMatched && !anchorHeld) return "地方與東西皆不足，讀取中斷。";
  if (!placeMatched) return "尚未位於對應場域，讀取中斷。";
  return "缺少對應錨點，讀取中斷。";
}

function readRecord(definition, currentPlaceId, inventory, moonStonePresent) {
  const placeMatched = currentPlaceId === definition.placeId;
  const anchorHeld = inventory.includes(definition.anchorItemId);
  const moonStoneOK = moonStonePresent || inventory.includes("item.moonStone");
  if (!placeMatched || !anchorHeld || !moonStoneOK) {
    return {
      status: "interrupted",
      recordId: definition.id,
      displayedFragments: interruptedFragments(definition),
      interruptionReason: interruptionReason(placeMatched, anchorHeld, moonStoneOK),
    };
  }
  return {
    status: "recorded",
    recordId: definition.id,
    displayedFragments: definition.fragments.map((fragment) =>
      fragment.missing ? missingDisplay(fragment.text) : fragment.text
    ),
    interruptionReason: "",
  };
}

function visibleFacts(facts, flags, experiencedFactIds) {
  return facts.filter((fact) => {
    if (fact.layer === "author") return false;
    if (fact.layer === "player") return true;
    if (fact.revealFlag && flags[fact.revealFlag] !== true) return false;
    return experiencedFactIds.has(fact.id);
  });
}

function statusText(chapter) {
  switch (chapter.playableState) {
    case "playable":
      return `可玩　${chapter.contentStatus}`;
    case "indexedNotInteractive":
      return "資料包已掛載，互動尚未接入";
    case "bodyUnavailable":
      return "正文未接入";
    case "outlineSlot":
      return "綱要槽，不可玩";
    case "reservedSlot":
      return "卷末保留，內容尚未定稿";
    default:
      return chapter.playableState;
  }
}

function statusNarration(chapter) {
  switch (chapter.playableState) {
    case "playable":
      return chapter.titleFromOutline;
    case "indexedNotInteractive":
      return "本章資料包已掛載，互動尚未接入。不提供替代對白。";
    case "bodyUnavailable":
      return "正文未接入。";
    case "outlineSlot":
      return "本章僅有綱要槽，不是可玩劇本。";
    case "reservedSlot":
      return "卷末保留，內容尚未定稿。";
    default:
      return chapter.titleFromOutline;
  }
}

async function fetchJson(url) {
  const response = await fetch(url);
  if (!response.ok) {
    throw new Error(`找不到資源：${url}`);
  }
  return response.json();
}

export async function loadContent(base = "./data") {
  const [manifest, catalog, bible] = await Promise.all([
    fetchJson(`${base}/manifest.json`),
    fetchJson(`${base}/catalog.json`),
    fetchJson(`${base}/bible.json`),
  ]);

  const scripts = {};
  const dataPacks = {};
  const jobs = [];

  for (const chapter of catalog.chapters) {
    if (isPlayable(chapter) && chapter.index <= 25) {
      jobs.push(
        fetchJson(`${base}/scripts/ch${pad3(chapter.index)}.json`).then((script) => {
          scripts[chapter.playableScriptPackId] = script;
        })
      );
    }
    if (chapter.index >= 2 && chapter.index <= 25) {
      jobs.push(
        fetchJson(`${base}/packs/ch${pad3(chapter.index)}.json`).then((pack) => {
          dataPacks[pack.id] = pack;
        })
      );
    }
  }

  await Promise.all(jobs);

  return makeContent({ manifest, catalog, bible, scripts, dataPacks });
}

export function makeContent({ manifest, catalog, bible, scripts, dataPacks }) {
  return {
    manifest,
    catalog,
    bible,
    scripts,
    dataPacks,
    chapter(id) {
      return catalog.chapters.find((chapter) => chapter.id === id) || null;
    },
    script(chapter) {
      if (!chapter?.playableScriptPackId) return null;
      return scripts[chapter.playableScriptPackId] || null;
    },
  };
}

export class GameSession {
  constructor(content, save = newGame()) {
    this.content = content;
    this.save = clone(save);
    this.lastMessage = "";
  }

  startNewGame() {
    this.save = newGame();
    this.lastMessage = "新的旅程開始。";
    this.enterCurrentChapterIfPlayable();
  }

  restore(loaded, { advanceCompleted = true } = {}) {
    this.save = clone(loaded);
    normalize(this.save, this.content, advanceCompleted);
    this.lastMessage = "已讀取存檔。";
  }

  snapshot() {
    const chapter = this.content.chapter(this.save.chapterId) || this.content.catalog.chapters[0];
    const scene = this.currentScene();
    return {
      save: this.save,
      chapter,
      scene,
      narration: scene?.narration ?? [statusNarration(chapter)],
      visibleHotspots: this.visibleHotspots(scene),
      visibleActions: this.visibleActions(scene),
      lastMessage: this.lastMessage,
      journal: (this.save.records || []).filter((entry) => entry.experienced),
      erosionSummary: erosionSummary(this.save.erosionState),
      viewpointLabel: this.viewpointLabel(),
      partySummary: this.partySummary(),
      visibleRecordIds: scene?.recordIds ?? [],
      firstSectionComplete:
        this.save.completedChapterIds.includes("v1.ch025") ||
        this.save.flags["section.exploration.complete"] === true,
      firstSectionClosingText: this.firstSectionClosingText(),
    };
  }

  inspect(hotspotId) {
    const scene = this.currentScene();
    const hotspot = this.visibleHotspots(scene).find((item) => item.id === hotspotId);
    if (!hotspot) {
      this.lastMessage = "此處目前無法調查。";
      return;
    }
    if (hotspot.requiresItem && !this.save.inventory.includes(hotspot.requiresItem)) {
      this.lastMessage = "缺少對應之物，無法繼續。";
      return;
    }
    this.lastMessage = hotspot.inspectText;
    this.markExperienced(hotspot.id);
    this.revealFacts(hotspot.revealsFactIds || []);
    this.applyFlags(hotspot.setsFlags || []);
    this.grantItems(hotspot.grantsItems || []);
    syncParty(this.save);
    if (hotspot.erosionEvent) {
      this.save.erosionState = applyErosion(hotspot.erosionEvent, this.save.erosionState);
    }
    if (hotspot.journalTitle && hotspot.journalBody) {
      this.appendJournal(`journal.${hotspot.id}`, hotspot.journalTitle, hotspot.journalBody);
    }
    if (hotspot.nextSceneId) {
      this.move(hotspot.nextSceneId);
    }
  }

  perform(actionId) {
    const scene = this.currentScene();
    const action = this.visibleActions(scene).find((item) => item.id === actionId);
    if (!action) {
      this.lastMessage = "此行動目前無法執行。";
      return;
    }
    this.lastMessage = action.resultText;
    this.revealFacts(action.revealsFactIds || []);
    this.applyFlags(action.setsFlags || []);
    this.grantItems(action.grantsItems || []);
    syncParty(this.save);
    if (action.erosionEvent) {
      this.save.erosionState = applyErosion(action.erosionEvent, this.save.erosionState);
    }
    this.appendJournal(`journal.action.${action.id}`, action.title, action.resultText);
    if (action.nextSceneId) {
      this.move(action.nextSceneId);
    }
    if (action.completesChapter) {
      this.completeCurrentChapter();
    }
  }

  attemptRecordRead(recordId) {
    const definition = this.allRecords().find((item) => item.id === recordId);
    if (!definition) {
      this.lastMessage = "沒有對應的記錄。";
      return {
        status: "interrupted",
        recordId,
        displayedFragments: ["……"],
        interruptionReason: "沒有對應的記錄。",
      };
    }
    const result = readRecord(
      definition,
      this.save.currentPlaceId,
      this.save.inventory,
      this.save.inventory.includes("item.moonStone")
    );
    if (result.status === "interrupted") {
      this.lastMessage = result.interruptionReason;
      this.appendJournal(
        `journal.read.${recordId}.interrupted`,
        "讀取中斷",
        result.displayedFragments.join("\n")
      );
    } else {
      this.lastMessage = "月之石留下可回看的殘缺記錄。";
      this.appendJournal(
        `journal.read.${recordId}`,
        "記錄殘句",
        result.displayedFragments.join("\n")
      );
    }
    return result;
  }

  attemptSampleRead(placeId, inventory) {
    const definition = this.allRecords().find((item) => item.id === "record.ch002.moonStone.sample");
    if (!definition) {
      return {
        status: "interrupted",
        recordId: "record.ch002.moonStone.sample",
        displayedFragments: ["……"],
        interruptionReason: "沒有對應的記錄。",
      };
    }
    return readRecord(definition, placeId, inventory, inventory.includes("item.moonStone"));
  }

  visibleCodexFacts() {
    return visibleFacts(
      this.content.bible.facts,
      this.save.flags,
      this.experiencedFactIdsForCodex()
    );
  }

  canOpenChapter(chapter) {
    if (!isPlayable(chapter) || chapter.index > 25) return false;
    if (this.save.chapterId === chapter.id) return true;
    if (chapter.id === "v1.ch000") return true;
    if (this.save.completedChapterIds.includes(chapter.id)) return true;
    const previousId = chapter.index === 0 ? null : chapterIdFor(chapter.index - 1);
    return Boolean(previousId && this.save.completedChapterIds.includes(previousId));
  }

  openChapter(chapter) {
    if (!isPlayable(chapter) || chapter.index > 25) return false;
    if (this.save.chapterId !== chapter.id) {
      if (this.canOpenChapter(chapter)) {
        this.save.chapterId = chapter.id;
        applyDefaultEntry(this.save);
        this.restore(this.save, { advanceCompleted: false });
      } else if (chapter.index <= 25) {
        this.advanceToChapterStart(chapter.index);
      } else {
        return false;
      }
    }
    return true;
  }

  advanceToChapterStart(index) {
    this.startNewGame();
    if (index <= 0) return;
    if (index === 1) {
      this.perform("action.ch000.toFront");
      this.inspect("hotspot.ch000.stele");
      this.perform("action.ch000.finish");
      return;
    }
    const finishers = playthroughFinishers();
    finishers[0](this);
    for (let chapter = 2; chapter < index; chapter += 1) {
      finishers[chapter - 1](this);
    }
  }

  enterCurrentChapterIfPlayable() {
    const chapter = this.content.chapter(this.save.chapterId);
    const script = chapter ? this.content.script(chapter) : null;
    if (!script) return;
    this.save.sceneId = script.startSceneId;
    const scene = script.scenes.find((item) => item.id === script.startSceneId);
    if (scene) this.save.currentPlaceId = scene.locationId;
  }

  currentScene() {
    const chapter = this.content.chapter(this.save.chapterId);
    const script = chapter ? this.content.script(chapter) : null;
    if (!script) return null;
    return script.scenes.find((scene) => scene.id === this.save.sceneId) || null;
  }

  visibleHotspots(scene) {
    if (!scene) return [];
    return scene.hotspots.filter(
      (hotspot) =>
        (hotspot.requiresFlags || []).every((flag) => this.save.flags[flag] === true) &&
        (hotspot.hiddenIfFlags || []).every((flag) => this.save.flags[flag] !== true)
    );
  }

  visibleActions(scene) {
    if (!scene) return [];
    return scene.actions.filter(
      (action) =>
        (action.requiresFlags || []).every((flag) => this.save.flags[flag] === true) &&
        (action.hiddenIfFlags || []).every((flag) => this.save.flags[flag] !== true)
    );
  }

  applyFlags(flags) {
    for (const flag of flags) this.save.flags[flag] = true;
  }

  markExperienced(id) {
    if (!this.save.experiencedHotspotIds.includes(id)) {
      this.save.experiencedHotspotIds.push(id);
    }
  }

  revealFacts(ids) {
    const authorIds = new Set(
      this.content.bible.facts.filter((fact) => fact.layer === "author").map((fact) => fact.id)
    );
    for (const id of ids) {
      if (authorIds.has(id) || String(id).startsWith("fact.author.")) continue;
      if (!this.save.experiencedFactIds.includes(id)) {
        this.save.experiencedFactIds.push(id);
      }
    }
  }

  experiencedFactIdsForCodex() {
    const ids = new Set(this.save.experiencedFactIds);
    const experiencedHotspots = new Set(this.save.experiencedHotspotIds);
    const journalIds = new Set(this.save.records.map((entry) => entry.id));
    for (const script of Object.values(this.content.scripts)) {
      for (const scene of script.scenes) {
        for (const hotspot of scene.hotspots) {
          if (experiencedHotspots.has(hotspot.id) || journalIds.has(`journal.${hotspot.id}`)) {
            for (const factId of hotspot.revealsFactIds || []) ids.add(factId);
          }
        }
        for (const action of scene.actions) {
          if (journalIds.has(`journal.action.${action.id}`)) {
            for (const factId of action.revealsFactIds || []) ids.add(factId);
          }
        }
      }
    }
    for (const fact of this.content.bible.facts) {
      if (fact.layer === "author") ids.delete(fact.id);
    }
    for (const id of [...ids]) {
      if (String(id).startsWith("fact.author.")) ids.delete(id);
    }
    return ids;
  }

  appendJournal(id, title, body) {
    if (this.save.records.some((entry) => entry.id === id)) return;
    this.save.records.push({
      id,
      chapterId: this.save.chapterId,
      title,
      body,
      experienced: true,
    });
  }

  move(sceneId) {
    this.save.sceneId = sceneId;
    const scene = this.currentScene();
    if (scene) this.save.currentPlaceId = scene.locationId;
  }

  completeCurrentChapter() {
    const finishedId = this.save.chapterId;
    if (!this.save.completedChapterIds.includes(finishedId)) {
      this.save.completedChapterIds.push(finishedId);
    }
    const chapter = this.content.chapter(finishedId);
    if (chapter) {
      this.save.flags[`ch${pad3(chapter.index)}.completed`] = true;
    }
    const nextId = nextPlayableChapterId(finishedId, this.content);
    if (nextId) {
      const finishedTitle = this.content.chapter(finishedId)?.titleFromOutline ?? finishedId;
      const nextTitle = this.content.chapter(nextId)?.titleFromOutline ?? nextId;
      this.save.chapterId = nextId;
      this.enterCurrentChapterIfPlayable();
      this.lastMessage = `〈${finishedTitle}〉已讀。進入〈${nextTitle}〉。`;
    } else if (finishedId === "v1.ch025") {
      this.lastMessage = this.firstSectionClosingText();
    }
  }

  grantItems(items) {
    for (const item of items) {
      if (!this.save.inventory.includes(item)) this.save.inventory.push(item);
    }
  }

  firstSectionClosingText() {
    return "第一大章探索暫告段落。後續章回（Ch.26 起）待原著匯入。存檔已保留。";
  }

  viewpointLabel() {
    if (this.save.flags["ch03.rememberedName"] === true) return "視角：希拉達";
    return "視角：無名旅者";
  }

  partySummary() {
    if (this.save.flags["lulu.present"] === true) {
      if (this.save.flags["ch03.rememberedName"] === true) return "同行：希拉達、露露";
      return "同行：無名旅者、露露";
    }
    return "同行：無名旅者";
  }

  allRecords() {
    const records = [];
    for (const script of Object.values(this.content.scripts)) {
      records.push(...(script.records || []));
    }
    for (const pack of Object.values(this.content.dataPacks)) {
      records.push(...(pack.records || []));
    }
    return records;
  }
}

export function playthroughFinishers() {
  return [
    (session) => {
      session.startNewGame();
      session.perform("action.ch000.toFront");
      session.inspect("hotspot.ch000.stele");
      session.perform("action.ch000.finish");
      session.inspect("hotspot.ch001.lightBands");
      session.perform("action.ch001.wake");
      session.inspect("hotspot.ch001.bones");
      session.inspect("hotspot.ch001.hands");
      session.perform("action.ch001.hide");
      session.inspect("hotspot.ch001.beast");
      session.perform("action.ch001.walk");
      session.inspect("hotspot.ch001.cry");
      session.perform("action.ch001.approachMirror");
      session.inspect("hotspot.ch001.mirrors");
      session.perform("action.ch001.touchMirror");
      session.inspect("hotspot.ch001.finger");
      session.perform("action.ch001.finish");
    },
    (session) => {
      session.inspect("hotspot.ch002.finger");
      session.inspect("hotspot.ch002.cry");
      session.perform("action.ch002.enterCave");
      session.inspect("hotspot.ch002.girl");
      session.inspect("hotspot.ch002.pillar");
      session.perform("action.ch002.askHow");
      session.perform("action.ch002.smash");
      session.perform("action.ch002.pry");
      session.perform("action.ch002.dig");
      session.inspect("hotspot.ch002.pendantHint");
      session.inspect("hotspot.ch002.pendant");
      session.perform("action.ch002.showPendant");
      session.perform("action.ch002.openPillar");
      session.inspect("hotspot.ch002.luluSelf");
      session.inspect("hotspot.ch002.azureEyes");
      session.perform("action.ch002.givePendant");
      session.inspect("hotspot.ch002.translucent");
      session.perform("action.ch002.toMouth");
      session.inspect("hotspot.ch002.moon");
      session.perform("action.ch002.finish");
    },
    (session) => {
      session.inspect("hotspot.ch003.finger");
      session.perform("action.ch003.explainChange");
      session.inspect("hotspot.ch003.shards");
      session.perform("action.ch003.lookMoon");
      session.inspect("hotspot.ch003.leftHand");
      session.perform("action.ch003.testHands");
      session.perform("action.ch003.tryPull");
      session.perform("action.ch003.shakeHand");
      session.perform("action.ch003.rememberName");
      session.inspect("hotspot.ch003.hungerAsk");
      session.perform("action.ch003.finish");
    },
    (session) => {
      session.inspect("hotspot.ch004.noHunger");
      session.perform("action.ch004.seekFood");
      session.inspect("hotspot.ch004.silence");
      session.inspect("hotspot.ch004.ring");
      session.inspect("hotspot.ch004.vines");
      session.perform("action.ch004.recallJessica");
      session.inspect("hotspot.ch004.emptySlots");
      session.perform("action.ch004.keepWalking");
      session.inspect("hotspot.ch004.fruit");
      session.inspect("hotspot.ch004.noRoot");
      session.perform("action.ch004.touchFruit");
    },
    (session) => {
      session.inspect("hotspot.ch005.withered");
      session.inspect("hotspot.ch005.redRing");
      session.perform("action.ch005.goNorth");
      session.inspect("hotspot.ch005.moon");
      session.perform("action.ch005.shadowTest");
      session.perform("action.ch005.climb");
      session.inspect("hotspot.ch005.marks");
      session.inspect("hotspot.ch005.emblem");
      session.perform("action.ch005.approachCockpit");
      session.inspect("hotspot.ch005.greenLight");
      session.perform("action.ch005.leaveWreck");
      session.inspect("hotspot.ch005.emptyVillage");
      session.inspect("hotspot.ch005.movingLight");
      session.perform("action.ch005.finish");
    },
    (session) => {
      session.inspect("hotspot.ch006.shadow");
      session.inspect("hotspot.ch006.movingLight");
      session.inspect("hotspot.ch006.noPrints");
      session.perform("action.ch006.followLight");
      session.inspect("hotspot.ch006.room");
      session.inspect("hotspot.ch006.cabinet");
      session.inspect("hotspot.ch006.jars");
      session.inspect("hotspot.ch006.hiddenSlot");
      session.perform("action.ch006.fleeSmoke");
      session.inspect("hotspot.ch006.upperLight");
      session.inspect("hotspot.ch006.street");
      session.inspect("hotspot.ch006.stele");
      session.inspect("hotspot.ch006.terminal");
      session.perform("action.ch006.finish");
    },
    (session) => {
      session.inspect("hotspot.ch007.fingerHeat");
      session.inspect("hotspot.ch007.clearSand");
      session.inspect("hotspot.ch007.firstRead");
      session.inspect("hotspot.ch007.copyFail");
      session.perform("action.ch007.readDates");
      session.inspect("hotspot.ch007.year1872");
      session.inspect("hotspot.ch007.slab");
      session.inspect("hotspot.ch007.missingShard");
      session.inspect("hotspot.ch007.laterYears");
      session.inspect("hotspot.ch007.lastLines");
      session.perform("action.ch007.seeTower");
    },
    (session) => {
      session.inspect("hotspot.ch008.tower");
      session.inspect("hotspot.ch008.badge");
      session.inspect("hotspot.ch008.badgeTouch");
      session.perform("action.ch008.enterTower");
      session.inspect("hotspot.ch008.rooms");
      session.inspect("hotspot.ch008.storage");
      session.inspect("hotspot.ch008.ration");
      session.inspect("hotspot.ch008.stairs");
      session.perform("action.ch008.toObservatory");
      session.inspect("hotspot.ch008.handle");
      session.inspect("hotspot.ch008.moonNow");
      session.perform("action.ch008.finish");
    },
    (session) => {
      session.inspect("hotspot.ch009.beam");
      session.perform("action.ch009.enterControl");
      session.inspect("hotspot.ch009.tools");
      session.inspect("hotspot.ch009.lockedDoor");
      session.inspect("hotspot.ch009.footsteps");
      session.inspect("hotspot.ch009.inspector");
      session.inspect("hotspot.ch009.duty");
      session.inspect("hotspot.ch009.button");
      session.inspect("hotspot.ch009.core");
      session.inspect("hotspot.ch009.passBy");
      session.inspect("hotspot.ch009.voice");
      session.inspect("hotspot.ch009.label");
      session.perform("action.ch009.finish");
    },
    (session) => {
      session.inspect("hotspot.ch010.button");
      session.perform("action.ch010.pushDoor");
      session.inspect("hotspot.ch010.terminalAgain");
      session.inspect("hotspot.ch010.runes");
      session.inspect("hotspot.ch010.doors");
      session.inspect("hotspot.ch010.relief");
      session.perform("action.ch010.enterStandby");
      session.inspect("hotspot.ch010.husks");
      session.inspect("hotspot.ch010.labels");
      session.inspect("hotspot.ch010.sync");
      session.inspect("hotspot.ch010.dutyLoop");
      session.inspect("hotspot.ch010.wake");
      session.perform("action.ch010.finish");
    },
    (session) => {
      session.inspect("hotspot.ch011.pulledBack");
      session.inspect("hotspot.ch011.briefWake");
      session.inspect("hotspot.ch011.terminal");
      session.inspect("hotspot.ch011.inspectorRise");
      session.perform("action.ch011.leaveStandby");
      session.inspect("hotspot.ch011.closedDoors");
      session.inspect("hotspot.ch011.notWholeTower");
      session.inspect("hotspot.ch011.crystalLamps");
      session.perform("action.ch011.exitTower");
      session.inspect("hotspot.ch011.towerLights");
      session.inspect("hotspot.ch011.inspectorOut");
      session.inspect("hotspot.ch011.toVillage");
      session.inspect("hotspot.ch011.clearPath");
      session.inspect("hotspot.ch011.halfHouse");
      session.inspect("hotspot.ch011.villageRed");
      session.perform("action.ch011.toCliff");
      session.inspect("hotspot.ch011.deadEnd");
      session.inspect("hotspot.ch011.narrowGap");
      session.inspect("hotspot.ch011.mirrorLight");
      session.perform("action.ch011.finish");
    },
    (session) => {
      session.inspect("hotspot.ch012.throughBreak");
      session.inspect("hotspot.ch012.inspectorBlocked");
      session.inspect("hotspot.ch012.stillWall");
      session.inspect("hotspot.ch012.middleFinger");
      session.inspect("hotspot.ch012.cannotReturn");
      session.perform("action.ch012.toLedge");
      session.inspect("hotspot.ch012.dropStone");
      session.inspect("hotspot.ch012.rainStarts");
      session.inspect("hotspot.ch012.seekShelter");
      session.inspect("hotspot.ch012.crossWater");
      session.inspect("hotspot.ch012.moonStoneRain");
      session.inspect("hotspot.ch012.slipRescue");
      session.perform("action.ch012.toRecess");
      session.inspect("hotspot.ch012.cutMarks");
      session.inspect("hotspot.ch012.metalStake");
      session.inspect("hotspot.ch012.ration");
      session.inspect("hotspot.ch012.lightStop");
      session.perform("action.ch012.finish");
    },
    (session) => {
      session.inspect("hotspot.ch013.risingWater");
      session.inspect("hotspot.ch013.oldPath");
      session.inspect("hotspot.ch013.findEgg");
      session.inspect("hotspot.ch013.pullEgg");
      session.perform("action.ch013.startClimb");
      session.inspect("hotspot.ch013.brokenSteps");
      session.inspect("hotspot.ch013.unreadMarks");
      session.inspect("hotspot.ch013.handEgg");
      session.inspect("hotspot.ch013.fallingRock");
      session.inspect("hotspot.ch013.narrowRidge");
      session.perform("action.ch013.toPlatform");
      session.inspect("hotspot.ch013.blackFog");
      session.inspect("hotspot.ch013.lookBack");
      session.inspect("hotspot.ch013.eastView");
      session.inspect("hotspot.ch013.darkGate");
      session.inspect("hotspot.ch013.silentName");
      session.perform("action.ch013.finish");
    },
    (session) => {
      session.inspect("hotspot.ch014.cannotCross");
      session.inspect("hotspot.ch014.findPavilion");
      session.perform("action.ch014.enterPavilion");
      session.inspect("hotspot.ch014.wallMarks");
      session.inspect("hotspot.ch014.drawMap");
      session.inspect("hotspot.ch014.jessicaName");
      session.inspect("hotspot.ch014.moonStoneRecord");
      session.inspect("hotspot.ch014.recordRules");
      session.perform("action.ch014.continueTalk");
      session.inspect("hotspot.ch014.recorderWord");
      session.inspect("hotspot.ch014.memoryBreak");
      session.inspect("hotspot.ch014.eggOnMap");
      session.inspect("hotspot.ch014.redraw");
      session.perform("action.ch014.finish");
    },
    (session) => {
      session.inspect("hotspot.ch015.lookBack");
      session.inspect("hotspot.ch015.twistedStake");
      session.inspect("hotspot.ch015.fogFriction");
      session.perform("action.ch015.toApproach");
      session.inspect("hotspot.ch015.repairLayers");
      session.inspect("hotspot.ch015.nameGate");
      session.inspect("hotspot.ch015.placeAndThing");
      session.inspect("hotspot.ch015.scorchMarks");
      session.perform("action.ch015.toGate");
      session.inspect("hotspot.ch015.gateLook");
      session.inspect("hotspot.ch015.innerWall");
      session.inspect("hotspot.ch015.eggQuiet");
      session.perform("action.ch015.finish");
    },
    (session) => {
      session.inspect("hotspot.ch016.enterGap");
      session.inspect("hotspot.ch016.stoneSlots");
      session.inspect("hotspot.ch016.eggStuck");
      session.inspect("hotspot.ch016.clearedPath");
      session.perform("action.ch016.toDefense");
      session.inspect("hotspot.ch016.wallHoles");
      session.inspect("hotspot.ch016.drainGroove");
      session.inspect("hotspot.ch016.woodWedges");
      session.inspect("hotspot.ch016.someoneCame");
      session.inspect("hotspot.ch016.templeLight");
      session.inspect("hotspot.ch016.memoryRecall");
      session.inspect("hotspot.ch016.moonHidden");
      session.inspect("hotspot.ch016.innerWallDamage");
      session.inspect("hotspot.ch016.fallenStele");
      session.perform("action.ch016.toBarracks");
      session.inspect("hotspot.ch016.stoneBeds");
      session.inspect("hotspot.ch016.wallSlots");
      session.inspect("hotspot.ch016.maybeBarracks");
      session.inspect("hotspot.ch016.distantFigure");
      session.perform("action.ch016.finish");
    },
    (session) => {
      session.inspect("hotspot.ch017.figureLeaves");
      session.inspect("hotspot.ch017.noStairs");
      session.inspect("hotspot.ch017.blackWall");
      session.perform("action.ch017.enterRoom");
      session.inspect("hotspot.ch017.slitWatch");
      session.inspect("hotspot.ch017.emptyRoom");
      session.inspect("hotspot.ch017.bootPrints");
      session.inspect("hotspot.ch017.unreadablePlaque");
      session.inspect("hotspot.ch017.closedDoor");
      session.inspect("hotspot.ch017.hiddenNiche");
      session.inspect("hotspot.ch017.readPottery");
      session.inspect("hotspot.ch017.twoCalendars");
      session.inspect("hotspot.ch017.recordPottery");
      session.inspect("hotspot.ch017.strangersCome");
      session.perform("action.ch017.finish");
    },
    (session) => {
      session.inspect("hotspot.ch018.lockSpeaks");
      session.inspect("hotspot.ch018.askPurpose");
      session.inspect("hotspot.ch018.noMemory");
      session.perform("action.ch018.toPlaque");
      session.inspect("hotspot.ch018.plaqueTalk");
      session.inspect("hotspot.ch018.oldCalendar");
      session.inspect("hotspot.ch018.recordPlaque");
      session.perform("action.ch018.toMeal");
      session.inspect("hotspot.ch018.sitByFire");
      session.inspect("hotspot.ch018.eggTalk");
      session.inspect("hotspot.ch018.names");
      session.inspect("hotspot.ch018.needRoad");
      session.inspect("hotspot.ch018.whyCome");
      session.inspect("hotspot.ch018.fingerSeen");
      session.perform("action.ch018.finish");
    },
    (session) => {
      session.inspect("hotspot.ch019.jennySees");
      session.inspect("hotspot.ch019.canControl");
      session.inspect("hotspot.ch019.luluStepsIn");
      session.perform("action.ch019.leaveRoom");
      session.inspect("hotspot.ch019.paleStones");
      session.inspect("hotspot.ch019.crossDitch");
      session.inspect("hotspot.ch019.gear");
      session.inspect("hotspot.ch019.hollowWall");
      session.inspect("hotspot.ch019.outside");
      session.inspect("hotspot.ch019.templeFar");
      session.perform("action.ch019.toFork");
      session.inspect("hotspot.ch019.mainRoad");
      session.inspect("hotspot.ch019.hideHand");
      session.inspect("hotspot.ch019.halfRation");
      session.inspect("hotspot.ch019.farewell");
      session.perform("action.ch019.finish");
    },
    (session) => {
      session.inspect("hotspot.ch020.seeWall");
      session.inspect("hotspot.ch020.wagon");
      session.inspect("hotspot.ch020.crowd");
      session.inspect("hotspot.ch020.windCloak");
      session.perform("action.ch020.toStall");
      session.inspect("hotspot.ch020.askPack");
      session.inspect("hotspot.ch020.repairOffer");
      session.inspect("hotspot.ch020.holdEgg");
      session.inspect("hotspot.ch020.repaired");
      session.perform("action.ch020.wrapHand");
      session.inspect("hotspot.ch020.wrapFingers");
      session.perform("action.ch020.toGate");
      session.inspect("hotspot.ch020.races");
      session.inspect("hotspot.ch020.gateSign");
      session.perform("action.ch020.toBoard");
      session.inspect("hotspot.ch020.eightHundred");
      session.inspect("hotspot.ch020.ironBeast");
      session.inspect("hotspot.ch020.erosionNotice");
      session.inspect("hotspot.ch020.noGuild");
      session.inspect("hotspot.ch020.freeGuild");
      session.inspect("hotspot.ch020.recordBoard");
      session.perform("action.ch020.finish");
    },
    (session) => {
      session.inspect("hotspot.ch021.rememberUnread");
      session.inspect("hotspot.ch021.gateGuard");
      session.inspect("hotspot.ch021.lookBackBoard");
      session.perform("action.ch021.toStreet");
      session.inspect("hotspot.ch021.unreadSigns");
      session.inspect("hotspot.ch021.crackedSign");
      session.perform("action.ch021.toTavern");
      session.inspect("hotspot.ch021.sitWall");
      session.inspect("hotspot.ch021.grayEar");
      session.inspect("hotspot.ch021.askPrice");
      session.inspect("hotspot.ch021.sewForMeal");
      session.inspect("hotspot.ch021.overheard");
      session.inspect("hotspot.ch021.oldMan");
      session.inspect("hotspot.ch021.moonGleam");
      session.perform("action.ch021.finish");
    },
    (session) => {
      session.inspect("hotspot.ch022.hideNecklace");
      session.inspect("hotspot.ch022.lodgingOffer");
      session.inspect("hotspot.ch022.decideFollow");
      session.perform("action.ch022.toStreet");
      session.inspect("hotspot.ch022.elfEars");
      session.inspect("hotspot.ch022.arriveHouse");
      session.perform("action.ch022.toGuest");
      session.inspect("hotspot.ch022.checkEgg");
      session.perform("action.ch022.toWorkshop");
      session.inspect("hotspot.ch022.nameStone");
      session.inspect("hotspot.ch022.unreadRubbing");
      session.inspect("hotspot.ch022.assembleArray");
      session.inspect("hotspot.ch022.noReaction");
      session.inspect("hotspot.ch022.turnNode");
      session.inspect("hotspot.ch022.scrollRecord");
      session.inspect("hotspot.ch022.eighteenHundred");
      session.inspect("hotspot.ch022.jessicaName");
      session.perform("action.ch022.finish");
    },
    (session) => {
      session.inspect("hotspot.ch023.eggQuiet");
      session.inspect("hotspot.ch023.namesGiven");
      session.perform("action.ch023.toStreet");
      session.inspect("hotspot.ch023.dwarfSword");
      session.inspect("hotspot.ch023.hideArm");
      session.perform("action.ch023.toGuild");
      session.inspect("hotspot.ch023.wrongWindow");
      session.inspect("hotspot.ch023.needLetter");
      session.inspect("hotspot.ch023.escortTalk");
      session.inspect("hotspot.ch023.jobSplit");
      session.perform("action.ch023.toBoard");
      session.inspect("hotspot.ch023.recordNotice");
      session.inspect("hotspot.ch023.eckhartName");
      session.inspect("hotspot.ch023.ironBeastTalk");
      session.inspect("hotspot.ch023.noticeUpdate");
      session.perform("action.ch023.finish");
    },
    (session) => {
      session.inspect("hotspot.ch024.walkCity");
      session.inspect("hotspot.ch024.templeFar");
      session.perform("action.ch024.toDinner");
      session.inspect("hotspot.ch024.dinnerTalk");
      session.inspect("hotspot.ch024.nodeTurn");
      session.inspect("hotspot.ch024.recordChart");
      session.inspect("hotspot.ch024.askJessica");
      session.inspect("hotspot.ch024.thunderWolf");
      session.perform("action.ch024.toMorning");
      session.inspect("hotspot.ch024.rewrap");
      session.inspect("hotspot.ch024.directions");
      session.inspect("hotspot.ch024.escortPrice");
      session.inspect("hotspot.ch024.wolfBadge");
      session.perform("action.ch024.toYard");
      session.inspect("hotspot.ch024.thirdMeet");
      session.inspect("hotspot.ch024.saveWorker");
      session.inspect("hotspot.ch024.afterSave");
      session.perform("action.ch024.finish");
    },
    (session) => {
      session.inspect("hotspot.ch025.showHand");
      session.inspect("hotspot.ch025.afternoonPlan");
      session.perform("action.ch025.toMarket");
      session.inspect("hotspot.ch025.ironClasp");
      session.inspect("hotspot.ch025.auctionWatch");
      session.perform("action.ch025.toYard");
      session.inspect("hotspot.ch025.grayEarAgain");
      session.inspect("hotspot.ch025.register");
      session.inspect("hotspot.ch025.ginardoAsk");
      session.inspect("hotspot.ch025.dutyBoard");
      session.inspect("hotspot.ch025.missingNews");
      session.perform("action.ch025.finish");
    },
  ];
}

export const storage = {
  key: SAVE_KEY,
  hasSave() {
    try {
      return Boolean(localStorage.getItem(SAVE_KEY));
    } catch {
      return false;
    }
  },
  save(game) {
    localStorage.setItem(SAVE_KEY, JSON.stringify(game));
  },
  load() {
    const raw = localStorage.getItem(SAVE_KEY);
    if (!raw) throw new Error("存檔無法讀取。");
    return JSON.parse(raw);
  },
  clear() {
    localStorage.removeItem(SAVE_KEY);
  },
};

export { newGame, statusText, isPlayable, chapterIdFor, pad3 };
