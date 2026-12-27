#!/usr/bin/env node
/**
 * Copy Ch.00–Ch.25 playable data from the Swift package into web-preview/data.
 * Author-layer bible facts and authorOnly character fields are stripped so they
 * never ship to the browser.
 */
import { mkdir, readFile, writeFile, copyFile, readdir } from "node:fs/promises";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const here = dirname(fileURLToPath(import.meta.url));
const previewRoot = join(here, "..");
const resourceRoot = join(
  previewRoot,
  "..",
  "Packages/MoonArrowEngine/Sources/MoonArrowEngine/Resources"
);
const dataRoot = join(previewRoot, "data");

async function readJson(rel) {
  return JSON.parse(await readFile(join(resourceRoot, rel), "utf8"));
}

async function writeJson(rel, value) {
  const path = join(dataRoot, rel);
  await mkdir(dirname(path), { recursive: true });
  await writeFile(path, JSON.stringify(value, null, 2) + "\n");
}

function stripAuthorFields(value) {
  if (Array.isArray(value)) return value.map(stripAuthorFields);
  if (value && typeof value === "object") {
    const next = {};
    for (const [key, child] of Object.entries(value)) {
      if (key === "authorOnly" || key === "trueCategory") continue;
      next[key] = stripAuthorFields(child);
    }
    return next;
  }
  return value;
}

async function copyJson(srcRel, destRel) {
  const dest = join(dataRoot, destRel);
  await mkdir(dirname(dest), { recursive: true });
  await copyFile(join(resourceRoot, srcRel), dest);
}

async function copySanitizedJson(srcRel, destRel) {
  const raw = JSON.parse(await readFile(join(resourceRoot, srcRel), "utf8"));
  await writeJson(destRel, stripAuthorFields(raw));
}

const bible = await readJson("bible/bible.json");
const playerBible = {
  facts: (bible.facts || []).filter((fact) => fact.layer !== "author"),
  characters: (bible.characters || []).map((character) => ({
    id: character.id,
    names: character.names,
    roleKnown: character.roleKnown,
  })),
  items: (bible.items || [])
    .filter((item) => item.authorOnly !== true)
    .map((item) => ({
      id: item.id,
      playerVisibleName: item.playerVisibleName,
    })),
};

await mkdir(dataRoot, { recursive: true });
await copyJson("manifest.json", "manifest.json");
await copyJson("locale/zh-Hant/ui.json", "ui.json");
await copyJson("volumes/v1/catalog.json", "catalog.json");
await writeJson("bible.json", playerBible);

for (let index = 0; index <= 25; index += 1) {
  const id = String(index).padStart(3, "0");
  await copyJson(`volumes/v1/chapters/ch${id}.json`, `chapters/ch${id}.json`);
  await copySanitizedJson(`volumes/v1/scripts/ch${id}.json`, `scripts/ch${id}.json`);
}

for (let index = 2; index <= 25; index += 1) {
  const id = String(index).padStart(3, "0");
  await copySanitizedJson(`volumes/v1/packs/ch${id}.json`, `packs/ch${id}.json`);
}

const shipped = await readdir(dataRoot);
const bibleCheck = JSON.parse(await readFile(join(dataRoot, "bible.json"), "utf8"));
if (bibleCheck.facts.some((fact) => fact.layer === "author")) {
  throw new Error("Author-layer facts leaked into web-preview bible");
}
if (JSON.stringify(bibleCheck).includes("authorOnly")) {
  throw new Error("authorOnly fields leaked into web-preview bible");
}
if (JSON.stringify(bibleCheck).includes("本人不知道自己已死")) {
  throw new Error("author-only character text leaked into web-preview bible");
}

console.log(`Prepared web-preview data (${shipped.length} top-level entries).`);
