import { Directive, ElementRef, Input, Renderer2, effect, inject } from '@angular/core';
import { PriorityLevel, PriorityColors } from '../models/todo.model';

@Directive({
  selector: '[appPriorityClass]',
  standalone: true
})
export class PriorityClassDirective {
  @Input() set appPriorityClass(priority: PriorityLevel) {
    this.updateClass(priority);
  }

  private readonly el = inject(ElementRef);
  private readonly renderer = inject(Renderer2);

  private updateClass(priority: PriorityLevel): void {
    const color = PriorityColors[priority];
    this.renderer.setStyle(this.el.nativeElement, 'border-left-color', color);
    this.renderer.setStyle(this.el.nativeElement, 'transition', 'border-color 0.3s');
  }
}