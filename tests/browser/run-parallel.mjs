import { spawn } from "node:child_process";

const suites = [
  "tests/browser/structured-renderer.smoke.mjs",
  "tests/browser/library-search-accessibility.smoke.mjs",
  "tests/browser/experience-pack-preservation.smoke.mjs",
  "tests/browser/home-viewport.smoke.mjs"
];

const results = await Promise.all(suites.map(script => new Promise(resolve => {
  const child = spawn(process.execPath, [script], {
    cwd: process.cwd(),
    env: process.env,
    stdio: ["ignore", "pipe", "pipe"]
  });
  let stdout = "";
  let stderr = "";
  child.stdout.setEncoding("utf8").on("data", chunk => { stdout += chunk; });
  child.stderr.setEncoding("utf8").on("data", chunk => { stderr += chunk; });
  child.on("error", error => resolve({ script, code: 1, stdout, stderr: stderr + error.stack }));
  child.on("close", code => resolve({ script, code: code ?? 1, stdout, stderr }));
})));

for (const result of results) {
  const status = result.code === 0 ? "PASS" : "FAIL";
  process.stdout.write("\\n=== " + status + ": " + result.script + " ===\\n");
  if (result.stdout) process.stdout.write(result.stdout);
  if (result.stderr) process.stderr.write(result.stderr);
}

const failed = results.filter(result => result.code !== 0);
process.stdout.write("\\nBrowser suites: " + (results.length - failed.length) + "/" + results.length + " passed.\\n");
if (failed.length) process.exitCode = 1;
