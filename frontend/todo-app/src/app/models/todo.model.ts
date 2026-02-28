export enum PriorityLevel {
  Low = 1,
  Medium = 2,
  High = 3,
  Critical = 4
}

export interface Todo {
  id: number;
  title: string;
  description: string;
  isCompleted: boolean;
  createdAt: Date;
  updatedAt?: Date;
  dueDate?: Date;
  priority: PriorityLevel;
  tags: Set<string>;
  estimatedHours?: number;
  isOverdue?: boolean;
  timeUntilDue?: string;
  timeStatus: string;
}

export interface CreateTodo {
  title: string;
  description?: string;
  dueDate?: Date;
  priority: PriorityLevel;
  //tags?: Set<string>;
  estimatedHours?: number;
}

export interface UpdateTodo {
  title: string;
  description: string;
  isCompleted: boolean;
  dueDate?: Date;
  priority: PriorityLevel;
  tags: Set<string>;
  estimatedHours?: number;
}

export interface TodoSummary {
  id: number;
  title: string;
  isCompleted: boolean;
  priority: PriorityLevel;
  dueDate?: Date;
}

export interface TodoStatistics {
  totalCount: number;
  completedCount: number;
  pendingCount: number;
  overdueCount: number;
  criticalCount: number;
  completionRate: number;
}

export const PriorityLabels: Record<PriorityLevel, string> = {
  [PriorityLevel.Low]: 'Low',
  [PriorityLevel.Medium]: 'Medium',
  [PriorityLevel.High]: 'High',
  [PriorityLevel.Critical]: 'Critical'
};

export const PriorityColors: Record<PriorityLevel, string> = {
  [PriorityLevel.Low]: '#4caf50',
  [PriorityLevel.Medium]: '#ff9800',
  [PriorityLevel.High]: '#f44336',
  [PriorityLevel.Critical]: '#9c27b0'
};