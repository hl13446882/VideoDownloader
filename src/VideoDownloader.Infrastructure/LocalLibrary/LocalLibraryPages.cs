namespace VideoDownloader.Infrastructure.LocalLibrary;

internal static class LocalLibraryPages
{
    public const string GalleryHtml = """
<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8"/>
<meta name="viewport" content="width=device-width, initial-scale=1"/>
<title>本地视频</title>
<style>
  :root { color-scheme: dark; --bg:#0f172a; --card:#1e293b; --muted:#94a3b8; --fg:#e2e8f0; --accent:#38bdf8; }
  * { box-sizing: border-box; }
  body { margin:0; font-family: "Segoe UI", system-ui, sans-serif; background:var(--bg); color:var(--fg); }
  header { display:flex; flex-wrap:wrap; gap:12px; align-items:center; padding:16px 20px; border-bottom:1px solid #334155; position:sticky; top:0; background:rgba(15,23,42,.92); backdrop-filter:blur(8px); z-index:2; }
  h1 { font-size:18px; margin:0; font-weight:600; }
  .tools { display:flex; gap:8px; margin-left:auto; flex-wrap:wrap; }
  button.tool { background:#334155; color:var(--fg); border:0; border-radius:8px; padding:8px 12px; cursor:pointer; font-size:13px; }
  button.tool.active { background:var(--accent); color:#0f172a; font-weight:600; }
  main { padding:16px 20px 40px; }
  .group { margin-bottom:20px; }
  .group > summary { list-style:none; cursor:pointer; font-weight:600; padding:8px 0; color:var(--accent); }
  .group > summary::-webkit-details-marker { display:none; }
  .group > summary::before { content:'▸ '; }
  .group[open] > summary::before { content:'▾ '; }
  .grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(220px,1fr)); gap:14px; }
  .card { background:var(--card); border-radius:12px; overflow:hidden; border:1px solid #334155; display:flex; flex-direction:column; }
  .cover { display:block; aspect-ratio:16/10; background:#0b1220; cursor:pointer; position:relative; overflow:hidden; }
  .cover img { width:100%; height:100%; object-fit:cover; object-position:center; display:block; }
  .thumb-placeholder { width:100%; height:100%; display:flex; align-items:center; justify-content:center; background:#0b1220; }
  .thumb-placeholder svg { width:48px; height:48px; opacity:.4; }
  .cover.cover-audio { display:flex; align-items:center; justify-content:center; text-decoration:none;
    background:linear-gradient(165deg,#1e293b 0%,#0f172a 100%); border-bottom:1px solid #334155; }
  .cover.cover-audio .audio-label { color:#e2e8f0; font-size:28px; font-weight:700; letter-spacing:.18em; user-select:none; }
  .meta { padding:10px 12px 12px; display:flex; flex-direction:column; gap:4px; min-height:96px; }
  .row { display:flex; align-items:center; gap:6px; flex-wrap:wrap; }
  .time { color:var(--muted); font-size:12px; line-height:1.2; }
  .author { color:#64748b; font-size:11px; text-decoration:none; }
  a.author:hover { color:var(--accent); text-decoration:underline; }
  .author-row { display:flex; align-items:center; gap:8px; flex-wrap:wrap; }
  .sub-ready { color:#4ade80; font-size:11px; font-weight:600; }
  button.edit { background:transparent; border:0; color:var(--accent); font-size:12px; line-height:1.2; padding:0; cursor:pointer; }
  button.edit:hover { text-decoration:underline; }
  select.kind { background:#0b1220; color:var(--fg); border:1px solid #475569; border-radius:4px; font-size:12px; line-height:1.2; padding:1px 4px; max-width:7.5em; }
  .name { font-size:13px; font-weight:600; word-break:break-all; }
  .name .meta-sfx { color:var(--muted); font-weight:500; }
  .caption { font-size:12px; color:#cbd5e1; word-break:break-word; display:-webkit-box; -webkit-line-clamp:2; -webkit-box-orient:vertical; overflow:hidden; }
  .empty { color:var(--muted); padding:40px 8px; text-align:center; }
  dialog { border:1px solid #475569; border-radius:12px; background:#1e293b; color:var(--fg); padding:0; width:min(440px,92vw); }
  dialog::backdrop { background:rgba(2,6,23,.65); }
  .dlg { padding:16px 18px 18px; display:flex; flex-direction:column; gap:10px; }
  .dlg h2 { margin:0; font-size:16px; }
  .dlg label { font-size:12px; color:var(--muted); display:flex; flex-direction:column; gap:4px; }
  .dlg input, .dlg textarea { background:#0b1220; color:var(--fg); border:1px solid #475569; border-radius:8px; padding:8px 10px; font:inherit; }
  .dlg textarea { min-height:72px; resize:vertical; }
  .fname-row { display:flex; align-items:center; gap:4px; flex-wrap:wrap; }
  .fname-row input { flex:1; min-width:120px; }
  .fname-row .locked { color:var(--muted); font-size:12px; word-break:break-all; }
  .dlg-actions { display:flex; gap:8px; justify-content:flex-end; margin-top:4px; }
  .dlg-actions button { background:#334155; color:var(--fg); border:0; border-radius:8px; padding:8px 12px; cursor:pointer; }
  .dlg-actions button.primary { background:var(--accent); color:#0f172a; font-weight:600; }
  .err { color:#fca5a5; font-size:12px; min-height:1em; }
  .privacy-toggle { display:flex; flex-direction:row; align-items:center; gap:8px; cursor:pointer; }
  .privacy-toggle input[type=checkbox] { width:16px; height:16px; }
  .privacy-toggle span { font-size:13px; color:var(--fg); }
  .lock-icon { color:#f59e0b; font-size:14px; margin-left:4px; }
  .group-private > summary { color:#f59e0b; }
  .card-private { border-color:#f59e0b33; }
  .card-encrypted .cover::after {
    content:'🔒'; position:absolute; top:6px; right:6px; font-size:16px;
    background:rgba(0,0,0,.5); border-radius:4px; padding:2px 4px;
  }
</style>
</head>
<body>
<header>
  <h1>本地视频</h1>
  <div class="tools">
    <button id="btnImport" class="tool" type="button">导入</button>
    <button id="btnTime" class="tool active" type="button">按时间</button>
    <button id="btnSite" class="tool" type="button">按站点分组</button>
    <button id="btnKind" class="tool" type="button">按类型分组</button>
  </div>
</header>
<div id="authorFilter" style="padding:0 20px"></div>
<main id="root"><div class="empty">加载中…</div></main>
<dialog id="editDlg">
  <form class="dlg" method="dialog" id="editForm">
    <h2>编辑卡片</h2>
    <label>文件名
      <div class="fname-row">
        <input id="editTitle" name="titleHead" autocomplete="off" required/>
        <span class="locked" id="editMeta"></span>
      </div>
    </label>
    <label>文案
      <textarea id="editCaption" name="caption"></textarea>
    </label>
    <div class="err" id="editErr"></div>
    <div class="dlg-actions">
      <button type="button" id="editCancel">取消</button>
      <button type="submit" class="primary">保存</button>
    </div>
  </form>
</dialog>
<dialog id="kindDlg">
  <form class="dlg" method="dialog" id="kindForm">
    <h2>添加新分类</h2>
    <label>分类名称
      <input id="kindLabel" name="label" autocomplete="off" maxlength="32" required placeholder="例如：纪录片"/>
    </label>
    <label class="privacy-toggle">
      <input type="checkbox" id="kindPrivate"/>
      <span>隐私分类（需要密码才能查看）</span>
    </label>
    <label id="kindPasswordRow" hidden>隐私密码
      <input id="kindPassword" type="password" autocomplete="new-password" placeholder="设置隐私密码"/>
    </label>
    <div class="err" id="kindErr"></div>
    <div class="dlg-actions">
      <button type="button" id="kindCancel">取消</button>
      <button type="submit" class="primary">添加</button>
    </div>
  </form>
</dialog>
<dialog id="privacyDlg">
  <form class="dlg" method="dialog" id="privacyForm">
    <h2>输入隐私密码</h2>
    <label>分类：<span id="privacyKindLabel"></span></label>
    <label>密码
      <input id="privacyPassword" type="password" autocomplete="current-password" required placeholder="输入隐私密码"/>
    </label>
    <div class="err" id="privacyErr"></div>
    <div class="dlg-actions">
      <button type="button" id="privacyCancel">取消</button>
      <button type="submit" class="primary">确认</button>
    </div>
  </form>
</dialog>
<script>
const MODE_KEY = 'vd-local-gallery-mode';
const NEW_KIND = '__new__';
function readSavedMode(){
  try {
    const q = new URLSearchParams(location.search).get('group');
    if(q==='site' || q==='kind' || q==='time') return q;
  } catch (_) {}
  try {
    const s = localStorage.getItem(MODE_KEY);
    if(s==='site' || s==='kind' || s==='time') return s;
  } catch (_) {}
  return 'time';
}
function saveMode(m){
  try { localStorage.setItem(MODE_KEY, m); } catch (_) {}
}
const authorFilter = new URLSearchParams(location.search).get('author');
let mode = authorFilter === null ? readSavedMode() : 'time';
saveMode(mode);
let editingId = null;
let kinds = [{ value:'', label:'未分类' }];
let kindSelectEl = null;
let kindSelectPrev = '';
const root = document.getElementById('root');
const dlg = document.getElementById('editDlg');
const kindDlg = document.getElementById('kindDlg');
document.getElementById('btnImport').onclick = () => {
  try {
    if (window.chrome && chrome.webview && chrome.webview.postMessage)
      chrome.webview.postMessage({ type: 'vd-import-folder' });
  } catch (_) {}
};
document.getElementById('btnTime').onclick = () => setMode('time');
document.getElementById('btnSite').onclick = () => setMode('site');
document.getElementById('btnKind').onclick = () => setMode('kind');
window.addEventListener('vd-import-done', () => { try { load(); } catch (_) {} });
window.__vdImportDone = () => { try { load(); } catch (_) {} };
document.getElementById('editCancel').onclick = () => dlg.close();
document.getElementById('kindCancel').onclick = () => {
  kindDlg.close();
  restoreKindSelect();
};
document.getElementById('kindPrivate').onchange = () => {
  document.getElementById('kindPasswordRow').hidden = !document.getElementById('kindPrivate').checked;
  if (!document.getElementById('kindPrivate').checked)
    document.getElementById('kindPassword').value = '';
};
const privacyDlg = document.getElementById('privacyDlg');
document.getElementById('privacyCancel').onclick = () => privacyDlg.close();
let privacyResolve = null;
let privacyValidate = null;
privacyDlg.addEventListener('close', () => {
  if(privacyResolve) privacyResolve(null);
  privacyResolve = null;
  privacyValidate = null;
});
function showPrivacyPrompt(kindLabel, validate = null){
  return new Promise(resolve => {
    privacyResolve = resolve;
    privacyValidate = validate;
    document.getElementById('privacyKindLabel').textContent = kindLabel;
    document.getElementById('privacyPassword').value = '';
    document.getElementById('privacyErr').textContent = '';
    privacyDlg.showModal();
    document.getElementById('privacyPassword').focus();
  });
}
document.getElementById('privacyForm').onsubmit = async (e) => {
  e.preventDefault();
  const pw = document.getElementById('privacyPassword').value;
  const err = document.getElementById('privacyErr');
  err.textContent = '';
  if (!pw) { err.textContent = '请输入密码'; return; }
  const submit = e.submitter;
  if(submit) submit.disabled = true;
  try {
    if(privacyValidate) await privacyValidate(pw);
  } catch(ex) {
    err.textContent = ex.message || '验证失败，请重试';
    document.getElementById('privacyPassword').select();
    return;
  } finally {
    if(submit) submit.disabled = false;
  }
  if(!privacyDlg.open) return;
  if (privacyResolve) { privacyResolve(pw); privacyResolve = null; }
  privacyDlg.close();
};
function setMode(m){
  if(authorFilter !== null){ location.href='/?group='+encodeURIComponent(m); return; }
  mode = m;
  saveMode(mode);
  try {
    const u = new URL(location.href);
    u.searchParams.set('group', m);
    history.replaceState(null, '', u.pathname + u.search);
  } catch (_) {}
  document.getElementById('btnTime').classList.toggle('active', mode==='time');
  document.getElementById('btnSite').classList.toggle('active', mode==='site');
  document.getElementById('btnKind').classList.toggle('active', mode==='kind');
  load();
}
function playHref(item){
  const base = (item.playUrl || '').split('?')[0];
  if(!base) return base;
  return base + '?group=' + encodeURIComponent(mode === 'site' || mode === 'kind' ? mode : 'time')
    + (authorFilter === null ? '' : '&author=' + encodeURIComponent(authorFilter));
}
function esc(s){ return String(s??'').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c])); }
function kindOptions(selected){
  const opts = kinds.map(k => `<option value="${esc(k.value)}"${(selected||'')===k.value?' selected':''}>${esc(k.label)}</option>`).join('');
  return opts + `<option value="${NEW_KIND}">+ 新增分类</option>`;
}
const AUDIO_SVG = `<svg viewBox="0 0 48 48" fill="none" xmlns="http://www.w3.org/2000/svg"><circle cx="24" cy="24" r="22" fill="#334155"/><path d="M20 16v16l14-8z" fill="#94a3b8"/><path d="M16 20h-2v8h2v-8zm0 0l4-4h2v16h-2l-4-4" stroke="#94a3b8" stroke-width="1.5" fill="none"/></svg>`;
const PENDING_SVG = `<svg viewBox="0 0 48 48" fill="none" xmlns="http://www.w3.org/2000/svg"><rect width="48" height="48" rx="6" fill="#1e293b"/><circle cx="24" cy="24" r="8" stroke="#475569" stroke-width="2" fill="none"/><path d="M24 18v6l4 2" stroke="#475569" stroke-width="2" stroke-linecap="round"/></svg>`;
function card(item){
  const meta = item.metaSuffix || '';
  const ext = item.extension || '';
  const audio = !!item.isAudioOnly;
  const ts = item.thumbStatus || '';
  const coverClass = audio ? 'cover cover-audio' : 'cover';
  const cardClass = 'card' + (item.isEncrypted ? ' card-encrypted' : '') + (item.isPrivateKind ? ' card-private' : '');
  let coverBody;
  if (audio || ts === 'audio') {
    coverBody = `<span class="audio-label">音频</span>`;
  } else if (ts === 'ready') {
    coverBody = `<img data-src="${esc(item.thumbUrl)}" alt="" decoding="async" class="thumb-lazy" onerror="this.style.opacity=.25"/>`;
  } else {
    coverBody = `<div class="thumb-placeholder" data-src="${esc(item.thumbUrl)}" data-pending="1">${PENDING_SVG}</div>`;
  }
  const lockBadge = item.isPrivateKind || item.isEncrypted ? '<span class="lock-icon" title="隐私视频">🔒</span>' : '';
  return `<article class="${cardClass}" data-id="${esc(item.id)}">
    <a class="${coverClass}" href="${esc(playHref(item))}" title="播放">
      ${coverBody}
    </a>
    <div class="meta">
      <div class="row">
        <span class="time">${esc(item.downloadedAtText)}</span>
        ${lockBadge}
        <button type="button" class="edit" data-edit="${esc(item.id)}">编辑</button>
        ${item.isEncrypted ? `<button type="button" class="edit" data-unprotect="${esc(item.id)}" style="color:#f59e0b">取消隐私</button>` : ''}
        <select class="kind" data-kind="${esc(item.id)}" title="视频类型">${kindOptions(item.videoKind)}</select>
      </div>
      <div class="author-row">
        <a class="author" href="/?group=time&amp;author=${esc(encodeURIComponent((item.author || '').trim()))}" title="只显示该作者的视频，按名称排序">${esc(item.authorDisplay || '作者：未知')}</a>
        ${item.subtitleRecognized ? '<span class="sub-ready">已识别</span>' : ''}
      </div>
      <div class="name">${esc(item.titleHead)}<span class="meta-sfx">${esc(meta)}${esc(ext)}</span></div>
      <div class="caption">${esc(item.caption)}</div>
    </div>
  </article>`;
}
function restoreKindSelect(){
  if(kindSelectEl){
    kindSelectEl.value = kindSelectPrev;
    kindSelectEl = null;
  }
}
function openKindDlg(sel){
  kindSelectEl = sel;
  kindSelectPrev = sel.dataset.prev || '';
  sel.value = kindSelectPrev;
  document.getElementById('kindLabel').value = '';
  document.getElementById('kindErr').textContent = '';
  kindDlg.showModal();
  document.getElementById('kindLabel').focus();
}
function bindCardEvents(scope){
  scope.querySelectorAll('button.edit').forEach(btn => {
    if (btn.dataset.unprotect) {
      btn.onclick = () => handleUnprotect(btn.dataset.unprotect);
      return;
    }
    btn.onclick = () => openEdit(btn.getAttribute('data-edit'));
  });
  scope.querySelectorAll('select.kind').forEach(sel => {
    sel.dataset.prev = sel.value;
    sel.onchange = async () => {
      const id = sel.getAttribute('data-kind');
      if(sel.value === NEW_KIND){
        openKindDlg(sel);
        return;
      }
      const prev = sel.dataset.prev || '';
      try {
        await postEdit({ id, videoKind: sel.value });
        sel.dataset.prev = sel.value;
        if (mode === 'kind') load();
      } catch (e) {
        alert(e.message || String(e));
        sel.value = prev;
        load();
      }
    };
  });
}
async function handleUnprotect(id){
  try {
    const apiKinds = await fetchKinds();
    const allKinds = [{ value:'', label:'未分类' }, ...apiKinds.filter(k => k && k.value)];
    const itemRes = await fetch('/api/item?id='+encodeURIComponent(String(id).replace(/-/g,'')));
    if(!itemRes.ok) throw new Error('无法加载条目');
    const item = await itemRes.json();
    const kindValue = item.videoKind || '';
    const kindInfo = allKinds.find(k => k.value === kindValue);
    if(!kindInfo || !kindInfo.isPrivate){ alert('该视频不在隐私分类中'); return; }
    const pw = await showPrivacyPrompt(kindInfo.label);
    if(!pw) return;
    const res = await fetch('/api/privacy/unprotect', {
      method:'POST',
      headers:{ 'Content-Type':'application/json' },
      body: JSON.stringify({ id, password: pw })
    });
    if(!res.ok){
      const t = await res.text();
      throw new Error(t || ('HTTP '+res.status));
    }
    await load();
  } catch (ex) {
    alert(ex.message || String(ex));
  }
}
async function openEdit(id){
  const res = await fetch('/api/item?id='+encodeURIComponent(String(id).replace(/-/g,'')));
  if(!res.ok){ alert('无法加载条目'); return; }
  const item = await res.json();
  editingId = item.id;
  document.getElementById('editTitle').value = item.titleHead || '';
  document.getElementById('editMeta').textContent = (item.metaSuffix || '') + (item.extension || '');
  document.getElementById('editCaption').value = item.caption || '';
  document.getElementById('editErr').textContent = '';
  dlg.showModal();
  document.getElementById('editTitle').focus();
}
document.getElementById('editForm').onsubmit = async (e) => {
  e.preventDefault();
  const titleHead = document.getElementById('editTitle').value;
  const caption = document.getElementById('editCaption').value;
  const err = document.getElementById('editErr');
  err.textContent = '';
  try {
    await postEdit({ id: editingId, titleHead, caption });
    dlg.close();
    load();
  } catch (ex) {
    err.textContent = ex.message || String(ex);
  }
};
document.getElementById('kindForm').onsubmit = async (e) => {
  e.preventDefault();
  const label = document.getElementById('kindLabel').value.trim();
  const err = document.getElementById('kindErr');
  err.textContent = '';
  if(!label){ err.textContent = '请输入分类名称'; return; }
  const isPrivate = document.getElementById('kindPrivate').checked;
  const password = document.getElementById('kindPassword').value;
  if(isPrivate && !password){ err.textContent = '隐私分类需要设置密码'; return; }
  try {
    const created = await postKind(label, isPrivate, password);
    document.getElementById('kindPrivate').checked = false;
    document.getElementById('kindPassword').value = '';
    document.getElementById('kindPasswordRow').hidden = true;
    const apiKinds = await fetchKinds();
    kinds = [{ value:'', label:'未分类' }, ...apiKinds.filter(k => k && k.value)];
    if(!kinds.some(k => k.value === created.value))
      kinds.push({ value: created.value, label: created.label });
    const sel = kindSelectEl;
    const id = sel && sel.getAttribute('data-kind');
    kindDlg.close();
    kindSelectEl = null;
    if(sel && id){
      await load();
      const fresh = root.querySelector('select.kind[data-kind="'+id+'"]');
      if(fresh){
        fresh.value = created.value;
        fresh.dataset.prev = created.value;
        await postEdit({ id, videoKind: created.value });
        if (mode === 'kind') await load();
      }
    } else {
      await load();
    }
  } catch (ex) {
    err.textContent = ex.message || String(ex);
  }
};
async function postEdit(body){
  const res = await fetch('/api/edit', {
    method:'POST',
    headers:{ 'Content-Type':'application/json' },
    body: JSON.stringify(body)
  });
  if(!res.ok){
    const t = await res.text();
    throw new Error(t || ('HTTP '+res.status));
  }
  return res.json();
}
async function postKind(label, isPrivate, password){
  const body = { label };
  if (isPrivate) { body.isPrivate = true; body.password = password || ''; }
  const res = await fetch('/api/kinds', {
    method:'POST',
    headers:{ 'Content-Type':'application/json' },
    body: JSON.stringify(body)
  });
  if(!res.ok){
    const t = await res.text();
    throw new Error(t || ('HTTP '+res.status));
  }
  return res.json();
}
async function fetchKinds(){
  const res = await fetch('/api/kinds');
  if(!res.ok) throw new Error('无法加载分类');
  const data = await res.json();
  return Array.isArray(data) ? data : [];
}
const MAX_CONCURRENT_THUMBS = 16;
let activeThumbLoads = 0;
const thumbQueue = [];
function drainThumbQueue(){
  while(activeThumbLoads < MAX_CONCURRENT_THUMBS && thumbQueue.length){
    const el = thumbQueue.shift();
    if(!el.isConnected || el.dataset.loaded === '1') continue;
    activeThumbLoads++;
    const src = el.dataset.src;
    const isPlaceholder = el.tagName === 'DIV';
    if(isPlaceholder){
      const img = new Image();
      img.decoding = 'async';
      img.onload = () => {
        el.replaceWith(img);
        img.src = src;
        img.classList.add('thumb-lazy');
        img.dataset.loaded = '1';
        activeThumbLoads--;
        drainThumbQueue();
      };
      img.onerror = () => {
        el.innerHTML = AUDIO_SVG;
        el.dataset.loaded = '1';
        activeThumbLoads--;
        drainThumbQueue();
      };
      img.src = src;
    } else {
      el.onload = () => { el.dataset.loaded = '1'; activeThumbLoads--; drainThumbQueue(); };
      el.onerror = () => { el.style.opacity = '.25'; el.dataset.loaded = '1'; activeThumbLoads--; drainThumbQueue(); };
      el.src = src;
    }
  }
}
let thumbObserver = null;
function initThumbLazyLoad(scope){
  if(thumbObserver) thumbObserver.disconnect();
  thumbObserver = new IntersectionObserver((entries) => {
    for(const entry of entries){
      if(entry.isIntersecting){
        const el = entry.target;
        thumbObserver.unobserve(el);
        if(el.dataset.loaded === '1') continue;
        thumbQueue.push(el);
        drainThumbQueue();
      }
    }
  }, { rootMargin: '200px' });
  scope.querySelectorAll('[data-src]:not([data-loaded="1"])').forEach(el => thumbObserver.observe(el));
}
async function load(){
  root.innerHTML = '<div class="empty">加载中…</div>';
  const q = authorFilter !== null ? '?author='+encodeURIComponent(authorFilter)
    : mode==='site' ? '?group=site' : (mode==='kind' ? '?group=kind' : '');
  const [videosRes, kindsRes] = await Promise.allSettled([
    fetch('/api/videos'+q).then(r => r.json()),
    fetchKinds()
  ]);
  if (kindsRes.status === 'fulfilled') {
    kinds = [{ value:'', label:'未分类' }, ...kindsRes.value.filter(k => k && k.value)];
  }
  const data = videosRes.status === 'fulfilled' ? videosRes.value : [];
  if(mode==='site' || mode==='kind'){
    if(!data.length){ root.innerHTML='<div class="empty">暂无已完成的本地下载</div>'; return; }
    root.innerHTML = data.map(g => {
      const isPrivate = mode === 'kind' && g.isPrivate;
      const isUnlocked = mode === 'kind' && g.isUnlocked;
      const cls = 'group' + (isPrivate ? ' group-private' : '');
      const cnt = g.items.length;
      const inner = cnt > 0
        ? `<div class="grid">${g.items.map(card).join('')}</div>`
        : (isPrivate && !isUnlocked ? '<div class="empty">需要密码查看</div>' : '<div class="empty">暂无内容</div>');
      return `<details class="${cls}" ${isUnlocked ? 'open' : ''} data-kind-value="${esc(g.isPrivate ? (kinds.find(k => k.label === g.group)?.value || '') : '')}" data-private="${isPrivate ? '1' : '0'}" data-unlocked="${isUnlocked ? '1' : '0'}">
        <summary>${esc(g.group)}${isPrivate ? (isUnlocked ? ' 🔓（点击上锁）' : ' 🔒') : `（${cnt}）`}</summary>
        ${inner}
      </details>`;
    }).join('');
    if(mode === 'kind'){
      root.querySelectorAll('details.group-private').forEach(det => {
        const summary = det.querySelector('summary');
        if(!summary) return;
        summary.addEventListener('click', async (e) => {
          e.preventDefault();
          const kindValue = det.getAttribute('data-kind-value') || '';
          const label = kinds.find(k => k.value === kindValue)?.label || '隐私分类';
          try {
            if(det.dataset.unlocked === '1'){
              const res = await fetch('/api/privacy/lock', {
                method:'POST', headers:{ 'Content-Type':'application/json' },
                body: JSON.stringify({ kindValue })
              });
              if(!res.ok) throw new Error('上锁失败，请重试');
              await load();
              return;
            }
            const pw = await showPrivacyPrompt(label, async password => {
              const res = await fetch('/api/privacy/unlock', {
              method:'POST',
              headers:{ 'Content-Type':'application/json' },
              body: JSON.stringify({ kindValue, password })
            });
            if(!res.ok){
              const t = await res.text();
              throw new Error(t || '密码错误');
            }
            });
            if(!pw) return;
            await load();
          } catch (ex) {
            alert(ex.message || String(ex));
          }
        });
      });
    }
  } else {
    if(!data.length){ root.innerHTML='<div class="empty">暂无已完成的本地下载</div>'; return; }
    root.innerHTML = `<div class="grid">${data.map(card).join('')}</div>`;
  }
  bindCardEvents(root);
  initThumbLazyLoad(root);
}
if(authorFilter !== null){
  document.getElementById('authorFilter').innerHTML = `作者：${esc(authorFilter || '未知')} · 按名称排序 <a href="/?group=time">显示全部视频</a>`;
}
document.getElementById('btnTime').classList.toggle('active', mode==='time');
document.getElementById('btnSite').classList.toggle('active', mode==='site');
document.getElementById('btnKind').classList.toggle('active', mode==='kind');
load();
</script>
</body>
</html>
""";

    public const string PlayerHtml = """
<!DOCTYPE html>
<html lang="zh-CN">
<head>
<meta charset="utf-8"/>
<meta name="viewport" content="width=device-width, initial-scale=1"/>
<title>播放</title>
<style>
  :root { color-scheme: dark; --bg:#0f172a; --fg:#e2e8f0; --muted:#94a3b8; --accent:#38bdf8; }
  body { margin:0; font-family:"Segoe UI",system-ui,sans-serif; background:var(--bg); color:var(--fg); }
  header { display:flex; gap:12px; align-items:center; padding:12px 16px; border-bottom:1px solid #334155; }
  a { color:var(--accent); text-decoration:none; }
  .nav-hint { margin-left:auto; color:var(--muted); font-size:12px; }
  button.tool {
    background:#334155; color:var(--fg); border:0; border-radius:8px;
    padding:6px 10px; cursor:pointer; font-size:13px;
  }
  button.tool:hover { background:var(--accent); color:#0f172a; }
  .wrap { max-width:1100px; margin:0 auto; padding:16px; position:relative; box-sizing:border-box; }
  .stage { position:relative; }
  /* No picture yet: hide player chrome; only meta (time / name / caption) stays. */
  body:not(.media-ready) .stage { display:none; }
  video { width:100%; max-height:75vh; background:#000; border-radius:10px; display:block; }
  .arrow {
    position:absolute; top:50%; transform:translateY(-50%);
    width:44px; height:44px; border:0; border-radius:999px;
    background:rgba(15,23,42,.72); color:var(--fg); font-size:22px; cursor:pointer;
    display:flex; align-items:center; justify-content:center;
    z-index:2;
  }
  .arrow:hover { background:rgba(56,189,248,.9); color:#0f172a; }
  .arrow:disabled { opacity:.25; cursor:default; }
  .arrow.prev { left:10px; }
  .arrow.next { right:10px; }
  .meta { margin-top:12px; display:flex; flex-direction:column; gap:6px; }
  .row { display:flex; align-items:center; gap:6px; flex-wrap:wrap; }
  .time { color:var(--muted); font-size:13px; line-height:1.2; }
  button.edit { background:transparent; border:0; color:var(--accent); font-size:13px; line-height:1.2; padding:0; cursor:pointer; }
  button.edit:hover { text-decoration:underline; }
  select.kind { background:#0b1220; color:var(--fg); border:1px solid #475569; border-radius:4px; font-size:12px; line-height:1.2; padding:1px 4px; max-width:7.5em; }
  .name { font-weight:600; word-break:break-all; }
  .name .meta-sfx { color:var(--muted); font-weight:500; }
  .caption { color:#cbd5e1; white-space:pre-wrap; }
  .pos { color:var(--muted); font-size:12px; margin-top:4px; }
  dialog { border:1px solid #475569; border-radius:12px; background:#1e293b; color:var(--fg); padding:0; width:min(440px,92vw); }
  dialog::backdrop { background:rgba(2,6,23,.65); }
  .dlg { padding:16px 18px 18px; display:flex; flex-direction:column; gap:10px; }
  .dlg h2 { margin:0; font-size:16px; }
  .dlg label { font-size:12px; color:var(--muted); display:flex; flex-direction:column; gap:4px; }
  .dlg input, .dlg textarea { background:#0b1220; color:var(--fg); border:1px solid #475569; border-radius:8px; padding:8px 10px; font:inherit; }
  .dlg textarea { min-height:72px; resize:vertical; }
  .fname-row { display:flex; align-items:center; gap:4px; flex-wrap:wrap; }
  .fname-row input { flex:1; min-width:120px; }
  .fname-row .locked { color:var(--muted); font-size:12px; word-break:break-all; }
  .dlg-actions { display:flex; gap:8px; justify-content:flex-end; margin-top:4px; }
  .dlg-actions button { background:#334155; color:var(--fg); border:0; border-radius:8px; padding:8px 12px; cursor:pointer; }
  .dlg-actions button.primary { background:var(--accent); color:#0f172a; font-weight:600; }
  .err { color:#fca5a5; font-size:12px; min-height:1em; }
  .privacy-toggle { display:flex; flex-direction:row; align-items:center; gap:8px; cursor:pointer; }
  .privacy-toggle input[type=checkbox] { width:16px; height:16px; }
  .privacy-toggle span { font-size:13px; color:var(--fg); }
  /* Host window is borderless fullscreen — fill the entire WebView. */
  body.host-fs { overflow:hidden; background:#000; }
  body.host-fs header { display:none; }
  body.host-fs .wrap {
    max-width:none; width:100%; height:100vh; margin:0; padding:16px;
    display:flex; flex-direction:column; box-sizing:border-box;
  }
  body.host-fs .stage { flex:1; min-height:0; }
  body:not(.media-ready).host-fs .stage { display:none; }
  body.host-fs video {
    width:100%; height:100%; max-height:none; border-radius:0; object-fit:contain;
  }
  body.host-fs .meta { margin-top:0; padding-top:12px; flex-shrink:0; }
  body:not(.media-ready).host-fs .meta {
    margin:auto 0; padding:24px; max-width:720px;
  }
</style>
</head>
<body>
<header>
  <a id="galleryBack" href="/">← 本地视频</a>
  <strong id="title">播放</strong>
  <button type="button" class="tool" id="btnFs" title="全屏 (F)">全屏</button>
  <span class="nav-hint">滚轮或 ← → 切换 · F 全屏 · Esc 退出</span>
</header>
<div class="wrap" id="playerRoot">
  <div class="stage" id="stage">
    <button type="button" class="arrow prev" id="btnPrev" title="上一条" aria-label="上一条">‹</button>
    <video id="player" controls autoplay playsinline></video>
    <button type="button" class="arrow next" id="btnNext" title="下一条" aria-label="下一条">›</button>
  </div>
  <div class="meta">
    <div class="row">
      <span class="time" id="time"></span>
      <button type="button" class="edit" id="btnEdit" hidden>编辑</button>
      <select class="kind" id="kindSelect" title="视频类型" hidden></select>
    </div>
    <div class="name" id="name"></div>
    <div class="caption" id="caption"></div>
    <div class="pos" id="pos"></div>
  </div>
</div>
<dialog id="editDlg">
  <form class="dlg" method="dialog" id="editForm">
    <h2>编辑卡片</h2>
    <label>文件名
      <div class="fname-row">
        <input id="editTitle" name="titleHead" autocomplete="off" required/>
        <span class="locked" id="editMeta"></span>
      </div>
    </label>
    <label>文案
      <textarea id="editCaption" name="caption"></textarea>
    </label>
    <div class="err" id="editErr"></div>
    <div class="dlg-actions">
      <button type="button" id="editCancel">取消</button>
      <button type="submit" class="primary">保存</button>
    </div>
  </form>
</dialog>
<dialog id="kindDlg">
  <form class="dlg" method="dialog" id="kindForm">
    <h2>添加新分类</h2>
    <label>分类名称
      <input id="kindLabel" name="label" autocomplete="off" maxlength="32" required placeholder="例如：纪录片"/>
    </label>
    <label class="privacy-toggle">
      <input type="checkbox" id="kindPrivate"/>
      <span>隐私分类（需要密码才能查看）</span>
    </label>
    <label id="kindPasswordRow" hidden>隐私密码
      <input id="kindPassword" type="password" autocomplete="new-password" placeholder="设置隐私密码"/>
    </label>
    <div class="err" id="kindErr"></div>
    <div class="dlg-actions">
      <button type="button" id="kindCancel">取消</button>
      <button type="submit" class="primary">添加</button>
    </div>
  </form>
</dialog>
<dialog id="privacyDlg">
  <form class="dlg" method="dialog" id="privacyForm">
    <h2>输入隐私密码</h2>
    <label>分类：<span id="privacyKindLabel"></span></label>
    <label>密码
      <input id="privacyPassword" type="password" autocomplete="current-password" required placeholder="输入隐私密码"/>
    </label>
    <div class="err" id="privacyErr"></div>
    <div class="dlg-actions">
      <button type="button" id="privacyCancel">取消</button>
      <button type="submit" class="primary">确认</button>
    </div>
  </form>
</dialog>
<script>
let playlist = [];
let index = -1;
let wheelLock = 0;
let loadToken = 0;
let hostFs = false;
let currentItem = null;
let editingId = null;
let kinds = [{ value:'', label:'未分类' }];
let kindSelectPrev = '';
const NEW_KIND = '__new__';
const MODE_KEY = 'vd-local-gallery-mode';
const norm = id => String(id||'').replace(/-/g,'').toLowerCase();
const video = document.getElementById('player');
const warmupTasks = new Map();
const prefetchedMedia = new Map();
const dlg = document.getElementById('editDlg');
const kindDlg = document.getElementById('kindDlg');
const kindSelect = document.getElementById('kindSelect');
const btnEdit = document.getElementById('btnEdit');

function idFromPath(pathname){
  const last = (pathname||location.pathname).split('/').filter(Boolean).pop() || '';
  return norm(last.split('?')[0]);
}

function itemId(item){
  if(!item) return '';
  if(item.id) return norm(item.id);
  const last = String(item.playUrl||'').split('/').pop() || '';
  return norm(last.split('?')[0]);
}

document.getElementById('galleryBack').href = '/?'+new URLSearchParams(location.search).toString();

function galleryMode(){
  if(new URLSearchParams(location.search).has('author')) return 'time';
  const q = new URLSearchParams(location.search).get('group');
  if(q==='site' || q==='kind') return q;
  if(q==='time') return 'time';
  try {
    const s = localStorage.getItem(MODE_KEY);
    if(s==='site' || s==='kind' || s==='time') return s;
  } catch (_) {}
  return 'time';
}

function videosApiUrl(mode){
  const author = new URLSearchParams(location.search).get('author');
  if(author !== null) return '/api/videos?author='+encodeURIComponent(author);
  if(mode==='site' || mode==='kind') return '/api/videos?group=' + encodeURIComponent(mode);
  return '/api/videos';
}

function flattenPlaylist(data, mode){
  if(mode==='site' || mode==='kind'){
    if(!Array.isArray(data)) return [];
    // Same top-to-bottom order as the gallery: groups in API order, items within each group as shown.
    const list = [];
    for(const g of data){
      if(Array.isArray(g?.items)) list.push(...g.items);
    }
    return list;
  }
  return Array.isArray(data) ? data : [];
}

function playHref(item, mode){
  const base = (item?.playUrl || (item?.id ? ('/play/' + norm(item.id)) : '')).split('?')[0];
  if(!base) return base;
  const g = (mode==='site' || mode==='kind') ? mode : 'time';
  const author = new URLSearchParams(location.search).get('author');
  return base + '?group=' + encodeURIComponent(g) + (author === null ? '' : '&author='+encodeURIComponent(author));
}

function setMediaReady(ready){
  document.body.classList.toggle('media-ready', !!ready);
}

function postHostFs(active){
  try {
    if (window.chrome && chrome.webview && chrome.webview.postMessage)
      chrome.webview.postMessage({ type: 'vd-local-fullscreen', active: !!active });
  } catch (_) {}
}

function isFullscreen(){
  return hostFs || document.body.classList.contains('host-fs');
}

function enterFullscreen(){
  if(isFullscreen()) return;
  hostFs = true;
  document.body.classList.add('host-fs');
  postHostFs(true);
  syncFsButton();
}

function exitFullscreen(){
  if(!isFullscreen()) return;
  hostFs = false;
  document.body.classList.remove('host-fs');
  postHostFs(false);
  syncFsButton();
}

function toggleFullscreen(){
  if(isFullscreen()) exitFullscreen();
  else enterFullscreen();
}

window.__vdSetHostFullscreen = function(active){
  hostFs = !!active;
  document.body.classList.toggle('host-fs', hostFs);
  syncFsButton();
};

function syncFsButton(){
  const btn = document.getElementById('btnFs');
  btn.textContent = isFullscreen() ? '退出全屏' : '全屏';
}

function syncButtons(){
  document.getElementById('btnPrev').disabled = index <= 0;
  document.getElementById('btnNext').disabled = index < 0 || index >= playlist.length - 1;
  if(index >= 0)
    document.getElementById('pos').textContent = (index+1) + ' / ' + playlist.length;
  else
    document.getElementById('pos').textContent = '';
}

function scheduleWarmups(){
  if(index < 0 || !playlist.length) return;
  const wanted = playlist.slice(index + 1, index + 3)
    .filter(item => item && !item.isPrivateKind && !item.isEncrypted && item.streamUrl)
    .map(item => ({ id: itemId(item), url: item.streamUrl }))
    .filter(item => item.id);
  const wantedById = new Map(wanted.map(item => [item.id, item]));

  for(const [id, task] of warmupTasks){
    if(!wantedById.has(id) || wantedById.get(id).url !== task.url){
      task.controller?.abort();
      warmupTasks.delete(id);
    }
  }
  for(const item of wanted){
    if(warmupTasks.has(item.id)) continue;
    if(prefetchedMedia.get(item.id) === item.url) continue;
    prefetchedMedia.delete(item.id);
    const controller = new AbortController();
    const task = { url: item.url, controller };
    warmupTasks.set(item.id, task);
    void (async () => {
      let completed = false;
      try {
        const response = await fetch(item.url, {
          headers: { Range: 'bytes=0-8388607' },
          signal: controller.signal,
          credentials: 'same-origin'
        });
        if(response.status !== 206) return;
        if(response.body){
          const reader = response.body.getReader();
          while(true){
            const { done } = await reader.read();
            if(done) break;
          }
          completed = !controller.signal.aborted;
        } else {
          await response.arrayBuffer();
          completed = !controller.signal.aborted;
        }
      } catch(ex) {
        if(!controller.signal.aborted) console.debug('video data prefetch skipped', ex);
      } finally {
        if(completed) prefetchedMedia.set(item.id, item.url);
        if(warmupTasks.get(item.id) === task) task.controller = null;
      }
    })();
  }
}

function cancelWarmups(){
  for(const task of warmupTasks.values()) task.controller?.abort();
  warmupTasks.clear();
}

function esc(s){ return String(s??'').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c])); }

function kindOptionsHtml(selected){
  const opts = kinds.map(k => `<option value="${esc(k.value)}"${(selected||'')===k.value?' selected':''}>${esc(k.label)}</option>`).join('');
  return opts + `<option value="${NEW_KIND}">+ 新增分类</option>`;
}

function fillKindSelect(selected){
  kindSelect.innerHTML = kindOptionsHtml(selected || '');
  kindSelect.value = selected || '';
  kindSelect.dataset.prev = kindSelect.value;
  kindSelectPrev = kindSelect.value;
}

function displayName(item){
  if(!item) return '';
  if(item.titleHead){
    return (item.titleHead || '') + (item.metaSuffix || '') + (item.extension || '');
  }
  return item.fileName || '';
}

function applyMeta(item){
  currentItem = item || null;
  const fname = displayName(item) || item?.fileName || '';
  document.getElementById('title').textContent = fname || '播放';
  document.getElementById('time').textContent = item?.downloadedAtText || '';
  const nameEl = document.getElementById('name');
  if(item?.titleHead){
    nameEl.innerHTML = esc(item.titleHead) + '<span class="meta-sfx">' + esc(item.metaSuffix || '') + esc(item.extension || '') + '</span>';
  } else {
    nameEl.textContent = fname;
  }
  document.getElementById('caption').textContent = item?.caption || '';
  document.title = fname || '播放';

  const hasId = !!(item && item.id);
  btnEdit.hidden = !hasId;
  kindSelect.hidden = !hasId;
  if(hasId){
    btnEdit.setAttribute('data-edit', item.id);
    fillKindSelect(item.videoKind || '');
  }
  let unprotectBtn = document.getElementById('btnUnprotect');
  if(item?.isEncrypted && hasId){
    if(!unprotectBtn){
      unprotectBtn = document.createElement('button');
      unprotectBtn.type = 'button';
      unprotectBtn.className = 'edit';
      unprotectBtn.id = 'btnUnprotect';
      unprotectBtn.style.color = '#f59e0b';
      unprotectBtn.textContent = '取消隐私';
      btnEdit.after(unprotectBtn);
    }
    unprotectBtn.onclick = () => handleUnprotect();
    unprotectBtn.hidden = false;
  } else if(unprotectBtn) {
    unprotectBtn.hidden = true;
  }
}

function patchPlaylistItem(updated){
  if(!updated?.id) return;
  const id = norm(updated.id);
  const i = playlist.findIndex(x => itemId(x) === id);
  if(i >= 0){
    playlist[i] = { ...playlist[i], ...updated };
  }
  if(currentItem && norm(currentItem.id) === id){
    currentItem = { ...currentItem, ...updated };
  }
}

async function fetchKinds(){
  const res = await fetch('/api/kinds');
  if(!res.ok) throw new Error('无法加载分类');
  const data = await res.json();
  return Array.isArray(data) ? data : [];
}

async function postEdit(body){
  const res = await fetch('/api/edit', {
    method:'POST',
    headers:{ 'Content-Type':'application/json' },
    body: JSON.stringify(body)
  });
  if(!res.ok){
    const t = await res.text();
    throw new Error(t || ('HTTP '+res.status));
  }
  return res.json();
}

async function postKind(label, isPrivate, password){
  const body = { label };
  if (isPrivate) { body.isPrivate = true; body.password = password || ''; }
  const res = await fetch('/api/kinds', {
    method:'POST',
    headers:{ 'Content-Type':'application/json' },
    body: JSON.stringify(body)
  });
  if(!res.ok){
    const t = await res.text();
    throw new Error(t || ('HTTP '+res.status));
  }
  return res.json();
}

async function refreshKinds(){
  try {
    const apiKinds = await fetchKinds();
    kinds = [{ value:'', label:'未分类' }, ...apiKinds.filter(k => k && k.value)];
  } catch (_) {}
}

function openKindDlg(){
  kindSelectPrev = kindSelect.dataset.prev || '';
  kindSelect.value = kindSelectPrev;
  document.getElementById('kindLabel').value = '';
  document.getElementById('kindErr').textContent = '';
  kindDlg.showModal();
  document.getElementById('kindLabel').focus();
}

async function openEdit(){
  const id = currentItem?.id;
  if(!id) return;
  const res = await fetch('/api/item?id='+encodeURIComponent(String(id).replace(/-/g,'')));
  if(!res.ok){ alert('无法加载条目'); return; }
  const item = await res.json();
  editingId = item.id;
  document.getElementById('editTitle').value = item.titleHead || '';
  document.getElementById('editMeta').textContent = (item.metaSuffix || '') + (item.extension || '');
  document.getElementById('editCaption').value = item.caption || '';
  document.getElementById('editErr').textContent = '';
  dlg.showModal();
  document.getElementById('editTitle').focus();
}

btnEdit.onclick = () => openEdit();
document.getElementById('editCancel').onclick = () => dlg.close();
document.getElementById('kindCancel').onclick = () => {
  kindDlg.close();
  kindSelect.value = kindSelectPrev;
};
const privacyDlg = document.getElementById('privacyDlg');
document.getElementById('privacyCancel').onclick = () => privacyDlg.close();
document.getElementById('kindPrivate').onchange = () => {
  document.getElementById('kindPasswordRow').hidden = !document.getElementById('kindPrivate').checked;
  if (!document.getElementById('kindPrivate').checked)
    document.getElementById('kindPassword').value = '';
};
let privacyResolve = null;
let privacyValidate = null;
privacyDlg.addEventListener('close', () => {
  if(privacyResolve) privacyResolve(null);
  privacyResolve = null;
  privacyValidate = null;
});
function showPrivacyPrompt(kindLabel, validate = null){
  return new Promise(resolve => {
    privacyResolve = resolve;
    privacyValidate = validate;
    document.getElementById('privacyKindLabel').textContent = kindLabel;
    document.getElementById('privacyPassword').value = '';
    document.getElementById('privacyErr').textContent = '';
    privacyDlg.showModal();
    document.getElementById('privacyPassword').focus();
  });
}
document.getElementById('privacyForm').onsubmit = async (e) => {
  e.preventDefault();
  const pw = document.getElementById('privacyPassword').value;
  const err = document.getElementById('privacyErr');
  err.textContent = '';
  if (!pw) { err.textContent = '请输入密码'; return; }
  const submit = e.submitter;
  if(submit) submit.disabled = true;
  try {
    if(privacyValidate) await privacyValidate(pw);
  } catch(ex) {
    err.textContent = ex.message || '验证失败，请重试';
    document.getElementById('privacyPassword').select();
    return;
  } finally {
    if(submit) submit.disabled = false;
  }
  if(!privacyDlg.open) return;
  if (privacyResolve) { privacyResolve(pw); privacyResolve = null; }
  privacyDlg.close();
};
async function handleUnprotect(){
  if(!currentItem?.id) return;
  try {
    await refreshKinds();
    const kindValue = currentItem.videoKind || '';
    const kindInfo = kinds.find(k => k.value === kindValue);
    if(!kindInfo || !kindInfo.isPrivate){ alert('该视频不在隐私分类中'); return; }
    const pw = await showPrivacyPrompt(kindInfo.label);
    if(!pw) return;
    const res = await fetch('/api/privacy/unprotect', {
      method:'POST',
      headers:{ 'Content-Type':'application/json' },
      body: JSON.stringify({ id: currentItem.id, password: pw })
    });
    if(!res.ok){
      const t = await res.text();
      throw new Error(t || ('HTTP '+res.status));
    }
    const itemRes = await fetch('/api/item?id='+encodeURIComponent(String(currentItem.id).replace(/-/g,'')));
    if(!itemRes.ok) throw new Error('无法刷新视频信息');
    const updated = await itemRes.json();
    patchPlaylistItem(updated);
    applyMeta({ ...currentItem, ...updated });
    video.src = currentItem.streamUrl;
    video.load();
  } catch (ex) {
    alert(ex.message || String(ex));
  }
}

kindSelect.onchange = async () => {
  if(!currentItem?.id) return;
  if(kindSelect.value === NEW_KIND){
    openKindDlg();
    return;
  }
  const prev = kindSelect.dataset.prev || '';
  try {
    const updated = await postEdit({ id: currentItem.id, videoKind: kindSelect.value });
    kindSelect.dataset.prev = kindSelect.value;
    patchPlaylistItem(updated);
    applyMeta({ ...currentItem, ...updated });
  } catch (e) {
    alert(e.message || String(e));
    kindSelect.value = prev;
  }
};

document.getElementById('editForm').onsubmit = async (e) => {
  e.preventDefault();
  const titleHead = document.getElementById('editTitle').value;
  const caption = document.getElementById('editCaption').value;
  const err = document.getElementById('editErr');
  err.textContent = '';
  try {
    const updated = await postEdit({ id: editingId, titleHead, caption });
    dlg.close();
    patchPlaylistItem(updated);
    applyMeta({ ...currentItem, ...updated });
  } catch (ex) {
    err.textContent = ex.message || String(ex);
  }
};

document.getElementById('kindForm').onsubmit = async (e) => {
  e.preventDefault();
  const label = document.getElementById('kindLabel').value.trim();
  const err = document.getElementById('kindErr');
  err.textContent = '';
  if(!label){ err.textContent = '请输入分类名称'; return; }
  if(!currentItem?.id){ err.textContent = '当前条目无效'; return; }
  const isPrivate = document.getElementById('kindPrivate').checked;
  const password = document.getElementById('kindPassword').value;
  if(isPrivate && !password){ err.textContent = '隐私分类需要设置密码'; return; }
  try {
    const created = await postKind(label, isPrivate, password);
    document.getElementById('kindPrivate').checked = false;
    document.getElementById('kindPassword').value = '';
    document.getElementById('kindPasswordRow').hidden = true;
    await refreshKinds();
    if(!kinds.some(k => k.value === created.value))
      kinds.push({ value: created.value, label: created.label });
    kindDlg.close();
    const updated = await postEdit({ id: currentItem.id, videoKind: created.value });
    patchPlaylistItem(updated);
    applyMeta({ ...currentItem, ...updated, videoKind: created.value });
  } catch (ex) {
    err.textContent = ex.message || String(ex);
  }
};

async function loadById(id, { push } = { push: false }){
  const token = ++loadToken;
  const keepFs = isFullscreen();
  setMediaReady(false);
  syncButtons();

  const itemRes = await fetch('/api/item?id='+encodeURIComponent(id));
  if(token !== loadToken) return;
  if(!itemRes.ok){
    applyMeta({ fileName: '文件不存在或未完成', downloadedAtText: '', caption: '' });
    video.removeAttribute('src');
    video.load();
    syncButtons();
    return;
  }

  const item = await itemRes.json();
  if(token !== loadToken) return;
  applyMeta(item);
  index = playlist.findIndex(x => itemId(x) === norm(item.id));
  syncButtons();

  if(push){
    const href = playHref(item, galleryMode());
    if(href){
      try { history.pushState({ id: norm(item.id) }, '', href); } catch (_) {}
    }
  }

  let streamUrl = item.streamUrl;
  if((item.isEncrypted || item.isPrivateKind) && !item.isUnlocked){
    const kindValue = item.videoKind || '';
    const kindInfo = kinds.find(k => k.value === kindValue);
    const kindLabel = kindInfo ? kindInfo.label : '隐私分类';
    try {
      const pw = await showPrivacyPrompt(kindLabel, async password => {
        const res = await fetch('/api/privacy/unlock', {
          method:'POST', headers:{ 'Content-Type':'application/json' },
          body: JSON.stringify({ kindValue, password })
        });
        if(!res.ok) throw new Error(await res.text() || '解锁失败');
      });
      if(!pw || token !== loadToken){ setMediaReady(false); return; }
    } catch (_) {
      setMediaReady(false);
      return;
    }
  }

  const onReady = () => {
    if(token !== loadToken) return;
    setMediaReady(true);
    if(keepFs){
      hostFs = true;
      document.body.classList.add('host-fs');
      syncFsButton();
    }
    video.play().catch(() => {});
    scheduleWarmups();
  };
  const activeVideo = video;
  activeVideo.onloadeddata = onReady;
  activeVideo.oncanplay = onReady;
  activeVideo.onerror = () => {
    if(token !== loadToken) return;
    setMediaReady(false);
  };
  activeVideo.onended = () => {
    if(index >= 0 && index < playlist.length - 1) go(1);
  };
  activeVideo.ondblclick = e => {
    e.preventDefault();
    toggleFullscreen();
  };
  activeVideo.src = streamUrl;
  activeVideo.load();
}

function go(delta){
  if(index < 0 || !playlist.length) return;
  const next = index + delta;
  if(next < 0 || next >= playlist.length) return;
  const item = playlist[next];
  const id = itemId(item);
  if(!id) return;
  index = next;
  syncButtons();
  scheduleWarmups();
  loadById(id, { push: true });
}

async function boot(){
  setMediaReady(false);
  const mode = galleryMode();
  try { localStorage.setItem(MODE_KEY, mode); } catch (_) {}
  await refreshKinds();
  const id = idFromPath(location.pathname);
  const listRes = await fetch(videosApiUrl(mode));
  const data = listRes.ok ? await listRes.json() : [];
  // time / site / kind — always the same sequence the gallery currently shows.
  playlist = flattenPlaylist(data, mode);
  index = playlist.findIndex(x => itemId(x) === id);
  syncButtons();
  await loadById(id, { push: false });
}

document.getElementById('btnPrev').onclick = () => go(-1);
document.getElementById('btnNext').onclick = () => go(1);
document.getElementById('btnFs').onclick = () => toggleFullscreen();

document.addEventListener('keydown', e => {
  if(e.target && (e.target.tagName === 'INPUT' || e.target.tagName === 'TEXTAREA' || e.target.tagName === 'SELECT')) return;
  if(dlg.open || kindDlg.open || privacyDlg.open) return;
  if(e.key === 'ArrowLeft' || e.key === 'ArrowUp'){ e.preventDefault(); go(-1); }
  if(e.key === 'ArrowRight' || e.key === 'ArrowDown'){ e.preventDefault(); go(1); }
  if(e.key === 'f' || e.key === 'F'){ e.preventDefault(); toggleFullscreen(); }
  if(e.key === 'Escape' && isFullscreen()){ e.preventDefault(); exitFullscreen(); }
});

window.addEventListener('wheel', e => {
  const now = Date.now();
  if(now < wheelLock) return;
  if(Math.abs(e.deltaY) < 20) return;
  wheelLock = now + 450;
  e.preventDefault();
  go(e.deltaY > 0 ? 1 : -1);
}, { passive: false });

window.addEventListener('popstate', () => {
  const id = idFromPath(location.pathname);
  index = playlist.findIndex(x => itemId(x) === id);
  scheduleWarmups();
  loadById(id, { push: false });
});

window.addEventListener('pagehide', cancelWarmups);

boot();
</script>
</body>
</html>
""";
}
