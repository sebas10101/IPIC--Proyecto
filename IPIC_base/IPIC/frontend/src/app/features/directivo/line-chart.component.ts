import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

export interface ChartSeries {
  name: string;
  color: string;
  values: number[];
}

interface Tick {
  value: number;
  y: number;
}

interface XLabel {
  x: number;
  text: string;
}

interface Dot {
  x: number;
  y: number;
  value: number;
}

interface DrawnSeries {
  name: string;
  color: string;
  points: string;
  dots: Dot[];
}

// Gráfica de líneas en SVG puro (sin librerías). Se reutiliza en el dashboard y en reportes.
@Component({
  selector: 'app-line-chart',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <figure class="chart">
      <svg [attr.viewBox]="'0 0 ' + width + ' ' + height" role="img" [attr.aria-label]="title()">
        @for (t of yTicks(); track t.value) {
          <line class="chart-grid" [attr.x1]="padLeft" [attr.x2]="width - padRight" [attr.y1]="t.y" [attr.y2]="t.y" />
          <text class="chart-axis" text-anchor="end" [attr.x]="padLeft - 6" [attr.y]="t.y + 3">{{ t.value }}</text>
        }
        @for (l of xLabels(); track l.x) {
          <text class="chart-axis" text-anchor="middle" [attr.x]="l.x" [attr.y]="height - 8">{{ l.text }}</text>
        }
        @for (s of drawn(); track s.name) {
          <polyline fill="none" stroke-width="2.2" stroke-linejoin="round" [attr.stroke]="s.color" [attr.points]="s.points" />
          @for (d of s.dots; track $index) {
            <circle r="2.8" [attr.cx]="d.x" [attr.cy]="d.y" [attr.fill]="s.color">
              <title>{{ s.name }}: {{ d.value }}</title>
            </circle>
          }
        }
      </svg>
      <figcaption class="chart-legend">
        @for (s of series(); track s.name) {
          <span><i [style.background]="s.color"></i>{{ s.name }}</span>
        }
      </figcaption>
    </figure>
  `,
})
export class LineChartComponent {
  readonly title = input('Gráfica');
  readonly labels = input.required<string[]>();
  readonly series = input.required<ChartSeries[]>();

  protected readonly width = 720;
  protected readonly height = 260;
  protected readonly padLeft = 36;
  protected readonly padRight = 12;
  protected readonly padTop = 12;
  protected readonly padBottom = 28;

  private readonly maxY = computed(() => {
    const max = Math.max(0, ...this.series().flatMap((s) => s.values));
    return Math.max(1, Math.ceil(max / 4)) * 4;
  });

  protected readonly yTicks = computed<Tick[]>(() => {
    const max = this.maxY();
    return [0, 1, 2, 3, 4].map((i) => ({ value: (max / 4) * i, y: this.yOf((max / 4) * i) }));
  });

  protected readonly xLabels = computed<XLabel[]>(() => {
    const labels = this.labels();
    const every = Math.max(1, Math.ceil(labels.length / 8));
    return labels.flatMap((text, i) => (i % every === 0 ? [{ x: this.xOf(i), text }] : []));
  });

  protected readonly drawn = computed<DrawnSeries[]>(() =>
    this.series().map((s) => {
      const dots = s.values.map((value, i) => ({ x: this.xOf(i), y: this.yOf(value), value }));
      return { name: s.name, color: s.color, dots, points: dots.map((d) => `${d.x},${d.y}`).join(' ') };
    })
  );

  private xOf(index: number): number {
    const count = this.labels().length;
    const span = this.width - this.padLeft - this.padRight;
    return this.padLeft + (count <= 1 ? span / 2 : (index * span) / (count - 1));
  }

  private yOf(value: number): number {
    const span = this.height - this.padTop - this.padBottom;
    return this.padTop + span - (value / this.maxY()) * span;
  }
}
