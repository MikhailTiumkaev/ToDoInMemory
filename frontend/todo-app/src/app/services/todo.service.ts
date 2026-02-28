import { Injectable, inject, signal, computed, DestroyRef } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, map, of, tap, switchMap } from 'rxjs';
import { Todo, CreateTodo, UpdateTodo, TodoSummary, TodoStatistics, PriorityLevel } from '../models/todo.model';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { toSignal, toObservable } from '@angular/core/rxjs-interop';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TodoService {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly apiUrl = environment.apiUrl;
  
  // Signal-based state management
  private readonly todosSignal = signal<Todo[]>([]);
  private readonly loadingSignal = signal<boolean>(false);
  private readonly errorSignal = signal<string | null>(null);
  private readonly searchTermSignal = signal<string>('');
  
  // Public readonly signals
  public readonly todos = this.todosSignal.asReadonly();
  public readonly loading = this.loadingSignal.asReadonly();
  public readonly error = this.errorSignal.asReadonly();
  public readonly searchTerm = this.searchTermSignal.asReadonly();
  
  // Computed signals
  public readonly incompleteCount = computed(() => 
    this.todos().filter(t => !t.isCompleted).length
  );
  
  public readonly completedCount = computed(() => 
    this.todos().filter(t => t.isCompleted).length
  );
  
  public readonly criticalTodos = computed(() => 
    this.todos().filter(t => t.priority === PriorityLevel.Critical && !t.isCompleted)
  );
  
  public readonly overdueTodos = computed(() => 
    this.todos().filter(t => t.isOverdue)
  );
  
  public readonly filteredTodos = computed(() => {
    const term = this.searchTerm().toLowerCase();
    if (!term) return this.todos();
    
    return this.todos().filter(t => 
      t.title.toLowerCase().includes(term) ||
      t.description?.toLowerCase().includes(term) ||
      Array.from(t.tags).some(tag => tag.toLowerCase().includes(term))
    );
  });
  
  public readonly todosByPriority = computed(() => {
    const grouped = new Map<PriorityLevel, Todo[]>();
    for (const todo of this.todos()) {
      if (!grouped.has(todo.priority)) {
        grouped.set(todo.priority, []);
      }
      grouped.get(todo.priority)!.push(todo);
    }
    return grouped;
  });

  constructor() {
    this.loadTodos();
  }

  private loadTodos(): void {
    this.loadingSignal.set(true);
    this.errorSignal.set(null);
    
    this.http.get<Todo[]>(this.apiUrl).pipe(
      tap(todos => {
        // Convert date strings to Date objects
        const processedTodos = todos.map(t => ({
          ...t,
          createdAt: new Date(t.createdAt),
          updatedAt: t.updatedAt ? new Date(t.updatedAt) : undefined,
          dueDate: t.dueDate ? new Date(t.dueDate) : undefined
        }));
        this.todosSignal.set(processedTodos);
        this.loadingSignal.set(false);
      }),
      catchError(error => {
        this.errorSignal.set('Failed to load todos');
        this.loadingSignal.set(false);
        console.error('Error loading todos:', error);
        return of([]);
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe();
  }

  getTodoSummaries(): Observable<TodoSummary[]> {
    return this.http.get<TodoSummary[]>(`${this.apiUrl}/summaries`);
  }

  getStatistics(): Observable<TodoStatistics> {
    return this.http.get<TodoStatistics>(`${this.apiUrl}/statistics`);
  }

  searchTodos(term: string): Observable<Todo[]> {
    const params = new HttpParams().set('q', term);
    return this.http.get<Todo[]>(`${this.apiUrl}/search`, { params }).pipe(
      map(todos => todos.map(t => ({
        ...t,
        createdAt: new Date(t.createdAt),
        updatedAt: t.updatedAt ? new Date(t.updatedAt) : undefined,
        dueDate: t.dueDate ? new Date(t.dueDate) : undefined
      })))
    );
  }

  getTodo(id: number): Observable<Todo> {
    return this.http.get<Todo>(`${this.apiUrl}/${id}`).pipe(
      map(t => ({
        ...t,
        createdAt: new Date(t.createdAt),
        updatedAt: t.updatedAt ? new Date(t.updatedAt) : undefined,
        dueDate: t.dueDate ? new Date(t.dueDate) : undefined
      }))
    );
  }

  getTodosByPriority(priority: PriorityLevel): Observable<Todo[]> {
    return this.http.get<Todo[]>(`${this.apiUrl}/priority/${priority}`).pipe(
      map(todos => todos.map(t => ({
        ...t,
        createdAt: new Date(t.createdAt),
        updatedAt: t.updatedAt ? new Date(t.updatedAt) : undefined,
        dueDate: t.dueDate ? new Date(t.dueDate) : undefined
      })))
    );
  }

  createTodo(todo: CreateTodo): Observable<Todo> {
    this.loadingSignal.set(true);
    
    return this.http.post<Todo>(this.apiUrl, todo).pipe(
      map(newTodo => ({
        ...newTodo,
        createdAt: new Date(newTodo.createdAt),
        dueDate: newTodo.dueDate ? new Date(newTodo.dueDate) : undefined
      })),
      tap(newTodo => {
        this.todosSignal.update(todos => [...todos, newTodo]);
        this.loadingSignal.set(false);
      }),
      catchError(error => {
        this.errorSignal.set(error.error?.message || 'Failed to create todo');
        this.loadingSignal.set(false);
        throw error;
      })
    );
  }

  updateTodo(id: number, todo: UpdateTodo): Observable<Todo> {
    this.loadingSignal.set(true);
    
    return this.http.put<Todo>(`${this.apiUrl}/${id}`, todo).pipe(
      map(updatedTodo => ({
        ...updatedTodo,
        createdAt: new Date(updatedTodo.createdAt),
        updatedAt: new Date(updatedTodo.updatedAt!),
        dueDate: updatedTodo.dueDate ? new Date(updatedTodo.dueDate) : undefined
      })),
      tap(updatedTodo => {
        this.todosSignal.update(todos =>
          todos.map(t => t.id === id ? updatedTodo : t)
        );
        this.loadingSignal.set(false);
      }),
      catchError(error => {
        this.errorSignal.set(error.error?.message || 'Failed to update todo');
        this.loadingSignal.set(false);
        throw error;
      })
    );
  }

  toggleComplete(id: number): Observable<Todo> {
    return this.http.patch<Todo>(`${this.apiUrl}/${id}/toggle`, {}).pipe(
      map(toggledTodo => ({
        ...toggledTodo,
        createdAt: new Date(toggledTodo.createdAt),
        updatedAt: new Date(toggledTodo.updatedAt!),
        dueDate: toggledTodo.dueDate ? new Date(toggledTodo.dueDate) : undefined
      })),
      tap(toggledTodo => {
        this.todosSignal.update(todos =>
          todos.map(t => t.id === id ? toggledTodo : t)
        );
      })
    );
  }

  deleteTodo(id: number): Observable<void> {
    this.loadingSignal.set(true);
    
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      tap(() => {
        this.todosSignal.update(todos => todos.filter(t => t.id !== id));
        this.loadingSignal.set(false);
      }),
      catchError(error => {
        this.errorSignal.set('Failed to delete todo');
        this.loadingSignal.set(false);
        throw error;
      })
    );
  }

  setSearchTerm(term: string): void {
    this.searchTermSignal.set(term);
  }

  clearError(): void {
    this.errorSignal.set(null);
  }

  refresh(): void {
    this.loadTodos();
  }
}