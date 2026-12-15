// Social cards (1200x630) and PNG icons for the website, drawn off-screen with CoreGraphics + CoreText.
// No window, no Dock icon. Run from the project root (build.py does this when cards are missing or with --cards):
//   swift tools/site/cards.swift <spec.json>
// spec.json: {"site": "<abs path to site/>", "cards": [{"out": "assets/social/card.png", "kind": "home"|"chart",
//             "title": "...", "eyebrow": "...", "tagline": "...", "foot": "...", "image": "assets/charts/....png"}],
//             "icons": true}
import CoreGraphics
import CoreText
import Foundation
import ImageIO
import UniformTypeIdentifiers

struct Card: Decodable { let out: String; let kind: String; let title: String; let eyebrow: String; let tagline: String; let foot: String; let image: String }
struct Spec: Decodable { let site: String; let cards: [Card]; let icons: Bool }

let args = CommandLine.arguments
guard args.count > 1, let data = FileManager.default.contents(atPath: args[1]),
      let spec = try? JSONDecoder().decode(Spec.self, from: data) else {
    FileHandle.standardError.write("usage: swift cards.swift spec.json\n".data(using: .utf8)!)
    exit(2)
}
let site = URL(fileURLWithPath: spec.site)

// Fonts: IBM Plex from the site (woff2). Falls back to the system font when CoreText cannot load them.
var fontNote = "IBM Plex (woff2)"
func plex(_ file: String) -> CTFontDescriptor? {
    let url = site.appendingPathComponent("assets/fonts/" + file)
    guard let d = try? Data(contentsOf: url),
          let descs = CTFontManagerCreateFontDescriptorsFromData(d as CFData) as? [CTFontDescriptor], let f = descs.first else { return nil }
    return f
}
let condensed = plex("ibm-plex-sans-condensed-latin-700-normal.woff2")
let mono400 = plex("ibm-plex-mono-latin-400-normal.woff2")
let mono600 = plex("ibm-plex-mono-latin-600-normal.woff2")
if condensed == nil || mono400 == nil { fontNote = "system font (Plex woff2 not loadable)" }
func font(_ d: CTFontDescriptor?, _ size: CGFloat, fallbackWeight: CGFloat = 0) -> CTFont {
    if let d { return CTFontCreateWithFontDescriptor(d, size, nil) }
    return CTFontCreateUIFontForLanguage(fallbackWeight > 0 ? .emphasizedSystem : .system, size, nil)!
}

func rgb(_ hex: UInt32, _ a: CGFloat = 1) -> CGColor {
    CGColor(red: CGFloat((hex >> 16) & 0xFF) / 255, green: CGFloat((hex >> 8) & 0xFF) / 255, blue: CGFloat(hex & 0xFF) / 255, alpha: a)
}
let bg = rgb(0xF2F1EF), ink = rgb(0x141410), dim = rgb(0x4A4943), muted = rgb(0x6B6A64), rule = rgb(0xD6D4CF), accent = rgb(0x0072CE)

let W = 1200, H = 630
func context(_ w: Int, _ h: Int) -> CGContext {
    let ctx = CGContext(data: nil, width: w, height: h, bitsPerComponent: 8, bytesPerRow: 0,
                        space: CGColorSpace(name: CGColorSpace.sRGB)!, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    // Top-left origin, y down (text is flipped back per line).
    ctx.translateBy(x: 0, y: CGFloat(h))
    ctx.scaleBy(x: 1, y: -1)
    return ctx
}

func attributed(_ s: String, _ f: CTFont, _ c: CGColor, tracking: CGFloat = 0) -> NSAttributedString {
    NSAttributedString(string: s, attributes: [
        NSAttributedString.Key(kCTFontAttributeName as String): f,
        NSAttributedString.Key(kCTForegroundColorAttributeName as String): c,
        NSAttributedString.Key(kCTKernAttributeName as String): tracking,
    ])
}

/// Draws one line with its baseline at y (top-left coordinates). Returns its width.
@discardableResult
func text(_ ctx: CGContext, _ s: String, _ f: CTFont, _ c: CGColor, x: CGFloat, y: CGFloat, tracking: CGFloat = 0) -> CGFloat {
    let line = CTLineCreateWithAttributedString(attributed(s, f, c, tracking: tracking))
    ctx.saveGState()
    ctx.translateBy(x: x, y: y)
    ctx.scaleBy(x: 1, y: -1)
    ctx.textPosition = .zero
    CTLineDraw(line, ctx)
    ctx.restoreGState()
    return CGFloat(CTLineGetTypographicBounds(line, nil, nil, nil))
}

func width(_ s: String, _ f: CTFont, tracking: CGFloat = 0) -> CGFloat {
    CGFloat(CTLineGetTypographicBounds(CTLineCreateWithAttributedString(attributed(s, f, ink, tracking: tracking)), nil, nil, nil))
}

/// Greedy word wrap into at most maxLines lines.
func wrap(_ s: String, _ f: CTFont, _ maxW: CGFloat, maxLines: Int, tracking: CGFloat = 0) -> [String] {
    var lines: [String] = [], cur = ""
    for w in s.split(separator: " ").map(String.init) {
        let t = cur.isEmpty ? w : cur + " " + w
        if width(t, f, tracking: tracking) <= maxW || cur.isEmpty { cur = t } else { lines.append(cur); cur = w }
    }
    if !cur.isEmpty { lines.append(cur) }
    return Array(lines.prefix(maxLines))
}

/// The D3-MAUI mark (axis corner and a line), as in assets/mark-light.svg, at (x, y) with side s.
func mark(_ ctx: CGContext, x: CGFloat, y: CGFloat, s: CGFloat, axis: CGColor = ink) {
    let k = s / 64
    ctx.saveGState()
    ctx.translateBy(x: x, y: y)
    ctx.scaleBy(x: k, y: k)
    ctx.setLineWidth(6)
    ctx.setLineCap(.butt)
    ctx.setLineJoin(.miter)
    ctx.setStrokeColor(axis)
    ctx.move(to: CGPoint(x: 6, y: 6)); ctx.addLine(to: CGPoint(x: 6, y: 58)); ctx.addLine(to: CGPoint(x: 58, y: 58))
    ctx.strokePath()
    ctx.setStrokeColor(accent)
    ctx.move(to: CGPoint(x: 16, y: 44)); ctx.addLine(to: CGPoint(x: 28, y: 30)); ctx.addLine(to: CGPoint(x: 38, y: 38)); ctx.addLine(to: CGPoint(x: 54, y: 14))
    ctx.strokePath()
    ctx.restoreGState()
}

func loadImage(_ rel: String) -> CGImage? {
    let url = site.appendingPathComponent(rel)
    guard let src = CGImageSourceCreateWithURL(url as CFURL, nil) else { return nil }
    return CGImageSourceCreateImageAtIndex(src, 0, nil)
}

/// Draws a chart render inside a white framed box (the renders have transparent or white backgrounds).
func chart(_ ctx: CGContext, _ img: CGImage, in box: CGRect) {
    ctx.setFillColor(rgb(0xFFFFFF))
    ctx.fill(box)
    ctx.setStrokeColor(rule)
    ctx.setLineWidth(2)
    ctx.stroke(box.insetBy(dx: -1, dy: -1))
    let pad: CGFloat = 14
    let inner = box.insetBy(dx: pad, dy: pad)
    let ar = CGFloat(img.width) / CGFloat(img.height)
    var w = inner.width, h = w / ar
    if h > inner.height { h = inner.height; w = h * ar }
    let r = CGRect(x: inner.midX - w / 2, y: inner.midY - h / 2, width: w, height: h)
    ctx.saveGState()
    ctx.interpolationQuality = .high
    // CGContext.draw expects y-up; undo the flip for the image.
    ctx.translateBy(x: r.minX, y: r.maxY)
    ctx.scaleBy(x: 1, y: -1)
    ctx.draw(img, in: CGRect(x: 0, y: 0, width: w, height: h))
    ctx.restoreGState()
}

func write(_ ctx: CGContext, _ rel: String) {
    let url = site.appendingPathComponent(rel)
    try? FileManager.default.createDirectory(at: url.deletingLastPathComponent(), withIntermediateDirectories: true)
    guard let img = ctx.makeImage(), let dest = CGImageDestinationCreateWithURL(url as CFURL, UTType.png.identifier as CFString, 1, nil) else {
        FileHandle.standardError.write("cannot write \(rel)\n".data(using: .utf8)!); exit(1)
    }
    CGImageDestinationAddImage(dest, img, nil)
    CGImageDestinationFinalize(dest)
}

for card in spec.cards {
    let ctx = context(W, H)
    ctx.setFillColor(bg)
    ctx.fill(CGRect(x: 0, y: 0, width: W, height: H))
    // accent strip on the left edge
    ctx.setFillColor(accent)
    ctx.fill(CGRect(x: 0, y: 0, width: 10, height: H))
    guard let img = loadImage(card.image) else { FileHandle.standardError.write("missing \(card.image)\n".data(using: .utf8)!); exit(1) }

    let left: CGFloat = 64
    let eyebrow = font(mono600, 18, fallbackWeight: 1)
    let foot = font(mono400, 17)
    if card.kind == "home" {
        mark(ctx, x: left, y: 64, s: 64)
        let brand = font(condensed, 92, fallbackWeight: 1)
        text(ctx, card.title.uppercased(), brand, ink, x: left, y: 224, tracking: 2)
        let tag = font(condensed, 40, fallbackWeight: 1)
        var y: CGFloat = 288
        for l in wrap(card.tagline.uppercased(), tag, 420, maxLines: 3, tracking: 1) { text(ctx, l, tag, accent, x: left, y: y, tracking: 1); y += 46 }
        var fy: CGFloat = 470
        for l in wrap(card.foot, foot, 400, maxLines: 4) { text(ctx, l, foot, dim, x: left, y: fy); fy += 28 }
        chart(ctx, img, in: CGRect(x: 520, y: 130, width: 630, height: 372))
    } else {
        text(ctx, card.eyebrow.uppercased(), eyebrow, accent, x: left, y: 88, tracking: 4)
        let title = font(condensed, 64, fallbackWeight: 1)
        var y: CGFloat = 170
        for l in wrap(card.title.uppercased(), title, 380, maxLines: 4, tracking: 1) { text(ctx, l, title, ink, x: left, y: y, tracking: 1); y += 64 }
        var fy = max(y + 10, 420)
        for l in wrap(card.tagline, foot, 370, maxLines: 4) { text(ctx, l, foot, dim, x: left, y: fy); fy += 27 }
        mark(ctx, x: left, y: 540, s: 36)
        let brand = font(condensed, 30, fallbackWeight: 1)
        text(ctx, "D3-MAUI", brand, ink, x: left + 50, y: 568, tracking: 2)
        chart(ctx, img, in: CGRect(x: 470, y: 108, width: 680, height: 414))
    }
    write(ctx, card.out)
}

if spec.icons {
    for (size, rel) in [(32, "assets/icons/favicon-32.png"), (180, "assets/icons/apple-touch-icon.png"), (512, "assets/icons/icon-512.png")] {
        let ctx = context(size, size)
        ctx.setFillColor(bg)
        ctx.fill(CGRect(x: 0, y: 0, width: size, height: size))
        let inset = CGFloat(size) * (size >= 180 ? 0.16 : 0.04)
        mark(ctx, x: inset, y: inset, s: CGFloat(size) - 2 * inset)
        write(ctx, rel)
    }
}
print("cards: \(spec.cards.count), fonts: \(fontNote)")
