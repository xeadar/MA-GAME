import {
  GameSession,
  loadContent,
  storage,
  statusText,
  isPlayable,
} from "./engine.js";

const app = document.getElementById("app");
const state = {
  content: null,
  session: null,
  route: "title",
  chapterId: null,
  lastReadResult: null,
  loadError: null,
  drawerOpen: false,
};

function el(tag, attrs = {}, children = []) {
  const node = document.createElement(tag);
  for (const [key, value] of Object.entries(attrs)) {
    if (value == null || value === false) continue;
    if (key === "className") node.className = value;
    else if (key === "text") node.textContent = value;
    else if (key === "disabled") node.disabled = Boolean(value);
    else if (key.startsWith("on") && typeof value === "function") {
      node.addEventListener(key.slice(2).toLowerCase(), value);
    } else if (key === "dataset") {
      Object.assign(node.dataset, value);
    } else {
      node.setAttribute(key, value === true ? "" : String(value));
    }
  }
  const appendChild = (child) => {
    if (child == null || child === false) return;
    if (Array.isArray(child)) {
      for (const item of child) appendChild(item);
      return;
    }
    node.append(child.nodeType ? child : document.createTextNode(String(child)));
  };
  appendChild(children);
  return node;
}

function persist() {
  if (!state.session) return;
  storage.save(state.session.save);
}

function snapshot() {
  return state.session?.snapshot() ?? null;
}

function setRoute(route, chapterId = null) {
  state.route = route;
  state.chapterId = chapterId;
  state.drawerOpen = false;
  render();
}

function startNewGame() {
  state.session.startNewGame();
  persist();
  state.lastReadResult = null;
  setRoute("play");
}

function continueGame() {
  if (!storage.hasSave()) return;
  try {
    state.session.restore(storage.load());
    state.lastReadResult = null;
    setRoute("play");
  } catch (error) {
    state.loadError = error.message || "存檔無法讀取。";
    render();
  }
}

function resetGame() {
  storage.clear();
  state.session = new GameSession(state.content);
  state.lastReadResult = null;
  setRoute("title");
}

function inspect(id) {
  state.session.inspect(id);
  persist();
  render();
}

function perform(id) {
  state.session.perform(id);
  persist();
  render();
}

function attemptRecordRead(recordId) {
  state.lastReadResult = state.session.attemptRecordRead(recordId);
  persist();
  render();
}

function attemptSampleRead(placeId, inventory) {
  state.lastReadResult = state.session.attemptSampleRead(placeId, inventory);
  render();
}

function openChapter(chapter) {
  if (isPlayable(chapter) && chapter.index <= 25) {
    state.session.openChapter(chapter);
    persist();
    state.lastReadResult = null;
    setRoute("play");
    return;
  }
  setRoute("chapterDetail", chapter.id);
}

function header(title, left, right = []) {
  return el("header", { className: "topbar" }, [
    el("div", { className: "topbar-side" }, left),
    el("h1", { className: "topbar-title", text: title }),
    el("div", { className: "topbar-side topbar-right" }, right),
  ]);
}

function textButton(label, onClick, extra = {}) {
  return el("button", { className: extra.className || "linkish", type: "button", text: label, onClick, ...extra.attrs }, []);
}

function renderTitle() {
  const hasSave = storage.hasSave();
  return el("section", { className: "screen title-screen" }, [
    header("月矢", [], []),
    el("div", { className: "title-body" }, [
      el("div", { className: "title-copy" }, [
        el("p", { className: "game-title", text: "月矢" }),
        el("p", { className: "subtitle", text: "第一大章　第一節（探索篇）" }),
        el("p", { className: "footnote", text: "以當下視角觀察。記錄只保存已親歷之事。" }),
      ]),
      el("div", { className: "stack" }, [
        el("button", { className: "btn primary", type: "button", text: "新遊戲", onClick: startNewGame }),
        el("button", {
          className: "btn",
          type: "button",
          text: "繼續",
          disabled: !hasSave,
          onClick: continueGame,
        }),
        el("button", {
          className: "btn ghost",
          type: "button",
          text: "章節總覽",
          onClick: () => setRoute("overview"),
        }),
        el("button", {
          className: "btn ghost",
          type: "button",
          text: "重置",
          disabled: !hasSave,
          onClick: resetGame,
        }),
      ]),
    ]),
  ]);
}

function renderOverview() {
  const catalog = state.content.catalog;
  const sections = [];

  sections.push(
    el("section", { className: "list-section" }, [
      el("h2", { text: "遊戲分節" }),
      ...catalog.gameSections.map((section) =>
        el("div", { className: "list-card" }, [
          el("p", { text: `${section.title}　${section.subtitle}` }),
          el("p", {
            className: "caption",
            text: `Ch.${String(section.chapterStart).padStart(2, "0")}～Ch.${String(section.chapterEnd).padStart(2, "0")}`,
          }),
        ])
      ),
    ])
  );

  for (const arc of catalog.arcs) {
    const chapters = catalog.chapters.filter((chapter) => chapter.arcId === arc.id);
    sections.push(
      el("section", { className: "list-section" }, [
        el("h2", { text: arc.title }),
        ...chapters.map((chapter) =>
          el(
            "button",
            {
              className: "chapter-row",
              type: "button",
              onClick: () => openChapter(chapter),
            },
            [
              el("div", { className: "chapter-meta" }, [
                el("p", { text: `Ch.${String(chapter.index).padStart(2, "0")}　${chapter.titleFromOutline}` }),
                el("p", { className: "caption", text: statusText(chapter) }),
              ]),
              isPlayable(chapter) && chapter.index <= 25
                ? el("span", { className: "playable-tag", text: "可玩" })
                : null,
            ]
          )
        ),
      ])
    );
  }

  return el("section", { className: "screen" }, [
    header(
      "章節總覽",
      [textButton("主畫面", () => setRoute("title"))],
      [textButton("記錄讀取", () => setRoute("recordLab"))]
    ),
    el("div", { className: "scroll" }, sections),
  ]);
}

function renderChapterDetail() {
  const chapter = state.content.chapter(state.chapterId);
  const core = chapter?.outlineCore || [];
  return el("section", { className: "screen" }, [
    header(state.chapterId || "", [textButton("返回總覽", () => setRoute("overview"))]),
    el("div", { className: "scroll pad" }, [
      el("h2", { className: "scene-title", text: chapter?.titleFromOutline || "" }),
      el("p", { className: "muted", text: chapter?.notes || "" }),
      core.length
        ? el("div", { className: "stack-start" }, [
            el("h3", { text: "總綱核心（索引，非可玩對白）" }),
            ...core.map((line) => el("p", { text: `・${line}` })),
          ])
        : null,
      chapter?.playableState === "indexedNotInteractive"
        ? el("p", { className: "muted", text: "本章尚未做成完整互動。此處不提供替代對白。" })
        : null,
    ]),
  ]);
}

function renderPlay() {
  const snap = snapshot();
  const blocks = [
    el("p", { className: "caption", text: snap?.viewpointLabel || "" }),
    el("p", { className: "caption", text: snap?.partySummary || "" }),
    el("h2", {
      className: "scene-title",
      text: snap?.scene?.title || snap?.chapter.titleFromOutline || "",
    }),
    ...(snap?.narration || []).map((line) => el("p", { className: "narration", text: line })),
  ];

  if (snap?.lastMessage) {
    blocks.push(el("p", { className: "message", text: snap.lastMessage }));
  }

  blocks.push(el("p", { className: "footnote", text: `侵蝕：${snap?.erosionSummary || ""}` }));

  if (snap?.firstSectionComplete) {
    blocks.push(
      el("div", { className: "complete-box", id: "sectionComplete" }, [
        el("h3", { text: "第一大章探索暫告段落" }),
        el("p", {
          text: snap.firstSectionClosingText || "後續章回（Ch.26 起）待原著匯入。存檔已保留。",
        }),
        el("p", { className: "footnote", text: "Ch.00～Ch.25 皆可於總覽回看。" }),
      ])
    );
  }

  if (snap?.visibleHotspots?.length) {
    blocks.push(el("h3", { text: "調查" }));
    for (const hotspot of snap.visibleHotspots) {
      blocks.push(
        el("button", {
          className: "btn",
          type: "button",
          text: hotspot.name,
          onClick: () => inspect(hotspot.id),
        })
      );
    }
  }

  if (snap?.visibleActions?.length) {
    blocks.push(el("h3", { text: "行動" }));
    for (const action of snap.visibleActions) {
      blocks.push(
        el("button", {
          className: "btn primary",
          type: "button",
          text: action.title,
          onClick: () => perform(action.id),
        })
      );
    }
  }

  if (snap?.visibleRecordIds?.length) {
    blocks.push(el("h3", { text: "地方＋東西" }));
    blocks.push(
      el("p", {
        className: "footnote",
        text: "讀取需要同時滿足場域與錨點。條件不足則中斷，不補完。",
      })
    );
    for (const recordId of snap.visibleRecordIds) {
      blocks.push(
        el("button", {
          className: "btn",
          type: "button",
          text: "以月之石讀取",
          onClick: () => attemptRecordRead(recordId),
        })
      );
    }
    if (state.lastReadResult) {
      const result = state.lastReadResult;
      blocks.push(
        el("p", {
          className: "subhead",
          text: result.status === "recorded" ? "讀取留下殘句" : "讀取中斷",
        })
      );
      if (result.interruptionReason) {
        blocks.push(el("p", { text: result.interruptionReason }));
      }
      for (const line of result.displayedFragments) {
        blocks.push(el("p", { text: line }));
      }
    }
  }

  return el("section", { className: "screen" }, [
    header(
      "探索",
      [textButton("總覽", () => setRoute("overview"))],
      [
        textButton("記錄本", () => setRoute("journal")),
        textButton("存檔", () => {
          persist();
          render();
        }),
        textButton("讀檔", continueGame),
      ]
    ),
    el("div", { className: "scroll pad play-body" }, blocks),
    state.drawerOpen ? renderDrawer() : null,
    el("button", {
      className: "drawer-toggle",
      type: "button",
      text: "章節",
      onClick: () => {
        state.drawerOpen = !state.drawerOpen;
        render();
      },
    }),
  ]);
}

function renderDrawer() {
  const chapters = state.content.catalog.chapters.filter((chapter) => chapter.index <= 25);
  return el("aside", { className: "drawer" }, [
    el("div", { className: "drawer-head" }, [
      el("h2", { text: "章節總覽" }),
      textButton("關閉", () => {
        state.drawerOpen = false;
        render();
      }),
    ]),
    el(
      "div",
      { className: "drawer-list" },
      chapters.map((chapter) =>
        el("button", {
          className: "chapter-row",
          type: "button",
          text: `Ch.${String(chapter.index).padStart(2, "0")}　${chapter.titleFromOutline}`,
          onClick: () => openChapter(chapter),
        })
      )
    ),
  ]);
}

function renderJournal() {
  const snap = snapshot();
  const entries = snap?.journal || [];
  const facts = state.session.visibleCodexFacts();
  return el("section", { className: "screen" }, [
    header("記錄本", [textButton("返回", () => setRoute("play"))]),
    el("div", { className: "scroll" }, [
      el("section", { className: "list-section" }, [
        el("h2", { text: "已親歷記錄" }),
        entries.length
          ? entries.map((entry) =>
              el("div", { className: "list-card" }, [
                el("h3", { text: entry.title }),
                el("p", { text: entry.body }),
              ])
            )
          : el("p", { className: "muted pad", text: "尚無記錄。" }),
      ]),
      el("section", { className: "list-section" }, [
        el("h2", { text: "當下可知" }),
        facts.length
          ? facts.map((fact) => el("p", { className: "list-card", text: fact.text }))
          : el("p", { className: "muted pad", text: "沒有可顯示的圖鑑條目。" }),
      ]),
    ]),
  ]);
}

function renderRecordLab() {
  const result = state.lastReadResult;
  return el("section", { className: "screen" }, [
    header("記錄讀取", [textButton("返回總覽", () => setRoute("overview"))]),
    el("div", { className: "scroll pad" }, [
      el("h2", { className: "scene-title", text: "地方＋東西" }),
      el("p", {
        className: "muted",
        text: "此處驗證記錄規則。讀取樣本只使用資料包中的殘句，不補完。",
      }),
      el("button", {
        className: "btn",
        type: "button",
        text: "條件不足：僅有月之石、不在對應場域",
        onClick: () => attemptSampleRead("place.ch001.bonePlain", ["item.moonStone"]),
      }),
      el("button", {
        className: "btn",
        type: "button",
        text: "條件不足：在晶窟、沒有月之石",
        onClick: () => attemptSampleRead("place.ch002.crystalCave", []),
      }),
      el("button", {
        className: "btn primary",
        type: "button",
        text: "條件滿足：晶窟＋月之石",
        onClick: () => attemptSampleRead("place.ch002.crystalCave", ["item.moonStone"]),
      }),
      result
        ? el("div", { className: "stack-start" }, [
            el("h3", { text: result.status === "recorded" ? "讀取留下殘句" : "讀取中斷" }),
            result.interruptionReason ? el("p", { text: result.interruptionReason }) : null,
            ...result.displayedFragments.map((line) => el("p", { text: line })),
          ])
        : null,
    ]),
  ]);
}

function render() {
  app.replaceChildren();
  if (state.loadError) {
    app.append(el("p", { className: "pad", text: state.loadError }));
    return;
  }
  const view = {
    title: renderTitle,
    overview: renderOverview,
    play: renderPlay,
    journal: renderJournal,
    chapterDetail: renderChapterDetail,
    recordLab: renderRecordLab,
  }[state.route];
  app.append(view());
}

async function boot() {
  try {
    state.content = await loadContent("./data");
    state.session = new GameSession(state.content);
    if (storage.hasSave()) {
      try {
        state.session.restore(storage.load());
      } catch {
        storage.clear();
      }
    }
    render();
  } catch (error) {
    state.loadError = error.message || String(error);
    render();
  }
}

boot();
