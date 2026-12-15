// Windowless page snapshots for checking the site's layout: an off-screen WKWebView (no window, no Dock icon),
// full-page PNGs, plus an overflow report. Exits by itself; a watchdog kills it after the time limit.
//   swift tools/site/snap.swift <out-dir> <timeout-seconds> <page.html>@<width>@<theme>[@<name>] ...
// theme: paper | midnight | ... (the site's theme ids). Output: <out-dir>/<name>.png and a line per page on stdout.
import AppKit
import WebKit

let args = Array(CommandLine.arguments.dropFirst())
guard args.count >= 3 else { print("usage: snap.swift out-dir timeout page@width@theme[@name] ..."); exit(2) }
let outDir = URL(fileURLWithPath: args[0])
let limit = Double(args[1]) ?? 120
try? FileManager.default.createDirectory(at: outDir.appendingPathComponent("slices"), withIntermediateDirectories: true)

struct Job { let file: URL; let width: CGFloat; let theme: String; let name: String }
let jobs: [Job] = args.dropFirst(2).map { spec in
    let p = spec.split(separator: "@").map(String.init)
    let file = URL(fileURLWithPath: p[0])
    let name = p.count > 3 ? p[3] : file.deletingPathExtension().lastPathComponent + "-\(p[1])-\(p[2])"
    return Job(file: file, width: CGFloat(Double(p[1]) ?? 390), theme: p.count > 2 ? p[2] : "paper", name: name)
}

let app = NSApplication.shared
app.setActivationPolicy(.prohibited)
DispatchQueue.main.asyncAfter(deadline: .now() + limit) {
    FileHandle.standardError.write("snap: time limit reached\n".data(using: .utf8)!)
    exit(3)
}

/// Serves site/ under d3site://site/ so pages load same-origin, as on the web (file:// breaks font preloads).
final class SiteScheme: NSObject, WKURLSchemeHandler {
    let root: URL
    init(root: URL) { self.root = root }
    func webView(_ webView: WKWebView, start task: WKURLSchemeTask) {
        guard let url = task.request.url else { return }
        var path = url.path
        if path.hasPrefix("/D3-MAUI/") { path = String(path.dropFirst("/D3-MAUI".count)) }
        if path.hasSuffix("/") { path += "index.html" }
        let file = root.appendingPathComponent(String(path.dropFirst()))
        guard let data = try? Data(contentsOf: file) else {
            task.didReceive(HTTPURLResponse(url: url, statusCode: 404, httpVersion: "HTTP/1.1", headerFields: [:])!)
            task.didFinish()
            return
        }
        let types = ["html": "text/html", "css": "text/css", "js": "text/javascript", "png": "image/png", "svg": "image/svg+xml",
                     "woff2": "font/woff2", "json": "application/json", "xml": "application/xml", "txt": "text/plain"]
        let mime = types[file.pathExtension] ?? "application/octet-stream"
        task.didReceive(HTTPURLResponse(url: url, statusCode: 200, httpVersion: "HTTP/1.1",
                                        headerFields: ["Content-Type": mime, "Content-Length": String(data.count), "Access-Control-Allow-Origin": "*"])!)
        task.didReceive(data)
        task.didFinish()
    }
    func webView(_ webView: WKWebView, stop task: WKURLSchemeTask) {}
}

final class Runner: NSObject, WKNavigationDelegate {
    var index = 0
    var web: WKWebView!
    var themed = false

    func next() {
        guard index < jobs.count else { exit(0) }
        themed = false
        let job = jobs[index]
        let config = WKWebViewConfiguration()
        let path = job.file.path
        guard let cut = path.range(of: "/site/") else { print("\(job.name): not under site/"); index += 1; next(); return }
        let root = URL(fileURLWithPath: String(path[..<cut.upperBound]))
        config.setURLSchemeHandler(SiteScheme(root: root), forURLScheme: "d3site")
        web = WKWebView(frame: CGRect(x: 0, y: 0, width: job.width, height: 900), configuration: config)
        web.navigationDelegate = self
        web.load(URLRequest(url: URL(string: "d3site://site/" + String(path[cut.upperBound...]))!))
    }

    func webView(_ webView: WKWebView, didFinish navigation: WKNavigation!) {
        let job = jobs[index]
        // Save the theme and load again, so the page starts in it as for a returning visitor (no switch after the
        // first paint: an off-screen view does not run CSS transitions, so a late switch would be captured mid-way).
        if !themed {
            themed = true
            webView.evaluateJavaScript("try { localStorage.setItem('d3maui.theme', '\(job.theme)'); } catch (e) {}") { _, _ in webView.reload() }
            return
        }
        let setup = """
        (function(){
          document.querySelectorAll('img[loading=lazy]').forEach(function(i){ i.loading='eager'; });
          document.fonts && document.fonts.load('700 20px "IBM Plex Sans Condensed"');
          return Math.ceil(document.documentElement.scrollHeight); })()
        """
        webView.evaluateJavaScript(setup) { result, _ in
            let h = min(CGFloat((result as? NSNumber)?.doubleValue ?? 900), 30000)
            webView.frame = CGRect(x: 0, y: 0, width: job.width, height: h)
            DispatchQueue.main.asyncAfter(deadline: .now() + 2.5) { self.capture(job) }
        }
    }

    func webView(_ webView: WKWebView, didFail navigation: WKNavigation!, withError error: Error) { fail(error) }
    func webView(_ webView: WKWebView, didFailProvisionalNavigation navigation: WKNavigation!, withError error: Error) { fail(error) }

    func fail(_ error: Error) {
        print("\(jobs[index].name): load failed: \(error.localizedDescription)")
        index += 1
        next()
    }

    func capture(_ job: Job) {
        // Elements wider than the viewport that are not inside a scrolling box.
        let probe = """
        (function(){ var W = document.documentElement.clientWidth, out = [];
          function scrolls(e){ for (var p = e.parentElement; p; p = p.parentElement) { var s = getComputedStyle(p).overflowX; if (s === 'auto' || s === 'scroll' || s === 'hidden') return true; } return false; }
          document.querySelectorAll('body *').forEach(function(e){ var r = e.getBoundingClientRect(); if (r.width > 0 && (r.right > W + 1 || r.left < -1) && !scrolls(e)) out.push(e.tagName.toLowerCase() + (e.className && typeof e.className === 'string' ? '.' + e.className.split(' ')[0] : '') + ' ' + Math.round(r.left) + '..' + Math.round(r.right)); });
          var small = []; document.querySelectorAll('a, button, summary').forEach(function(e){ var r = e.getBoundingClientRect(); if (r.width > 0 && r.height > 0 && r.height < 24 && !e.closest('p, li, td, figcaption')) small.push((e.textContent || '').trim().slice(0, 24)); });
          var fonts = []; if (document.fonts) document.fonts.forEach(function(f){ fonts.push(f.family.replace(/"/g,'') + ' ' + f.weight + ':' + f.status); });
          var btns = []; document.querySelectorAll('.btn').forEach(function(b){ var cs = getComputedStyle(b); btns.push((b.textContent || '').trim().slice(0, 14) + ' ' + cs.color + ' on ' + cs.backgroundColor); });
          return JSON.stringify({ theme: document.documentElement.dataset.theme, btns: btns, fonts: fonts, scrollWidth: document.documentElement.scrollWidth, width: W, overflow: out.slice(0, 8), overflowCount: out.length, smallTargets: small.slice(0, 8), smallCount: small.length }); })()
        """
        web.evaluateJavaScript(probe) { result, _ in
            let report = (result as? String) ?? "{}"
            let cfg = WKSnapshotConfiguration()
            cfg.rect = self.web.bounds
            cfg.snapshotWidth = NSNumber(value: Double(job.width))
            self.web.takeSnapshot(with: cfg) { image, error in
                if let image, let tiff = image.tiffRepresentation, let rep = NSBitmapImageRep(data: tiff),
                   let png = rep.representation(using: .png, properties: [:]) {
                    let url = outDir.appendingPathComponent(job.name + ".png")
                    try? png.write(to: url)
                    // Slices of about 1400 image px, easier to look at than one tall image.
                    if let cg = rep.cgImage {
                        let step = 1400, total = cg.height
                        var y = 0, n = 0
                        while y < total {
                            n += 1
                            let r = CGRect(x: 0, y: y, width: cg.width, height: min(step, total - y))
                            if let part = cg.cropping(to: r) {
                                let pr = NSBitmapImageRep(cgImage: part)
                                try? pr.representation(using: .png, properties: [:])?.write(to: outDir.appendingPathComponent("slices/\(job.name)-\(n).png"))
                            }
                            y += step
                        }
                    }
                    print("\(job.name): \(Int(self.web.bounds.height))px tall \(report)")
                } else {
                    print("\(job.name): snapshot failed: \(error?.localizedDescription ?? "no image")")
                }
                self.index += 1
                self.next()
            }
        }
    }
}

let runner = Runner()
DispatchQueue.main.async { runner.next() }
app.run()
