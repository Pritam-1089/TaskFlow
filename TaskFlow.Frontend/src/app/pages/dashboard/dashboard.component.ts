import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DashboardService } from '../../services/dashboard.service';
import { DashboardDto } from '../../models/api.models';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  template: `
    <div class="dashboard">
      <h1>Dashboard</h1>
      @if (data) {
        <div class="stats-grid">
          <div class="stat-card purple">
            <div class="stat-value">{{ data.totalProjects }}</div>
            <div class="stat-label">Projects</div>
          </div>
          <div class="stat-card blue">
            <div class="stat-value">{{ data.totalTasks }}</div>
            <div class="stat-label">Total Tasks</div>
          </div>
          <div class="stat-card green">
            <div class="stat-value">{{ data.completedTasks }}</div>
            <div class="stat-label">Completed</div>
          </div>
          <div class="stat-card red">
            <div class="stat-value">{{ data.overdueTasks }}</div>
            <div class="stat-label">Overdue</div>
          </div>
        </div>

        <div class="sections">
          <div class="section">
            <h3>Tasks by Status</h3>
            <div class="bar-chart">
              @for (entry of statusEntries; track entry[0]) {
                <div class="bar-row">
                  <span class="bar-label">{{ entry[0] }}</span>
                  <div class="bar-track">
                    <div class="bar-fill" [style.width.%]="getBarWidth(entry[1])" [class]="'status-' + entry[0].toLowerCase()"></div>
                  </div>
                  <span class="bar-count">{{ entry[1] }}</span>
                </div>
              }
            </div>
          </div>

          <div class="section">
            <h3>Recent Tasks</h3>
            @for (task of data.recentTasks; track task.id) {
              <div class="task-row">
                <span class="priority-dot" [class]="'p-' + task.priority.toLowerCase()"></span>
                <span class="task-title">{{ task.title }}</span>
                <span class="task-status" [class]="'s-' + task.status.toLowerCase()">{{ task.status }}</span>
              </div>
            } @empty {
              <p class="empty">No tasks yet. <a routerLink="/projects">Create a project</a> to get started.</p>
            }
          </div>
        </div>
      } @else {
        <p>Loading...</p>
      }
    </div>
  `,
  styles: [`
    h1 { font-size: 24px; margin-bottom: 24px; color: #1a1a2e; }
    .stats-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 32px; }
    .stat-card { padding: 24px; border-radius: 12px; color: #fff; }
    .stat-value { font-size: 32px; font-weight: 700; }
    .stat-label { font-size: 14px; opacity: 0.85; margin-top: 4px; }
    .purple { background: linear-gradient(135deg, #7c3aed, #a855f7); }
    .blue { background: linear-gradient(135deg, #2563eb, #3b82f6); }
    .green { background: linear-gradient(135deg, #059669, #10b981); }
    .red { background: linear-gradient(135deg, #dc2626, #ef4444); }
    .sections { display: grid; grid-template-columns: 1fr 1fr; gap: 24px; }
    .section { background: #fff; padding: 24px; border-radius: 12px; box-shadow: 0 1px 4px rgba(0,0,0,0.06); }
    h3 { margin: 0 0 16px; font-size: 16px; color: #1a1a2e; }
    .bar-row { display: flex; align-items: center; gap: 12px; margin-bottom: 12px; }
    .bar-label { width: 80px; font-size: 13px; color: #64748b; }
    .bar-track { flex: 1; height: 8px; background: #f1f5f9; border-radius: 4px; overflow: hidden; }
    .bar-fill { height: 100%; border-radius: 4px; transition: width 0.3s; }
    .bar-count { font-size: 13px; font-weight: 600; color: #374151; width: 24px; text-align: right; }
    .status-todo { background: #94a3b8; }
    .status-inprogress { background: #3b82f6; }
    .status-review { background: #f59e0b; }
    .status-done { background: #10b981; }
    .task-row { display: flex; align-items: center; gap: 10px; padding: 10px 0; border-bottom: 1px solid #f1f5f9; }
    .priority-dot { width: 8px; height: 8px; border-radius: 50%; }
    .p-low { background: #94a3b8; } .p-medium { background: #3b82f6; } .p-high { background: #f59e0b; } .p-urgent { background: #ef4444; }
    .task-title { flex: 1; font-size: 14px; color: #1e293b; }
    .task-status { font-size: 12px; padding: 3px 10px; border-radius: 12px; font-weight: 500; }
    .s-todo { background: #f1f5f9; color: #64748b; }
    .s-inprogress { background: #dbeafe; color: #2563eb; }
    .s-review { background: #fef3c7; color: #d97706; }
    .s-done { background: #d1fae5; color: #059669; }
    .empty { font-size: 14px; color: #94a3b8; }
    .empty a { color: #7c3aed; }
    @media (max-width: 768px) {
      .stats-grid { grid-template-columns: repeat(2, 1fr); }
      .sections { grid-template-columns: 1fr; }
    }
  `]
})
export class DashboardComponent implements OnInit {
  data?: DashboardDto;
  statusEntries: [string, number][] = [];

  constructor(private dashboardService: DashboardService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.dashboardService.getDashboard().subscribe(d => {
      this.data = d;
      this.statusEntries = Object.entries(d.tasksByStatus);
      this.cdr.markForCheck();
    });
  }

  getBarWidth(count: number): number {
    const max = Math.max(...this.statusEntries.map(e => e[1]), 1);
    return (count / max) * 100;
  }
}
