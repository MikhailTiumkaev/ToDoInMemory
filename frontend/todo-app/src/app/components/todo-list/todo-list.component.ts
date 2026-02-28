import { Component, inject, signal, computed, viewChild, effect } from '@angular/core';
import { TodoService } from '../../services/todo.service';
import { PriorityLevel, PriorityLabels, TodoStatistics } from '../../models/todo.model';
import { TodoFormComponent } from '../todo-form/todo-form.component'
import { PriorityClassDirective } from '../../directives/priority-class.directive'
import { CommonModule, DatePipe } from '@angular/common';

@Component({
  imports: [
    TodoFormComponent, 
    PriorityClassDirective,
    DatePipe,
    CommonModule
  ],
  selector: 'app-todo-list',
  templateUrl: './todo-list.component.html',
  styleUrls: ['./todo-list.component.css']
})
export class TodoListComponent {
  readonly todoService = inject(TodoService);
  
  // View children
  readonly searchInput = viewChild<HTMLInputElement>('searchInput');
  
  // Signals from service
  readonly todos = this.todoService.filteredTodos;
  readonly loading = this.todoService.loading;
  readonly error = this.todoService.error;
  readonly incompleteCount = this.todoService.incompleteCount;
  readonly completedCount = this.todoService.completedCount;
  readonly criticalTodos = this.todoService.criticalTodos;
  readonly overdueTodos = this.todoService.overdueTodos;
  readonly todosByPriority = this.todoService.todosByPriority;
  
  // Local signals
  readonly filterPriority = signal<PriorityLevel | undefined>(undefined);
  readonly showCompleted = signal<boolean>(true);
  readonly sortBy = signal<'priority' | 'dueDate' | 'created'>('priority');
  readonly statistics = signal<TodoStatistics | null>(null);
  readonly selectedTodoId = signal<number | null>(null);
  
  // Computed filtered and sorted todos
  readonly displayedTodos = computed(() => {
    let filtered = this.todos();
    
    if (this.filterPriority()) {
      filtered = filtered.filter(t => t.priority === this.filterPriority());
    }
    
    if (!this.showCompleted()) {
      filtered = filtered.filter(t => !t.isCompleted);
    }
    
    // Sort
    const sort = this.sortBy();
    return [...filtered].sort((a, b) => {
      switch (sort) {
        case 'priority':
          return b.priority - a.priority;
        case 'dueDate':
          if (!a.dueDate) return 1;
          if (!b.dueDate) return -1;
          return a.dueDate.getTime() - b.dueDate.getTime();
        case 'created':
          return b.createdAt.getTime() - a.createdAt.getTime();
        default:
          return 0;
      }
    });
  });

  readonly PriorityLevel = PriorityLevel;
  readonly priorityLabels = PriorityLabels;

  constructor() {
    // Load statistics on init
    //this.loadStatistics();
    
    // Effect to log changes
    effect(() => {
      console.log(`Todos updated: ${this.todos().length} items`);
    });
  }

  // loadStatistics(): void {
  //   this.todoService.getStatistics().subscribe({
  //     next: (stats) => this.statistics.set(stats),
  //     error: (err) => console.error('Failed to load statistics:', err)
  //   });
  // }

  toggleComplete(id: number): void {
    this.selectedTodoId.set(id);
    this.todoService.toggleComplete(id).subscribe({
      next: () => {
        this.selectedTodoId.set(null);
        //this.loadStatistics();
      },
      error: (err) => {
        console.error('Error toggling todo:', err);
        this.selectedTodoId.set(null);
      }
    });
  }

  deleteTodo(id: number): void {
    if (confirm('Are you sure you want to delete this todo?')) {
      this.selectedTodoId.set(id);
      this.todoService.deleteTodo(id).subscribe({
        next: () => {
          this.selectedTodoId.set(null);
          //this.loadStatistics();
        },
        error: (err) => {
          console.error('Error deleting todo:', err);
          this.selectedTodoId.set(null);
        }
      });
    }
  }

  onSearch(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.todoService.setSearchTerm(input.value);
  }

  clearSearch(): void {
    this.todoService.setSearchTerm('');
    const input = this.searchInput();
    if (input) {
      input.value = '';
    }
  }

  setFilterPriority(priority?: PriorityLevel): void {
    this.filterPriority.set(priority);
  }

  setSortBy(sort: 'priority' | 'dueDate' | 'created'): void {
    this.sortBy.set(sort);
  }

  toggleShowCompleted(): void {
    this.showCompleted.update(value => !value);
  }

  getPriorityClass(priority: PriorityLevel): string {
    const classes: Record<PriorityLevel, string> = {
      [PriorityLevel.Low]: 'priority-low',
      [PriorityLevel.Medium]: 'priority-medium',
      [PriorityLevel.High]: 'priority-high',
      [PriorityLevel.Critical]: 'priority-critical'
    };
    return classes[priority];
  }

  getProgressPercentage(): number {
    const total = this.todos().length;
    if (total === 0) return 0;
    return (this.completedCount() / total) * 100;
  }

  refresh(): void {
    this.todoService.refresh();
    //this.loadStatistics();
  }

  clearError(): void {
    this.todoService.clearError();
  }

  isSelected(id: number): boolean {
    return this.selectedTodoId() === id;
  }
}