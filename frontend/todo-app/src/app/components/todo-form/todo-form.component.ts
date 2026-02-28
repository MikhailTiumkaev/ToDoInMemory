import { Component, EventEmitter, Output, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { TodoService } from '../../services/todo.service';
import { PriorityLevel } from '../../models/todo.model';
import {DatePipe, JsonPipe} from '@angular/common';

@Component({
  imports: [
    JsonPipe,
    ReactiveFormsModule
  ],
  selector: 'app-todo-form',
  templateUrl: './todo-form.component.html',
  styleUrls: ['./todo-form.component.css']
})
export class TodoFormComponent {
  @Output() todoCreated = new EventEmitter<void>();
  
  private readonly fb = inject(FormBuilder);
  private readonly todoService = inject(TodoService);
  
  todoForm: FormGroup;
  isExpanded = signal<boolean>(false);
  submitting = signal<boolean>(false);
  
  readonly PriorityLevel = PriorityLevel;
  readonly priorities = [
    { value: PriorityLevel.Low, label: 'Low', color: '#4caf50' },
    { value: PriorityLevel.Medium, label: 'Medium', color: '#ff9800' },
    { value: PriorityLevel.High, label: 'High', color: '#f44336' },
    { value: PriorityLevel.Critical, label: 'Critical', color: '#9c27b0' }
  ];
  
  readonly tags = signal<string[]>([]);
  readonly tagInput = signal<string>('');

  constructor() {
    this.todoForm = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(200)]],
      description: ['', Validators.maxLength(1000)],
      priority: [PriorityLevel.Medium, Validators.required],
      dueDate: [''],
      estimatedHours: ['', [Validators.min(0), Validators.max(168)]],
      tags: [[]]
    });

    // Custom validator for due date
    this.todoForm.get('dueDate')?.valueChanges.subscribe(() => {
      this.validateDueDate();
    });
  }

  private validateDueDate(): void {
    const dueDate = this.todoForm.get('dueDate')?.value;
    if (dueDate) {
      const selectedDate = new Date(dueDate);
      const now = new Date();
      if (selectedDate < now) {
        this.todoForm.get('dueDate')?.setErrors({ pastDate: true });
      }
    }
  }

  addTag(): void {
    const tag = this.tagInput().trim();
    if (tag && !this.tags().includes(tag) && this.tags().length < 10) {
      this.tags.update(tags => [...tags, tag]);
      this.tagInput.set('');
      this.todoForm.patchValue({ tags: this.tags() });
    }
  }

  removeTag(tagToRemove: string): void {
    this.tags.update(tags => tags.filter(t => t !== tagToRemove));
    this.todoForm.patchValue({ tags: this.tags() });
  }

  toggleExpand(): void {
    this.isExpanded.update(value => !value);
  }

  resetForm(): void {
    this.todoForm.reset({
      priority: PriorityLevel.Medium,
      tags: []
    });
    this.tags.set([]);
    this.tagInput.set('');
    this.isExpanded.set(false);
  }

  onSubmit(): void {
    if (this.todoForm.invalid) {
      Object.keys(this.todoForm.controls).forEach(key => {
        const control = this.todoForm.get(key);
        control?.markAsTouched();
      });
      return;
    }

    this.submitting.set(true);

    const formValue = this.todoForm.value;
    const todoData = {
      title: formValue.title,
      description: formValue.description,
      priority: formValue.priority,
      dueDate: formValue.dueDate ? new Date(formValue.dueDate) : undefined,
      tags: new Set(formValue.tags),
      estimatedHours: formValue.estimatedHours ? Number(formValue.estimatedHours) : undefined
    };

    this.todoService.createTodo(todoData).subscribe({
      next: () => {
        this.resetForm();
        this.submitting.set(false);
        this.todoCreated.emit();
      },
      error: (err) => {
        console.error('Error creating todo:', err);
        this.submitting.set(false);
      }
    });
  }

  get titleControl() { return this.todoForm.get('title'); }
  get dueDateControl() { return this.todoForm.get('dueDate'); }
}