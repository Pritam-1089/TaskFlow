export interface AuthResponse {
  token: string;
  userId: number;
  fullName: string;
  email: string;
}

export interface ProjectDto {
  id: number;
  name: string;
  description?: string;
  createdBy: string;
  createdAt: string;
  memberCount: number;
  taskCount: number;
}

export interface ProjectDetailDto {
  id: number;
  name: string;
  description?: string;
  createdBy: string;
  createdAt: string;
  members: MemberDto[];
  tasks: TaskDto[];
}

export interface MemberDto {
  id: number;
  userId: number;
  fullName: string;
  email: string;
  role: string;
  joinedAt: string;
}

export interface TaskDto {
  id: number;
  title: string;
  description?: string;
  status: TaskStatus;
  priority: TaskPriority;
  assignedTo?: string;
  assignedToUserId?: number;
  dueDate?: string;
  createdAt: string;
  commentCount: number;
}

export interface TaskDetailDto extends TaskDto {
  projectName: string;
  comments: CommentDto[];
  activityLogs: ActivityLogDto[];
}

export interface CommentDto {
  id: number;
  content: string;
  userName: string;
  createdAt: string;
}

export interface ActivityLogDto {
  id: number;
  action: string;
  userName: string;
  createdAt: string;
}

export interface DashboardDto {
  totalProjects: number;
  totalTasks: number;
  completedTasks: number;
  overdueTasks: number;
  tasksByStatus: Record<string, number>;
  tasksByPriority: Record<string, number>;
  recentTasks: TaskDto[];
}

export type TaskStatus = 'Todo' | 'InProgress' | 'Review' | 'Done';
export type TaskPriority = 'Low' | 'Medium' | 'High' | 'Urgent';
