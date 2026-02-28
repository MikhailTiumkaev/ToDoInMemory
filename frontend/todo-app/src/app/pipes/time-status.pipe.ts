import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'timeStatus',
  standalone: true
})
export class TimeStatusPipe implements PipeTransform {
  transform(dueDate: Date | undefined, isCompleted: boolean): string {
    if (!dueDate) return 'No due date';
    if (isCompleted) return 'Completed';
    
    const now = new Date();
    const due = new Date(dueDate);
    const diffMs = due.getTime() - now.getTime();
    const diffHours = diffMs / (1000 * 60 * 60);
    const diffDays = diffHours / 24;
    
    if (diffMs < 0) return 'Overdue';
    if (diffHours < 24) return 'Due soon';
    if (diffDays < 7) return `Due in ${Math.round(diffDays)} days`;
    return `Due on ${due.toLocaleDateString()}`;
  }
}