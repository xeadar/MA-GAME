#!/usr/bin/env node
import { readFile } from "node:fs/promises";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { GameSession, makeContent, playthroughFinishers } from "../engine.js";

const dataRoot = join(dirname(fileURLToPath(import.meta.url)), "..", "data");

async function readJson(rel) {
  return JSON.parse(await readFile(join(dataRoot, rel), "utf8"));
}

function pad3(n) {
  return String(n).padStart(3, "0");
}

async function loadFromDisk() {
  const [manifest, catalog, bible] = await Promise.all([
    readJson("manifest.json"),
    readJson("catalog.json"),
    readJson("bible.json"),
  ]);
  const scripts = {};
  const dataPacks = {};
  for (let index = 0; index <= 25; index += 1) {
    const script = await readJson(`scripts/ch${pad3(index)}.json`);
    scripts[script.id] = script;
  }
  for (let index = 2; index <= 25; index += 1) {
    const pack = await readJson(`packs/ch${pad3(index)}.json`);
    dataPacks[pack.id] = pack;
  }
  return makeContent({ manifest, catalog, bible, scripts, dataPacks });
}

function assert(condition, message) {
  if (!condition) throw new Error(message);
}

const content = await loadFromDisk();
assert(content.bible.facts.every((fact) => fact.layer !== "author"), "author facts shipped");
assert(!JSON.stringify(content.bible).includes("已死"), "author death fact leaked");
assert(!JSON.stringify(content.bible).includes("天音"), "author moon-core fact leaked");

const session = new GameSession(content);
session.startNewGame();
assert(session.snapshot().viewpointLabel === "視角：無名旅者", "opening viewpoint");
assert(session.visibleCodexFacts().every((fact) => fact.layer !== "author"), "codex author leak");

session.inspect("hotspot.ch000.eighthPillar");
const journal = session.snapshot().journal.map((entry) => entry.title + entry.body).join("");
assert(journal.includes("第八根石柱"), "ch000 journal");
assert(!journal.includes("希拉達"), "early name leak");

const finishers = playthroughFinishers();
for (const finish of finishers) finish(session);

assert(session.save.completedChapterIds.includes("v1.ch025"), "ch025 complete");
assert(session.snapshot().firstSectionComplete, "section complete");
assert(session.lastMessage.includes("第一大章探索暫告段落"), "closing text");
assert(session.save.inventory.includes("item.moonStone"), "moon stone kept");
assert(session.save.inventory.includes("item.eggShaped"), "egg kept");
assert(session.snapshot().viewpointLabel === "視角：希拉達", "named viewpoint");

const blob =
  session.snapshot().journal.map((entry) => entry.title + entry.body).join("") +
  session.visibleCodexFacts().map((fact) => fact.text).join("") +
  session.snapshot().narration.join("") +
  session.lastMessage;
for (const leak of ["已死", "1998", "傑西卡即", "龍蛋", "天引", "天音", "祀月曆"]) {
  assert(!blob.includes(leak), `player text leaked ${leak}`);
}

const jump = new GameSession(content);
jump.startNewGame();
jump.openChapter(content.chapter("v1.ch012"));
assert(jump.save.chapterId === "v1.ch012", "jump to ch012");
assert(jump.save.sceneId === "scene.ch012.breakMirror", "ch012 start scene");
assert(jump.save.inventory.includes("item.moonStone"), "jump keeps moon stone");

jump.openChapter(content.chapter("v1.ch025"));
assert(jump.save.chapterId === "v1.ch025", "jump to ch025");
assert(jump.save.sceneId === "scene.ch025.canalAlley", "ch025 start scene");

const review = new GameSession(content);
review.startNewGame();
for (const finish of finishers) finish(review);
review.openChapter(content.chapter("v1.ch000"));
assert(review.save.chapterId === "v1.ch000", "reopen completed ch000");
assert(review.save.sceneId === "scene.ch000.wedge", "ch000 review starts at wedge");
review.openChapter(content.chapter("v1.ch012"));
assert(review.save.chapterId === "v1.ch012", "reopen completed ch012");
assert(review.save.sceneId === "scene.ch012.breakMirror", "ch012 review start scene");
jump.inspect("hotspot.ch025.showHand");
jump.inspect("hotspot.ch025.afternoonPlan");
jump.perform("action.ch025.toMarket");
assert(jump.save.sceneId !== "scene.ch025.canalAlley", "ch025 tap advances");

const sample = jump.attemptSampleRead("place.ch002.crystalCave", ["item.moonStone"]);
assert(sample.status === "recorded", "sample read");
assert(sample.displayedFragments.includes("……"), "missing fragment kept");

console.log("verify-playthrough: ok");
