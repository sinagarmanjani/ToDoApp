export interface Task {
  id: number;
  title: string;
  description: string;
  isCompleted: boolean;
  priority: number;
  dueDate: string | null;
  createdAt: string;
}

