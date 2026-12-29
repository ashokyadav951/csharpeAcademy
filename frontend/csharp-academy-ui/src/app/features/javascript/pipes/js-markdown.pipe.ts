import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'jsMarkdown',
  standalone: true,
})
export class JsMarkdownPipe implements PipeTransform {
  transform(raw: string | null | undefined): string {
    if (!raw) return '';

    // 1. Escape HTML first to guarantee safe rendering
    let text = raw
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;');

    // 2. Protect fenced code blocks
    const codeBlocks: string[] = [];
    text = text.replace(/```(\w+)?\n([\s\S]*?)```/g, (_, lang: string, code: string) => {
      const idx = codeBlocks.length;
      const cls = lang ? ` class="language-${lang}"` : '';
      codeBlocks.push(`<pre class="jsa-md-pre"><code${cls}>${code.trimEnd()}</code></pre>`);
      return `@@CODEBLOCK_${idx}@@`;
    });

    // 3. Protect inline code
    const inlineCodes: string[] = [];
    text = text.replace(/`([^`\n]+)`/g, (_, code: string) => {
      const idx = inlineCodes.length;
      inlineCodes.push(`<code class="jsa-inline-code">${code}</code>`);
      return `@@INLINE_${idx}@@`;
    });

    // 4. Parse markdown tables
    const lines = text.split('\n');
    const out: string[] = [];
    let i = 0;

    while (i < lines.length) {
      const line = lines[i];
      if (
        line.trim().startsWith('|') &&
        i + 1 < lines.length &&
        /^\|[\s:|-]+\|$/.test(lines[i + 1].trim())
      ) {
        const headers = line
          .trim()
          .slice(1, -1)
          .split('|')
          .map((c) => c.trim());
        i += 2;
        const rows: string[][] = [];
        while (i < lines.length && lines[i].trim().startsWith('|')) {
          rows.push(
            lines[i]
              .trim()
              .slice(1, -1)
              .split('|')
              .map((c) => c.trim())
          );
          i++;
        }
        const thead = `<thead><tr>${headers.map((h) => `<th>${this.inlineFmt(h)}</th>`).join('')}</tr></thead>`;
        const tbody = `<tbody>${rows
          .map((r) => `<tr>${r.map((c) => `<td>${this.inlineFmt(c)}</td>`).join('')}</tr>`)
          .join('')}</tbody>`;
        out.push(`<div class="table-responsive my-3"><table class="table table-sm jsa-md-table mb-0">${thead}${tbody}</table></div>`);
        continue;
      }

      // Unordered list block
      if (/^\s*-\s+/.test(line)) {
        const items: string[] = [];
        while (i < lines.length && /^\s*-\s+/.test(lines[i])) {
          items.push(`<li>${this.inlineFmt(lines[i].replace(/^\s*-\s+/, ''))}</li>`);
          i++;
        }
        out.push(`<ul class="jsa-md-list">${items.join('')}</ul>`);
        continue;
      }

      // Ordered list block
      if (/^\s*\d+\.\s+/.test(line)) {
        const items: string[] = [];
        while (i < lines.length && /^\s*\d+\.\s+/.test(lines[i])) {
          items.push(`<li>${this.inlineFmt(lines[i].replace(/^\s*\d+\.\s+/, ''))}</li>`);
          i++;
        }
        out.push(`<ol class="jsa-md-list">${items.join('')}</ol>`);
        continue;
      }

      if (line.trim().startsWith('@@CODEBLOCK_')) {
        out.push(line.trim());
      } else if (line.trim().length > 0) {
        out.push(`<p>${this.inlineFmt(line)}</p>`);
      }
      i++;
    }

    let html = out.join('\n');

    // 5. Restore protected inline code & fenced blocks
    html = html.replace(/@@INLINE_(\d+)@@/g, (_, idx) => inlineCodes[Number(idx)] ?? '');
    html = html.replace(/@@CODEBLOCK_(\d+)@@/g, (_, idx) => codeBlocks[Number(idx)] ?? '');
    return html;
  }

  private inlineFmt(input: string): string {
    return input
      .replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>')
      .replace(/\*([^*]+)\*/g, '<em>$1</em>');
  }
}
