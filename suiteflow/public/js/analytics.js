// Read-only projections of the filtered records. Nothing here invents history.
import { esc } from './format.js';

export function dailyFindings(rows, days, now = new Date()) {
  const end = new Date(now); end.setUTCHours(0, 0, 0, 0);
  const buckets = Array.from({ length: days }, (_, i) => ({ date: new Date(end.getTime() - (days - 1 - i) * 86400000).toISOString().slice(0, 10), count: 0 }));
  const map = new Map(buckets.map(b => [b.date, b]));
  for (const row of rows) {
    const d = new Date(row.created);
    if (row.created && Number.isFinite(d.getTime())) { const b = map.get(d.toISOString().slice(0, 10)); if (b) b.count++; }
  }
  return buckets;
}

// Current period and the period before it, aligned day by day.
export function periodComparison(rows, days, now = new Date()) {
  const both = dailyFindings(rows, days * 2, now);
  const prior = both.slice(0, days), current = both.slice(days);
  const sum = a => a.reduce((t, x) => t + x.count, 0);
  return { current, prior, currentTotal: sum(current), priorTotal: sum(prior) };
}

export function trendChart(rows, days) {
  const { current, prior, currentTotal, priorTotal } = periodComparison(rows, days);
  const max = Math.max(1, ...current.map(p => p.count), ...prior.map(p => p.count));
  const w = 680, h = 220, left = 40, right = 12, top = 12, base = 176;
  const step = (w - left - right) / current.length, bw = Math.max(3, step * 0.62);
  const x = i => left + i * step + step / 2;
  const y = v => base - v / max * (base - top);
  const ticks = [...new Set([0, Math.ceil(max / 2), max])];
  const delta = currentTotal - priorTotal;
  const summary = `${currentTotal} reported in the last ${days} days, ${priorTotal} in the ${days} days before (${delta === 0 ? 'no change' : (delta > 0 ? '+' : '') + delta}).`;
  const grid = ticks.map(v => `<line class="grid" x1="${left}" x2="${w - right}" y1="${y(v)}" y2="${y(v)}"/><text x="${left - 6}" y="${y(v) + 4}" text-anchor="end">${v}</text>`).join('');
  const bars = current.map((p, i) => `<rect class="cbar" x="${(x(i) - bw / 2).toFixed(1)}" y="${y(p.count).toFixed(1)}" width="${bw.toFixed(1)}" height="${(base - y(p.count)).toFixed(1)}"><title>${p.date}: ${p.count}</title></rect>`).join('');
  const line = `<polyline class="prior" points="${prior.map((p, i) => `${x(i).toFixed(1)},${y(p.count).toFixed(1)}`).join(' ')}"/>`;
  const labels = current.map((p, i) => (i === 0 || i === current.length - 1 || i % Math.ceil(days / 6) === 0) ? `<text x="${x(i).toFixed(1)}" y="${base + 16}" text-anchor="middle">${p.date.slice(5)}</text>` : '').join('');
  const rowsHtml = current.map((p, i) => `<tr><td>${p.date}</td><td class="right">${p.count}</td><td>${prior[i].date}</td><td class="right">${prior[i].count}</td></tr>`).join('');
  return `<section class="panel" aria-labelledby="trend-h"><header><h2 id="trend-h">Findings reported per day</h2><label class="sr-only" for="trendPeriod">Period</label><select id="trendPeriod"><option value="7" ${days === 7 ? 'selected' : ''}>Last 7 days</option><option value="30" ${days === 30 ? 'selected' : ''}>Last 30 days</option></select></header>
  <p><strong class="num">${currentTotal}</strong> reported in the last ${days} days, against <span class="num">${priorTotal}</span> in the ${days} days before. <span class="muted">From retained records, UTC dates.</span></p>
  <svg class="trend" viewBox="0 0 ${w} ${h}" role="img" aria-label="${esc(summary)}">${grid}${bars}${line}${labels}</svg>
  <div class="key"><span class="k-cur">Last ${days} days</span><span class="k-prior">Previous ${days} days (same day position)</span></div>
  <details class="data"><summary>View chart data</summary><div class="tablewrap"><table><caption>Findings per day, current and previous period</caption><thead><tr><th scope="col">Date (UTC)</th><th scope="col" class="right">Findings</th><th scope="col">Previous date</th><th scope="col" class="right">Findings</th></tr></thead><tbody>${rowsHtml}</tbody></table></div></details></section>`;
}
