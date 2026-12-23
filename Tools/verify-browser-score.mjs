// Run from a directory with Playwright installed. Serve each published player on localhost.
import assert from "node:assert/strict";
import { createRequire } from "node:module";
import { resolve } from "node:path";

const { chromium } = createRequire(resolve("package.json"))("playwright");
const urls = process.argv.slice(2);
assert.equal(urls.length, 2, "Pass the interpreter URL followed by the AOT URL.");
const browser = await chromium.launch({
    channel: process.env.BROWSER_CHANNEL || undefined,
    args: ["--enable-unsafe-swiftshader"]
});

try {
    for (const [index, url] of urls.entries()) {
        const context = await browser.newContext();
        try {
            // Observe only successful operations. Never seed storage or alter the values returned to the game.
            await context.addInitScript(() => {
                window.scoreOperations = [];
                for (const name of ["getItem", "setItem"]) {
                    const original = Storage.prototype[name];
                    Storage.prototype[name] = function (key, ...args) {
                        const result = original.call(this, key, ...args);
                        if (this === localStorage && key.endsWith(":flappy-bird/best-score.txt")) {
                            window.scoreOperations.push({ name, key, value: args[0] ?? result });
                        }
                        return result;
                    };
                }
            });
            const first = await play(context, url, true);
            const read = first.operations.find(op => op.name === "getItem");
            assert.ok(read && read.value === null, "The new browser context must start with an empty best score.");
            const write = first.operations.filter(op => op.name === "setItem").at(-1);
            assert.ok(write && write.key === read.key, "No successful write to the application score key.");
            assert.ok(first.best > 0 && first.best === first.score);
            assert.equal(Buffer.from(write.value, "base64").toString(), String(first.best));

            const next = await play(context, url, false);
            assert.deepEqual(next.operations, [{ ...read, value: write.value }]);
            assert.equal(next.score, 0);
            assert.equal(next.best, first.best);
            console.log(JSON.stringify({ deployment: index === 0 ? "interpreter" : "aot", first, next }));
        } finally {
            await context.close();
        }
    }
} finally {
    await browser.close();
}

async function play(context, url, earnScore) {
    const page = await context.newPage();
    const panels = [];
    page.on("pageerror", error => console.error(error.message));
    page.on("console", message => {
        const match = /Game over\. Score (\d+), best (\d+)\./.exec(message.text());
        if (match) panels.push({ score: Number(match[1]), best: Number(match[2]) });
        if (message.type() === "error") console.error(message.text());
    });
    // Match the controller's 50 ms step cap even when software rendering misses frames.
    await page.addInitScript(() => {
        let previous = performance.now();
        window.playTime = 0;
        function advance(now) {
            window.playTime += Math.min(50, Math.max(0, now - previous));
            previous = now;
            requestAnimationFrame(advance);
        }
        window.addEventListener("keydown", () => { window.lastKeyTime = window.playTime; });
        requestAnimationFrame(advance);
    });
    await page.goto(url);
    await page.waitForFunction(() => window.scoreOperations.length > 0 || document.querySelector("#error")?.textContent, null, {
        timeout: 120000
    });
    assert.equal(await page.locator("#error").textContent(), "");
    await page.locator("canvas").focus();
    await page.waitForTimeout(1000);
    for (let attempt = 0; attempt < (earnScore ? 6 : 1); attempt++) {
        const previous = panels.length;
        await page.keyboard.press("Space");
        if (earnScore) {
            // Anchor the flight to the start key so a late frame cannot shift every subsequent flap.
            const start = await page.evaluate(() => window.lastKeyTime);
            for (const offset of [255, 930, 1600]) {
                await page.waitForFunction(deadline => window.playTime >= deadline, start + offset);
                if (panels.length !== previous) break;
                await page.keyboard.press("Space");
            }
        }
        for (let wait = 0; panels.length === previous && wait < 100; wait++) {
            await page.waitForTimeout(100);
        }
        assert.ok(panels.length > previous, "The game over panel did not receive both score labels.");
        await page.waitForTimeout(1200);
        if (panels.at(-1).best > 0 || !earnScore) break;
    }
    const operations = await page.evaluate(() => window.scoreOperations);
    await page.close();
    return { ...panels.at(-1), operations };
}
