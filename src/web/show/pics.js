// The show build only (tools/web/show.mjs). A claude.ai page may hold at most 511 files and the game has thousands, so
// its pictures, sounds and fonts are packed into packs/*.txt, which the frame (frame.html) downloads and keeps as
// window.__webPack. This file runs first in every page of the game (the app's, the menu's, the chest's, the rigs') and
// hands the page the packed file (a blob: URL) wherever it names one by its path: elements' src / href / poster,
// markup, inline styles and style sheets (url(...)), fetch and XHR. Anything else (scripts, clips) loads as before.
// A file whose pack is still on its way: an element's src, a fetch and an XHR wait for it; in markup and styles a
// clear pixel that names the file (HOLD) stands in and is swapped when the pack lands.
(function () {
  var P = null;
  try { for (var w = window; !P && w !== w.parent; w = w.parent) P = w.parent.__webPack || null; } catch (e) { /* no frame */ }
  if (!P) return;

  // the frame's Start over clears what the game saved in this browser: note the keys as they are written
  try {
    var setI = Storage.prototype.setItem;
    Storage.prototype.setItem = function (k, v) {
      if (this === window.localStorage) P.saved(String(k));
      return setI.call(this, k, v);
    };
  } catch (e) { /* no storage */ }

  // a path or URL -> the packed file's key ('export/tripo/x/x-front.svg'), or null
  function keyOf(u) {
    if (typeof u !== 'string' || !u || /^(blob:|data:|#|about:|javascript:)/i.test(u)) return null;
    var abs;
    try { abs = new URL(u.replace(/&amp;/g, '&'), document.baseURI).href; } catch (e) { return null; }
    if (abs.indexOf(P.base) !== 0) return null;
    var key = abs.slice(P.base.length).split('#')[0].split('?')[0];
    try { key = decodeURIComponent(key); } catch (e) { /* keep it */ }
    return P.has(key) ? key : null;
  }
  var HOLD = 'data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7#pk:';
  function urlOf(k) { return P.url(k) || HOLD + encodeURIComponent(k).replace(/[()']/g, escape); }
  function fix(u) { var k = keyOf(u); return k ? urlOf(k) : u; }
  // the held names in a string, now that a pack has landed
  var HELD = /data:image\/gif;base64,R0lGODlhAQABAIAAAAAAAP\/\/\/yH5BAEAAAAALAAAAAABAAEAAAIBRAA7#pk:([^"')\s&]+)/g;
  function unhold(s) { return s.replace(HELD, function (m, k) { return P.url(decodeURIComponent(k)) || m; }); }
  P.onPack(function () {
    if (!document || !window.document) return;
    document.querySelectorAll('[style*="#pk:"],[src*="#pk:"],[href*="#pk:"],[poster*="#pk:"]').forEach(function (el) {
      ['style', 'src', 'href', 'poster'].forEach(function (n) {
        var v = el.getAttribute(n);
        if (v && v.indexOf('#pk:') >= 0) { var f = unhold(v); if (f !== v) setA.call(el, n, f); }
      });
      var x = el.getAttributeNS('http://www.w3.org/1999/xlink', 'href');
      if (x && x.indexOf('#pk:') >= 0) setANS.call(el, 'http://www.w3.org/1999/xlink', 'xlink:href', unhold(x));
    });
    document.querySelectorAll('style').forEach(function (el) {
      if (el.textContent.indexOf('#pk:') >= 0) { var f = unhold(el.textContent); if (f !== el.textContent) el.textContent = f; }
    });
  });

  var CSSURL = /url\(\s*(&quot;|["']?)((?:(?!&quot;)[^"')])*)\1\s*\)/g;
  function fixCss(s) {
    if (typeof s !== 'string' || s.indexOf('url(') < 0) return s;
    return s.replace(CSSURL, function (m, q, u) { var k = keyOf(u); return k ? 'url(' + q + urlOf(k) + q + ')' : m; });
  }
  var ATTR = /(\s(?:src|href|xlink:href|poster)\s*=\s*)(["'])([^"']*)\2/gi;
  function fixHtml(s) {
    if (typeof s !== 'string') return s;
    s = s.replace(ATTR, function (m, a, q, u) { var k = keyOf(u); return k ? a + q + urlOf(k) + q : m; });
    return fixCss(s);
  }

  function own(obj, prop) {
    for (var o = obj; o; o = Object.getPrototypeOf(o)) {
      var d = Object.getOwnPropertyDescriptor(o, prop);
      if (d) return { o: o, d: d };
    }
    return null;
  }
  function wrapSet(obj, prop, f) {
    var h = own(obj, prop);
    if (!h || !h.d.set) return;
    var d = h.d;
    Object.defineProperty(h.o, prop, {
      configurable: true, enumerable: d.enumerable, get: d.get,
      set: function (v) { d.set.call(this, f.call(this, v)); },
    });
  }

  // elements' URL properties: an element whose file isn't here yet gets it (and loads) when its pack lands, unless it
  // has been given another one meanwhile
  function wrapSrc(proto) {
    var h = own(proto, 'src');
    var set = h.d.set;
    Object.defineProperty(h.o, 'src', {
      configurable: true, enumerable: h.d.enumerable, get: h.d.get,
      set: function (v) { var el = this; give(el, String(v), function (u) { set.call(el, u); }); },
    });
  }
  function give(el, v, put) {
    var k = keyOf(v);
    el.__pk = null;
    if (!k) return put(v);
    var u = P.url(k);
    if (u) return put(u);
    el.__pk = k;
    P.when(k).then(function (b) { if (el.__pk === k) { el.__pk = null; put(b); } });
  }
  wrapSrc(HTMLImageElement.prototype);
  wrapSrc(HTMLSourceElement.prototype);
  wrapSrc(HTMLMediaElement.prototype);
  var A0 = window.Audio;
  window.Audio = function (u) { var a = new A0(); a.preload = 'auto'; if (u !== undefined) a.src = u; return a; };
  window.Audio.prototype = A0.prototype;
  wrapSet(HTMLVideoElement.prototype, 'poster', fix);
  wrapSet(HTMLInputElement.prototype, 'src', fix);

  // attributes
  var URLATTR = { src: 1, href: 1, 'xlink:href': 1, poster: 1 };
  var setA = Element.prototype.setAttribute, setANS = Element.prototype.setAttributeNS;
  Element.prototype.setAttribute = function (n, v) {
    var l = String(n).toLowerCase(), el = this;
    if (l === 'src' && (el instanceof HTMLImageElement || el instanceof HTMLMediaElement)) return void give(el, String(v), function (u) { setA.call(el, n, u); });
    if (URLATTR[l]) v = fix(String(v)); else if (l === 'style') v = fixCss(String(v));
    return setA.call(this, n, v);
  };
  Element.prototype.setAttributeNS = function (ns, n, v) {
    var l = String(n).toLowerCase();
    if (URLATTR[l] || /:href$/.test(l)) v = fix(String(v)); else if (l === 'style') v = fixCss(String(v));
    return setANS.call(this, ns, n, v);
  };

  // markup
  wrapSet(Element.prototype, 'innerHTML', fixHtml);
  wrapSet(Element.prototype, 'outerHTML', fixHtml);
  if (window.ShadowRoot) wrapSet(ShadowRoot.prototype, 'innerHTML', fixHtml);
  var iah = Element.prototype.insertAdjacentHTML;
  Element.prototype.insertAdjacentHTML = function (p, h) { return iah.call(this, p, fixHtml(h)); };
  var ccf = Range.prototype.createContextualFragment;
  Range.prototype.createContextualFragment = function (h) { return ccf.call(this, fixHtml(h)); };
  var pfs = DOMParser.prototype.parseFromString;
  DOMParser.prototype.parseFromString = function (s, t) { return pfs.call(this, fixHtml(s), t); };

  // styles
  var probe = document.createElement('div').style;
  var sp = own(probe, 'setProperty');
  if (sp && sp.d.value) {
    var setP = sp.d.value;
    sp.o.setProperty = function (n, v, pr) { return setP.call(this, n, fixCss(v), pr); };
  }
  ['cssText', 'background', 'backgroundImage', 'mask', 'maskImage', 'webkitMask', 'webkitMaskImage', 'borderImage',
    'borderImageSource', 'listStyle', 'listStyleImage', 'content', 'cursor', 'shapeOutside'].forEach(function (p) { wrapSet(probe, p, fixCss); });
  wrapSet(HTMLElement.prototype, 'style', fixCss);
  if (window.SVGElement) wrapSet(SVGElement.prototype, 'style', fixCss);
  var isStyle = function (n) { return n && n.nodeName && n.nodeName.toLowerCase() === 'style'; };
  wrapSet(Node.prototype, 'textContent', function (v) { return isStyle(this) ? fixCss(v) : v; });
  wrapSet(HTMLElement.prototype, 'innerText', function (v) { return isStyle(this) ? fixCss(v) : v; });
  var ctn = Document.prototype.createTextNode;
  Document.prototype.createTextNode = function (t) { return ctn.call(this, fixCss(t)); };
  var ir = CSSStyleSheet.prototype.insertRule;
  CSSStyleSheet.prototype.insertRule = function (r, i) { return ir.call(this, fixCss(r), i); };
  if (CSSStyleSheet.prototype.replaceSync) {
    var rs = CSSStyleSheet.prototype.replaceSync;
    CSSStyleSheet.prototype.replaceSync = function (t) { return rs.call(this, fixCss(t)); };
  }

  // inline styles set property by property (el.style.backgroundImage = ..., React's style prop): Chromium handles those
  // names inside the style object, out of reach of a setter, so an observer swaps them in the style attribute. Its
  // callback runs before the next frame is styled, so the original path is never fetched.
  function scanStyle(el) {
    var s = el.getAttribute && el.getAttribute('style');
    if (s && s.indexOf('url(') >= 0) { var f = fixCss(s); if (f !== s) setA.call(el, 'style', f); }
  }
  new MutationObserver(function (recs) {
    for (var i = 0; i < recs.length; i++) {
      var r = recs[i];
      if (r.type === 'attributes') { scanStyle(r.target); continue; }
      for (var j = 0; j < r.addedNodes.length; j++) {
        var n = r.addedNodes[j];
        if (n.nodeType !== 1) continue;
        scanStyle(n);
        var q = n.querySelectorAll('[style*="url("]');
        for (var k = 0; k < q.length; k++) scanStyle(q[k]);
      }
    }
  }).observe(document, { subtree: true, childList: true, attributes: true, attributeFilter: ['style'] });

  // fetch
  var f0 = window.fetch;
  window.fetch = function (input, init) {
    var k = keyOf(typeof input === 'string' ? input : input && input.url);
    if (k) return P.when(k).then(function () { return new Response(P.blob(k), { status: 200, headers: { 'Content-Type': P.type(k) } }); });
    return f0.apply(this, arguments);
  };
  var xo = XMLHttpRequest.prototype.open, xs = XMLHttpRequest.prototype.send;
  XMLHttpRequest.prototype.open = function (m, u) {
    var a = Array.prototype.slice.call(arguments), k = keyOf(String(u));
    this.__pk = null;
    if (k && !P.url(k)) { this.__pk = k; }
    if (k && P.url(k)) a[1] = P.url(k);
    this.__open = a;
    return xo.apply(this, a);
  };
  XMLHttpRequest.prototype.send = function (body) {
    var x = this;
    if (!x.__pk) return xs.call(x, body);
    var type = x.responseType;
    P.when(x.__pk).then(function (u) { x.__open[1] = u; xo.apply(x, x.__open); x.responseType = type; xs.call(x, body); });
  };
})();
